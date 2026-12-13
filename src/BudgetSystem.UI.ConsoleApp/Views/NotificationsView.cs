using BudgetSystem.DTO.Notifications;
using BudgetSystem.Logic.Interfaces;

namespace BudgetSystem.UI.ConsoleApp.Views;

public class NotificationsView {
    private readonly INotificationService _notificationService;

    public NotificationsView(INotificationService notificationService) {
        _notificationService = notificationService;
    }

    public void Show() {
        ConsoleInput.Header("POWIADOMIENIA");
        var powiadomienia = _notificationService.GetNotifications(DateTime.Today);
        if (powiadomienia.Count == 0) {
            ConsoleInput.Success("Wszystko w porządku - brak powiadomień.");
            return;
        }
        powiadomienia.ForEach(PrintNotification);
    }

    public static void PrintNotification(NotificationResult n) {
        var kolor = n.Level switch {
            NotificationLevel.Alert => ConsoleColor.Red,
            NotificationLevel.Warning => ConsoleColor.Yellow,
            _ => ConsoleColor.Gray
        };
        ConsoleInput.WriteColor(n.ToString(), kolor);
    }
}
