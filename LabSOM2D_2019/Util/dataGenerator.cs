using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using SOM.Util;


namespace LabSOM2D.Util
{
  /// <summary>
  /// Por el momento solo genera puntos en 2 y 3 dimensiones
  /// </summary>
  public class dataGenerator
  {
    private int seed = 0;

    public int Seed
    {
      get
      {
        seed++;
        return seed;
      }

    }



    public dataGenerator()
    {
      seed = DateTime.Now.Year + DateTime.Now.Month + DateTime.Now.Day + DateTime.Now.Hour + DateTime.Now.Minute + DateTime.Now.Second + DateTime.Now.Millisecond;
    }

    public string[][] binaryData(int numVariables)
    {
      int rows = (int)Math.Pow(2, numVariables);
      string[][] result = new string[rows][];
      for (int i = 0; i < rows; i++)
      {
        result[i] = new string[numVariables];
        char[] binario = ToBinaryC(i);
        for (int j = 0; j < numVariables; j++)
        {
          result[i][j] = "0";
        }
        for (int j = 0; j < binario.Length; j++)
        {
          result[i][numVariables - 1 - j] = (binario[binario.Length - 1 - j]).ToString();
        }
      }
      return result;
    }

    public char[] ToBinaryC(int number)
    {
      string result = Convert.ToString(number, 2);
      char[] separado = result.ToCharArray();

      return separado;
    }

    public double[][] cacahute(int points)
    {
      Random r1 = new Random(Seed);
      double radio1 = 10 * r1.NextDouble();
      CVector centro1 = new CVector(0f, 0f, 0f);
      double[][] esfera1 = sphere(points, centro1, radio1);
      CVector centro2 = new CVector(7f, 0f, 0f);
      double[][] esfera2 = sphere(points, centro2, 0.7 * radio1);
      double[][] penut = new double[2 * points][];
      for (int i = 0; i < 2 * points; i++)
      {
        if (i < points)
        {
          penut[i] = esfera1[i];
        }
        else
        {
          penut[i] = esfera2[i - points];
        }
      }
      return penut;
    }
    /// <summary>
    /// Genra puntos aleatoriamente en un cuadro con una distrib´ción uniforme
    /// </summary>
    /// <param name="points">El numero de puntos a generar</param>
    /// <param name="scale">La escala</param>
    /// <param name="pointsDimension">Dimensiones de los puntos</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generaPuntosCuadro(int points, double scale, int pointsDimension)
    {
      double[][] result = new double[points][];
      Random r = new Random(Seed);
      for (int i = 0; i < points; i++)
      {
        if (pointsDimension == 3)
        {
          double[] temp = { r.NextDouble() * scale - (scale / 2), r.NextDouble() * scale - (scale / 2), r.NextDouble() * scale - (scale / 2) };
          result[i] = temp;
        }
        else
        {
          double[] temp = { r.NextDouble() * scale - (scale / 2), r.NextDouble() * scale - (scale / 2) };
          result[i] = temp;
        }
      }
      return result;
    }

    /// <summary>
    /// Genera un grid de puntos
    /// </summary>
    /// <param name="size">El tamaño del grid</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generateGridPoints(double size)
    {
      float halfsize = (float)(size / 2.0);
      int i = 0;
      double[][] result = new double[(int)(size * size)][];
      for (float x = -halfsize; x < halfsize; x += 1.0f)
      {
        for (float y = -halfsize; y < halfsize; y += 1.0f)
        {
          double[] temp = { x, y };
          result[i] = temp;
          i++;
        }
      }
      return result;
    }

    /// <summary>
    /// Genera un grid de puntos
    /// </summary>
    /// <param name="size">El tamaño del grid</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generate3DGridPoints(double size)
    {
      float halfsize = (float)(size / 2.0);

      double[][] result = new double[(int)(size * size * size)][];
      int i = 0;
      for (float x = -halfsize; x < halfsize; x += 1.0f)
      {
        for (float y = -halfsize; y < halfsize; y += 1.0f)
        {
          for (float z = -halfsize; z < halfsize; z += 1.0f)
          {
            double[] temp = { x, y, z };
            result[i] = temp;
            i++;
          }
        }
      }
      return result;
    }

