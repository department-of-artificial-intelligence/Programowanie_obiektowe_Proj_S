using System;

namespace Project.Model
{
    public class Ventilation : Actuating_Device
    {
        private int fanSpeed;

        public void SetFanSpeed(int speed)
        {
            fanSpeed = Math.Clamp(speed, 0, 100);
        }

        public int GetFanSpeed()
        {
            return fanSpeed;
        }
    }
}