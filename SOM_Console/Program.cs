using System;

namespace SOM_Console
{
  public class Program
  {
    static void Main(string[] args)
    {
      if (args.Length == 6)
      {
        try
        {
          // string fileName, int SOMType, int metricp, int heightp, int widthp, int iterations)
          som_console som = new som_console(args[0], int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), int.Parse(args[5]));
        }
        catch (Exception excs) { Console.WriteLine("Error " + excs.StackTrace); }
      }
      else if (args.Length == 7)
      {
        // string fileName, Reference Vectors' FaileName, int SOMType, int metricp, int heightp, int widthp, int iterations)
        som_console som = new som_console(args[0], args[1], int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), int.Parse(args[5]), int.Parse(args[6]));
      }
      else
      {
        som_console som = new som_console();
      }

    }
  }
}
