using System;
using System.Collections.Generic;
using System.Text;
using System.Collections;
using SOM.NET;
//No existe este módulo
//using AlgoritmosElio;

namespace SOM.NET.VoronoiNet
{
  /// <summary>
  /// This class induce a voronoi net from the data. With a trained som and the data it build a matrix 
  /// with the rule: If exist a x(t) with nj the winner neuron a ni the second winner neuron then Mij=1. 
  /// After that the algorithn normalize this matrix an it calleds it G. ...
  /// 
  /// This class have to use the SOM in order to build the matrix M
  /// </summary>
  public class VoronoiNetInducer
  {

    private Net trainedNet = null;
    private double[][] X = null;
    //The matrix of k x k. A  binary matrix. Mij = 1 if there is an arc from ni to nj and otherwise cero.
    public double[][] M = null;
    //The arriving Connections to nj node;
    public double[] O = null;
    //The normalized matrix. A stochastic matrix.
    public double[][] G = null;
    public double[][] powerMatrixG = null;
    public double[] L = null;
    private int powerG = 10;
    public int k;
    private Neuron secondWinner;
    private double alfaD = 0.85;
    private bool buildGWinthD = true;
    private bool iterateG = true;

    /// <summary>
    /// The class constructor
    /// </summary>
    /// <param name="trainedNet_">A trained SOM</param>
    /// <param name="X_">The data</param>
    /// <param name="powerG_">The power of G</param>
    public VoronoiNetInducer(Net trainedNet_, double[][] X_, int powerG_, bool buildGWinthD_, bool iterateGParam)
    {
      trainedNet = trainedNet_;
      X = X_;
      powerG = powerG_;
      buildGWinthD = buildGWinthD_;
      k = trainedNet.height * trainedNet.width;
      iterateG = iterateGParam;
    }

    /// <summary>
    /// The class constructor
    /// </summary>
    /// <param name="trainedNet_">A trained SOM</param>
    /// <param name="X_">The data</param>
    /// <param name="powerG_">The power of G</param>
    public VoronoiNetInducer(Net trainedNet_, double[][] X_, int powerG_, bool buildGWinthD_, double alfa, bool iterateGParam)
    {
      trainedNet = trainedNet_;
      X = X_;
      powerG = powerG_;
      alfaD = alfa;
      buildGWinthD = buildGWinthD_;
      k = trainedNet.height * trainedNet.width;
      iterateG = iterateGParam;
    }


    /// <summary>
    /// Induces the voronio net.
    /// </summary>
    public bool induceVoronioNet()
    {
      //M is the induced voronoi net
      buildM();

      try
      {
        //Usar componente de elio de matlab
        //AlgoritmosElioNative.AlgoritmosElio algElio = new AlgoritmosElioNative.AlgoritmosElio();
        //algElio.powdesp(M, alfaD, powerG);
      }
      catch
      {

        //            if (System.Windows.MessageBox.Show("There was an error trying to use Mr. SOM's MatLab Components, Do you want to save the M matrix?", "There was an error", System.Windows.MessageBoxButton.OKCancel).Equals(System.Windows.MessageBoxResult.OK))
        //          {
        //            System.Windows.Forms.SaveFileDialog file = new System.Windows.Forms.SaveFileDialog();
        //          file.DefaultExt = ".txt";
        //        if (file.ShowDialog().Equals(System.Windows.Forms.DialogResult.OK))
        //      {
        ////        //(new Util.ReadSavePoints()).savePoints(file.FileName, M);
        //    return false;
        //                   }
        //             }
      }
      //calculateG();
      //buildL();
      return false;
    }

    /// <summary>
    /// 
    /// </summary>
    private void calculateG()
    {
      //Costruir O. Se recorre toda la matriz M para contar los unos en las columnas
      buildO();
      //Construir G. Se recorre toda la matriz M 
      if (buildGWinthD)
        buildG_WithD(); //Aplica G=alfa*M-(1-alfa) (desplazamiento)
      else
        buildG_WithOutD(); //no aplica desplazamiento

      //Iterar G (Multiplizacion de G por si misma)

      buildPowerG();
    }

    private void buildO()
    {
      O = new double[k];
      for (int j = 0; j < k; j++)
      {
        double sum = 0;
        M[j][j] = 1;
        for (int i = 0; i < k; i++)
        {
          sum += M[i][j];
        }
        O[j] = sum;
      }
    }
    /// <summary>
    /// Builds the G.
    /// </summary>
    private void buildG_WithOutD()
    {
      //init G
      G = new double[k][];
      for (int i = 0; i < k; i++)
        G[i] = new double[k];
      for (int j = 0; j < k; j++)
      {
        for (int i = 0; i < k; i++)
        {
          if (O[j] != 0)
            G[i][j] = M[i][j] / O[j];
          else
            G[i][j] = 0;
        }
      }
    }


    /// <summary>
    /// Builds the G.
    /// </summary>
    private void buildG_WithD()
    {
      //init G
      G = new double[k][];
      for (int i = 0; i < k; i++)
        G[i] = new double[k];
      for (int j = 0; j < k; j++)
      {
        for (int i = 0; i < k; i++)
        {
          if (O[j] != 0)
            G[i][j] = (M[i][j] / O[j]) * alfaD + (1 - alfaD) / k;
          else
            G[i][j] = (1 - alfaD) / k;
        }
      }
    }

