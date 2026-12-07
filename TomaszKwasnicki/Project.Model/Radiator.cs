namespace Project.Model
{
    public class Radiator : Actuating_Device
    {
        private float targetTemperature;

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