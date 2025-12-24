using System;
namespace M1Practice2
{
  public class InvalidFlavourException : Exception
  {
    public InvalidFlavourException(string msg) : base(msg)
    {
    }
  }
}