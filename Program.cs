namespace Car2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Car ferrari = new Car();
            ferrari.Color = "Red";
            ferrari.Brand = "Ferrari";
            ferrari.MaxSpeed = 380;
            ferrari.HorsePower = 600; 


            Car volvo = new Car();
            volvo.Color = "Green";
            volvo.Brand = "Volvo";
            volvo.MaxSpeed = 400;
            volvo.HorsePower = 250;

            ferrari.ShowInfo();
            ferrari.Drive();

            volvo.ShowInfo();
            volvo.Drive();
            volvo.Honk();
            volvo.Fuel();

            volvo.IsFasterThan();
        }
    }
}
