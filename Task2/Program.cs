class Program
{
    static void Main(string[] args)
    {
        // ----- Car Object -----
        Car car = new Car()
        {
            Brand = "Toyota",
            Speed = 150,
            Seats = 5
        };

        car.Start();          // base class method
        car.DisplayInfo();    // overridden method
        car.Stop();           // base class method

        Console.WriteLine("--------------------------------");

       
        Motorcycle bike = new Motorcycle()
        {
            Brand = "Yamaha",
            Speed = 90,
            HasCarrier = true
        };

        bike.Start();         // base class method
        bike.DisplayInfo();   // overridden method
        bike.Stop();          // base class method
    }
}
