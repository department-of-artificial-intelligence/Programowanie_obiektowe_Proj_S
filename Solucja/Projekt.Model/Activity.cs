using System;
using System.Collections.Generic;
using System.Text;

namespace System.Model
{
    public abstract class Activity
    {
        public string Subject { get; set; }
        public enum DayOfWeek
        {
            Monday,
            Tuesday,
            Wednesday,
            Thursday,
            Friday,
            Saturday,
            Sunday
        }
        public DateTime TimeOfStart { get; set; }
        public int Duration { get; set; } //in minutes
    }
}
