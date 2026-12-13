using System;
using System.Collections.Generic;
using System.Linq;

namespace Project.Data
{
    public class SmartkHomeRespository
    {
        public SmartkHomeRespository()
        {
            using var db = new SmartHomeContext();
            db.Database.EnsureCreated(); // Sprawdza czy tabela istnieje
        }

        public void AddAverage(string roomName, double averageValue)
        {
            using var db = new SmartHomeContext();
            db.AverageRecords.Add(new AverageRecord
            {
                RoomName = roomName,
                AverageValue = averageValue,
                SavedAt = DateTime.Now
            }); // Dodaje wiersze ODPOWIEDNIK INSERT
            db.SaveChanges(); // Zapisuje do bazy danych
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