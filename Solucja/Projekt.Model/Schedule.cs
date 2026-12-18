using System;
using System.Collections.Generic;
using System.Text;

namespace Korepetycje.Model
{
    public class Schedule
    {
        public int Id { get; set; }
        public List<Activity> Activities { get; set; } = new();
        public int PersonId { get; set; }

        public bool IsFree(DateTime start, int minutes)
        {
            DateTime end = start.AddMinutes(minutes);
            return !Activities.Any(a => a.TimeOfStart < end && start < a.TimeOfEnd);
        }
    }
}
