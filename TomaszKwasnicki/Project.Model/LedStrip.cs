using System;

namespace Project.Model
{
    public class LedStrip : Actuating_Device
    {
        private string hexColor = "#FFFFFF";
        private int brightness = 100;

        public void SetColor(string hexColor)
        {
            this.hexColor = hexColor;
        }

        public string GetColor()
        {
            return hexColor;
        }

        public void SetBrightness(int level)
        {
            brightness = Math.Clamp(level, 0, 100);
        }

        public int GetBrightness()
        {
            return brightness;
        }
    }
}