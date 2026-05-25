using System;
using System.Collections.Generic;
using NeonHarbor.Core;
using NeonHarbor.Core.Save;

namespace NeonHarbor.Gameplay.Weather
{
    public sealed class WeatherScheduler
    {
        private readonly Dictionary<string, WeatherDefinition> _definitions;
        private readonly List<string> _orderedWeatherIds;
        private readonly int _seed;
        private int _transitionCount;

        public WeatherScheduler(IEnumerable<WeatherDefinition> definitions, string initialWeatherId, GameTimestamp now, int seed, int? initialDurationMinutes)
        {
            _definitions = BuildDefinitionMap(definitions, out _orderedWeatherIds);
            if (!_definitions.ContainsKey(initialWeatherId))
            {
                throw new KeyNotFoundException("Weather ID is not registered: " + initialWeatherId);
            }

            _seed = seed;
            Current = new WeatherState(
                _definitions[initialWeatherId],
                now,
                now.AddMinutes(initialDurationMinutes ?? PickDurationMinutes(_definitions[initialWeatherId], 0)));
        }

        private WeatherScheduler(Dictionary<string, WeatherDefinition> definitions, List<string> orderedWeatherIds, WeatherSchedulerSnapshot snapshot)
        {
            _definitions = definitions;
            _orderedWeatherIds = orderedWeatherIds;
            if (!_definitions.ContainsKey(snapshot.CurrentWeatherId))
            {
                throw new KeyNotFoundException("Weather ID is not registered: " + snapshot.CurrentWeatherId);
            }

            _seed = snapshot.Seed;
            _transitionCount = snapshot.TransitionCount;
            Current = new WeatherState(
                _definitions[snapshot.CurrentWeatherId],
                new GameTimestamp(snapshot.StartedAtMinutes),
                new GameTimestamp(snapshot.EndsAtMinutes));
        }

        public WeatherState Current { get; private set; }

        public IReadOnlyList<WeatherTransitionEvent> AdvanceTo(GameTimestamp now)
        {
            var events = new List<WeatherTransitionEvent>();
            while (now >= Current.EndsAt)
            {
                string previousWeatherId = Current.CurrentWeatherId;
                GameTimestamp transitionAt = Current.EndsAt;
                _transitionCount++;
                string nextWeatherId = PickNextWeatherId(previousWeatherId);
                WeatherDefinition nextWeather = _definitions[nextWeatherId];
                int duration = PickDurationMinutes(nextWeather, _transitionCount);

                Current = new WeatherState(nextWeather, transitionAt, transitionAt.AddMinutes(duration));
                events.Add(new WeatherTransitionEvent(previousWeatherId, nextWeatherId, transitionAt));
            }

            return events;
        }

        public WeatherSchedulerSnapshot ToSnapshot()
        {
            return new WeatherSchedulerSnapshot(Current.CurrentWeatherId, Current.StartedAt.TotalMinutes, Current.EndsAt.TotalMinutes, _seed, _transitionCount);
        }

        public WeatherSaveState ToSaveState()
        {
            return new WeatherSaveState
            {
                WeatherId = Current.CurrentWeatherId,
                StartedAtWorldMinute = Current.StartedAt.TotalMinutes,
                NextTransitionWorldMinute = Current.EndsAt.TotalMinutes,
                Seed = _seed,
                TransitionCount = _transitionCount
            };
        }

        public static WeatherScheduler FromSnapshot(IEnumerable<WeatherDefinition> definitions, WeatherSchedulerSnapshot snapshot)
        {
            Dictionary<string, WeatherDefinition> map = BuildDefinitionMap(definitions, out List<string> orderedIds);
            return new WeatherScheduler(map, orderedIds, snapshot);
        }

        public static WeatherScheduler FromSaveState(IEnumerable<WeatherDefinition> definitions, WeatherSaveState saveState)
        {
            if (saveState == null)
            {
                throw new ArgumentNullException(nameof(saveState));
            }

            List<WeatherDefinition> definitionList = new List<WeatherDefinition>(definitions);
            WeatherDefinition? currentDefinition = definitionList.Find(definition => string.Equals(definition.Id, saveState.WeatherId, StringComparison.Ordinal));
            long nextTransitionWorldMinute = saveState.NextTransitionWorldMinute;
            if (currentDefinition != null && nextTransitionWorldMinute <= saveState.StartedAtWorldMinute)
            {
                nextTransitionWorldMinute = saveState.StartedAtWorldMinute + currentDefinition.MinDurationMinutes;
            }

            var snapshot = new WeatherSchedulerSnapshot(
                saveState.WeatherId,
                saveState.StartedAtWorldMinute,
                nextTransitionWorldMinute,
                saveState.Seed,
                saveState.TransitionCount);

            return FromSnapshot(definitionList, snapshot);
        }

        private string PickNextWeatherId(string currentWeatherId)
        {
            if (_orderedWeatherIds.Count == 1)
            {
                return currentWeatherId;
            }

            int currentIndex = _orderedWeatherIds.IndexOf(currentWeatherId);
            int pick = PositiveHash(_seed, _transitionCount, currentIndex) % (_orderedWeatherIds.Count - 1);
            if (pick >= currentIndex)
            {
                pick++;
            }

            return _orderedWeatherIds[pick];
        }

        private int PickDurationMinutes(WeatherDefinition definition, int salt)
        {
            int range = definition.MaxDurationMinutes - definition.MinDurationMinutes;
            if (range == 0)
            {
                return definition.MinDurationMinutes;
            }

            return definition.MinDurationMinutes + PositiveHash(_seed, salt, StableStringHash(definition.Id)) % (range + 1);
        }

        private static Dictionary<string, WeatherDefinition> BuildDefinitionMap(IEnumerable<WeatherDefinition> definitions, out List<string> orderedWeatherIds)
        {
            var map = new Dictionary<string, WeatherDefinition>(StringComparer.Ordinal);
            orderedWeatherIds = new List<string>();

            foreach (WeatherDefinition definition in definitions)
            {
                if (map.ContainsKey(definition.Id))
                {
                    throw new InvalidOperationException("Duplicate weather ID: " + definition.Id);
                }

                map.Add(definition.Id, definition);
                orderedWeatherIds.Add(definition.Id);
            }

            if (orderedWeatherIds.Count == 0)
            {
                throw new ArgumentException("At least one weather definition is required.", nameof(definitions));
            }

            orderedWeatherIds.Sort(StringComparer.Ordinal);
            return map;
        }

        private static int PositiveHash(int seed, int salt, int value)
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 31 + seed;
                hash = hash * 31 + salt;
                hash = hash * 31 + value;
                return hash & 0x7fffffff;
            }
        }

        private static int StableStringHash(string value)
        {
            unchecked
            {
                int hash = 23;
                for (int i = 0; i < value.Length; i++)
                {
                    hash = hash * 31 + value[i];
                }

                return hash;
            }
        }
    }
}
