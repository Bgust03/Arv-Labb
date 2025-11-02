namespace Arv
{
    internal class Vehicle
    {
        public string _brand = "";
        public string _model = "";
        public string _color = "";
        public int _maxSpeed = 0;
        public int _wheels = 0;

        public Vehicle(string brand, string model, string color, int maxSpeed, int wheels)
        {
            _brand = brand;
            _model = model;
            _color = color;
            _maxSpeed = maxSpeed;
            _wheels = wheels;
        }

        public void PrintOutInfo()
        {
            Console.WriteLine($"Märke: {_brand}\nModel: {_model}\nFärg: {_color}\nMaxHastighet: {_maxSpeed} km/h\nHjul: {_wheels}");
        }
        public void Honk()
        {
            Console.WriteLine("Fordonet tutar!!!");
        }
        public void Drive()
        {
            Console.WriteLine("Fordonet kör!");
        }
        public virtual void StartEngine()
        {
        }
    }
}
