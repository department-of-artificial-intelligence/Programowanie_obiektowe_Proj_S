namespace Project.Model
{
    public class AirCondition : Actuating_Device
    {
        private string mode = "Auto";
        private float targetTemperature;

        public void SetMode(string mode)
        {
            this.mode = mode;
        }

        public string GetMode()
        {
            return mode;
        }

        public void SetTargetTemperature(float temp)
        {
            targetTemperature = temp;
        }

        public float GetTargetTemperature()
        {
            return targetTemperature;
        }
    }
}