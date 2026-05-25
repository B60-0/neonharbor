using System;
using System.Collections.Generic;
using System.Linq;
using NeonHarbor.Gameplay.Routing;

namespace NeonHarbor.Gameplay.Employees
{
    public sealed class EmployeeAutomationService
    {
        private readonly EmployeeAutomationState _state;

        public EmployeeAutomationService(EmployeeAutomationState state)
        {
            _state = state ?? throw new ArgumentNullException(nameof(state));
        }

        public EmployeeTaskSelection SelectTask(string employeeId, int currentDay)
        {
            EmployeeState employee = GetEmployee(employeeId);
            EmployeeErrorReason readiness = GetReadinessError(employee, currentDay);
            if (readiness != EmployeeErrorReason.None)
            {
                return Failure(readiness);
            }

            return employee.Role switch
            {
                EmployeeRole.Cleaner => SelectCleanerTask(employee),
                EmployeeRole.Grower => SelectStationTask(
                    employee,
                    AutomationStationKind.GrowPod,
                    AutomationStationKind.DryingRack,
                    AutomationStationKind.SporeBed),
                EmployeeRole.Handler => SelectRouteTask(employee),
                EmployeeRole.Technician => SelectStationTask(
                    employee,
                    AutomationStationKind.MixingStation,
                    AutomationStationKind.ProcessorStation),
                _ => Failure(EmployeeErrorReason.NoTask)
            };
        }

        public EmployeeWorkResult ExecuteNextTask(string employeeId, int currentDay)
        {
            EmployeeTaskSelection selection = SelectTask(employeeId, currentDay);
            if (!selection.Success)
            {
                return new EmployeeWorkResult(false, null, selection.ErrorReason, selection.VisibleReason);
            }

            EmployeeAutomationTask task = selection.Task!;
            switch (task.Kind)
            {
                case EmployeeTaskKind.OperateStation:
                    _state.Stations[task.TargetId].Operate();
                    break;
                case EmployeeTaskKind.TransferRoute:
                    ExecuteRouteTransfer(GetEmployee(employeeId), task.RouteId!);
                    break;
                case EmployeeTaskKind.CollectTrash:
                    _state.Properties[task.TargetId].CollectTrashToDumpster(task.Quantity);
                    break;
                default:
                    throw new InvalidOperationException("Unsupported employee task.");
            }

            return new EmployeeWorkResult(true, task, EmployeeErrorReason.None, ToVisibleReason(EmployeeErrorReason.None));
        }

        public EmployeePaymentResult PayEmployeeForDay(string employeeId, int day)
        {
            EmployeeState employee = GetEmployee(employeeId);
            if (employee.PaidThroughDay >= day)
            {
                return new EmployeePaymentResult(employee.EmployeeId, true, EmployeeErrorReason.None, ToVisibleReason(EmployeeErrorReason.None), _state.CashOnHand);
            }

            if (!_state.TrySpendCash(employee.DailyWage))
            {
                return new EmployeePaymentResult(employee.EmployeeId, false, EmployeeErrorReason.Unpaid, ToVisibleReason(EmployeeErrorReason.Unpaid), _state.CashOnHand);
            }

            employee.MarkPaidThrough(day);
            return new EmployeePaymentResult(employee.EmployeeId, true, EmployeeErrorReason.None, ToVisibleReason(EmployeeErrorReason.None), _state.CashOnHand);
        }

        public IReadOnlyList<EmployeePaymentResult> PayDailyWages(int day)
        {
            return _state.Employees.Values
                .OrderBy(employee => employee.EmployeeId, StringComparer.Ordinal)
                .Select(employee => PayEmployeeForDay(employee.EmployeeId, day))
                .ToList();
        }

        public static string ToVisibleReason(EmployeeErrorReason reason)
        {
            return reason switch
            {
                EmployeeErrorReason.None => "ready",
                EmployeeErrorReason.Unpaid => "unpaid",
                EmployeeErrorReason.NoBedOrLocker => "no bed/locker",
                EmployeeErrorReason.MissingInput => "missing input",
                EmployeeErrorReason.FullOutput => "full output",
                EmployeeErrorReason.BlockedRoute => "blocked route",
                EmployeeErrorReason.NoTask => "no task",
                _ => "no task"
            };
        }

