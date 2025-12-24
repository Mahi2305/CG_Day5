using System;
namespace M1Practice1
{
  public class Laptop : Computer
  {
    public int DisplaySize { get; set; }
    public int BatteryVolt { get; set; }

    public double LaptopPriceCalculation()
    {
      int processorCost=0;

      if (Processor == "i3")
      {
        processorCost=2500;
      }else if (Processor == "i5")
      { 
        processorCost=5000;
      }else if (Processor == "i7")
      {
        processorCost=6500;
      }

      double ramPrice=RamSize*200;
      double hardDiskPrice=HardDiskSize*1500;
      double graphicPrice=GraphicCard*2500;
      double displayPrice=DisplaySize*250;
      double batteryPrice=BatteryVolt*20;

      double total=processorCost+ramPrice+hardDiskPrice+graphicPrice+displayPrice+batteryPrice;

      return total;
    }
  }
}