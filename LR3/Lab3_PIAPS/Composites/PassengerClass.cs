using Lab3_PIAPS.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PIAPS.Composites
{
    public class PassengerClass : Leaf
    {
        protected List<Passenger> passengers = new List<Passenger>();

        public PassengerClass(string className): base(className, 0)
        {

        }

        public void AddPassenger(Passenger passenger)
        {
            passengers.Add(passenger);
        }

        public void RemovePassenger(Passenger passenger)
        {
            passengers.Remove(passenger);
            Console.WriteLine($"Passenger {passenger.name} was removed!");
        }           

        public override void GetReadyForFlight()
        {
            foreach (var passenger in passengers)
            {
                CheckBaggageWeight(passenger);
                passenger.GetReadyForFlight();
            }
        }

        public void CheckBaggageWeight(Passenger psngr)
        {
            if (psngr.baggageWeight > 60)
            {
                Console.WriteLine($"Passenger {psngr.name} cares too much baggage (over 60 kgs)");
                RemovePassenger(psngr);
            }
        }
    }
}
