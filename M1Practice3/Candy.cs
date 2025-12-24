using System;
namespace M1Practice3
{
  public class Candy
  {
    public string Flavour { get; set; }
    public int Quantity { get; set; }
    public int PricePerPiece { get; set; }
    public double TotalPrice { get; set; }
    public double Discount { get; set; }

    public bool ValidateCandyFlavour()
    {
      if (Flavour.Equals("Strawberry") || Flavour.Equals("Lemon") || Flavour.Equals("Mint"))
      {
        return true;
      }
      return false;
    }
  }
}