    /// <summary>
    /// Genera clusters en 2D en posiciones aleatoreas y de tamaños aleatores.
    /// </summary>
    /// <param name="points">El numero de puntos por cluster</param>
    /// <param name="rmax">el radio máximo de los clusters</param>
    /// <param name="numClusters">el numero de clustrs</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generaClusters2D(int points, double rmax, int numClusters, double size)
    {
      int con = 0;
      double[][] result = new double[points * numClusters][];
      for (int i = 0; i < numClusters; i++)
      {
        Random r = new Random(Seed + i);

        double[] origen = { r.NextDouble() * size - (size / 2), r.NextDouble() * size - (size / 2) };

        double radio = r.NextDouble() * rmax;

        for (int j = 0; j < points; j++)
        {
          double[] temp = { r.NextDouble() * radio * 2 - (radio * 2 / 2), r.NextDouble() * radio * 2 - (radio * 2 / 2) };
          double d = Math.Sqrt(temp[0] * temp[0] + temp[1] * temp[1]);
          if (d <= radio)
          {
            temp[0] = temp[0] + origen[0];
            temp[1] = temp[1] + origen[1];

            result[con] = temp;
            con++;
          }
          else
          {
            j--;
          }
        }
      }
      return result;
    }


    /// <summary>
    /// Genera clusters en 3D en posiciones aleatoreas y de tamaños aleatores. Los puntos se generan en el interior de una esfera.
    /// </summary>
    /// <param name="points">El numero de puntos por cluster</param>
    /// <param name="rmax">el radio máximo de los clusters</param>
    /// <param name="numClusters">el numero de clustrs</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generaClusters3d(int points, double rmax, int numClusters, double size)
    {

      int con = 0;
      double[][] result = new double[points * numClusters][];

      for (int i = 0; i < numClusters; i++)
      {
        Random r = new Random(Seed + i);
        double[] origen = { r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10 };
        double radio = r.NextDouble() * rmax;


        for (int j = 0; j < points; j++)
        {
          double[] temp = { r.NextDouble() * radio * 2 - (radio * 2 / 2), r.NextDouble() * radio * 2 - (radio * 2 / 2), r.NextDouble() * radio * 2 - (radio * 2 / 2) };
          double d = Math.Sqrt(temp[0] * temp[0] + temp[1] * temp[1] + temp[2] * temp[2]);
          if (d <= radio)
          {
            temp[0] = temp[0] + origen[0];
            temp[1] = temp[1] + origen[1];
            temp[2] = temp[2] + origen[2];

            result[con] = temp;
            con++;
          }
          else
          {
            j--;
          }
        }
      }

      return result;
    }

    /// <summary>
    /// Genera clusters en 3D en posiciones aleatoreas y de tamaños aleatores. Los puntos se generan en el interior de una esfera.
    /// </summary>
    /// <param name="points">El numero de puntos por cluster</param>
    /// <param name="rmax">el radio máximo de los clusters</param>
    /// <param name="numClusters">el numero de clustrs</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generaClustersNd(int points, double rmax, int numClusters, double size, int dimension)
    {

      int con = 0;
      double[][] result = new double[points * numClusters][];

      for (int i = 0; i < numClusters; i++)
      {
        Random r = new Random(Seed + i);

        //Calcular el origen
        double[] origen = new double[dimension];

        for (int n = 0; n < dimension; n++)
        {
          origen[n] = r.NextDouble() * 20 - 10;
        }


        double radio = r.NextDouble() * rmax;


        for (int j = 0; j < points; j++)
        {
          //Generar el punto
          double[] temp = new double[dimension];
          for (int n = 0; n < dimension; n++)
          {
            temp[n] = r.NextDouble() * radio * 2 - (radio * 2 / 2);
          }

          double d = Math.Sqrt(temp[0] * temp[0] + temp[1] * temp[1] + temp[2] * temp[2]);

          //Verificar que el punto cayó dentro de la esfera.
          if (d <= radio)
          {
            for (int n = 0; n < dimension; n++)
            {
              temp[n] = temp[n] + origen[n];
            }
            result[con] = temp;
            con++;
          }
          else
          {
            j--;
          }
        }
      }

      return result;
    }



