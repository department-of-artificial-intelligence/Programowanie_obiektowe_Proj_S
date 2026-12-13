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
            return critVal;
        }
    }
}