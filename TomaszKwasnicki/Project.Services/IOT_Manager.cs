using System;
using System.Collections.Generic;
using System.Linq;
using Project.Data;
using Project.Model;

namespace Project.Services
{
    public class IOT_Manager : IIotManager
    {
        public string RoomName { get; set; } = string.Empty;
        public List<Room> Rooms { get; } = new List<Room>();

        public IOT_Manager()
        {
            EnsureDatabaseCreated();
        }

        private void EnsureDatabaseCreated()
        {
            using var db = new SmartHomeContext();
            db.Database.EnsureCreated();
        }

        public void AddRoom(string roomName)
        {
            if (string.IsNullOrWhiteSpace(roomName))
                return;

            string normalized = roomName.Trim();
            if (!Rooms.Any(r => r.Field.Equals(normalized, StringComparison.OrdinalIgnoreCase)))
            {
                Rooms.Add(new Room { Field = normalized });
            }
        }

        public void RegisterDeviceToRoom(string roomName, Iot_Device device)
        {
            if (device == null || string.IsNullOrWhiteSpace(roomName))
                return;

            var room = Rooms.FirstOrDefault(r => r.Field.Equals(roomName.Trim(), StringComparison.OrdinalIgnoreCase));
            if (room == null)
            {
                room = new Room { Field = roomName.Trim() };
                Rooms.Add(room);
            }

            if (device is Actuating_Device actuatingDevice)
            {
                if (!room.ActuatingDevices.Contains(actuatingDevice))
                    room.ActuatingDevices.Add(actuatingDevice);
            }
            else if (device is Sensors sensor)
            {
                if (!room.SensorsList.Contains(sensor))
                    room.SensorsList.Add(sensor);
            }
        }

        public double SaveAverageForRoom(string roomName)
        {
            var room = Rooms.FirstOrDefault(r => r.Field.Equals(roomName.Trim(), StringComparison.OrdinalIgnoreCase));
            if (room == null || room.SensorsList.Count == 0)
                return 0.0;

            double average = room.SensorsList.Average(s => (double)s.ReadValue());

            using var db = new SmartHomeContext();
            db.AverageRecords.Add(new AverageRecord
            {
                RoomName = room.Field,
                AverageValue = average,
                SavedAt = DateTime.Now
            });
            db.SaveChanges();

            return average;
        }

        public int SaveFixedDataForRoom(string roomName)
        {
            var room = Rooms.FirstOrDefault(r => r.Field.Equals(roomName.Trim(), StringComparison.OrdinalIgnoreCase));
            if (room == null)
                return 0;

            var records = new List<FixedDeviceConfigRecord>();
            DateTime now = DateTime.Now;

            foreach (var sensor in room.SensorsList)
            {
                float? minVal = sensor is TemperatureSensor tempSensor ? tempSensor.MinTemp : null;
                float? maxVal = sensor is TemperatureSensor tSensor ? tSensor.MaxTemp
                              : sensor is HumiditySensor humSensor ? humSensor.CritVal
                              : null;

                records.Add(new FixedDeviceConfigRecord
                {
                    RoomName = room.Field,
                    DeviceName = sensor.Name,
                    DeviceType = sensor.GetType().Name,
                    MinThreshold = minVal,
                    MaxThreshold = maxVal,
                    UpdatedAt = now
                });
            }

            foreach (var actuator in room.ActuatingDevices)
            {
                records.Add(new FixedDeviceConfigRecord
                {
                    RoomName = room.Field,
                    DeviceName = actuator.Name,
                    DeviceType = actuator.GetType().Name,
                    MinThreshold = null,
                    MaxThreshold = null,
                    UpdatedAt = now
                });
            }

            if (records.Count == 0)
                return 0;

            using var db = new SmartHomeContext();
            db.FixedDeviceConfigs.AddRange(records);
            db.SaveChanges();

            return records.Count;
        }

        public List<AverageRecord> GetRecentAverages(int count = 5)
        {
            using var db = new SmartHomeContext();
            return db.AverageRecords
                .OrderByDescending(r => r.Id)
                .Take(count)
                .ToList();
        }

        public void EvaluateAllRooms()
        {
            foreach (var room in Rooms)
            {
                room.EvaluateConditions();
            }
        }

        public void UpdateDashboard()
        {
            EvaluateAllRooms();
        }

        public void SaveDataToDB()
        {
            foreach (var room in Rooms)
            {
                SaveFixedDataForRoom(room.Field);
                if (room.SensorsList.Count > 0)
                {
                    SaveAverageForRoom(room.Field);
                }
            }
        }
    }
}