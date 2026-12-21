using Project.DTO.ChargingSession;
using Project.DTO.Extensions;
using Project.Model.Entities;
using Xunit;

namespace Project.Tests.Mappings
{
    public class ChargingSessionMappingExtensionsTests
    {
        [Fact]
        public void ToDto_ShouldMapActiveSession()
        {

            var session = new ChargingSession(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid());


            ChargingSessionDto dto = session.ToDto();


            Assert.Equal(session.SessionId, dto.SessionId);
            Assert.Equal(session.UserId, dto.UserId);
            Assert.Equal(session.CarId, dto.CarId);
            Assert.Equal(session.StationId, dto.StationId);
            Assert.Equal(session.StartedAt, dto.StartedAt);
            Assert.Null(dto.FinishedAt);
            Assert.Equal("Active", dto.Status);
        }

        [Fact]
        public void ToDto_ShouldMapCompletedSession()
        {

            var session = new ChargingSession(
                Guid.NewGuid(),
                Guid.NewGuid(),
                Guid.NewGuid());

            session.Complete(20, 2);


            ChargingSessionDto dto = session.ToDto();

            Assert.Equal("Completed", dto.Status);
            Assert.Equal(20m, dto.EnergyConsumedKWh);
            Assert.Equal(40m, dto.TotalCost);
            Assert.NotNull(dto.FinishedAt);
        }
    }
}
