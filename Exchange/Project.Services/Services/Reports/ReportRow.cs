namespace Exchange.Services.Reports;

public record ReportRow(string Label, int Count, decimal TotalValuePln, decimal AverageValuePln);

//public class ReportRow {
//    public string Label { get; init; }
//    public int Count { get; init; }
//    public decimal TotalValuePln { get; init; }
//    public decimal AverageValuePln { get; init; }

//    public ReportRow(string label, int count, decimal totalValuePln, decimal averageValuePln) {
//        Label = label;
//        Count = count;
//        TotalValuePln = totalValuePln;
//        AverageValuePln = averageValuePln;
//    }
//}