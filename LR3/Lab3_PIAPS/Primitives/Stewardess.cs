using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PIAPS.Primitives
{
    class Stewardess : Leaf
    {
        public Stewardess(string name) : base(name, 0)
        {
        }

        public override void GetReadyForFlight()
        {
            Console.WriteLine($"Stewardess {name} is ready for flight.");
        }
    }
}