    /// <summary>
    /// Builds the power G.
    /// </summary>
    private void buildPowerG()
    {
      powerMatrixG = pow(G, powerG);
    }

    /// <summary>
    /// Builds the L.
    /// </summary>
    private void buildL()
    {
      //double[] temp = new double[k];
      L = new double[k];
      for (int i = 0; i < k; i++)
      {
        L[i] = powerMatrixG[i][0];
        //temp[i] = 1.0/(double)k;
      }
      // L = product(powerMatrixG, temp);
    }

    /// <summary>
    /// 
    /// </summary>
    public void reBuildL()
    {
      //double[] temp = new double[k];
      L = new double[k];
      for (int i = 0; i < k; i++)
      {
        L[i] = powerMatrixG[i][0];
        //temp[i] = 1.0/(double)k;
      }
      // L = product(powerMatrixG, temp);
    }

    /// <summary>
    /// This method build the M matrix. It is a connection matrix
    /// </summary>
    private void buildM()
    {
      //create M. k=pxq
      M = new double[k][];
      for (int i = 0; i < k; i++)
        M[i] = new double[k];

      //For all data
      for (int ix = 0; ix < X.Length; ix++)
      {

        Neuron win = getFirtsAndSeccondWinner(X[ix]);


        //j is the winner coordenate
        int j = win.ia * trainedNet.width + win.ja;
        //i is the second winner coordoinate.
        int i = secondWinner.ia * trainedNet.width + secondWinner.ja;
        M[i][j] = 1;
      }
    }

    /// <summary>
    /// Gets the firts and seccond winner.
    /// </summary>
    /// <param name="x">The x.</param>
    /// <returns></returns>
    private Neuron getFirtsAndSeccondWinner(double[] x)
    {
      double temp = trainedNet.neurons[0][0].getActiva(x, trainedNet.somParameters.Distance);
      Neuron win = (Neuron)trainedNet.neurons[0][0];
      double seconTemp = trainedNet.neurons[trainedNet.height / 2][trainedNet.width / 2].getActiva(x, trainedNet.somParameters.Distance);
      secondWinner = (Neuron)trainedNet.neurons[trainedNet.height / 2][trainedNet.width / 2];
      for (int i = 0; i < trainedNet.height; i++)
      {
        for (int j = 0; j < trainedNet.width; j++)
        {
          double actualNeuronActivation = trainedNet.neurons[i][j].getActiva(x, trainedNet.somParameters.Distance);
          if (actualNeuronActivation < temp)
          {
            win = (Neuron)trainedNet.neurons[i][j];
            temp = trainedNet.neurons[i][j].activacion;
          }
          else if (actualNeuronActivation > temp && actualNeuronActivation < seconTemp)
          {
            secondWinner = (Neuron)trainedNet.neurons[i][j];
            seconTemp = actualNeuronActivation;
          }
        }
      }
      //Agregar la activacion de este dato

      return win;
    }



    /// <summary>
    /// Creates the matrix.
    /// </summary>
    /// <param name="rows">The rows.</param>
    /// <param name="cols">The cols.</param>
    /// <returns></returns>
    private double[][] createMatrix(int rows, int cols)
    {
      double[][] result = new double[rows][];
      for (int i = 0; i < rows; i++)
        result[i] = new double[cols];
      return result;
    }



    /// <summary>
    /// Pows the specified matrix.
    /// </summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="power">The power.</param>
    /// <returns></returns>
    private double[][] pow(double[][] matrix, int power)
    {
      if (iterateG)
      {
        double[][] result = createMatrix(matrix.Length, matrix[0].Length);
        //make the indentity
        for (int i = 0; i < k; i++)
          result[i][i] = 1;
        //Get product 1


        result = product(matrix, result);
        for (int ind = 1; ind < power; ind++)
        {
          result = product(result, matrix);
        }

        return result;
      }
      else
      {
        return G;
      }
    }

    /// <summary>
    /// Products the specified matrix.
    /// </summary>
    /// <param name="matrix1">The matrix1.</param>
    /// <param name="matrix2">The matrix2.</param>
    /// <returns></returns>
    private double[][] product(double[][] matrix1, double[][] matrix2)
    {
      double[][] result = createMatrix(matrix1.Length, matrix1[0].Length);
      //If we want to make a general method we have to get the the number of rows and columns
      for (int i = 0; i < k; i++)
      {
        for (int j = 0; j < k; j++)
        {
          double sumOfProd = 0;
          for (int m = 0; m < k; m++)
          {
            sumOfProd += matrix1[i][m] * matrix2[m][j];
          }
          result[i][j] = sumOfProd;
        }
      }
      return result;
    }

    /// <summary>
    /// Products the specified matrix.
    /// </summary>
    /// <param name="matrix">The matrix.</param>
    /// <param name="vector">The vector.</param>
    /// <returns></returns>
    private double[] product(double[][] matrix, double[] vector)
    {
      double[] result = new double[vector.Length];
      //If we want to make a general method we have to get the the number of rows and columns
      for (int i = 0; i < k; i++)
      {
        double sumOfProd = 0;
        for (int m = 0; m < k; m++)
        {
          sumOfProd += matrix[i][m] * vector[m];
        }
        result[i] = sumOfProd;
      }
      return result;
    }

  }
}
