class Program
{
    static void Main(string[] args)
    {
        
        Printer p = new Printer();
        p.Print("Hello World");
        p.Print(100);
        p.Print("Repeat", 3);

        Console.WriteLine("--------------------------------");

        
        NepaliTeacher nt = new NepaliTeacher();
        nt.Name = "Ram";
        nt.Teaching();      // overridden
        nt.SalaryInfo();    // sealed method

        Console.WriteLine("--------------------------------");

       
        EnglishTeacher et = new EnglishTeacher();
        et.Name = "John";
        et.Teaching();      // uses base class method
        et.SalaryInfo();    // sealed method
    }
}
