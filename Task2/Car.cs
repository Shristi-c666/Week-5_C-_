public class Car : Vehicle
{
    public int Seats { get; set; }

    public override void DisplayInfo()
    {
        base.DisplayInfo();   // Using base class (code reusability)
        Console.WriteLine($"Seats: {Seats}");
    }
}
