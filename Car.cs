using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car2
{
    internal class Car
    {
        public string Brand;
        public string Color;
        public int MaxSpeed;
        public int HorsePower;
        public CarType CarType;

    }
    public void ShowInfo()
        {
            Console.WriteLine($"Carinfo: {Brand}, ");


        }
        public void Drive()
        {
            Console.WriteLine($"The {Brand} is ");
        }
        public void Honk()
        {
            Console.WriteLine("Beep Beep");
        }
        public void Fuel() {
            Console.WriteLine($"Car is of type; {CarType}");
            switch( CarType ) {
                case CarType.Electric:
                    Console.WriteLine("Electric fule")
    }

}