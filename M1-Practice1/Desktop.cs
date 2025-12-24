using System;

namespace M1Practice1
{
  public class Desktop : Computer
  {
    public int MonitorSize { get; set; }
    public int PowerSupplyVolt { get; set; }

    public double DesktopPriceCalculation()
    {
      int processorCost=0;

      if (Processor == "i3")
      {
        processorCost=1500;
      }else if(Processor == "i5")
      {
        processorCost=3000;
      }else if (Processor == "i7")
      {
        processorCost=4500;
      }

      double ramPrice=RamSize*200;
      double hardDiskPrice=HardDiskSize*1500;
      double graphicPrice=GraphicCard*2500;
      double monitorPrice=MonitorSize*250;
      double powerPrice=PowerSupplyVolt*20;

      double total=processorCost+ramPrice+hardDiskPrice+graphicPrice+monitorPrice+powerPrice;

      return total;
    }
  }
}