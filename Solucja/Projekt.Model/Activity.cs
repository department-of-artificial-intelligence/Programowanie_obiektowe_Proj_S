using System;
using System.Collections.Generic;
using System.Text;

namespace Korepetycje.Model
{
    public abstract class Activity
    {
        public int Id { get; set; }
        public string Subject { get; set; }
        public DayOfWeek Day { get; set; }
        public DateTime TimeOfStart { get; set; }
        public int Duration { get; set; } //in minutes
    }
}