    /// <summary>
    /// Genera clusters en 3D en posiciones aleatoreas y de tamaños aleatores.
    /// </summary>
    /// <param name="points">El numero de puntos por cluster</param>
    /// <param name="rmax">el radio máximo de los clusters</param>
    /// <param name="numClusters">el numero de clustrs</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generaClusters3dSuperficieEsferas(int points, double rmax, int numClusters, double size)
    {
      ArrayList poin = new ArrayList();
      double[][] result = new double[points * numClusters][];

      for (int i = 0; i < numClusters; i++)
      {
        Random r = new Random(Seed + i);
        double[] origen = { r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10 };
        double radio = r.NextDouble() * rmax;

        poin = sphere(poin, points, new CVector(origen), radio);
      }

      poin.CopyTo(result);
      return result;
    }






    /// <summary>
    /// Genera puntos en 2D en un circulo
    /// </summary>
    /// <param name="points">El numero de puntos</param>
    /// <param name="radio">El radio del circulo</param>
    /// <param name="origen">El origen del circulo</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generatePointsCircle(int points, double radio, double[] origen)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      for (int i = 0; i < points; i++)
      {

        double[] temp = { r.NextDouble() * radio * 2 - (radio * 2 / 2), r.NextDouble() * radio * 2 - (radio * 2 / 2) };
        double d = Math.Sqrt(temp[0] * temp[0] + temp[1] * temp[1]);
        if (d <= radio)
        {
          temp[0] = temp[0] + origen[0];
          temp[1] = temp[1] + origen[1];

          result[i] = temp;
        }
      }
      return result;
    }

