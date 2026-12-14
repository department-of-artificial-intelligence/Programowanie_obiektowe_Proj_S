using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project1.Model;
using Services.DTO.Branch;

namespace Services.Extensions
{
    public static class BranchExtensions
    {
        public static void DisplayInfo(this BranchDto branch)
        {
            Console.WriteLine($"BranchInfo:{branch.Id}/{branch.Name}/{branch.Address}/{branch.City}/{branch.PhoneNumber}/{branch.OpeningHours}");
        }
    }
}
