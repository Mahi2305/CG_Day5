using System;
namespace M1Practice2
{
  public class Cake
  {
    public string Flavour { get; set; }
    public int QuantityInKg { get; set; }
    public double PricePerKg { get; set; }

    public bool CakeOrder()
    {
      if(!(Flavour.Equals("Chocolate") && Flavour.Equals("Red velvet") && Flavour.Equals("Vanilla")))
      {
        throw new InvalidFlavourException("Flavour not available. Please select the available flavour");
      }

      if (QuantityInKg <= 0)
      {
        throw new Exception("Quatity must be greater than zero");
      }
      return true;
    }

    public double CalculatePrice()
    {
      double total=QuantityInKg*PricePerKg;
      double discount=0;

      if(Flavour.Equals("Vanilla"))
      {
        discount=3;
      }else if (Flavour.Equals("Chocolate"))
      {
        discount=5;
      }else if(Flavour.Equals("Red Velvet"))
      {
        discount=10;
      }

      double discountedPrice=total-(total*discount/100);
      return discountedPrice;
    }
  }
}