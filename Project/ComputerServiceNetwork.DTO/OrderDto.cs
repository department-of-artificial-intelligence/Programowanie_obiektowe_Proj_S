using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerServiceNetwork.DTO {
    public class OrderDto {
        public int Id { get; set; }
        public string ClientName { get; set; } = string.Empty;
        public string TechnicianName { get; set; } = string.Empty;
        public string DeviceModel { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal TotalCost { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
