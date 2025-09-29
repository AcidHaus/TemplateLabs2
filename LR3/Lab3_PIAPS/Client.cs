using Lab3_PIAPS.Composites;
using Lab3_PIAPS.Primitives;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab3_PIAPS
{
    public class Client
    {
        public void LoadPlane()
        {
            Pilot pilot1 = new Pilot("Tom");
            Pilot pilot2 = new Pilot("Alice");

            Stewardess f1 = new Stewardess("Anna");
            Stewardess f2 = new Stewardess("Bob");
            Stewardess f3 = new Stewardess("Charlie");
            Stewardess f4 = new Stewardess("Diana");
            Stewardess f5 = new Stewardess("Eve");
            Stewardess f6 = new Stewardess("Frank");

            FirstClass firstClass = new FirstClass();
            BusinessClass businessClass = new BusinessClass();
            EconomyClass economyClass = new EconomyClass();

            firstClass.AddPassenger(new Passenger("John", 70));
            firstClass.AddPassenger(new Passenger("Kate", 50));

            businessClass.AddPassenger(new Passenger("Mike", 30));
            businessClass.AddPassenger(new Passenger("Sarah", 25));

            economyClass.AddPassenger(new Passenger("Alex", 15));
            economyClass.AddPassenger(new Passenger("Linda", 10));

            pilot1.GetReadyForFlight();
            pilot2.GetReadyForFlight();

            f1.GetReadyForFlight();
            f2.GetReadyForFlight();
            f3.GetReadyForFlight();
            f4.GetReadyForFlight();
            f5.GetReadyForFlight();
            f6.GetReadyForFlight();

            firstClass.GetReadyForFlight();
            businessClass.GetReadyForFlight();
            economyClass.GetReadyForFlight();
        }
    }
}
