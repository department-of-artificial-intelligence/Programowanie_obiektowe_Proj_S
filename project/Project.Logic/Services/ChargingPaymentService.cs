using Project.Model.Interfaces;

namespace Project.Logic.Services
{
    public sealed class ChargingPaymentService : IChargingPaymentService
    {
        public bool Pay(IUser user, decimal amount)
        {
            ArgumentNullException.ThrowIfNull(user);

            if (amount <= 0)
                throw new ArgumentOutOfRangeException(nameof(amount), "The amount must be greater than 0.");

            return user.Wallet.PayForCharging(amount);
        }
    }
}