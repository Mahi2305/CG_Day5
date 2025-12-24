using System;
using System.Globalization;
using M1Practice2;

class Program
{
  static void Main()
  {
    Cake cake=new Cake();

  System.Console.WriteLine("Enter flavour :");
  cake.Flavour=Console.ReadLine();

  System.Console.WriteLine("Enter quantity in Kg :");
  cake.QuantityInKg=int.Parse(Console.ReadLine());

  System.Console.WriteLine("Enter price per Kg :");
  cake.PricePerKg= double.Parse(Console.ReadLine());

    try
    {
      bool valid=cake.CakeOrder();

      if (valid)
      {
        System.Console.WriteLine("Cake order successful");
        double price=cake.CalculatePrice();
        System.Console.WriteLine("Discounted price : "+price);
      }
    }catch(InvalidFlavourException e)
    {
      System.Console.WriteLine(e.Message);
    }catch(Exception e)
    {
      System.Console.WriteLine(e.Message);
    }
  }
}