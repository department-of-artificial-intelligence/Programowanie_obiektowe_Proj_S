namespace Project.Model.Interfaces
{
    public interface IChargingPaymentService
    {
        bool Pay(IUser user, decimal amount);
    }
}
