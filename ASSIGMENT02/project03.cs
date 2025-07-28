using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT02
{
    internal class Duration
    {
        public int Hours { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }

        // Constructors
        public Duration() { }

        public Duration(int hours, int minutes, int seconds)
        {
            Hours = hours;
            Minutes = minutes;
            Seconds = seconds;

            NormalizeTime();
        }

        public Duration(int totalSeconds)
        {
            Hours = totalSeconds / 3600;
            int remainder = totalSeconds % 3600;
            Minutes = remainder / 60;
            Seconds = remainder % 60;
        }

        // Normalize the time (adjust if seconds or minutes exceed 60)
        private void NormalizeTime()
        {
            if (Seconds >= 60)
            {
                Minutes += Seconds / 60;
                Seconds %= 60;
            }
            else if (Seconds < 0)
            {
                int borrow = (Math.Abs(Seconds) + 59) / 60;
                Minutes -= borrow;
                Seconds += borrow * 60;
            }

            if (Minutes >= 60)
            {
                Hours += Minutes / 60;
                Minutes %= 60;
            }
            else if (Minutes < 0)
            {
                int borrow = (Math.Abs(Minutes) + 59) / 60;
                Hours -= borrow;
                Minutes += borrow * 60;
            }

            if (Hours < 0) Hours = 0;
        }

        public override string ToString()
        {
            return $"Hours: {Hours}, Minutes: {Minutes}, Seconds: {Seconds}";
        }

        public override bool Equals(object obj)
        {
            if (obj is Duration other)
                return this.Hours == other.Hours &&
                       this.Minutes == other.Minutes &&
                       this.Seconds == other.Seconds;

            return false;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Hours, Minutes, Seconds);
        }

        // D3 = D1 + D2
        public static Duration operator +(Duration D1, Duration D2)
        {
            return new Duration(D1.Hours + D2.Hours, D1.Minutes + D2.Minutes, D1.Seconds + D2.Seconds);
        }

        // D3 = D1 + 7800
        public static Duration operator +(Duration D1, int seconds)
        {
            return new Duration(D1.sum() + seconds);
        }

        // D3 = 666 + D1
        public static Duration operator +(int seconds, Duration D1)
        {
            return new Duration(D1.sum() + seconds);
        }

        // D3 = ++D1
        public static Duration operator ++(Duration D1)
        {
            return new Duration(D1.Hours, D1.Minutes + 1, D1.Seconds);
        }

        // D3 = --D1
        public static Duration operator --(Duration D1)
        {
            return new Duration(D1.Hours, D1.Minutes - 1, D1.Seconds);
        }

        // D1 = D1 - D2
        public static Duration operator -(Duration D1, Duration D2)
        {
            int total = D1.sum() - D2.sum();
            if (total < 0) total = 0;
            return new Duration(total);
        }

        public int sum()
        {
            return Hours * 3600 + Minutes * 60 + Seconds;
        }
    }
}
