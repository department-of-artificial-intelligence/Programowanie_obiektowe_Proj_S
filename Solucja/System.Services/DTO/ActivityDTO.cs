using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Korepetycje.Services.DTO
{
    public class ActivityDTO
    {
        public string Subject { get; }
        public DateTime Start { get; }
        public int Duration { get; }

        public ActivityDTO(string subject, DateTime start, int duration)
        {
            Subject = subject;
            Start = start;
            Duration = duration;
        }
    }
}
