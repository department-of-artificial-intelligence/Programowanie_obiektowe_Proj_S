namespace Project.Model
{
    public class HumiditySensor : Sensors
    {
        private float critVal;

        public float CritVal
        {
            get => critVal;
            set => critVal = value;
        }
        public override float ReadValue()
        {
            Console.WriteLine("Zczytałem warotść z Czujnika wilgoci");
            return 21;
        }
        /*
        public override float ReadValue()
        {
            // Docelowo: pobranie świeżej wartości z warstwy komunikacji/sprzętu
            return currentValue;
        }

        public bool IsCritical()
        {
            return currentValue >= critVal;
        }
        */
    }
}