        private EmployeeTaskSelection SelectCleanerTask(EmployeeState employee)
        {
            if (!_state.Properties.TryGetValue(employee.PropertyId, out AutomationPropertyState? property))
            {
                return Failure(EmployeeErrorReason.NoBedOrLocker);
            }

            if (property.TrashQuantity <= 0)
            {
                return Failure(EmployeeErrorReason.NoTask);
            }

            if (property.DumpsterSpace <= 0)
            {
                return Failure(EmployeeErrorReason.FullOutput);
            }

            if (_state.IsCleanerPathBlocked(property.PropertyId))
            {
                return Failure(EmployeeErrorReason.BlockedRoute);
            }

            return Success(new EmployeeAutomationTask(EmployeeTaskKind.CollectTrash, employee.EmployeeId, property.PropertyId));
        }

        private EmployeeTaskSelection SelectStationTask(EmployeeState employee, params AutomationStationKind[] supportedKinds)
        {
            if (employee.AssignedStationIds.Count == 0)
            {
                return Failure(EmployeeErrorReason.NoTask);
            }

            List<EmployeeErrorReason> diagnostics = new();
            foreach (string stationId in employee.AssignedStationIds)
            {
                if (!_state.Stations.TryGetValue(stationId, out AutomationStationState? station) ||
                    station.PropertyId != employee.PropertyId ||
                    !supportedKinds.Contains(station.Kind))
                {
                    continue;
                }

                if (!station.HasOutputSpace)
                {
                    diagnostics.Add(EmployeeErrorReason.FullOutput);
                    continue;
                }

                if (!station.HasRequiredInput)
                {
                    diagnostics.Add(EmployeeErrorReason.MissingInput);
                    continue;
                }

                return Success(new EmployeeAutomationTask(EmployeeTaskKind.OperateStation, employee.EmployeeId, station.StationId));
            }

            return Failure(diagnostics.Count == 0 ? EmployeeErrorReason.NoTask : diagnostics[0]);
        }

        private EmployeeTaskSelection SelectRouteTask(EmployeeState employee)
        {
            if (employee.AssignedRoutes.Count == 0)
            {
                return Failure(EmployeeErrorReason.NoTask);
            }

            List<EmployeeErrorReason> diagnostics = new();
            foreach (EmployeeRoute route in employee.AssignedRoutes.OrderBy(route => route.Priority).ThenBy(route => route.RouteId, StringComparer.Ordinal))
            {
                if (_state.IsBlocked(route))
                {
                    diagnostics.Add(EmployeeErrorReason.BlockedRoute);
                    continue;
                }

                int available = GetAvailableQuantity(route.Source, route.ItemId);
                if (available <= 0)
                {
                    diagnostics.Add(EmployeeErrorReason.MissingInput);
                    continue;
                }

                int space = GetAvailableSpace(route.Destination, route.ItemId);
                if (space <= 0)
                {
                    diagnostics.Add(EmployeeErrorReason.FullOutput);
                    continue;
                }

                int quantity = Math.Min(route.MaxQuantity, Math.Min(available, space));
                return Success(new EmployeeAutomationTask(
                    EmployeeTaskKind.TransferRoute,
                    employee.EmployeeId,
                    route.Destination.EndpointId,
                    route.RouteId,
                    route.ItemId,
                    quantity));
            }

            return Failure(diagnostics.Count == 0 ? EmployeeErrorReason.NoTask : diagnostics[0]);
        }

