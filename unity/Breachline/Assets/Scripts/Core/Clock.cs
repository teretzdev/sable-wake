// Game clock: port of src/game/clock.ts. One day is 72 minutes of play at 1x; 36 light, 36 dark.

using System;
using System.Collections.Generic;

namespace Breachline.Core
{
    public sealed class GateStatus
    {
        public bool Open;
        public double Remaining;
        public double NextIn;
    }

    public static class Clock
    {
        public const double DayMinutes = 72;
        public const double HalfDay = 36;
        public const double ChannelSeconds = 4;
        public const double KeyRechargeMinutes = 10;
        public const double DownedSeconds = 30;
        public const double MaxHealth = 100;
        public const double HazardDps = 10;
        public const double HazardRadius = 5.5;
        public const double FallCurrencyLoss = 0.1;

        public static int DayNumber(double elapsed) => (int)Math.Floor(elapsed / DayMinutes) + 1;

        public static double TimeOfDay(double elapsed) => ((elapsed % DayMinutes) + DayMinutes) % DayMinutes;

        public static bool IsDark(double elapsed) => TimeOfDay(elapsed) >= HalfDay;

        public static string FormatDayClock(double elapsed)
        {
            double t = TimeOfDay(elapsed);
            int whole = (int)Math.Floor(t);
            int secs = (int)Math.Floor((t - whole) * 60);
            return whole.ToString("00") + ":" + secs.ToString("00");
        }

        public static string FormatMMSS(double minutes)
        {
            int total = (int)Math.Max(0, Math.Ceiling(minutes * 60 - 1e-6));
            int m = total / 60;
            int s = total % 60;
            return m.ToString("00") + ":" + s.ToString("00");
        }

        public static GateStatus GateStatusOf(GateDef gate, double elapsed)
        {
            double period = gate.Period ?? 0;
            double window = gate.Window ?? 0;
            double first = gate.First ?? 0;
            if (period <= 0 || window <= 0) return new GateStatus();
            double k = Math.Floor((elapsed - first) / period);
            for (double kk = Math.Max(0, k - 1); kk <= k + 2; kk++)
            {
                double start = first + kk * period;
                if (elapsed >= start && elapsed < start + window)
                    return new GateStatus { Open = true, Remaining = start + window - elapsed, NextIn = 0 };
            }
            double nextK = Math.Max(0, Math.Ceiling((elapsed - first) / period));
            double next = first + nextK * period;
            if (next <= elapsed + 1e-9) next += period;
            return new GateStatus { Open = false, Remaining = 0, NextIn = Math.Max(0, next - elapsed) };
        }

        public static double NextDawnOrDusk(double elapsed)
        {
            double t = TimeOfDay(elapsed);
            double dayStart = elapsed - t;
            return t < HalfDay ? dayStart + HalfDay : dayStart + DayMinutes;
        }

        private static readonly double[] StormWindowStarts = { 34, 40, 46 };

        // Each layer has one storm window of 6 game minutes per day (13-evil-lab, 15-solo-tune-capers-1-3):
        // Fantasy 34:00-40:00, Sci-fi 40:00-46:00, Modern 46:00-52:00. Windows do not overlap.
        public const double StormWindowLength = 6;

        public static double StormWindowStart(Zone zone)
            => zone == Zone.Fantasy ? 34 : zone == Zone.Scifi ? 40 : 46;

        public static bool StormWindowAt(Zone zone, double elapsed)
        {
            double t = TimeOfDay(elapsed);
            double start = StormWindowStart(zone);
            return t >= start && t < start + StormWindowLength;
        }

        public static double NextStormWindow(double elapsed)
        {
            double t = TimeOfDay(elapsed);
            double dayStart = elapsed - t;
            foreach (double s in StormWindowStarts)
                if (s > t + 1e-9) return dayStart + s;
            return dayStart + DayMinutes + StormWindowStarts[0];
        }

        public static double NextDusk(double elapsed)
        {
            double t = TimeOfDay(elapsed);
            double dayStart = elapsed - t;
            return t < HalfDay ? dayStart + HalfDay : dayStart + DayMinutes + HalfDay;
        }
    }
}
