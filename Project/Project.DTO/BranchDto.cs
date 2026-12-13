namespace Project.DTO
{
    public class BranchDto
    {
        public string BranchAddress { get; set; } = string.Empty;
        public int OrdersCount { get; set; }
        public decimal Revenue { get; set; }
    }
}
