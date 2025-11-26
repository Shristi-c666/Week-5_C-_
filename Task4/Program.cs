class Program
{
    static void Main(string[] args)
    {
        
        Vehicle car = new Car();
        car.Display();
        car.StartEngine();
        car.StopEngine();

       
        
        Vehicle bike = new Bike();
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}
