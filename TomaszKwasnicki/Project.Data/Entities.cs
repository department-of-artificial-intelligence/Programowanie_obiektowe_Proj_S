using System;

namespace Project.Data
{
    public class AverageRecord
    {
        public int Id { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public double AverageValue { get; set; }
        public DateTime SavedAt { get; set; }
    }

    public class FixedDeviceConfigRecord
    {
        public int Id { get; set; }
        public string RoomName { get; set; } = string.Empty;
        public string DeviceName { get; set; } = string.Empty;
        public string DeviceType { get; set; } = string.Empty;
        public float? MinThreshold { get; set; } // dzięki znakowi zapytania, mogę zapisać NULL
        public float? MaxThreshold { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}