        private void ExecuteRouteTransfer(EmployeeState employee, string routeId)
        {
            EmployeeRoute route = employee.AssignedRoutes.Single(candidate => candidate.RouteId == routeId);
            int quantity = Math.Min(route.MaxQuantity, Math.Min(GetAvailableQuantity(route.Source, route.ItemId), GetAvailableSpace(route.Destination, route.ItemId)));
            if (quantity <= 0)
            {
                throw new InvalidOperationException("Route is no longer executable.");
            }

            RemoveFromEndpoint(route.Source, route.ItemId, quantity);
            AddToEndpoint(route.Destination, route.ItemId, quantity);
        }

        private EmployeeErrorReason GetReadinessError(EmployeeState employee, int currentDay)
        {
            if (employee.PaidThroughDay < currentDay)
            {
                return EmployeeErrorReason.Unpaid;
            }

            if (!_state.Properties.TryGetValue(employee.PropertyId, out AutomationPropertyState? property))
            {
                return EmployeeErrorReason.NoBedOrLocker;
            }

            int assignedEmployees = _state.Employees.Values.Count(candidate => candidate.PropertyId == employee.PropertyId);
            return property.AccommodationSlots >= assignedEmployees ? EmployeeErrorReason.None : EmployeeErrorReason.NoBedOrLocker;
        }

        private int GetAvailableQuantity(RouteEndpoint endpoint, string itemId)
        {
            return endpoint.Kind switch
            {
                RouteEndpointKind.Container or RouteEndpointKind.LoadingBay => _state.Containers.TryGetValue(endpoint.EndpointId, out AutomationContainerState? container) ? container.GetQuantity(itemId) : 0,
                RouteEndpointKind.StationOutput => _state.Stations.TryGetValue(endpoint.EndpointId, out AutomationStationState? station) ? station.GetOutputQuantityFor(itemId) : 0,
                _ => 0
            };
        }

        private int GetAvailableSpace(RouteEndpoint endpoint, string itemId)
        {
            return endpoint.Kind switch
            {
                RouteEndpointKind.Container or RouteEndpointKind.LoadingBay => _state.Containers.TryGetValue(endpoint.EndpointId, out AutomationContainerState? container) ? container.GetAvailableSpace() : 0,
                RouteEndpointKind.StationInput => _state.Stations.TryGetValue(endpoint.EndpointId, out AutomationStationState? station) ? station.GetInputSpaceFor(itemId) : 0,
                _ => 0
            };
        }

        private void RemoveFromEndpoint(RouteEndpoint endpoint, string itemId, int quantity)
        {
            switch (endpoint.Kind)
            {
                case RouteEndpointKind.Container:
                case RouteEndpointKind.LoadingBay:
                    _state.Containers[endpoint.EndpointId].Remove(itemId, quantity);
                    break;
                case RouteEndpointKind.StationOutput:
                    _state.Stations[endpoint.EndpointId].RemoveOutput(itemId, quantity);
                    break;
                default:
                    throw new InvalidOperationException("Endpoint cannot provide route items.");
            }
        }

        private void AddToEndpoint(RouteEndpoint endpoint, string itemId, int quantity)
        {
            switch (endpoint.Kind)
            {
                case RouteEndpointKind.Container:
                case RouteEndpointKind.LoadingBay:
                    _state.Containers[endpoint.EndpointId].Add(itemId, quantity);
                    break;
                case RouteEndpointKind.StationInput:
                    _state.Stations[endpoint.EndpointId].AddInput(itemId, quantity);
                    break;
                default:
                    throw new InvalidOperationException("Endpoint cannot receive route items.");
            }
        }

        private EmployeeState GetEmployee(string employeeId)
        {
            if (!_state.Employees.TryGetValue(employeeId, out EmployeeState? employee))
            {
                throw new InvalidOperationException($"Unknown employee '{employeeId}'.");
            }

            return employee;
        }

        private static EmployeeTaskSelection Success(EmployeeAutomationTask task)
        {
            return new EmployeeTaskSelection(task, EmployeeErrorReason.None, ToVisibleReason(EmployeeErrorReason.None));
        }

        private static EmployeeTaskSelection Failure(EmployeeErrorReason reason)
        {
            return new EmployeeTaskSelection(null, reason, ToVisibleReason(reason));
        }
    }
}
