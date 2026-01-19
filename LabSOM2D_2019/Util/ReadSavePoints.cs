using System;
using System.IO;
using System.Collections;

namespace LabSOM2D.Util
{
  /// <summary>
  /// Descripción breve de ReadSavePoints.
  /// </summary>
  public class ReadSavePoints
  {
    public ReadSavePoints()
    {
      //
      // TODO: agregar aquí la lógica del constructor
      //
    }
    /// <summary>
    /// Guarda los datos del arreglo bidimensional
    /// </summary>
    /// <param name="filename">Nombre del archivo</param>
    /// <param name="points">Datos</param>
    public void saveVectors(string filename, double[,][] v, int renglones, int columnas, string[] componentNames)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s;

      //Write component names
      s = componentNames[0];
      for (int i = 1; i < componentNames.Length; i++)
      {
        s += ";" + componentNames[i];
      }
      sw.WriteLine(s);
      for (int m = 0; m < renglones; m++)
      {
        for (int n = 0; n < columnas; n++)
        {
          s = "" + v[m, n][0];
          for (int j = 1; j < v[m, n].Length; j++)
          {
            s += ";" + v[m, n][j];
          }
          sw.WriteLine(s);
        }
      }
      sw.Close();
    }



    /// <summary>
    /// Guarda los datos del arreglo bidimensional
    /// </summary>
    /// <param name="filename">Nombre del archivo</param>
    /// <param name="points">Datos</param>
    public void savePoints(string filename, double[][] points)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = "";
      /*//escribir las columnas
			s="x1";
			for(int i=1;i<points[0].Length;i++)
			{
				s+="x"+(i+1);
			}
			sw.WriteLine(s);*/

      for (int i = 0; i < points.Length; i++)
      {
        s = "" + points[i][0];
        for (int j = 1; j < points[i].Length; j++)
        {
          s += ";" + points[i][j];
        }
        sw.WriteLine(s);
      }
      sw.Close();
    }

    public void saveData(string filename, string[] componentLabels, string[] dataLabels, double[][] points, bool transpose)
    {
      if (transpose)
        saveDataT(filename, componentLabels, dataLabels, points);
      else
        saveData(filename, componentLabels, dataLabels, points);
    }

    public void saveData(string filename, string[] componentLabels, string[] dataLabels, double[][] points)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = "";
      //escribir las columnas
      s = "Name;" + componentLabels[0];
      for (int i = 1; i < componentLabels.Length; i++)
      {
        s += ";" + componentLabels[i];
      }
      sw.WriteLine(s);

      for (int i = 0; i < points.Length; i++)
      {
        s = "" + dataLabels[i];
        for (int j = 0; j < points[i].Length; j++)
        {
          s += ";" + points[i][j];
        }
        sw.WriteLine(s);
      }
      sw.Close();
    }
    public void saveDataT(string filename, string[] componentLabels, string[] dataLabels, double[][] points)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = "";
      //escribir las columnas
      s = "Name;" + dataLabels[0];
      for (int i = 1; i < dataLabels.Length; i++)
      {
        s += ";" + dataLabels[i];
      }
      sw.WriteLine(s);

      for (int j = 0; j < points[0].Length; j++)
      {
        s = "" + componentLabels[j];
        for (int i = 0; i < points.Length; i++)
        {
          s += ";" + points[i][j];
        }
        sw.WriteLine(s);
      }
      sw.Close();
    }

    public double[][] readPoints(string fileName)
    {
      StreamReader objReader = null;
      string[] resul = null;
      string line;
      ArrayList arra = new ArrayList();
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        line = objReader.ReadLine();
        while (line != null)
        {
          resul = line.Split(';');
          double[] po = new double[resul.Length];
          for (int i = 0; i < resul.Length; i++)
          {
            po[i] = Convert.ToDouble(resul[i]);
          }
          arra.Add(po);
          line = objReader.ReadLine();
        }
      }
      objReader.Close();
      double[][] re = new double[arra.Count][];
      for (int i = 0; i < re.Length; i++)
      {
        re[i] = (double[])arra[i];
      }

      return re;
    }

    public void savePoints(string filename, ArrayList points)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = "";
      //escribir las columnas
      /*s="x1";
			
			for(int i=1;i<points.Count;i++)
			{
				s+="x"+(i+1);
			}
			sw.WriteLine(s);*/
      for (int i = 0; i < points.Count; i++)
      {
        SOM.Util.Point p = (SOM.Util.Point)points[i];
        p.x = (p.x * 14f) / 448 - 7f;
        p.y = (p.y * 14f) / 480 - 7f;

        s = "" + p.x + ";" + p.y + ";" + p.z;
        sw.WriteLine(s);
      }

      sw.Close();
    }


    public void SaveData(string filename, string[] labels, ArrayList objects)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = labels[0];

      for (int i = 1; i < labels.Length; i++)
      {
        s += ";" + labels[i];
      }
      sw.WriteLine(s);

      foreach (ArrayList obj in objects)
      {
        foreach (string[] row in obj)
        {
          s = row[0];
          for (int i = 1; i < row.Length; i++)
          {
            s += ";" + row[i];
          }
          sw.WriteLine(s);
        }
      }

      sw.Close();
    }

    public void SaveDataWithComma(string filename, string[] labels, ArrayList objects)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = labels[0];

      for (int i = 1; i < labels.Length; i++)
      {
        s += "," + labels[i];
      }
      sw.WriteLine(s);

      foreach (ArrayList obj in objects)
      {
        foreach (string[] row in obj)
        {
          s = row[0];
          for (int i = 1; i < row.Length; i++)
          {
            s += "," + row[i];
          }
          sw.WriteLine(s);
        }
      }

      sw.Close();
    }


    /// <summary>
    /// Save the given list of errors
    /// </summary>
    /// <param name="filename"></param>
    /// <param name="vqE"></param>
    public void SaveError(string filename, double[] vqE)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);


      for (int i = 0; i < vqE.Length; i++)
      {
        string s = "" + vqE[i];
        sw.WriteLine(s);
      }


      sw.Close();
    }


  }
}
