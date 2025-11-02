namespace Arv
{
    internal class Boat: Vehicle
    {
        public bool _motor = false;
        public bool _sail = false;

        public Boat(string brand, string model, string color, int maxSpeed, int wheels, bool motor, bool sail) : base(brand, model, color, maxSpeed, wheels)
        {
            _motor = motor;
            _sail = sail;
        }

        public void startRowing()
        {
            if (_motor = true || _sail == true)
            {
                Console.WriteLine("Denna båt har inga åror!");
            }           
            else if (_motor && _sail)
            {
                Console.WriteLine("Du börjar ro");
            }
        }
        public override void StartEngine()
        {
            if (_motor == true)
            {
                Console.WriteLine("Vrroooomm!!");
            }
            else
            {
                Console.WriteLine("Denna båten har ingen motor");
            }
        }
    }
}
