
using Project.Model.Entities;
using Project.Model.Enums;
using Project.Logic.Services;

namespace Project.Tests
{
    public class ChargingSessionServiceTests
    {
        [Fact]
        public void StartSession_ShouldCreateActiveSession_AndSetStationInUse()
        {

            var wallet = new Wallet();
            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();


            var session = sessionService.StartSession(user, car, station);


            Assert.Equal(ChargingSessionStatus.Active, session.Status);
            Assert.Equal(ChargingStationStatus.InUse, station.Status);
            Assert.Equal(user.UserId, session.UserId);
            Assert.Equal(car.CarId, session.CarId);
            Assert.Equal(station.StationId, session.StationId);
        }

        [Fact]
        public void StartSession_WhenStationIsInUse_ShouldThrowException()
        {

            var wallet = new Wallet();
            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();


            sessionService.StartSession(user, car, station);


            Assert.Throws<InvalidOperationException>(() =>
                sessionService.StartSession(user, car, station));

            Assert.Equal(ChargingStationStatus.InUse, station.Status);
        }

        [Fact]
        public void FinishSession_WithSufficientBalance_ShouldCompleteSessionAndChargeWallet()
        {

            var wallet = new Wallet();
            wallet.Deposit(100);

            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();

            var session = sessionService.StartSession(user, car, station);


            bool result = sessionService.FinishSession(
                user, session, station, 20, 2);

            Assert.True(result);
            Assert.Equal(ChargingSessionStatus.Completed, session.Status);
            Assert.Equal(ChargingStationStatus.Available, station.Status);
            Assert.Equal(60, wallet.Balance);
            Assert.Equal(20, session.EnergyConsumedKWh);
            Assert.Equal(40, session.TotalCost);
            Assert.NotNull(session.FinishedAt);
        }

        [Fact]
        public void FinishSession_WhenBalanceIsInsufficient_ShouldNotCompleteSession()
        {

            var wallet = new Wallet();
            wallet.Deposit(10);

            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();

            var session = sessionService.StartSession(user, car, station);


            bool result = sessionService.FinishSession(
                user, session, station, 20, 2);

            Assert.False(result);
            Assert.Equal(ChargingSessionStatus.Active, session.Status);
            Assert.Equal(ChargingStationStatus.InUse, station.Status);
            Assert.Equal(10, wallet.Balance);
        }

        [Fact]
        public void StartSession_WhenCarBelongsToAnotherUser_ShouldThrowException()
        {

            var wallet = new Wallet();
            var user = new User("John", "john@example.com", "password_hash", wallet);

            var secondWallet = new Wallet();
            var secondUser = new User("Peter", "peter@example.com", "password_hash", secondWallet);

            var secondCar = new Car(secondUser.UserId, "BMW", "i4", 80);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();

            Assert.Throws<InvalidOperationException>(() =>
                sessionService.StartSession(user, secondCar, station));

            Assert.Equal(ChargingStationStatus.Available, station.Status);
        }

        [Fact]
        public void FinishSession_WhenSessionIsAlreadyCompleted_ShouldThrowException()
        {

            var wallet = new Wallet();
            wallet.Deposit(100);

            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();

            var session = sessionService.StartSession(user, car, station);

            
            sessionService.FinishSession(user, session, station, 20, 2);


            Assert.Throws<InvalidOperationException>(() =>
                sessionService.FinishSession(user, session, station, 20, 2));

            Assert.Equal(60, wallet.Balance);
            Assert.Equal(ChargingSessionStatus.Completed, session.Status);
        }

        [Fact]
        public void CancelSession_ShouldCancelSessionAndReleaseStation()
        {

            var wallet = new Wallet();
            wallet.Deposit(100);

            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();

            var session = sessionService.StartSession(user, car, station);


            sessionService.CancelSession(session, station);


            Assert.Equal(ChargingSessionStatus.Cancelled, session.Status);
            Assert.Equal(ChargingStationStatus.Available, station.Status);
            Assert.NotNull(session.FinishedAt);
            Assert.Equal(100, wallet.Balance);
        }

        [Fact]
        public void CancelSession_WhenSessionIsAlreadyCancelled_ShouldThrowException()
        {

            var wallet = new Wallet();

            var user = new User("John", "john@example.com", "password_hash", wallet);
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);

            var sessionService = new ChargingSessionService();

            var session = sessionService.StartSession(user, car, station);


            sessionService.CancelSession(session, station);


            Assert.Throws<InvalidOperationException>(() =>
                sessionService.CancelSession(session, station));

            Assert.Equal(ChargingSessionStatus.Cancelled, session.Status);
            Assert.Equal(ChargingStationStatus.Available, station.Status);
        }

        [Fact]
        public void StartSession_WhenUserIsInactive_ShouldThrowAndKeepStationAvailable()
        {
            var user = new User("John", "john@example.com", "password_hash", new Wallet());
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);
            user.Deactivate();

            Assert.Throws<InvalidOperationException>(() =>
                new ChargingSessionService().StartSession(user, car, station));
            Assert.Equal(ChargingStationStatus.Available, station.Status);
        }

        [Fact]
        public void StartSession_WhenCarIsInactive_ShouldThrowAndKeepStationAvailable()
        {
            var user = new User("John", "john@example.com", "password_hash", new Wallet());
            var car = new Car(user.UserId, "Tesla", "Model 3", 75);
            var station = new ChargingStation("Station 1", "Warsaw, Poland", 150);
            car.Deactivate();

            Assert.Throws<InvalidOperationException>(() =>
                new ChargingSessionService().StartSession(user, car, station));
            Assert.Equal(ChargingStationStatus.Available, station.Status);
        }
    }
}