    /// <summary>
    /// Genera puntos en 3D en un circulo
    /// </summary>
    /// <param name="points">El numero de puntos</param>
    /// <param name="radio">El radio del circulo</param>
    /// <param name="origen">El origen del circulo</param>
    /// <returns>El arreglo de puntos</returns>
    public double[][] generatePointsCircle3d(int points, double radio, double[] origen)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      for (int i = 0; i < points; i++)
      {
        double[] temp = { r.NextDouble() * radio * 2 - (radio * 2 / 2), r.NextDouble() * radio * 2 - (radio * 2 / 2), r.NextDouble() * radio * 2 - (radio * 2 / 2) };
        double d = Math.Sqrt(temp[0] * temp[0] + temp[1] * temp[1] + temp[2] * temp[2]);
        if (d <= radio)
        {
          temp[0] = temp[0] + origen[0];
          temp[1] = temp[1] + origen[1];
          temp[2] = temp[2] + origen[2];

          result[i] = temp;
        }
        else
        {
          i--;
        }
      }
      return result;
    }




    /// <summary>
    /// Genera un conjunto de puntos en una region toroidal en el espacio mediante la siguiente paremetrizacion
    /// x(u,v)=(a + b*cos(v))*cos(u)
    /// y(u,v)=(a + b*cos(v))*sin(u)
    /// z(u,,v)=b*sin(v)
    /// </summary>
    /// <param name="points">El numero de puntos</param>
    /// <param name="a">El parametro a</param>
    /// <param name="b">El parametro b</param>   
    public double[][] toroidalPoints3d(double a, double b, int points)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      int con = 0;

      /*x(u,v)=(a + b*cos(v))*cos(u)
        y(u,v)=(a + b*cos(v))*sin(u)
        z(u,,v)=b*sin(v) */

      while (con < points)
      {
        //generar u y v
        double[] temp = { r.NextDouble() * 2 * Math.PI, r.NextDouble() * 2 * Math.PI };
        double u = temp[0];
        double v = temp[1];
        double x = (a + b * Math.Cos(v)) * Math.Cos(u);
        double y = (a + b * Math.Cos(v)) * Math.Sin(u);
        double z = b * Math.Sin(v);
        double[] t = { x, y, z };
        result[con] = t;
        con++;
      }
      return result;
    }


    public double[][] generaClusterToroidalPoints3d(double a, double b, int points, int numClusters, double size)
    {
      ArrayList poin = new ArrayList();
      double[][] result = new double[points * numClusters][];

      for (int i = 0; i < numClusters; i++)
      {
        Random r = new Random(Seed + i);
        double[] origen = { r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10 };

        poin = toroidalPoints3d(poin, new CVector(origen), a, b, points);
      }

      poin.CopyTo(result);
      return result;
    }

    public double[][] generaClusterTorusSphereFixed3d(int ClustersTourus, int ClustersSpheres, int pointsPerFigure, double a, double b, double maxRadio, double size)
    {
      ArrayList poin = new ArrayList();
      double[][] result = new double[pointsPerFigure * ClustersTourus + pointsPerFigure * ClustersSpheres][];

      for (int i = 0; i < ClustersTourus; i++)
      {
        Random r = new Random(Seed + i);
        double[] origen = { r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10 };

        poin = toroidalPoints3d(poin, new CVector(origen), a, b, pointsPerFigure);
      }

      for (int i = 0; i < ClustersSpheres; i++)
      {
        Random r = new Random(Seed + i);

        double[] origen = { r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10, r.NextDouble() * 20 - 10 };
        double radio = r.NextDouble() * maxRadio;

        poin = sphere(poin, pointsPerFigure, new CVector(origen), radio);
      }

      poin.CopyTo(result);
      return result;
    }


    /// <summary>
    /// Genera un conjunto de puntos en una region toroidal en el espacio mediante la siguiente paremetrizacion
    /// x(u,v)=(a + b*cos(v))*cos(u)
    /// y(u,v)=(a + b*cos(v))*sin(u)
    /// z(u,,v)=b*sin(v)
    /// </summary>
    /// <param name="points">El numero de puntos</param>
    /// <param name="a">El parametro a</param>
    /// <param name="b">El parametro b</param>   
    public ArrayList toroidalPoints3d(ArrayList poin, CVector position, double a, double b, int points)
    {
      Random r = new Random(Seed);

      int con = 0;

      /*x(u,v)=(a + b*cos(v))*cos(u)
        y(u,v)=(a + b*cos(v))*sin(u)
        z(u,,v)=b*sin(v) */

      while (con < points)
      {
        //generar u y v
        double[] temp = { r.NextDouble() * 2 * Math.PI, r.NextDouble() * 2 * Math.PI };
        double u = temp[0];
        double v = temp[1];
        double x = (a + b * Math.Cos(v)) * Math.Cos(u);
        double y = (a + b * Math.Cos(v)) * Math.Sin(u);
        double z = b * Math.Sin(v);

        x += position.x;
        y += position.y;
        z += position.z;

        double[] t = { x, y, z };
        poin.Add(t);
        con++;
      }
      return poin;
    }

    /// <summary>
    /// Genera puntos en la superficie de dos toros entrelazados
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <param name="points"></param>
    /// <returns></returns>
    public double[][] toroidalPoints3d2(double a, double b, int points)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points * 2][];
      int con = 0;

      /*x(u,v)=(a + b*cos(v))*cos(u)
        y(u,v)=(a + b*cos(v))*sin(u)
        z(u,,v)=b*sin(v) */

      while (con < (points * 2))
      {
        //generar u y v
        double[] temp = { r.NextDouble() * 2 * Math.PI, r.NextDouble() * 2 * Math.PI };
        double[] temp2 = { r.NextDouble() * 2 * Math.PI, r.NextDouble() * 2 * Math.PI };

        double u = temp[0];
        double v = temp[1];
        double u2 = temp2[0];
        double v2 = temp2[1];

        double x = (a + b * Math.Cos(v)) * Math.Cos(u);
        double y = (a + b * Math.Cos(v)) * Math.Sin(u);
        double z = b * Math.Sin(v);

        double x2 = (a + b * Math.Cos(v2)) * Math.Cos(u2) - a;// (a - b/2);				
        double y2 = b * Math.Sin(v2);
        double z2 = (a + b * Math.Cos(v2)) * Math.Sin(u2);


        double[] t = { x, y, z };
        double[] t2 = { x2, y2, z2 };
        result[con] = t;
        con++;
        result[con] = t2;
        con++;
      }
      return result;
    }

    /// <summary>
    /// Genera puntos en una dona
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <param name="points"></param>
    /// <returns></returns>
    public double[][] toroidalPoints2d(double a, double b, int points)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      int con = 0;

      /*x(u,v)=(a + b*cos(v))*cos(u)
        y(u,v)=(a + b*cos(v))*sin(u)
        z(u,,v)=b*sin(v) */

      while (con < points)
      {
        //generar u y v
        double[] temp = { r.NextDouble() * 2 * Math.PI, r.NextDouble() * 2 * Math.PI };
        double u = temp[0];
        double v = temp[1];
        double x = (a + b * Math.Cos(v)) * Math.Cos(u);
        double y = (a + b * Math.Cos(v)) * Math.Sin(u);
        //double z=b*Math.Sin(v);
        double[] t = { x, y };
        result[con] = t;
        con++;
      }
      return result;
    }

    public ArrayList toroidalPoints2d(ArrayList poin, double a, double b, int points)
    {
      Random r = new Random(Seed);

      int con = 0;

      /*x(u,v)=(a + b*cos(v))*cos(u)
        y(u,v)=(a + b*cos(v))*sin(u)
        z(u,,v)=b*sin(v) */

      while (con < points)
      {
        //generar u y v
        double[] temp = { r.NextDouble() * 2 * Math.PI, r.NextDouble() * 2 * Math.PI };
        double u = temp[0];
        double v = temp[1];
        double x = (a + b * Math.Cos(v)) * Math.Cos(u);
        double y = (a + b * Math.Cos(v)) * Math.Sin(u);
        //double z=b*Math.Sin(v);
        double[] t = { x, y };
        poin.Add(t);
        con++;
      }
      return poin;
    }
    /*
    private void moebius(double a, double b, bool TresD)
    {
      if (ne == 3)
      {
        moebius(a, b, points);
      }
    }*/

    /// <summary>
    /// Genera un conjunto de puntos en la superficie de una banda de moebius usando la siguiente parametrizacion
    ///  x(s,t)=(b + s*cos(t/2))cos t
    /// y(s,t)=(b + s*cos(t/2))sen t
    /// z(s,t)=s*sin(t/2)    
    /// </summary>
    /// <param name="a"></param>
    /// <param name="b"></param>
    /// <param name="points"></param>
    public double[][] moebius(double a, double b, int points)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      int con = 0;

      /*  x(s,t)=(b + s*cos(t/2))cos t
        y(s,t)=(b + s*cos(t/2))sen t
        z(s,t)=s*sin(t/2) 
       */

      while (con < points)
      {
        //generar u y v
        double[] temp = { r.NextDouble() * a * 2 - a, r.NextDouble() * 2 * Math.PI };
        double s = temp[0];
        double T = temp[1];
        double x = (b + s * Math.Cos(T / 2)) * Math.Cos(T);
        double y = (b + s * Math.Cos(T / 2)) * Math.Sin(T);
        double z = s * Math.Sin(T / 2);
        double[] t = { x, y, z };
        result[con] = t;
        con++;
      }
      return result;
    }



    /// <summary>
    /// Genera puntos en una superficie senoidal
    /// </summary>
    /// <param name="points"></param>
    /// <returns></returns>
    public double[][] Sin3d(int points)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      int con = 0;

      while (con < points)
      {
        //generar u y v
        //double[] temp={r.NextDouble()*6*Math.PI-3*Math.PI,0,r.NextDouble()*6*Math.PI-3*Math.PI};
        double[] temp = { r.NextDouble() * 6 * Math.PI - 3 * Math.PI, r.NextDouble() * 6 * Math.PI - 3 * Math.PI, 0 };
        //temp[1]=Math.Sin(Math.PI*temp[0]) + Math.Sin(Math.PI*temp[2]);
        temp[2] = Math.Sin(temp[0]) + Math.Sin(temp[1]);
        result[con] = temp;
        con++;
      }
      return result;
    }


    /// <summary>
    /// Genera puntos en la superficie de una esfera
    /// </summary>
    /// <param name="position">Posicion de la esfera</param>
    /// <param name="radio">Radio de la esfera</param>
    public double[][] sphere(double radio, int points)
    {
      Random r = new Random(Seed);
      double[][] result = new double[points][];
      int con = 0;

      while (con < points)
      {
        //generar teta
        double teta = r.NextDouble() * 2 * Math.PI - Math.PI;
        double phi = r.NextDouble() * 2 * Math.PI - (Math.PI);

        double x = radio * Math.Cos(teta) * Math.Sin(phi);
        double y = radio * Math.Sin(teta) * Math.Sin(phi);
        double z = radio * Math.Cos(phi);

        double[] temp = { x, y, z };

        result[con] = temp;
        con++;
      }
      return result;
    }

    /// <summary>
    /// Genera puntos sobre la superficie de una esfera
    /// </summary>
    /// <param name="points"></param>
    /// <param name="position"></param>
    /// <param name="radio"></param>
    /// <returns></returns>
    public double[][] sphere(int points, CVector position, double radio)
    {
      Random r = new Random(Seed);
      int con = 0;
      double[][] result = new double[points][];
      while (con < points)
      {
        //generar teta
        double teta = r.NextDouble() * 2 * Math.PI - Math.PI;
        double phi = r.NextDouble() * 2 * Math.PI - (Math.PI);

        double x = radio * Math.Cos(teta) * Math.Sin(phi);
        double y = radio * Math.Sin(teta) * Math.Sin(phi);
        double z = radio * Math.Cos(phi);

        x += position.x;
        y += position.y;
        z += position.z;

        double[] temp = { x, y, z };
        result[con] = temp;
        con++;
      }
      return result;
    }

    /// <summary>
    /// Genera puntos sobre la superficie de una esfera
    /// </summary>
    /// <param name="points"></param>
    /// <param name="position"></param>
    /// <param name="radio"></param>
    /// <returns></returns>
    private ArrayList sphere(ArrayList puntos, int points, CVector position, double radio)
    {
      Random r = new Random(Seed);
      int con = 0;
      double[][] result = new double[points][];
      while (con < points)
      {
        //generar teta
        double teta = r.NextDouble() * 2 * Math.PI - Math.PI;
        double phi = r.NextDouble() * 2 * Math.PI - (Math.PI);

        double x = radio * Math.Cos(teta) * Math.Sin(phi);
        double y = radio * Math.Sin(teta) * Math.Sin(phi);
        double z = radio * Math.Cos(phi);

        x += position.x;
        y += position.y;
        z += position.z;

        double[] temp = { x, y, z };
        puntos.Add(temp);
        con++;
      }
      return puntos;
    }


    public double[][] createPiramide(int pointsBySphere, int height, int length, int wide, bool revolver)
    {
      ArrayList poin = new ArrayList(Seed);
      //height=10
      //length=4
      //wide=4

      for (int j = 0; j < height; j++)
      {
        for (int i = -length + j; i <= length - j; i += 1)
        {
          for (int k = -wide + j; k <= wide - j; k += 1)
          {
            poin = sphere(poin, pointsBySphere, new CVector(i, j, k), 0.2f);
          }
        }
      }

      if (revolver)
        return revuelve(poin);
      else
      {
        double[][] result = new double[poin.Count][];
        poin.CopyTo(result);
        return result;
      }


    }

    /// <summary>
    /// Pasa los puntos al arreglo para ser presentado a la red neuronal, pero los revuelve.
    /// La manera que opera es la siguiente: Se genera un numero entero
    /// aleatorio que es menor o igual a la longitud del arraylist, para meter el elemento que esta en 
    /// esa pocision al arreglo X. Se elimina ese elemento del arraylis. Esto se repite hasta que ya no hay
    ///  elementos en el arraylist
    /// </summary>
    /// <param name="p"></param>
    private double[][] revuelve(ArrayList p)
    {
      double[][] result = new double[p.Count][];
      Random r = new Random(Seed);
      int con = 0;
      while (p.Count > 0)
      {
        int i = r.Next(p.Count);
        result[con] = (double[])p[i];
        p.RemoveAt(i);
        con++;
      }
      return result;
    }


    public double[][] revuelve(double[][] X)
    {
      ArrayList points = new ArrayList();
      for (int i = 0; i < X.Length; i++)
        points.Add(X[i]);
      return revuelve(points);
    }


    public double[][] revuelve(double[][] X, string[] labels)
    {
      ArrayList points = new ArrayList();
      for (int i = 0; i < X.Length; i++)
        points.Add(X[i]);
      return revuelve(points, labels);
    }

    public string[] newLabels;
    private double[][] revuelve(ArrayList p, string[] labels)
    {
      double[][] result = new double[p.Count][];
      newLabels = new string[p.Count];
      Random r = new Random(Seed);
      int con = 0;
      while (p.Count > 0)
      {
        int i = r.Next(p.Count);
        result[con] = (double[])p[i];
        newLabels[con] = labels[i];
        p.RemoveAt(i);
        con++;
      }
      return result;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="points"></param>
    /// <param name="revolver"></param>
    /// <param name="capas"></param>
    /// <param name="factorRadio">El factor para calcular el radio de las esferas subsecuentes</param>
    /// <returns></returns>
    public double[][] createCebolla(int points, bool revolver, int capas, int factorRadio)
    {
      ArrayList poin = new ArrayList(Seed);

      for (int j = 1; j <= capas; j++)
      {
        poin = sphere(poin, points, new CVector(), ((float)j * factorRadio));
      }

      if (revolver)
        return revuelve(poin);
      else
      {
        double[][] result = new double[poin.Count][];
        poin.CopyTo(result);
        return result;
      }

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="points"></param>
    /// <param name="revolver"></param>
    /// <param name="capas"></param>
    /// <param name="factorRadio">El factor para calcular el radio de las esferas subsecuentes</param>
    /// <returns></returns>
    public double[][] createCebolla(int points, bool revolver, int capas, int r1, int r2)
    {
      ArrayList poin = new ArrayList();

      poin = sphere(poin, points, new CVector(), 1 * r1);
      poin = sphere(poin, points, new CVector(), 2 * r2);

      if (revolver)
        return revuelve(poin);
      else
      {
        double[][] result = new double[poin.Count][];
        poin.CopyTo(result);
        return result;
      }

    }

    public double[][] umbilic3d(int points)
    {
      Random r = new Random(Seed);

      double[][] result = new double[points][];
      int con = 0;
      /*
       * Parametrizacion
            z=sin(u)*(7 + cos((1/3)*u - 2*v)) + 2*cos((1/3)*u + v))
            y=cos(u)*(7 + cos((1/3)*u - 2*v)) + 2*cos((1/3)*u + v))
            x=sin((1/3)*u - 2*v)) + 2*sin((1/3)*u + v)
        */
      while (con < points)
      {
        //generar u y v				
        double u = r.NextDouble() * 2 * Math.PI - Math.PI;
        double v = r.NextDouble() * 2 * Math.PI - Math.PI;

        double z = Math.Sin(u) * (7 + Math.Cos(u / 3 - 2 * v) + 2 * Math.Cos(u / 3 + v));
        double y = Math.Cos(u) * (7 + Math.Cos(u / 3 - 2 * v) + 2 * Math.Cos(u / 3 + v));
        double x = Math.Sin(u / 3 - 2 * v) + 2 * Math.Sin(u / 3 + v);

        double[] temp = { x, y, z };

        result[con] = temp;
        con++;
      }
      return result;
    }


    public double[][] botleKlain(int points)
    {
      Random ra = new Random(Seed);
      double[][] result = new double[points][];
      int con = 0;

      /*
        r = 4(1 - Cos(u) / 2)
        x = 6 Cos(u)(1 + Sin(u)) + r Cos(u)Cos(v)     si 0<= u <Pi
        x = 6 Cos(u)(1 + Sin(u)) + r Cos(v + Pi)      si Pi< u <=2 Pi
        y = 16 Sin(u) + r Sin(u) Cos(v)               si 0< u <= Pi
        y = 16 Sin(u)                                 si Pi< u <=2 Pi
        z = r  Sin(v)

       */

      while (con < points)
      {
        //generar u y v
        double[] temp = { ra.NextDouble() * 2 * Math.PI, ra.NextDouble() * 2 * Math.PI };
        double u = temp[0];
        double v = temp[1];
        double r = 4 * (1 - (Math.Cos(u) / 2));
        double x;
        double y;

        if (u < Math.PI)
        {
          x = 6 * Math.Cos(u) * (1 + Math.Sin(u) + r * Math.Cos(u) * Math.Cos(v));
        }
        else
        {
          x = 6 * Math.Cos(u) * (1 + Math.Sin(u) + r * Math.Cos(v + Math.PI));
        }

        if (u > Math.PI)
          y = 16 * Math.Sin(u);
        else
          y = 16 * Math.Sin(u) + r * Math.Sin(u) * Math.Cos(v);

        double z = r * Math.Sin(v);

        x = x / 4.0;
        y = y / 4.0;
        z = z / 4.0;

        double[] t = { x, y, z };
        result[con] = t;
        con++;
      }
      return result;
    }




  }

}

