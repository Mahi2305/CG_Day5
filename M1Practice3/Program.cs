// See https://aka.ms/new-console-template for more information
using System;
using System.Data;
using M1Practice3;

public class Program
{
  public Candy CalculateDiscountedPrice(Candy candy)
  {
    candy.TotalPrice=candy.Quantity*candy.PricePerPiece;

    double discountPercent=0;

    if (candy.Flavour == "Strawberry")
    {
      discountPercent=15;
    }else if (candy.Flavour == "Lemon")
    {
      discountPercent=10;
    }else if (candy.Flavour == "Mint")
    {
      discountPercent=5;
    }

    candy.Discount=candy.TotalPrice-(candy.TotalPrice*discountPercent/100);
    return candy;
  }

  public static void Main()
  {
    Program p=new Program();
    Candy candy=new Candy();

    Console.WriteLine("Enter flavour");
      candy.Flavour = Console.ReadLine();

      Console.WriteLine("Enter quantity");
      candy.Quantity = int.Parse(Console.ReadLine());

      Console.WriteLine("Enter price per piece");
      candy.PricePerPiece = int.Parse(Console.ReadLine());

      if (!candy.ValidateCandyFlavour())
    {
      System.Console.WriteLine("Invalid Flavour");
      return;
    }

    Candy result = p.CalculateDiscountedPrice(candy);

    Console.WriteLine("Flavour : " + result.Flavour);
    Console.WriteLine("Quantity : " + result.Quantity);
    Console.WriteLine("Price Per Piece : " + result.PricePerPiece);
    Console.WriteLine("Total Price : " + result.TotalPrice);
    Console.WriteLine("Discount Price : " + result.Discount);
  }
}
