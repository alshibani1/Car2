namespace Car2
{
    public enum CarType
    {
        Electric,
        Gasoline,
        Diesel,
        Hybrid
    }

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
        public void Fuel()
        {
            Console.WriteLine($"Car is of type; {CarType}");
            switch (CarType)
            {
                case CarType.Electric:
                    Console.WriteLine("Electric fuel");
                    break;
                    // Add other cases as needed
            }
        }
        public void IsFasterThan(Car otherCar)
        {
            if (otherCar.MaxSpeed > MaxSpeed)
            {
                Console.WriteLine($"They are equal in speed");
            }
            else if (otherCar.MaxSpeed < MaxSpeed)
            {
                Console.WriteLine($"They are equal in speed");
            }
            else { 
            }
        }
    }
}