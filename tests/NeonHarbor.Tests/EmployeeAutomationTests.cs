using NeonHarbor.Gameplay.Employees;
using NeonHarbor.Gameplay.Routing;

namespace NeonHarbor.Tests;

public static class EmployeeAutomationTests
{
    private const int DayOne = 1;
    private const string PropertyId = "property.tidewalk_room";
    private const string FictionalInputId = "item.neon_starter";
    private const string FictionalOutputId = "item.seafoam_bundle";

    public static void GrowerSelectsAssignedStationTask()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, bedSlots: 1);
        var station = new AutomationStationState("station.grow_pod_a", PropertyId, AutomationStationKind.GrowPod, FictionalInputId, FictionalOutputId);
        station.SeedInput(1);
        state.Stations.Add(station.StationId, station);

        var grower = new EmployeeState("employee.mara", EmployeeRole.Grower, PropertyId, dailyWage: 10);
        grower.AssignStation(station.StationId);
        state.Employees.Add(grower.EmployeeId, grower);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(grower.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(grower.EmployeeId, DayOne);

        Assert(selection.Success, "Expected grower to select an assigned grow pod.");
        Assert(selection.Task!.Kind == EmployeeTaskKind.OperateStation, "Expected station operation task.");
        Assert(selection.Task.TargetId == station.StationId, "Expected the assigned station.");
    }

    public static void TechnicianSelectsProcessorTask()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, lockerSlots: 1);
        var station = new AutomationStationState("station.spark_processor_a", PropertyId, AutomationStationKind.ProcessorStation, FictionalInputId, FictionalOutputId);
        station.SeedInput(1);
        state.Stations.Add(station.StationId, station);

        var technician = new EmployeeState("employee.ren", EmployeeRole.Technician, PropertyId, dailyWage: 10);
        technician.AssignStation(station.StationId);
        state.Employees.Add(technician.EmployeeId, technician);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(technician.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(technician.EmployeeId, DayOne);

        Assert(selection.Success, "Expected technician to select a processor station.");
        Assert(selection.Task!.TargetId == station.StationId, "Expected assigned processor target.");
    }

    public static void PaymentControlsEmployeeAvailability()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 10, bedSlots: 1, trashQuantity: 1, dumpsterCapacity: 2);
        var cleaner = new EmployeeState("employee.ori", EmployeeRole.Cleaner, PropertyId, dailyWage: 10);
        state.Employees.Add(cleaner.EmployeeId, cleaner);

        var service = new EmployeeAutomationService(state);

        EmployeeTaskSelection unpaid = service.SelectTask(cleaner.EmployeeId, DayOne);
        Assert(!unpaid.Success, "Expected unpaid employee to be unavailable.");
        Assert(unpaid.ErrorReason == EmployeeErrorReason.Unpaid, "Expected unpaid visible reason.");

        EmployeePaymentResult paid = service.PayEmployeeForDay(cleaner.EmployeeId, DayOne);
        Assert(paid.Success, "Expected payment to succeed with enough cash.");
        Assert(paid.CashRemaining == 0, "Expected cash to be spent on wage.");

        EmployeeTaskSelection available = service.SelectTask(cleaner.EmployeeId, DayOne);
        Assert(available.Success, "Expected paid cleaner with accommodation to select trash task.");

        EmployeePaymentResult nextDayPayment = service.PayEmployeeForDay(cleaner.EmployeeId, day: 2);
        Assert(!nextDayPayment.Success, "Expected next daily payment to fail without cash.");
        Assert(service.SelectTask(cleaner.EmployeeId, currentDay: 2).ErrorReason == EmployeeErrorReason.Unpaid, "Expected unpaid on the next day.");
    }

    public static void HandlerUsesHighestPriorityAvailableRoute()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 100, bedSlots: 1);
        var lowPrioritySource = new AutomationContainerState("container.low_source", PropertyId, capacity: 5);
        var highPrioritySource = new AutomationContainerState("container.high_source", PropertyId, capacity: 5);
        var destination = new AutomationContainerState("container.output", PropertyId, capacity: 10);
        lowPrioritySource.Add(FictionalInputId, 1);
        highPrioritySource.Add(FictionalInputId, 1);
        state.Containers.Add(lowPrioritySource.ContainerId, lowPrioritySource);
        state.Containers.Add(highPrioritySource.ContainerId, highPrioritySource);
        state.Containers.Add(destination.ContainerId, destination);

        var handler = new EmployeeState("employee.joss", EmployeeRole.Handler, PropertyId, dailyWage: 10);
        handler.AssignRoute(BuildContainerRoute("route.low", lowPrioritySource.ContainerId, destination.ContainerId, priority: 10));
        handler.AssignRoute(BuildContainerRoute("route.high", highPrioritySource.ContainerId, destination.ContainerId, priority: 1));
        handler.AssignRoute(BuildContainerRoute("route.extra_a", lowPrioritySource.ContainerId, destination.ContainerId, priority: 11));
        handler.AssignRoute(BuildContainerRoute("route.extra_b", lowPrioritySource.ContainerId, destination.ContainerId, priority: 12));
        handler.AssignRoute(BuildContainerRoute("route.extra_c", lowPrioritySource.ContainerId, destination.ContainerId, priority: 13));
        AssertThrows(() => handler.AssignRoute(BuildContainerRoute("route.extra_d", lowPrioritySource.ContainerId, destination.ContainerId, priority: 14)), "Expected handlers to reject a sixth route.");
        state.Employees.Add(handler.EmployeeId, handler);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(handler.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(handler.EmployeeId, DayOne);

        Assert(selection.Success, "Expected handler to choose a route.");
        Assert(selection.Task!.RouteId == "route.high", "Expected the lowest priority number to run first.");
    }

    public static void HandlerReportsBlockedRoute()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, bedSlots: 1);
        var source = new AutomationContainerState("container.source", PropertyId, capacity: 5);
        var destination = new AutomationContainerState("container.destination", PropertyId, capacity: 5);
        source.Add(FictionalInputId, 1);
        state.Containers.Add(source.ContainerId, source);
        state.Containers.Add(destination.ContainerId, destination);

        var handler = new EmployeeState("employee.nix", EmployeeRole.Handler, PropertyId, dailyWage: 10);
        handler.AssignRoute(BuildContainerRoute("route.blocked", source.ContainerId, destination.ContainerId, priority: 1));
        state.Employees.Add(handler.EmployeeId, handler);
        state.BlockRoute("route.blocked");

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(handler.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(handler.EmployeeId, DayOne);

        Assert(!selection.Success, "Expected no executable route.");
        Assert(selection.ErrorReason == EmployeeErrorReason.BlockedRoute, "Expected blocked route reason.");
        Assert(selection.VisibleReason == "blocked route", "Expected player-facing blocked route text.");
    }

    public static void GrowerReportsMissingInputWhenSuppliesAreAbsent()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, bedSlots: 1);
        var station = new AutomationStationState("station.spore_bed_a", PropertyId, AutomationStationKind.SporeBed, FictionalInputId, FictionalOutputId);
        state.Stations.Add(station.StationId, station);

        var grower = new EmployeeState("employee.vela", EmployeeRole.Grower, PropertyId, dailyWage: 10);
        grower.AssignStation(station.StationId);
        state.Employees.Add(grower.EmployeeId, grower);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(grower.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(grower.EmployeeId, DayOne);

        Assert(!selection.Success, "Expected grower to wait for fictional supplies.");
        Assert(selection.ErrorReason == EmployeeErrorReason.MissingInput, "Expected missing input reason.");
        Assert(selection.VisibleReason == "missing input", "Expected player-facing missing input text.");
    }

    public static void NoAccommodationReportsBedLockerReason()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, bedSlots: 0, lockerSlots: 0, trashQuantity: 1, dumpsterCapacity: 1);
        var cleaner = new EmployeeState("employee.pax", EmployeeRole.Cleaner, PropertyId, dailyWage: 10);
        state.Employees.Add(cleaner.EmployeeId, cleaner);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(cleaner.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(cleaner.EmployeeId, DayOne);

        Assert(!selection.Success, "Expected employee without accommodation to be unavailable.");
        Assert(selection.ErrorReason == EmployeeErrorReason.NoBedOrLocker, "Expected no bed/locker reason.");
        Assert(selection.VisibleReason == "no bed/locker", "Expected player-facing no bed/locker text.");
    }

    public static void StationReportsFullOutputReason()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, bedSlots: 1);
        var station = new AutomationStationState(
            "station.drying_rack_a",
            PropertyId,
            AutomationStationKind.DryingRack,
            FictionalInputId,
            FictionalOutputId,
            outputCapacity: 1);
        station.SeedInput(1);
        station.SeedOutput(1);
        state.Stations.Add(station.StationId, station);

        var grower = new EmployeeState("employee.sola", EmployeeRole.Grower, PropertyId, dailyWage: 10);
        grower.AssignStation(station.StationId);
        state.Employees.Add(grower.EmployeeId, grower);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(grower.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(grower.EmployeeId, DayOne);

        Assert(!selection.Success, "Expected station with full output to block automation.");
        Assert(selection.ErrorReason == EmployeeErrorReason.FullOutput, "Expected full output reason.");
        Assert(selection.VisibleReason == "full output", "Expected player-facing full output text.");
    }

    public static void CleanerReportsNoTaskWhenPropertyIsClean()
    {
        EmployeeAutomationState state = BuildStateWithProperty(cash: 50, bedSlots: 1, dumpsterCapacity: 1);
        var cleaner = new EmployeeState("employee.lio", EmployeeRole.Cleaner, PropertyId, dailyWage: 10);
        state.Employees.Add(cleaner.EmployeeId, cleaner);

        var service = new EmployeeAutomationService(state);
        service.PayEmployeeForDay(cleaner.EmployeeId, DayOne);

        EmployeeTaskSelection selection = service.SelectTask(cleaner.EmployeeId, DayOne);

        Assert(!selection.Success, "Expected clean property to provide no cleaner task.");
        Assert(selection.ErrorReason == EmployeeErrorReason.NoTask, "Expected no task reason.");
        Assert(selection.VisibleReason == "no task", "Expected player-facing no task text.");
    }

    private static EmployeeAutomationState BuildStateWithProperty(
        int cash,
        int bedSlots = 0,
        int lockerSlots = 0,
        int trashQuantity = 0,
        int dumpsterCapacity = 0)
    {
        var state = new EmployeeAutomationState(cash);
        var property = new AutomationPropertyState(PropertyId, bedSlots, lockerSlots, dumpsterCapacity);
        if (trashQuantity > 0)
        {
            property.AddTrash(trashQuantity);
        }

        state.Properties.Add(property.PropertyId, property);
        return state;
    }

    private static EmployeeRoute BuildContainerRoute(string routeId, string sourceContainerId, string destinationContainerId, int priority)
    {
        return new EmployeeRoute(
            routeId,
            PropertyId,
            new RouteEndpoint(sourceContainerId, PropertyId, RouteEndpointKind.Container),
            new RouteEndpoint(destinationContainerId, PropertyId, RouteEndpointKind.Container),
            priority,
            FictionalInputId);
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition)
        {
            throw new InvalidOperationException(message);
        }
    }

    private static void AssertThrows(Action action, string message)
    {
        try
        {
            action();
        }
        catch (InvalidOperationException)
        {
            return;
        }

        throw new InvalidOperationException(message);
    }
}
