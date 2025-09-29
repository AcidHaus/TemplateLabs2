using Lab3_PIAPS.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PIAPS.Composites
{
    public class EconomyClass : PassengerClass
    {
        public EconomyClass() : base("Economy class")
        {

        }

        public override void GetReadyForFlight()
        {
            base.GetReadyForFlight();
            CheckBaggageWeight();
        }

        public void CheckBaggageWeight()
        {
            int totalBaggageWeight = 0;
            foreach (Passenger psngr in passengers) 
            {
                totalBaggageWeight += psngr.baggageWeight;
                base.CheckBaggageWeight(psngr);
            }

            if (totalBaggageWeight > 5200)
                Console.WriteLine("Baggage weight limit exceeded in Economy Class. Removing excess baggage.");
        }
    }
}
