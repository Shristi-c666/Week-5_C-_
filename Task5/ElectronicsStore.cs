using System.Collections.Generic;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();

    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
        Console.WriteLine($"{device.Brand} added to store.");
    }

    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
        Console.WriteLine($"{device.Brand} removed from store.");
    }

    public void ShowAllDeviceDetails()
    {
        foreach (var d in devices)
        {
            d.ShowInfo();   
            if (d is Laptop l)
            {
                l.TurnOnBattery();
            }
            else if (d is Smartphone s)
            {
                s.EnableCamera();
            }

            Console.WriteLine("--------------------------------");
        }
    }
}
