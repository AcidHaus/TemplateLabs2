using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PIAPS.Primitives
{
    public abstract class Leaf
    {
        public int baggageWeight;
        public string name;

        public Leaf(string Name, int BaggageWeight)
        {
            baggageWeight = BaggageWeight;
            name = Name;
        }

        public abstract void GetReadyForFlight();
    }
}
