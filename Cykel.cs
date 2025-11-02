namespace Arv
{
    internal class Cykel : Vehicle
    {
        public string _type = "";

        public Cykel(string brand, string model, string color, int maxSpeed, int wheels, string type) : base(brand, model, color, maxSpeed, wheels)
        {
            _type = type;
        }

        public void startPeddling()
        {
            Console.WriteLine("Du börjar cykla!");
        }
        public override void StartEngine()
        {
            Console.WriteLine("Cyklar har ingen motor!");
        }
    }
}
