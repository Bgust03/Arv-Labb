namespace Arv
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car car = new Car("Volvo", "XC60", "Svart", 180, 4, "Silver");
            Boat boat = new Boat("Nimbus", "C11", "Vit", 74, 0, true, false);
            Cykel cykel = new Cykel("Monark", "EMMA 3-VXL", "Svart", 50, 2, "Stadscykel" );
            Elcykel elcykel = new Elcykel("Ecoride", "Ambassador AXS H-7", "Svart", 25, 2, "Elcykel", 26);
            MountainBike mountainbike = new MountainBike("Canyon", "Neuron:ON AL", "Grå", 50, 2, "Mountainbike", true);

            Vehicle[] vehicles = { car, boat, cykel, elcykel, mountainbike };

            foreach (Vehicle vehicle in vehicles)
            {
                vehicle.StartEngine();
            }
        }
    }
}
