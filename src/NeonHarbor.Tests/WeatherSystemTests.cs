using System.Collections.Generic;
using NeonHarbor.Core;
using NeonHarbor.Gameplay.Weather;

namespace NeonHarbor.Tests
{
    internal static class WeatherSystemTests
    {
        public static void TransitionsWeatherAndExposesModifiers()
        {
            var weather = new List<WeatherDefinition>
            {
                new WeatherDefinition("weather_clear", "Clear", 0.0f, 1.0f, 0.0f, false, false, 60, 60),
                new WeatherDefinition("weather_light_rain", "Light Rain", 0.45f, 0.82f, 0.08f, true, true, 90, 90)
            };

            var start = GameTimestamp.FromParts(1, GameDayOfWeek.Monday, 6, 0);
            var scheduler = new WeatherScheduler(weather, "weather_clear", start, seed: 405, initialDurationMinutes: 60);

            TestAssert.Equal("weather_clear", scheduler.Current.CurrentWeatherId, "Initial weather should be clear.");
            TestAssert.False(scheduler.Current.IsWet, "Clear weather should not be wet.");

            var events = scheduler.AdvanceTo(start.AddMinutes(60));

            TestAssert.Equal(1, events.Count, "Weather should transition when its duration expires.");
            TestAssert.Equal("weather_clear", events[0].PreviousWeatherId, "Transition should report previous weather.");
            TestAssert.Equal("weather_light_rain", scheduler.Current.CurrentWeatherId, "Scheduler should move to the next deterministic weather.");
            TestAssert.True(scheduler.Current.IsWet, "Light rain should mark the world wet.");
            TestAssert.True(scheduler.Current.NpcUmbrellas, "Light rain should tell NPCs to use umbrellas.");
            TestAssert.Equal(0.82f, scheduler.Current.VisibilityModifier, "Weather should expose visibility modifier.");
            TestAssert.Equal(0.08f, scheduler.Current.SalesBonus, "Weather should expose sales bonus.");
            TestAssert.Equal(0.45f, scheduler.Current.Intensity, "Weather should expose intensity.");

            WeatherScheduler restored = WeatherScheduler.FromSaveState(weather, scheduler.ToSaveState());
            TestAssert.Equal("weather_light_rain", restored.Current.CurrentWeatherId, "Weather save state should preserve current weather ID.");
            TestAssert.True(restored.Current.IsWet, "Weather save state should preserve wet weather modifiers.");
            TestAssert.Equal(0, restored.AdvanceTo(start.AddMinutes(61)).Count, "Restored weather should keep its next transition time.");
        }
    }
}
