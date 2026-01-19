using System;
using System.Collections;
using System.Linq;
using System.Text;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET.Mapas
{
  /// <summary>
  /// Esta clase calcula cuatro mapas: Umatrix, Frecuencia, Qerror y Colores
  /// </summary>
  [Serializable]
  public class Mapas
  {
    /// <summary>
    /// SOM
    /// </summary>
    public Net net = null;
    /// <summary>
    /// La metrica usada en el entrenamiento
    /// </summary>
    DistanciaMD distancia = null;
    /// <summary>
    /// valores para UMatrix
    /// </summary>
    double[][] valoresUMatrix = null;
    /// <summary>
    /// valores para Frecuencia normalizados con el mayor
    /// </summary>
    private double[][] valoresFrec = null;
    private double[][] valoresQerror = null;
    private double[][] valoresVoronoiIN = null;


    /// <summary>
    /// 
    /// </summary>
    public double[][] promedioSumaComponentes = null;
    public double minPromedioComp = double.MaxValue;
    public double maxPromedioComp = double.MinValue;

    private double[][] valoresIndicador = null;


    private static Mapas instancia = null;



    public Mapas(Net net_, DistanciaMD distancia_)
    {
      net = net_;
      distancia = distancia_;
      //distancia = Euclidiana.Instancia;
      calculateMaps();

    }

    public Mapas(Net net_)
    {
      net = net_;
      distancia = net.somParameters.Distance;
      //Forzar la distancia eucludiana BORRAR
      // distancia = Euclidiana.Instancia;
      calculateMaps();
    }

    public static Mapas Instance(Net net_, DistanciaMD distancia_)
    {
      if (instancia != null)
        return instancia;
      else
        return new Mapas(net_, distancia_);
    }

    #region Propiedades

    public double[][] ValoresIndicador
    {
      get { return valoresIndicador; }
      set { valoresIndicador = value; }
    }

    public double[][] ValoresUMatrix
    {
      get { return valoresUMatrix; }
    }

    /// <summary>
    /// valores para Frecuencia normalizados con el mayor
    /// </summary>
    public double[][] ValoresFrec
    {
      get { return valoresFrec; }
    }

    public double[][] ValoresQerror
    {
      get { return valoresQerror; }
    }

    public double[][] ValoresVoronoiIN
    {
      get { return valoresVoronoiIN; }
      set { valoresVoronoiIN = value; }
    }


    #endregion

    #region métodos públicos



    /// <summary>
    /// Calcula los promedios de distancia entre los vectores de re-
    /// ferencia de la meurona con los de sus vecinas en un radio de uno
    /// El metodo devuleve los valores UMatrix y ademas los establece en las varuables de la red
    /// net.neurons[i][j].promUM, net.minUM = min, net.maxUM = max      
    /// </summary>
    public void calculateMaps()
    {
      //variables asociadas a Umatrix
      valoresUMatrix = new double[net.neurons.Length][];
      double min = net.neurons[0][0].promUM = getDistanciaPromedioConVecinas(0, 0);
      double max = min;
      double mean = 0;

      promedioSumaComponentes = new double[net.neurons.Length][];

      //Variables asociadas a Frecuencia
      valoresFrec = new double[net.neurons.Length][];
      //Encuentra la frecuencia maxima. Tambien rellena el arreglo de etiquetas.
      findMaxFrec();

      //Qerror
      valoresQerror = new double[net.neurons.Length][];


      for (int i = 0; i < net.neurons.Length; i++)
      {
        valoresUMatrix[i] = new double[net.neurons[i].Length];
        valoresFrec[i] = new double[net.neurons[i].Length];
        valoresQerror[i] = new double[net.neurons[i].Length];


        promedioSumaComponentes[i] = new double[net.neurons[i].Length];

        for (int j = 0; j < net.neurons[i].Length; j++)
        {
          //Umatrix
          double promA = getDistanciaPromedioConVecinas(i, j);
          mean+= promA;
          net.neurons[i][j].promUM = promA;
          valoresUMatrix[i][j] = promA;
          if (promA < min)
            min = promA;
          if (promA > max)
            max = promA;

          //Frecuencia
          valoresFrec[i][j] = ((double)net.neurons[i][j].voronoiVectors.Count / (double)net.maxFrec);

          //Qerror
          valoresQerror[i][j] = (double)(net.neurons[i][j].qError) / (double)(net.maxQE);

          //Promedio de la suma de las componentes de los elementos de voronoi
          promedioSumaComponentes[i][j] = promedioSumaCompVoronoi(i, j);
        }
      }
      net.minUM = min;
      net.maxUM = max;
      net.meanUM = mean / (net.width * net.height);
    }

    #endregion

    #region métodos privados


    private double promedioSumaCompVoronoi(int i, int j)
    {
      double sumaPromedio = 0;
      try
      {

        if (net.neurons[i][j].voronoiVectors.Count > 0)
        {

          for (int k = 0; k < net.neurons[i][j].voronoiVectors.Count; k++)
          {
            double suma = 0;
            for (int m = 0; m < ((double[])net.neurons[i][j].voronoiVectors[k]).Length; m++)
            {
              suma += ((double[])net.neurons[i][j].voronoiVectors[k])[m];
            }
            sumaPromedio += suma;
          }

          sumaPromedio = sumaPromedio / net.neurons[i][j].voronoiVectors.Count;

          sumaPromedio = Math.Log(sumaPromedio);

          if (sumaPromedio < minPromedioComp)
            minPromedioComp = sumaPromedio;
          if (sumaPromedio > maxPromedioComp)
            maxPromedioComp = sumaPromedio;
        }
      }
      catch (Exception er) { }

      return sumaPromedio;
    }

    /// <summary>
    /// Calcula la distancia promedio de las neurona que esta en la i, j
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    /// <returns></returns>
    private double getDistanciaPromedioConVecinas(int i, int j)
    {
      /*          N5
                P5---P6
          *  N4/       \N6
          *   P4       P1
          *  N3\       /N1
          *     P3---P2
          *        N2
* */

      /*
       * El mapa corre de la izquierda superior izquierda. La "i" corre de zquierda a derecha y la "j" de arriba a bajo
       * */

      double distanciaPromedio = 0;
      double con = 0;
      if (i % 2 == 0)
      {//Par
        if (i - 1 >= 0)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i - 1][j].w);//N3
          con++;
          if (j - 1 >= 0)
          {
            distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i - 1][j - 1].w);//N4
            con++;
          }
        }
        if (i + 1 < net.height && j - 1 >= 0)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i + 1][j - 1].w);//N6
          con++;
        }
        if (j - 1 >= 0)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i][j - 1].w);//N5
          con++;
        }
        if (j + 1 < net.width)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i][j + 1].w);//N2
          con++;
        }
        if (i + 1 < net.height)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i + 1][j].w);//N1
          con++;
        }
      }
      else
      {//Impar
        if (j - 1 >= 0)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i][j - 1].w);//N5
          con++;
        }
        if (j + 1 < net.width)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i][j + 1].w);//N2
          con++;
        }
        if (i - 1 >= 0)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i - 1][j].w);//N4
          con++;
        }
        if (i + 1 < net.height)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i + 1][j].w);//N6
          con++;
          if (j + 1 < net.width && i + 1 < net.height)
          {
            distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i + 1][j + 1].w);//N1
            con++;
          }
        }
        if (i - 1 >= 0 && j + 1 < net.width)
        {
          distanciaPromedio += distancia.Calcula(net.neurons[i][j].w, net.neurons[i - 1][j + 1].w);//N3
          con++;
        }
      }
      distanciaPromedio = distanciaPromedio / con;
      return distanciaPromedio;
    }

    /// <summary>
    /// Recorre todas las neuronas para encontrar la frecuencia maxima. El tamaño del conjunto voronoi mayor. Tambien 
    /// rellena la matriz de etiquetas.
    /// </summary>
    private void findMaxFrec()
    {
      int maxFr = 0;
      valoresIndicador = new double[net.neurons.Length][];

      for (int i = 0; i < net.neurons.Length; i++)
      {
        valoresIndicador[i] = new double[net.neurons[i].Length];
        for (int j = 0; j < net.neurons[i].Length; j++)
        {
          if (maxFr < net.neurons[i][j].voronoiVectors.Count)
            maxFr = net.neurons[i][j].voronoiVectors.Count;
          //Guardar las etiquetas de la neurona i,j 

          if (net.indicator)
            averageIndicator(i, j);
        }
      }
      net.maxFrec = maxFr;
    }

    private void averageIndicator(int i, int j)
    {
      double average = 0;
      for (int k = 0; k < net.neurons[i][j].mapedIndicator.Count; k++)
      {
        average += (double)net.neurons[i][j].mapedIndicator[k];
      }
      if (net.neurons[i][j].mapedIndicator.Count != 0)
        valoresIndicador[i][j] = average / net.neurons[i][j].mapedIndicator.Count;
      else
        valoresIndicador[i][j] = average;
    }

    #endregion

  }
}
