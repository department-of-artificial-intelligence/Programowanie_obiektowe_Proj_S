namespace Project.Model.Interfaces
{
    public interface IChargingSessionService
    {
        IChargingSession StartSession(
            IUser user,
            ICar car,
            IChargingStation station);

        bool FinishSession(
            IUser user,
            IChargingSession session,
            IChargingStation station,
            decimal energyConsumedKWh,
            decimal pricePerKWh);

        void CancelSession(
            IChargingSession session,
            IChargingStation station);
    }
}
