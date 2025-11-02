namespace Arv
{
    internal class Car : Vehicle
    {
        public string _rimColor = "";

        public Car(string brand, string model, string color, int maxSpeed, int wheels, string rimColor) : base(brand, model, color, maxSpeed, wheels)
        {
            _rimColor = rimColor;
        }

        public void Brake()
        {
            Console.WriteLine("Bilen bromsar!");
        }
        public override void StartEngine()
        {
            Console.WriteLine("Vrooooom!!!");
        }
    }
}
