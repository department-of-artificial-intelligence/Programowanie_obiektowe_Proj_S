namespace Exchange.DTO.Results;

public record ReportRowDto(string Label, int Count, decimal TotalValuePln, decimal AverageValuePln);
