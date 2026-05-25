using System;

namespace NeonHarbor.Core
{
    public sealed class GameClock : IGameClock
    {
        private double _fractionalMinutes;
        private double _gameMinutesPerRealSecond;

        public GameClock(GameTimestamp start, double gameMinutesPerRealSecond)
        {
            if (gameMinutesPerRealSecond <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(gameMinutesPerRealSecond), "Time scale must be positive.");
            }

            Now = start;
            GameMinutesPerRealSecond = gameMinutesPerRealSecond;
        }

        public GameTimestamp Now { get; private set; }

        public double GameMinutesPerRealSecond
        {
            get { return _gameMinutesPerRealSecond; }
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), "Time scale must be positive.");
                }

                _gameMinutesPerRealSecond = value;
            }
        }

        public TimeAdvanceResult AdvanceRealSeconds(double realSeconds)
        {
            if (realSeconds < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(realSeconds), "Cannot advance a negative real-time duration.");
            }

            double totalMinutes = realSeconds * GameMinutesPerRealSecond + _fractionalMinutes;
            long wholeMinutes = (long)Math.Floor(totalMinutes);
            _fractionalMinutes = totalMinutes - wholeMinutes;

            return AdvanceGameMinutes(wholeMinutes);
        }

        public TimeAdvanceResult AdvanceGameMinutes(long gameMinutes)
        {
            if (gameMinutes < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(gameMinutes), "Cannot advance a negative game-time duration.");
            }

            GameTimestamp previous = Now;
            Now = Now.AddMinutes(gameMinutes);
            return new TimeAdvanceResult(previous, Now, gameMinutes);
        }

        public void AdvanceMinutes(int minutes)
        {
            AdvanceGameMinutes(minutes);
        }

        public GameClockSnapshot ToSnapshot()
        {
            return new GameClockSnapshot(Now.TotalMinutes, GameMinutesPerRealSecond, _fractionalMinutes);
        }

        public static GameClock FromSnapshot(GameClockSnapshot snapshot)
        {
            var clock = new GameClock(new GameTimestamp(snapshot.TotalMinutes), snapshot.GameMinutesPerRealSecond);
            clock._fractionalMinutes = snapshot.FractionalMinutes;
            return clock;
        }
    }
}
