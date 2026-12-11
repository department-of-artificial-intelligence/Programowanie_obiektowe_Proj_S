using System;
using System.Collections.Generic;
using System.Text;

namespace Korepetycje.Model
{
    public class Schedule
    {
        public int Id { get; set; }
        public List<Activity> Activities { get; set; }
    }
}
