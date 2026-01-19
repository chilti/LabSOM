using System;
using System.Data;

using SOM.Util;
using SOM.NET.Batch;
using System.Collections;
namespace SOM.NET.Batch
{
  /// <summary>
  /// The batch SOM
  /// </summary>
  [Serializable]
  public class BatchSOM : Net
  {

    public int t_step = 0;

    #region Constructores

    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de BatchNeuronas de entrada</param>
    /// <param name="numNS">Numero de BatchNeuronas de salida</param>
    /// <param name="random">Si se generan o no aleatoriamente los pesos de las BatchNeuronas</param>
    /// <param name="size">rango maximo de inicializacion de los pesos</param>
    public BatchSOM(int numNE, int height_, int width_, bool random, SOMParameters somPara)
        : base(numNE, height_, width_, random, somPara)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de BatchNeuronas
      ne = numNE;

      width = width_;
      height = height_;
      somParameters = somPara;
      somParameters.sigmaTimeToChange = 10;
      neurons = new BatchNeuron[height_][];
      //inicializa cada BatchNeurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new BatchNeuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new BatchNeuron(numNE, i, j, random);
        }
      }
    }

    /// <summary>
    /// Constructor del SOM
    /// </summary>
    /// <param name="numNE">Numero de BatchNeuronas de entrada</param>
    /// <param name="numNS">Numero de BatchNeuronas de salida</param>
    /// <param name="random">Si se generan o no aleatoriamente los pesos de las BatchNeuronas</param>

    public BatchSOM(int numNE, int height_, int width_, bool random)
        : base(numNE, height_, width_, random)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de BatchNeuronas

      neurons = new BatchNeuron[height_][];
      //inicializa cada BatchNeurona
      for (int i = 0; i < height_; i++)
      {
        neurons[i] = new BatchNeuron[width_];
        for (int j = 0; j < width_; j++)
        {
          neurons[i][j] = new BatchNeuron(numNE, i, j, random);
        }
      }
      somParameters = new BatchSOMParameters();
      somParameters.sigmaTimeToChange = 10;
    }

    /// <summary>
    /// Inicializa una red con los pesos dados
    /// </summary>
    /// <param name="numNE"></param>
    /// <param name="height_"></param>
    /// <param name="width_"></param>
    /// <param name="weigths"></param>
    public BatchSOM(int numNE, int height_, int width_, double[][][] weigths)
    {

      ne = numNE;

      width = width_;
      height = height_;

      neurons = new BatchNeuron[height_][];
      //inicializa cada BatchNeurona
      for (int i = 0; i < height_; i++)
      {
        neurons[i] = new BatchNeuron[width_];
        for (int j = 0; j < width_; j++)
        {
          neurons[i][j] = new BatchNeuron(weigths[i][j], i, j);
        }
      }
      somParameters = new BatchSOMParameters();
      somParameters.sigmaTimeToChange = 10;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="numNE"></param>
    /// <param name="numNS"></param>
    /// <param name="maxComponentData"></param>
    public BatchSOM(int numNE, int height_, int width_, double[] maxComponentData)
            : base(numNE, height_, width_, maxComponentData)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de BatchNeuronas


      width = width_;
      height = height_;

      neurons = new BatchNeuron[height][];
      //inicializa cada BatchNeurona
      for (int i = 0; i < height; i++)
      {
        neurons[i] = new BatchNeuron[width];
        for (int j = 0; j < width; j++)
        {
          neurons[i][j] = new BatchNeuron(numNE, i, j, maxComponentData, height, width);
        }
      }
      somParameters = new BatchSOMParameters();
      somParameters.sigmaTimeToChange = 10;
    }


    #endregion


    /// <summary>
    /// Trains the specified X.
    /// </summary>
    /// <param name="X">The X.</param>
    public void train(double[][] X)
    {
      for (int t = t_step; t < iter; t++)
      {
        step(X, t);
      }
    }

    /// <summary>
    /// Steps the specified X.
    /// </summary>
    /// <param name="X">The X.</param>
    /// <param name="t">The t.</param>
    public void step(double[][] X, int t)
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < X.Length; j++)
      {
        //Sumar
        (getWinner(X[j])).addFeature(X[j]);
      }
      calculateXVoronoi();
      actualizaRed(t);
    }

    /// <summary>
    /// Calculates the X voronoi.
    /// </summary>
    private void calculateXVoronoi()
    {
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          ((BatchNeuron)neurons[i][j]).calculaCnetroideVoronoi();
        }
      }
    }

    /// <summary>
    /// Cleans the voronois.
    /// </summary>
    private void cleanVoronois()
    {
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          neurons[i][j].voronoiVectors.Clear();
        }
      }
    }

    /// <summary>
    /// Actualiza los pesos a
    /// </summary>
    /// <param name="t">El tiempo actual</param>
    public void actualizaRed(int t)
    {
      //double alfa=somParameters.getLearningF(t);
      double sigma = somParameters.getSigma(t, (height + width) / 2);
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          actualizaBatchNeurona((BatchNeuron)neurons[i][j], sigma);
        }
      }
    }

    /// <summary>
    /// Actualizas the batch neurona.
    /// </summary>
    /// <param name="n1">The n1.</param>
    /// <param name="sigma">The sigma.</param>
    private void actualizaBatchNeurona(BatchNeuron n1, double sigma)
    {
      double[] sumaVihijXi_1 = new double[n1.w.Length];
      double sumaVihij_1 = 0;
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          if (neurons[i][j].voronoiVectors.Count > 0)
          {
            double dif1 = getDiference(n1, (BatchNeuron)neurons[i][j]);
            double h1 = Math.Exp(-(dif1) / (2 * Math.Pow(sigma, 2.0)));

            //sumaVihij_1 += neurons[i][j].Asociatedfeatures.Count;
            sumaVihij_1 += neurons[i][j].voronoiVectors.Count * h1;
            //suma ni*hij*x
            for (int k = 0; k < ((BatchNeuron)neurons[i][j]).Xvoronoi.Length; k++)
            {
              //sumaVihijXi_1[k]+=neurons[i][j].Asociatedfeatures.Count*neurons[i][j].Xvoronoi[k];
              sumaVihijXi_1[k] += neurons[i][j].voronoiVectors.Count * h1 * ((BatchNeuron)neurons[i][j]).Xvoronoi[k];
            }
          }
        }
      }

      for (int k = 0; k < sumaVihijXi_1.Length; k++)
      {
        n1.w[k] = sumaVihijXi_1[k] / sumaVihij_1;
      }
    }


    /// <summary>
    /// Calcula la distanci entre las dos BatchNeuronas, tomando sus vectores de localiz
    /// acione en el grid
    /// </summary>
    /// <param name="win">The win.</param>
    /// <param name="other">The other.</param>
    /// <returns>
    /// La distancia entre klas dos BatchNeuronas
    /// </returns>
    private double getDiference(BatchNeuron win, BatchNeuron other)
    {
      //||win-other||2  ||ri - rc||2
      //return (Math.Sqrt(win.w[0]-other.w[0])+ Math.Sqrt(win.w[1]-other.w[1]));
      //return (Math.Pow((win.ia-other.ia),2)+ Math.Pow((win.ja-other.ja),2));

      //No se le saca la raiz cuadrada porqe en el calculo de lo gausina no se eleva al cuadrado
      double dif = ((CVector)(win.graphicalPos - other.graphicalPos)).magnitude2();
      return dif;
    }



    /// <summary>
    /// Calcula las activaciones de todas las BatchNeuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La BatchNeurona ganadora</returns>
    public BatchNeuron getWinner(double[] x)
    {
      double temp = neurons[0][0].getActiva(x);
      BatchNeuron win = (BatchNeuron)neurons[0][0];
      for (int i = 0; i < height; i++)
      {
        for (int j = 0; j < width; j++)
        {
          if (neurons[i][j].getActiva(x) < temp)
          {
            win = (BatchNeuron)neurons[i][j];
            temp = neurons[i][j].activacion;
          }
        }
      }
      return win;
    }



  }
}
