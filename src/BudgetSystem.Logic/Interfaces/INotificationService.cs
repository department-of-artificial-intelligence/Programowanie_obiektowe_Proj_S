using BudgetSystem.DTO.Notifications;
using BudgetSystem.Model;

namespace BudgetSystem.Logic.Interfaces;

public interface INotificationService {
    NotificationResult? SendReminder(Expense recurringExpense, DateTime today);
    List<NotificationResult> GetNotifications(DateTime today);
}
