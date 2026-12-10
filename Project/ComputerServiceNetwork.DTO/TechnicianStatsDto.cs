using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerServiceNetwork.DTO {
    public class TechnicianStatsDto {
        public int TechnicianId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;
        public bool IsBusy { get; set; }
        public int CompletedOrdersCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }
}