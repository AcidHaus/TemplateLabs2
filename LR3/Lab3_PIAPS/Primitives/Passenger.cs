using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PIAPS.Primitives
{
    public class Passenger : Leaf
    {
        public Passenger(string name, int baggageWeight) : base(name, baggageWeight)
        {
        }

        public override void GetReadyForFlight()
        {
            return;
        }
    }
}
