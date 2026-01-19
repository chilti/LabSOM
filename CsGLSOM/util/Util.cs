using System;
using System.Collections;
using System.Data;
using System.Diagnostics;

namespace SOM.Util
{
  /// <summary>
  /// Summary description for Util.
  /// </summary>

  public class Util
  {
    public Util()
    {
      //
      // TODO: Add constructor logic here
      //
    }

    public static string convierteACadenaConEstosDecimales(string numero, int decimales)
    {
      string[] divididoPorPunto = numero.Split('.');
      string resultado = "";

      if (divididoPorPunto.Length == 2)
      {

        if (divididoPorPunto[1].Length > decimales)
        {
          string parteDerecha = "";
          for (int i = 0; i < decimales; i++)
          {
            parteDerecha = parteDerecha + divididoPorPunto[1][i];
          }
          resultado = divididoPorPunto[0] + parteDerecha;
        }
        else
        {//Si hay menos decimales de los requeridos sele ponen todos
          resultado = numero;
        }
      }
      else { return "" + (-1); }
      return resultado;
    }

    /*
		public double prom(double[][] a)
		{			
			double suma;
			suma = 0.0;
			for (int i=0;i<a.length;i++)
			{
				for (int j=0;j<a[i].length;j++)
				{
					suma = suma + a[i][j];	
				}					
			}
			return (suma/(a.length*a[0].length));
		}

		public double varianza(double[][] a)
		{
			double vari,suma;
			vari = 0.0;
			suma = 0.0;
			for (int i=0;i<a.length;i++)
			{
				for (int j=0;j<a[i].length;j++)
				{
					suma = suma + Math.pow(a[i][j],2);
				}					
			}
			return ((suma/(a.length*a[0].length))-Math.pow(prom(a),2));
		}*/

  }
}
