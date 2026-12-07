namespace Project.Model
{
    public class TemperatureSensor : Sensors
    {
        private float maxTemp;
        private float minTemp;

        public void SetCurrentValue(float temp)
        {
            CurrentValue = temp;
        }

        public float MaxTemp
        {
            get => maxTemp;
            set => maxTemp = value;
        }

        public float MinTemp
        {
            get => minTemp;
            set => minTemp = value;
        }
        public override float ReadValue()
        {
            Console.WriteLine("Zczytałem warotść z Czujnika temperatury");
            return 21;
        }
        
        public bool IsOutOfBounds()
        {
            return CurrentValue < minTemp || CurrentValue > maxTemp;
        }
        
    }
}   