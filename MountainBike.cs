using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arv
{
    internal class MountainBike : Cykel
    {
        public bool _bottleHolder = false;

        public MountainBike(string brand, string model, string color, int maxSpeed, int wheels, string type, bool bottleHolder) : base(brand, model, color, maxSpeed, wheels, type)
        {
            _bottleHolder = bottleHolder;
        }

        public void Jump()
        {
            Console.WriteLine("Du hoppar med cyklen");
        }
        public override void StartEngine()
        {
            Console.WriteLine("Mountainbikes har ingen motor!");
        }
    }
}
