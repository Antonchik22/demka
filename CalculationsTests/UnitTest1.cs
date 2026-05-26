using System;
using Xunit;
using User.Lib;

namespace User.Tests
{
    public class CalculationsTests
    {
        private Calculations calc = new Calculations();

        [Fact]
        public void Test1()
        {
            TimeSpan[] startTimes = new TimeSpan[]
            {
                TimeSpan.FromHours(10),
                TimeSpan.FromHours(11),
                TimeSpan.FromHours(15),
                TimeSpan.FromHours(15).Add(TimeSpan.FromMinutes(30)),
                TimeSpan.FromHours(16).Add(TimeSpan.FromMinutes(50))
            };
            int[] durations = new int[] { 60, 30, 10, 10, 40 };
            TimeSpan begin = TimeSpan.FromHours(8);
            TimeSpan end = TimeSpan.FromHours(18);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            string[] expected = new string[]
            {
                "08:00-08:30", "08:30-09:00", "09:00-09:30", "09:30-10:00",
                "11:30-12:00", "12:00-12:30", "12:30-13:00", "13:00-13:30",
                "13:30-14:00", "14:00-14:30", "14:30-15:00",
                "15:40-16:10", "16:10-16:40", "17:30-18:00"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Test2()
        {
            TimeSpan[] startTimes = new TimeSpan[0];
            int[] durations = new int[0];
            TimeSpan begin = TimeSpan.FromHours(9);
            TimeSpan end = TimeSpan.FromHours(11);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            string[] expected = new string[]
            {
                "09:00-09:30", "09:30-10:00", "10:00-10:30", "10:30-11:00"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Test3()
        {
            TimeSpan[] startTimes = new TimeSpan[] { TimeSpan.FromHours(9) };
            int[] durations = new int[] { 480 };
            TimeSpan begin = TimeSpan.FromHours(9);
            TimeSpan end = TimeSpan.FromHours(17);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            Assert.Empty(result);
        }

        [Fact]
        public void Test4()
        {
            TimeSpan[] startTimes = new TimeSpan[] { TimeSpan.FromHours(10) };
            int[] durations = new int[] { 60 };
            TimeSpan begin = TimeSpan.FromHours(8);
            TimeSpan end = TimeSpan.FromHours(12);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            string[] expected = new string[]
            {
                "08:00-08:30", "08:30-09:00", "09:00-09:30", "09:30-10:00",
                "11:00-11:30", "11:30-12:00"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Test5()
        {
            TimeSpan[] startTimes = new TimeSpan[] { TimeSpan.FromHours(8) };
            int[] durations = new int[] { 60 };
            TimeSpan begin = TimeSpan.FromHours(8);
            TimeSpan end = TimeSpan.FromHours(12);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            string[] expected = new string[]
            {
                "09:00-09:30", "09:30-10:00", "10:00-10:30",
                "10:30-11:00", "11:00-11:30", "11:30-12:00"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Test6()
        {
            TimeSpan[] startTimes = new TimeSpan[] { TimeSpan.FromHours(10) };
            int[] durations = new int[] { 60 };
            TimeSpan begin = TimeSpan.FromHours(8);
            TimeSpan end = TimeSpan.FromHours(10).Add(TimeSpan.FromMinutes(30));
            int consultation = 60;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            string[] expected = new string[] { "08:00-09:00", "09:00-10:00" };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Test7()
        {
            TimeSpan[] startTimes = new TimeSpan[] { TimeSpan.FromHours(10) };
            int[] durations = new int[] { 60 };
            TimeSpan begin = TimeSpan.FromHours(9);
            TimeSpan end = TimeSpan.FromHours(11);
            int consultation = 0;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            Assert.Empty(result);
        }

        [Fact]
        public void Test8()
        {
            TimeSpan[] startTimes = new TimeSpan[]
            {
                TimeSpan.FromHours(10),
                TimeSpan.FromHours(9).Add(TimeSpan.FromMinutes(45))
            };
            int[] durations = new int[] { 60, 30 };
            TimeSpan begin = TimeSpan.FromHours(9);
            TimeSpan end = TimeSpan.FromHours(12);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            string[] expected = new string[]
            {
                "09:00-09:30", "09:30-10:00", "11:00-11:30", "11:30-12:00"
            };

            Assert.Equal(expected, result);
        }

        [Fact]
        public void Test9()
        {
            string[] result = calc.AvailablePeriods(null, new int[] { 30 }, TimeSpan.FromHours(9), TimeSpan.FromHours(17), 30);
            Assert.Empty(result);
        }

        [Fact]
        public void Test10()
        {
            TimeSpan[] startTimes = new TimeSpan[] { TimeSpan.FromHours(10), TimeSpan.FromHours(11) };
            int[] durations = new int[] { 60 };
            TimeSpan begin = TimeSpan.FromHours(9);
            TimeSpan end = TimeSpan.FromHours(12);
            int consultation = 30;

            string[] result = calc.AvailablePeriods(startTimes, durations, begin, end, consultation);

            Assert.Empty(result);
        }
    }
}