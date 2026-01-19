using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOMConsole
{
  class Program
  {
    static void Main(string[] args)
    {
      if (args.Length == 6)
      {
        try
        {
          // string fileName, int SOMType, int metricp, int heightp, int widthp, int iterations)
          som_console som = new som_console(args[0], int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), int.Parse(args[4]), int.Parse(args[5]));
          //som_console som = new som_console("data.txt", 1, 2, 40, 60, 1000);
          //Console.ReadKey();
        }
        catch (Exception excs) {

          StreamWriter sw;
          string fileName = args[0];
          sw = File.CreateText(fileName+"_ERROR.txt");
          sw.WriteLine(excs.Message);
          sw.WriteLine(excs.StackTrace);
          sw.Close();
          Console.WriteLine("Error " + excs.StackTrace); }
      }
      else
      {
        som_console som = new som_console();
      }
    }
  }
}
