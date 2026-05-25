using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using NeonHarbor.Gameplay.Employees;
using NeonHarbor.Gameplay.Rivals;

namespace NeonHarbor.Gameplay.Debug
{
    public sealed class QaTelemetryCounters
    {
        private readonly Dictionary<string, int> _failedSaleReasons = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _orderGenerationByCustomer = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _policeEncounterReasons = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _rivalEventsByKind = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _employeeBlockedReasons = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _stationThroughputUnits = new Dictionary<string, int>(StringComparer.Ordinal);
        private readonly Dictionary<string, int> _cashBottleneckReasons = new Dictionary<string, int>(StringComparer.Ordinal);

        public int Sales { get; private set; }
        public int FailedSales { get; private set; }
        public int OrdersGenerated { get; private set; }
        public int PoliceEncounters { get; private set; }
        public int RivalEvents { get; private set; }
        public int StationThroughputUnits { get; private set; }
        public int CashBottlenecks { get; private set; }

        public IReadOnlyDictionary<string, int> FailedSaleReasons => ReadOnly(_failedSaleReasons);
        public IReadOnlyDictionary<string, int> OrderGenerationByCustomer => ReadOnly(_orderGenerationByCustomer);
        public IReadOnlyDictionary<string, int> PoliceEncounterReasons => ReadOnly(_policeEncounterReasons);
        public IReadOnlyDictionary<string, int> RivalEventsByKind => ReadOnly(_rivalEventsByKind);
        public IReadOnlyDictionary<string, int> EmployeeBlockedReasons => ReadOnly(_employeeBlockedReasons);
        public IReadOnlyDictionary<string, int> StationThroughputByStation => ReadOnly(_stationThroughputUnits);
        public IReadOnlyDictionary<string, int> CashBottleneckReasons => ReadOnly(_cashBottleneckReasons);

        public void RecordSale()
        {
            Sales++;
        }

        public void RecordFailedSale(string reason)
        {
            FailedSales++;
            Increment(_failedSaleReasons, CleanKey(reason, "unknown"));
        }

        public void RecordOrderGenerated(string customerId)
        {
            OrdersGenerated++;
            Increment(_orderGenerationByCustomer, CleanKey(customerId, "unknown_customer"));
        }

        public void RecordPoliceEncounter(string reason)
        {
            PoliceEncounters++;
            Increment(_policeEncounterReasons, CleanKey(reason, "unknown"));
        }

        public void RecordRivalEvent(RivalEventKind kind)
        {
            RivalEvents++;
            Increment(_rivalEventsByKind, kind.ToString());
        }

        public void RecordEmployeeBlocked(EmployeeErrorReason reason)
        {
            if (reason == EmployeeErrorReason.None)
            {
                return;
            }

            Increment(_employeeBlockedReasons, reason.ToString());
        }

        public void RecordStationThroughput(string stationId, int units)
        {
            if (units <= 0)
            {
                return;
            }

            StationThroughputUnits += units;
            Increment(_stationThroughputUnits, CleanKey(stationId, "unknown_station"), units);
        }

        public void RecordCashBottleneck(string reason)
        {
            CashBottlenecks++;
            Increment(_cashBottleneckReasons, CleanKey(reason, "unknown"));
        }

        public QaTelemetrySnapshot CreateSnapshot()
        {
            return new QaTelemetrySnapshot(
                Sales,
                FailedSales,
                OrdersGenerated,
                PoliceEncounters,
                RivalEvents,
                StationThroughputUnits,
                CashBottlenecks,
                Copy(_failedSaleReasons),
                Copy(_orderGenerationByCustomer),
                Copy(_policeEncounterReasons),
                Copy(_rivalEventsByKind),
                Copy(_employeeBlockedReasons),
                Copy(_stationThroughputUnits),
                Copy(_cashBottleneckReasons));
        }

        private static void Increment(Dictionary<string, int> counters, string key, int amount = 1)
        {
            int current;
            counters.TryGetValue(key, out current);
            counters[key] = checked(current + amount);
        }

        private static string CleanKey(string value, string fallback)
        {
            return string.IsNullOrWhiteSpace(value) ? fallback : value.Trim();
        }

        private static IReadOnlyDictionary<string, int> ReadOnly(Dictionary<string, int> source)
        {
            return new ReadOnlyDictionary<string, int>(source);
        }

        private static IReadOnlyDictionary<string, int> Copy(Dictionary<string, int> source)
        {
            return new ReadOnlyDictionary<string, int>(new Dictionary<string, int>(source, StringComparer.Ordinal));
        }
    }

    public sealed class QaTelemetrySnapshot
    {
        public QaTelemetrySnapshot(
            int sales,
            int failedSales,
            int ordersGenerated,
            int policeEncounters,
            int rivalEvents,
            int stationThroughputUnits,
            int cashBottlenecks,
            IReadOnlyDictionary<string, int> failedSaleReasons,
            IReadOnlyDictionary<string, int> orderGenerationByCustomer,
            IReadOnlyDictionary<string, int> policeEncounterReasons,
            IReadOnlyDictionary<string, int> rivalEventsByKind,
            IReadOnlyDictionary<string, int> employeeBlockedReasons,
            IReadOnlyDictionary<string, int> stationThroughputByStation,
            IReadOnlyDictionary<string, int> cashBottleneckReasons)
        {
            Sales = sales;
            FailedSales = failedSales;
            OrdersGenerated = ordersGenerated;
            PoliceEncounters = policeEncounters;
            RivalEvents = rivalEvents;
            StationThroughputUnits = stationThroughputUnits;
            CashBottlenecks = cashBottlenecks;
            FailedSaleReasons = failedSaleReasons;
            OrderGenerationByCustomer = orderGenerationByCustomer;
            PoliceEncounterReasons = policeEncounterReasons;
            RivalEventsByKind = rivalEventsByKind;
            EmployeeBlockedReasons = employeeBlockedReasons;
            StationThroughputByStation = stationThroughputByStation;
            CashBottleneckReasons = cashBottleneckReasons;
        }

        public int Sales { get; }
        public int FailedSales { get; }
        public int OrdersGenerated { get; }
        public int PoliceEncounters { get; }
        public int RivalEvents { get; }
        public int StationThroughputUnits { get; }
        public int CashBottlenecks { get; }
        public IReadOnlyDictionary<string, int> FailedSaleReasons { get; }
        public IReadOnlyDictionary<string, int> OrderGenerationByCustomer { get; }
        public IReadOnlyDictionary<string, int> PoliceEncounterReasons { get; }
        public IReadOnlyDictionary<string, int> RivalEventsByKind { get; }
        public IReadOnlyDictionary<string, int> EmployeeBlockedReasons { get; }
        public IReadOnlyDictionary<string, int> StationThroughputByStation { get; }
        public IReadOnlyDictionary<string, int> CashBottleneckReasons { get; }
    }
}
