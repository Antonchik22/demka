using System;
using System.Collections.Generic;

namespace User.Lib
{
    public class Calculations
    {
        public string[] AvailablePeriods(
            TimeSpan[] startTimes,
            int[] durations,
            TimeSpan beginWorkingTime,
            TimeSpan endWorkingTime,
            int consultationTime)
        {
            if (startTimes == null || durations == null) return new string[0];
            if (startTimes.Length != durations.Length) return new string[0];
            if (consultationTime <= 0) return new string[0];

            List<string> result = new List<string>();
            TimeSpan current = beginWorkingTime;
            TimeSpan consultation = TimeSpan.FromMinutes(consultationTime);

            for (int i = 0; i < startTimes.Length; i++)
            {
                TimeSpan busyStart = startTimes[i];
                TimeSpan busyEnd = busyStart.Add(TimeSpan.FromMinutes(durations[i]));

                if (current < busyStart)
                {
                    AddFreeSlots(result, current, busyStart, consultation);
                }

                if (busyEnd > current)
                {
                    current = busyEnd;
                }
            }

            if (current < endWorkingTime)
            {
                AddFreeSlots(result, current, endWorkingTime, consultation);
            }

            return result.ToArray();
        }

        private void AddFreeSlots(List<string> list, TimeSpan start, TimeSpan end, TimeSpan consultation)
        {
            TimeSpan current = start;
            while (current + consultation <= end)
            {
                list.Add($"{FormatTime(current)}-{FormatTime(current + consultation)}");
                current = current + consultation;
            }
        }

        private string FormatTime(TimeSpan time)
        {
            return $"{time.Hours:D2}:{time.Minutes:D2}";
        }
    }
}