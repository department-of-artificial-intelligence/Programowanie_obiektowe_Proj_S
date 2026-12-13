using BudgetSystem.Utils.Abstractions;

namespace BudgetSystem.DTO.Notifications;

public enum NotificationLevel {
    Info,
    Warning,
    Alert,
}

public class NotificationResult : IPrintable {
    public NotificationLevel Level { get; set; }
    public string Message { get; set; } = string.Empty;

    public override string ToString() => $"[{Level}] {Message}";
}
