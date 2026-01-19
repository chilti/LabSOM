using System;
using System.Diagnostics;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET
{
  /// <summary>
  /// Represents a SOM.
  /// </summary>
  [Serializable]
  public class Net
  {
    private double Nc = 1;
    /// <summary>
    /// minimo promedio UMatrix
    /// </summary>
    public double minUM;
    /// <summary>
    /// maximo promedio umatrix
    /// </summary>
    public double maxUM;
    /// <summary>
    ///  promedio umatrix
    /// </summary>
    public double meanUM;

    public double minComp;
    public double maxComp;

    public double maxQE;
    /// <summary>
    /// arreglo de neuronas
    /// </summary>
    public int maxFrec;
    /// <summary>
    /// Conjunto de neuronas asociadas a la red neuronal
    /// </summary>
    public Neuron[][] neurons { get; set; } = null;
    public bool randomVector = false;
    public double[][] X = null;
    public string dataStruncture = "none";
    /// <summary>
    /// numero de neuronas de entrada
    /// </summary>
    public int ne;
    public int ns;


    public int width { get; set; }

    public int height { get; set; }

    /// <summary>
    /// Numero de veces que se han presentado los ejemplos
    /// </summary>
    public long iterAllSamples;
    /// <summary>
    /// Total de iteraciones a realizar
    /// </summary>
    public long iter;
    /// <summary>
    /// Determina la manera qe decae Sigma
    /// cero para que decaiga de una manera continua
    /// uno para que permanesca constante un tiempo y despues decaiga de manera continua
    /// </summary>
    public int sigmaMo = 0;
    /// <summary>
    /// Si se trata de datos de descritores o de puntos
    /// </summary>
    private readonly bool Data = false;

    public string[] ComponentNames = null;

    /// <summary>
    /// 
    /// </summary>
    public int iterOneSample = 0;

    public SOMParameters somParameters = new SOMParameters();

    public bool indicator = false;

    #region Constructores

    public Net()
    {

    }

    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de neuronas de entrada</param>
    /// <param name="numNS">Numero de neuronas de salida</param>    
    /// <param name="maxComponentData">rango maximo de las componentes de los datos</param>
    public Net(int numNE, int height_, int width_, double[] maxComponentData)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;

      width = width_;
      height = height_;
      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(numNE, i, j, maxComponentData, height, width);
          neurons[i][j].nameUint = i * width_ + j;
        }
      }
    }


    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de neuronas de entrada</param>
    /// <param name="numNS">Numero de neuronas de salida</param>
    /// <param name="random">Si se generan o no aleatoriamente los pesos de las neuronas</param>
    /// <param name="size">rango maximo de inicializacion de los pesos</param>
    public Net(int numNE, int height_, int width_, bool random, double size)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;

      width = width_;
      height = height_;
      randomVector = random;
      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(numNE, i, j, random, size);
          neurons[i][j].nameUint = i * width + j;
        }
      }
    }


    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de neuronas de entrada</param>
    /// <param name="numNS">Numero de neuronas de salida</param>
    /// <param name="random">Si se generan o no aleatoriamente los pesos de las neuronas</param>
    /// <param name="size">rango maximo de inicializacion de los pesos</param>
    /// <param name="somPara"></param>
    public Net(int numNE, int height_, int width_, bool random, double size, SOMParameters somPara)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;

      width = width_;
      height = height_;
      somParameters = somPara;
      randomVector = random;
      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(numNE, i, j, random, size);
          neurons[i][j].nameUint = i * width + j;
        }
      }
    }

    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de neuronas de entrada</param>
    /// <param name="numNS">Numero de neuronas de salida</param>
    /// <param name="random">Si se generan o no aleatoriamente los pesos de las neuronas</param>
    public Net(int numNE, int height_, int width_, bool random)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;

      width = width_;
      height = height_;
      randomVector = random;
      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(numNE, i, j, random);
          neurons[i][j].nameUint = i * width_ + j;
        }
      }
    }

    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de neuronas de entrada</param>
    /// <param name="numNS">Numero de neuronas de salida</param>
    /// <param name="weigths"Pesos iniciales</param>
    public Net(int numNE, int height_, int width_, double[][][] weigths)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;

      width = width_;
      height = height_;

      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(weigths[i][j], i, j);
          neurons[i][j].nameUint = i * width_ + j;
        }
      }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Net"/> class.
    /// </summary>
    /// <param name="numNE">The num NE.</param>
    /// <param name="numNS">The num NS.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    /// <param name="somPara">The som para.</param>
    public Net(int numNE, int height_, int width_, bool random, SOMParameters somPara)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;
      somParameters = somPara;

      width = width_;
      height = height_;
      randomVector = random;
      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(numNE, i, j, random);
          neurons[i][j].nameUint = i * width + j;
        }
      }
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Net"/> class.
    /// </summary>
    /// <param name="numNE">Numero de neuronas de entrada</param>
    /// <param name="numNS">Numero de neuronas de salida</param>
    /// <param name="random">Si se generan o no aleatoriamente los pesos de las neuronas</param>
    /// <param name="data">si se trata o no de datos y no de puntos</param>
    public Net(int numNE, int height_, int width_, bool random, bool data)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;

      width = width_;
      height = height_;
      Data = data;
      randomVector = random;
      neurons = new Neuron[height][];
      //inicializa cada neurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new Neuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new Neuron(numNE, i, j, random, data);
          neurons[i][j].nameUint = i * width + j;
        }
      }
    }

    #endregion


      /// <summary>
      /// Actualiza los pesos de acuerdo a la neurona ganadora dada
      /// </summary>
      /// <param name="win">Neurona ganadora</param>
      /// <param name="x">El dato</param>
      /// <param name="t">El tiempo actual</param>
      public void actualizaW(Neuron win, double[] x, int t)
    {
      double alfa = somParameters.getLearningF(t);
      double sigma = somParameters.getSigma(t, (height + width) / 2);
      double sigmaCuadrada = Math.Pow(sigma, 2.0);

      Parallel.For(0, height, i =>
      {
        for (int j = 0; j < width; j++)
        {
                //Gaussiana
                if (win != null && neurons[i][j] != null)
          {
            double dif = getDiference(win, neurons[i][j]);
            Nc = Math.Exp(-(dif) / (2 * sigmaCuadrada));
            double h = alfa * Nc;

            if (Data)
              neurons[i][j].actualizaW(x, h, win, t, 0);
            else
            {
                    //neurons[i][j].actualizaW(x,h,win,t);
                    neurons[i][j].actualizaWYo2(x, h, win, t);
            }
          }
          else
            Debug.WriteLine("" + win + " \n " + neurons[i][j]);
        }
      });
    }

    /// <summary>
    /// Actualiza losn pesos de las neuronas de acuerdo a la funcion seleccionada
    /// </summary>
    /// <param name="win">Neurona ganadora</param>
    /// <param name="x">Ejemplo</param>
    /// <param name="t">tiempo actual</param>
    public void actualizaW2(Neuron win, double[] x, int t)
    {
      double alfa = somParameters.getLearningF(t);
      double sigma = somParameters.getSigma(t, (height + width) / 2);
      double sigmaCuadrada = Math.Pow(sigma, 2.0);

      Parallel.For(0, height, i =>
      {
        for (int j = 0; j < width; j++)
        {
                //Gaussiana
                if (win != null && neurons[i][j] != null)
          {
            double dif = getDiference(win, neurons[i][j]);
            Nc = Math.Exp(-(dif) / (2 * sigmaCuadrada));

            double h = alfa * Nc;

            switch (somParameters.selectedFunction)
            {
              case 0:
                neurons[i][j].actualizaWCohonen(x, h, win);
                break;
              case 1:
                neurons[i][j].actualizaWYo1(x, h, win);
                break;
              case 2:
                neurons[i][j].actualizaW(x, h, win, t);
                break;
              case 3:
                neurons[i][j].actualizaWYo2(x, h, win, t);
                break;
              case 4:
                neurons[i][j].actualizaWViSOM(x, h, win, somParameters.getXi(t), getDiference(win, neurons[i][j]), somParameters.lamda);
                break;
            }
          }
          else
            Debug.WriteLine("" + win + " \n " + neurons[i][j]);
        }
      });
    }

    /// <summary>
    /// Calcula la distanci entre las dos neuronas, tomando sus vectores de localiz
    /// acione en el grid
    /// </summary>
    /// <param name="win"></param>
    /// <param name="other"></param>
    /// <returns>La distancia entre klas dos neuronas</returns>
    private static double getDiference(Neuron win, Neuron other)
    {
      //||win-other||2  ||ri - rc||2
      //return (Math.Sqrt(win.w[0]-other.w[0])+ Math.Sqrt(win.w[1]-other.w[1]));
      //return (Math.Pow((win.ia-other.ia),2)+ Math.Pow((win.ja-other.ja),2));

      //No se le saca la raiz cuadrada porqe en el calculo de lo gausina no se eleva al cuadrado
      double dif = ((win.graphicalPos - other.graphicalPos)).magnitude2();

      return dif;
    }





    /// <summary>
    /// Calcula las activaciones de todas las neuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La neurona ganadora</returns>
    public Neuron getWinner(double[] x)
    {
      double temp = neurons[0][0].getActiva(x);
      Neuron win = neurons[0][0];
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          if (neurons[i][j].getActiva(x) < temp)
          {
            win = neurons[i][j];
            temp = neurons[i][j].activacion;
          }
        }
      }
      return win;
    }

    /// <summary>
    /// Calcula las activaciones de todas las neuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La neurona ganadora</returns>
    public Neuron getWinner(double[] x, DistanciaMD dista)
    {
      double temp = neurons[0][0].getActiva(x, dista);
      Neuron win = neurons[0][0];


      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          if (neurons[i][j].getActiva(x, dista) < temp)
          {
            win = neurons[i][j];
            temp = neurons[i][j].activacion;
          }
        }
      }
      return win;
    }


    /// <summary>
    /// Calcula las activaciones de todas las neuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La neurona ganadora</returns>
    public Neuron getWinner(double[] x, DistanciaMD dista, ArrayList components)
    {
      passToAllNeurons(x, components);

      double temp = neurons[0][0].activacion;
      Neuron win = neurons[0][0];

      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          if (neurons[i][j].activacion < temp)
          {
            win = neurons[i][j];
            temp = neurons[i][j].activacion;
          }
        }
      }

      //double temp = neurons[0][0].getActiva(x, dista, components);
      //Neuron win = neurons[0][0];
      //for (int i = 0; i < height; i++)
      //{
      //  for (int j = 0; j < width; j++)
      //  {
      //    if (neurons[i][j].getActiva(x, dista, components) < temp)
      //    {
      //      win = neurons[i][j];
      //      temp = neurons[i][j].activacion;
      //    }
      //  }
      //}
      return win;
    }

    /// <summary>
    /// Calculate the neuron's activation given the datum
    /// </summary>
    /// <param name="x">The datum</param>
    /// <returns></returns>
    public void passToAllNeurons(double[] x, ArrayList components)
    {
      Parallel.For(0, height, i =>
      {
        Parallel.For(0, width, j =>
        {
          neurons[i][j].getActiva(x, somParameters.distance, components);
        });

      });
    }



    private Neuron[] componentNamesWinners = null;

    private void locateNeuronscomponentNamesWinners()
    {
      //Buscar las neuronas con los valores máximos en cada componente
      componentNamesWinners = new Neuron[ComponentNames.Length];
      Parallel.For(0, ComponentNames.Length, c =>
      {
        double tempMaxCompValue = double.MinValue;
        Neuron Temp = null;
        for (int i = 0; i < neurons.Length; i++)
        {
          for (int j = 0; j < neurons[i].Length; j++)
          {
            if (neurons[i][j].w[c] > tempMaxCompValue)
            {
              tempMaxCompValue = neurons[i][j].w[c];
              Temp = neurons[i][j];
            }
          }
        }
        componentNamesWinners[c] = Temp;
      });
    }




    #region Calculo de los promedios para la umatrix y la frecuencia
    /// <summary>
    /// Calcula los promedios de distancia entre los vectores de re-
    /// ferencia de la meurona con los de sus vecinas en un radio de uno
    /// </summary>
    public void calculateProm()
    {
      double min = neurons[0][0].promUM = getPromU(0, 0);
      double max = min;
      int maxFr = 0;
      for (int i = 0; i < neurons.Length; i++)
      {
        for (int j = 0; j < neurons[i].Length; j++)
        {
          double promA = getPromU(i, j);
          neurons[i][j].promUM = promA;
          if (promA < min)
            min = promA;
          if (promA > max)
            max = promA;
          if (maxFr < neurons[i][j].voronoiVectors.Count)
            maxFr = neurons[i][j].voronoiVectors.Count;
        }
      }
      minUM = min;
      maxUM = max;
      maxFrec = maxFr;
    }

    /// <summary>
    /// Funcion auxiliar paralos promedios de las distancias
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    /// <returns></returns>
    public double getPromU(int i, int j)
    {
      double prom = 0;
      double con = 0;
      if ((j - 1) > (-1))
      {
        prom += neurons[i][j].getDistancia(neurons[i][j - 1]);
        con++;
        if ((i - 1) > (-1))
        {
          prom += neurons[i][j].getDistancia(neurons[i - 1][j - 1]);
          prom += neurons[i][j].getDistancia(neurons[i - 1][j]);
          con += 2;
        }
        if ((i + 1) < neurons.Length)
        {
          prom += neurons[i][j].getDistancia(neurons[i + 1][j - 1]);
          prom += neurons[i][j].getDistancia(neurons[i + 1][j]);
          con += 2;
        }
      }
      if (j + 1 < neurons[0].Length)
      {
        prom += neurons[i][j].getDistancia(neurons[i][j + 1]);
        con++;
        if ((i - 1) > (-1))
        {
          prom += neurons[i][j].getDistancia(neurons[i - 1][j + 1]);
          con++;
        }
        if ((i + 1) < neurons.Length)
        {
          prom += neurons[i][j].getDistancia(neurons[i + 1][j + 1]);
          con++;
        }
      }
      return prom / con;
    }

    ///// <summary>
    ///// Calcula el numero de ejemplos que corresponden a una neurona
    ///// </summary>
    //public void reCalculateVoronios()
    //{
    //    for (int i = 0; i < X.Length; i++)
    //    {
    //        Neuron n = getWinner(X[i]);
    //        n.voronoiVectors.Add(i);
    //    }
    //}

    /// <summary>
    /// obtiene el valor de activacion mas alejado de la neurona dada
    /// </summary>
    /// <param name="win"></param>
    /// <returns></returns>
    public double getMasAlejado(Neuron win)
    {
      double mayor = 0;
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          double temp = neurons[i][j].activacion - win.activacion;
          if (temp > mayor)
            mayor = temp;
        }
      }
      return mayor;
    }


    #endregion

    /// <summary>
    /// Reset the voronois
    /// </summary>
    public void reSetVoronios()
    {
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          neurons[i][j].reSetVoronio();
        }
      }
    }

    /// <summary>
    /// Reset maped labes.
    /// </summary>
    public void reSetMapedLabes()
    {
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          neurons[i][j].mapedLabels = new List<string>();
          neurons[i][j].vectorOfMappedLabels = new List<double[]>();
        }
      }
    }

    /// <summary>
    /// Reset maped labes.
    /// </summary>
    public void reSetNewMapedLabels()
    {
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          neurons[i][j].newMapedLabels = new List<string>();
          neurons[i][j].vectorOfNewMappedLabels = new List<double[]>();
        }
      }
    }

    /// <summary>
    /// Reset maped labes.
    /// </summary>
    public void reSetMapedIndicators()
    {
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          neurons[i][j].mapedIndicator = new System.Collections.ArrayList();
        }
      }
    }

    public void mapComponentNamesLanbels()
    {
      locateNeuronscomponentNamesWinners();
      reSetNewMapedLabels();

      if (componentNamesWinners != null)
      {
        for (int i = 0; i < componentNamesWinners.Length; i++)
        {
          componentNamesWinners[i].newMapedLabels.Add(ComponentNames[i]);
          componentNamesWinners[i].mapedLabels.Add(ComponentNames[i]);
          //NOTA 
        }
      }

    }
    public void mapLabelsByCanonical()
    {
      reSetNewMapedLabels();

      for (int i = 0; i < ComponentNames.Length; i++)
      {
        double[] tempV = canonico(ComponentNames.Length, i);

        Neuron win = getWinner(tempV, somParameters.Distance);
        win.newMapedLabels.Add(ComponentNames[i]);
        win.vectorOfNewMappedLabels.Add(tempV);
        //Add
        win.mapedLabels.Add(ComponentNames[i]);
        win.vectorOfMappedLabels.Add(tempV);
      }


    }


    private double[] canonico(int L, int c)
    {
      double[] result = new double[L];
      for (int i = 0; i < L; i++)
      {
        if (i == c)
          result[i] = 1;
        else
          result[i] = 0;
      }

      return result;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="labels"></param>
    /// <param name="labelsNames"></param>
    public void mapLabels(double[][] labelsVectors, string[] labelsNames)
    {
      reSetNewMapedLabels();

      // SUSTITUIDO POR EL PARALLEL FOR
      for (int i = 0; i < labelsNames.Length; i++)
      {
        Neuron win = getWinner(labelsVectors[i], somParameters.Distance);
        win.newMapedLabels.Add(labelsNames[i]);
        win.vectorOfNewMappedLabels.Add(labelsVectors[i]);
        //Add
        win.mapedLabels.Add(labelsNames[i]);
        win.vectorOfMappedLabels.Add(labelsVectors[i]);
      }


      //Parallel.For(0, labelsNames.Length, i =>
      //{
      //  Neuron win = getWinner(labelsVectors[i], somParameters.Distance);
      //  lock (win.voronoiVectors)
      //  {
      //    win.newMapedLabels.Add(labelsNames[i]);
      //    win.vectorOfNewMappedLabels.Add(labelsVectors[i]);
      //    //Add
      //    win.mapedLabels.Add(labelsNames[i]);
      //    win.vectorOfMappedLabels.Add(labelsVectors[i]);
      //  }
      //});

    }


    public void mapLabels_ranking(double[][] labelsVectors, string[] labelsNames)
    {
      reSetNewMapedLabels();


      // SUSTITUIDO POR EL PARALLEL FOR
      for (int i = 0; i < labelsNames.Length; i++)
      {
        Neuron win = getWinner(labelsVectors[i], Ranking.Instancia);
        win.newMapedLabels.Add(labelsNames[i]);
        win.vectorOfNewMappedLabels.Add(labelsVectors[i]);
        //Add
        win.mapedLabels.Add(labelsNames[i]);
        win.vectorOfMappedLabels.Add(labelsVectors[i]);
      }

      //Parallel.For(0, labelsNames.Length, i =>
      //{
      //  MineriaDatos.DistanciaMultidimensional.Distance distancia = somParameters.Distance.newInstance();
      //  Neuron win = getWinner(labelsVectors[i], distancia);
      //  lock (win.voronoiVectors)
      //  {
      //    win.newMapedLabels.Add(labelsNames[i]);
      //    win.vectorOfNewMappedLabels.Add(labelsVectors[i]);
      //    //Add
      //    win.mapedLabels.Add(labelsNames[i]);
      //    win.vectorOfMappedLabels.Add(labelsVectors[i]);
      //  }
      //});
    }





    /// <summary>
    /// 
    /// </summary>
    /// <param name="indicatorVectors"></param>
    /// <param name="indicator"></param>
    public void mapIndicators(double[][] indicatorVectors, double[] indicator)
    {
      for (int i = 0; i < indicator.Length; i++)
      {
        Neuron win = getWinner(indicatorVectors[i], somParameters.Distance);
        win.mapedIndicator.Add(indicator[i]);
      }
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="indicatorVectors"></param>
    /// <param name="indicator"></param>
    public void mapData(double[][] data, string[] labels)
    {
      reSetVoronios();
      for (int i = 0; i < data.Length; i++)
      {
        Neuron win = getWinner(data[i], somParameters.Distance);
        win.voronoiVectors.Add(data[i]);
        win.voronoiLabels.Add(labels[i]);
        win.voronoiActivations.Add(win.activacion);
      }
    }

  }


}
