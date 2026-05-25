using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using NeonHarbor.Core.Contracts;
using NeonHarbor.Gameplay.Routing;

namespace NeonHarbor.Gameplay.Employees
{
    public enum EmployeeRole
    {
        Cleaner,
        Grower,
        Handler,
        Technician
    }

    public enum EmployeeErrorReason
    {
        None,
        Unpaid,
        NoBedOrLocker,
        MissingInput,
        FullOutput,
        BlockedRoute,
        NoTask
    }

    public enum EmployeeTaskKind
    {
        OperateStation,
        TransferRoute,
        CollectTrash
    }

    public sealed class EmployeeState
    {
        private readonly List<string> _assignedStationIds = new();
        private readonly List<EmployeeRoute> _assignedRoutes = new();

        public EmployeeState(string employeeId, EmployeeRole role, string propertyId, int dailyWage)
        {
            if (dailyWage < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(dailyWage), "Daily wage cannot be negative.");
            }

            EmployeeId = new StableId(employeeId).Value;
            Role = role;
            PropertyId = new StableId(propertyId).Value;
            DailyWage = dailyWage;
        }

        public string EmployeeId { get; }
        public EmployeeRole Role { get; }
        public string PropertyId { get; }
        public int DailyWage { get; }
        public int PaidThroughDay { get; private set; }
        public IReadOnlyList<string> AssignedStationIds => new ReadOnlyCollection<string>(_assignedStationIds);
        public IReadOnlyList<EmployeeRoute> AssignedRoutes => new ReadOnlyCollection<EmployeeRoute>(_assignedRoutes);

        public void MarkPaidThrough(int day)
        {
            if (day < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(day));
            }

            PaidThroughDay = Math.Max(PaidThroughDay, day);
        }

        public void AssignStation(string stationId)
        {
            stationId = new StableId(stationId).Value;
            if (!_assignedStationIds.Contains(stationId, StringComparer.Ordinal))
            {
                _assignedStationIds.Add(stationId);
            }
        }

        public void AssignRoute(EmployeeRoute route)
        {
            if (Role != EmployeeRole.Handler)
            {
                throw new InvalidOperationException("Only handlers can be assigned routes.");
            }

            if (route.PropertyId != PropertyId)
            {
                throw new InvalidOperationException("Employee routes must stay within the employee property.");
            }

            if (_assignedRoutes.Count >= 5)
            {
                throw new InvalidOperationException("Handlers can support up to five assigned routes.");
            }

            if (_assignedRoutes.Any(existing => existing.RouteId == route.RouteId))
            {
                return;
            }

            _assignedRoutes.Add(route);
        }
    }

    public sealed record EmployeeAutomationTask(
        EmployeeTaskKind Kind,
        string EmployeeId,
        string TargetId,
        string? RouteId = null,
        string? ItemId = null,
        int Quantity = 1);

    public sealed record EmployeeTaskSelection(
        EmployeeAutomationTask? Task,
        EmployeeErrorReason ErrorReason,
        string VisibleReason)
    {
        public bool Success => Task != null;
    }

    public sealed record EmployeeWorkResult(
        bool Success,
        EmployeeAutomationTask? Task,
        EmployeeErrorReason ErrorReason,
        string VisibleReason);

    public sealed record EmployeePaymentResult(
        string EmployeeId,
        bool Success,
        EmployeeErrorReason ErrorReason,
        string VisibleReason,
        int CashRemaining);

    public sealed class EmployeeAutomationState
    {
        private readonly HashSet<string> _blockedRouteIds = new(StringComparer.Ordinal);
        private readonly HashSet<string> _blockedConnections = new(StringComparer.Ordinal);

        public EmployeeAutomationState(int cashOnHand = 0)
        {
            if (cashOnHand < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(cashOnHand));
            }

            CashOnHand = cashOnHand;
        }

        public int CashOnHand { get; private set; }
        public Dictionary<string, AutomationPropertyState> Properties { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, AutomationContainerState> Containers { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, AutomationStationState> Stations { get; } = new(StringComparer.Ordinal);
        public Dictionary<string, EmployeeState> Employees { get; } = new(StringComparer.Ordinal);

        public void AddCash(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            CashOnHand += amount;
        }

        public bool TrySpendCash(int amount)
        {
            if (amount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            if (CashOnHand < amount)
            {
                return false;
            }

            CashOnHand -= amount;
            return true;
        }

        public void BlockRoute(string routeId)
        {
            _blockedRouteIds.Add(new StableId(routeId).Value);
        }

        public void UnblockRoute(string routeId)
        {
            _blockedRouteIds.Remove(new StableId(routeId).Value);
        }

        public void BlockConnection(string sourceEndpointId, string destinationEndpointId)
        {
            _blockedConnections.Add(BuildConnectionKey(sourceEndpointId, destinationEndpointId));
        }

        public bool IsBlocked(EmployeeRoute route)
        {
            return _blockedRouteIds.Contains(route.RouteId) ||
                _blockedConnections.Contains(BuildConnectionKey(route.Source.EndpointId, route.Destination.EndpointId));
        }

        public bool IsCleanerPathBlocked(string propertyId)
        {
            return _blockedConnections.Contains(BuildConnectionKey($"trash.{propertyId}", $"dumpster.{propertyId}"));
        }

        private static string BuildConnectionKey(string sourceEndpointId, string destinationEndpointId)
        {
            return $"{new StableId(sourceEndpointId).Value}->{new StableId(destinationEndpointId).Value}";
        }
    }
}
