using System;
using System.Collections.Generic;
using System.Linq;

namespace Project.Data
{
    // Jeśli zmienisz nazwę pliku na SmartHomeRepository.cs, zmień też nazwę klasy na SmartHomeRepository
    public class SmartkHomeRespository
    {
        public SmartkHomeRespository()
        {
            using var db = new SmartHomeContext();
            db.Database.EnsureCreated();
        }

        public void AddAverage(string roomName, double averageValue)
        {
            using var db = new SmartHomeContext();
            db.AverageRecords.Add(new AverageRecord
            {
                RoomName = roomName,
                AverageValue = averageValue,
                SavedAt = DateTime.Now
            });
            db.SaveChanges();
        }

        public void AddFixedConfigs(IEnumerable<FixedDeviceConfigRecord> records)
        {
            using var db = new SmartHomeContext();
            db.FixedDeviceConfigs.AddRange(records);
            db.SaveChanges();
        }

        public List<AverageRecord> GetLastAverages(int count = 5)
        {
            using var db = new SmartHomeContext();
            return db.AverageRecords
                .OrderByDescending(x => x.Id)
                .Take(count)
                .ToList();
        }
    }
}