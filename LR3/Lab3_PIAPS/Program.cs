using System;

namespace Lab3_PIAPS
{
    class Program
    {
        static void Main(string[] args)
        {
            Client flightControl = new Client();
            flightControl.LoadPlane();
        }
    }
}
