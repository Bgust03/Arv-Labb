namespace Arv
{
    internal class Elcykel : Cykel
    {
        public int _weight = 0;

        public Elcykel(string brand, string model, string color, int maxSpeed, int wheels, string type, int weight) : base(brand, model, color, maxSpeed, wheels, type)
        {
            _weight = weight;
        }

        public void StartBattery()
        {
            Console.WriteLine("Du startar batteriet");
        }
        public override void StartEngine()
        {
            Console.WriteLine("Elcyklar har ingen motor!");
        }
    }
}
