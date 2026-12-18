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
        public int Duration { get; set; } //in minutes
        public DateTime TimeOfStart { get; set; }
        public DateTime TimeOfEnd => TimeOfStart.AddMinutes(Duration);
        public int ScheduleId { get; set; }
    }
}
