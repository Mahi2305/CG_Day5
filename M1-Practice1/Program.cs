// See https://aka.ms/new-console-template for more information
using System;
using M1Practice1;
class Program
{
  static void Main()
  {
    System.Console.WriteLine("Option-1 Desktop");
    System.Console.WriteLine("Option-2 Laptop");
    System.Console.WriteLine("Desktop/Laptop :");
    int option=int.Parse(Console.ReadLine());

    if (option == 1)
    {
      Desktop d=new Desktop();

      Console.WriteLine("Enter the processor");
      d.Processor=Console.ReadLine(); // i3/i5/i7

      Console.WriteLine("Enter the ram size");
      d.RamSize=int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the hard disk size");
      d.HardDiskSize=int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the graphic card size");
      d.GraphicCard=int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the monitor size");
      d.MonitorSize=int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the power supply volt");
      d.PowerSupplyVolt=int.Parse(Console.ReadLine());

      double price=d.DesktopPriceCalculation();
      System.Console.WriteLine("Desktop price :"+price);
    }else if (option == 2)
    {
      Laptop l=new Laptop();

       Console.WriteLine("Enter the processor");
      l.Processor = Console.ReadLine(); // i3/i5/i7

      Console.WriteLine("Enter the ram size");
      l.RamSize = int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the hard disk size");
      l.HardDiskSize = int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the graphic card size");
      l.GraphicCard = int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the display size");
      l.DisplaySize = int.Parse(Console.ReadLine());

      Console.WriteLine("Enter the battery volt");
      l.BatteryVolt = int.Parse(Console.ReadLine());

      double price=l.LaptopPriceCalculation();

      System.Console.WriteLine("Laptop price :"+price);
    }
  }
}
