using Project.Model.Entities;
using Project.Model.Enums;
using Project.Model.Interfaces;

namespace Project.Logic.Services
{
    public sealed class ChargingSessionService : IChargingSessionService
    {
        public IChargingSession StartSession(
            IUser user,
            ICar car,
            IChargingStation station)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(car);
            ArgumentNullException.ThrowIfNull(station);

            if (car.OwnerId != user.UserId)
                throw new InvalidOperationException("This car does not belong to the user.");

            if (!user.IsActive)
                throw new InvalidOperationException("The user is inactive and cannot start a charging session.");

            if (!car.IsActive)
                throw new InvalidOperationException("The car is inactive and cannot be used for charging.");

            if (!station.StartCharging())
                throw new InvalidOperationException("The charging station is not available.");

            return new ChargingSession(user.UserId, car.CarId, station.StationId);
        }

        public bool FinishSession(
            IUser user,
            IChargingSession session,
            IChargingStation station,
            decimal energyConsumedKWh,
            decimal pricePerKWh)
        {
            ArgumentNullException.ThrowIfNull(user);
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(station);

            if (session.UserId != user.UserId)
                throw new InvalidOperationException("The session does not belong to the user.");

            if (session.StationId != station.StationId)
                throw new InvalidOperationException("The session belongs to another station.");

            if (session.Status != ChargingSessionStatus.Active)
                throw new InvalidOperationException("The session is not active.");

            if (station.Status != ChargingStationStatus.InUse)
                throw new InvalidOperationException("The station is not currently in use.");

            if (session is not ChargingSession concreteSession)
                throw new InvalidOperationException("Unknown session implementation.");

            if (energyConsumedKWh <= 0)
                throw new ArgumentOutOfRangeException(nameof(energyConsumedKWh), "Energy consumed must be greater than 0.");

            if (pricePerKWh <= 0)
                throw new ArgumentOutOfRangeException(nameof(pricePerKWh), "Price per kWh must be greater than 0.");


            decimal totalCost = checked(energyConsumedKWh * pricePerKWh);

            if (user.Wallet.Balance < totalCost)
                return false;

            bool paymentSuccessful = user.Wallet.PayForCharging(totalCost);

            if (!paymentSuccessful)
                return false;

            concreteSession.Complete(energyConsumedKWh, pricePerKWh);

            station.StopCharging();

            return true;
        }


        public void CancelSession(
            IChargingSession session,
            IChargingStation station)
        {
            ArgumentNullException.ThrowIfNull(session);
            ArgumentNullException.ThrowIfNull(station);

            if (session.StationId != station.StationId)
                throw new InvalidOperationException("The session belongs to another station.");

            if (session is not ChargingSession concreteSession)
                throw new InvalidOperationException("Unknown session implementation.");

            concreteSession.Cancel();
            station.StopCharging();
        }
    }
}