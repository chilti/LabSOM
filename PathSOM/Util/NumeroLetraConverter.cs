using System;

namespace LabSOM2D.Util
{
  /// <summary>
  /// Summary description for NumeroLetraConverter.
  /// </summary>
  public class NumeroLetraConverter
  {
    public NumeroLetraConverter()
    {
    }

    public string cantidadLetras(double numero)
    {
      int millones, miles, uni, decim = 0;
      long inter;
      string cantidad = "";

      inter = (long)numero;
      if (inter == 0)
      {
        cantidad = " CERO PESOS";
        return cantidad;
      }

      if (inter == 1)
      {
        cantidad = " UN PESO";
        return cantidad;
      }

      if (inter > 1)
      {
        cantidad = "";

        long temp;
        temp = (long)Math.Round((numero * 100), 2);
        decim = (int)(temp - (inter * 100));
        millones = (int)((int)(inter / 1000000));
        inter = ((int)(numero - (millones * 1000000)));
        miles = ((int)Decimal.Truncate(inter / 1000));
        uni = (int)(numero - ((millones * 1000000) + (miles * 1000)));

        if (millones == 1)
        {
          cantidad = cantidad + " UN MILLON ";
        }
        else if (millones > 1)
        {
          cantidad = cantidad + letrasUDC(millones) + "MILLONES";
        }

        if (miles == 1)
        {
          cantidad = "MIL ";
        }
        else if (miles > 1)
        {
          cantidad = cantidad + letrasUDC(miles) + "MIL ";
        }


        if (uni > 0)
        {
          cantidad = cantidad + letrasUDC(uni);
        }
      }


      cantidad = cantidad + "PESOS";

      if (decim > 0)
      {
        cantidad = cantidad + " " + decim.ToString() + "/100 M.N"; //" CON "+letrasUDC(decim)+"CENTAVOS";
      }

      return cantidad;
    }

    private string letrasUDC(int cifra)
    {
      string[] arrUnidades = {" ","UN ","DOS ","TRES ","CUATRO ","CINCO ","SEIS ",
                               "SIETE ","OCHO ","NUEVE ","DIEZ ","ONCE ","DOCE ",
                               "TRECE ","CATORCE ","QUINCE "};

      string[] arrCentenas = {" ","CIENTO ","DOSCIENTOS ","TRESCIENTOS ",
                               "CUATROCIENTOS ","QUINIENTOS ","SEISCIENTOS ",
                               "SETECIENTOS ","OCHOCIENTOS ","NOVECIENTOS "};

      string[] arrDecena = {" ","DIECI","VEINTI","TREINTA ","CUARENTA ","CINCUENTA ",
                             "SESENTA ","SETENTA ","OCHENTA ","NOVENTA " };


      int unidades, decenas, centenas, dobles;
      string valor;

      if (cifra == 100)
      {
        valor = " CIEN ";
        return valor;
      }
      else
      {
        valor = "";
        centenas = ((int)Decimal.Truncate(cifra / 100));
        dobles = cifra - (centenas * 100);
        decenas = (((int)Decimal.Truncate(cifra / 10)) - (centenas * 10));
        unidades = cifra - (decenas * 10) - (centenas * 100);
      }

      if (centenas > 0)
      {
        valor = valor + arrCentenas[centenas] + "";
      }
      if (dobles > 0)
      {
        if (dobles == 20)
        {
          valor = valor + "VEINTE ";
        }
        else
        {
          if (dobles < 16)
          {
            valor = valor + arrUnidades[dobles];
          }
          else
          {
            valor = valor + "" + arrDecena[decenas];
            if ((decenas > 2) && (unidades != 0))
            {
              valor = valor + "Y ";
            }
            if (unidades > 0)
            {
              valor = valor + arrUnidades[unidades];
            }
          }
        }
      }
      return valor;
    }

  }
}
