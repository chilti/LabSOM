using System;

using System.Threading;
using System.Collections;
using SOM.Util;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET.Batch
{
  /// <summary>
  /// Summary description for Neuron.
  /// </summary>
  [Serializable]
  public class BatchNeuron : Neuron
  {

    /// <summary>
    /// Variable para saber si cambio el voronoi
    /// </summary>
    public bool voronoiChanged = false;
    /// <summary>
    /// the asotiated voronoi set
    /// </summary>
    public double[] Xvoronoi = null;
    /// <summary>
    /// Funciones de correcion
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i_.</param>
    /// <param name="j_">The j_.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>



    public BatchNeuron(int numEn, int i_, int j_, double[] maxComponentData, int height, int width)
        : base(numEn, i_, j_, maxComponentData, height, width)
    {
      //
      // TODO: Add constructor logic here
      //
      Xvoronoi = new double[numEn];

    }

    public BatchNeuron(int numEn, int i_, int j_, bool random)
        : base(numEn, i_, j_, random)
    {
      //
      // TODO: Add constructor logic here
      //
      Xvoronoi = new double[numEn];

    }

    public BatchNeuron(double[] wp, int i_, int j_)
            : base(wp, i_, j_)
    {
      //
      // TODO: Add constructor logic here
      //
      Xvoronoi = new double[wp.Length];

    }

    /// <summary>
    /// Initializes a new instance of the <see cref="BatchNeuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i_.</param>
    /// <param name="j_">The j_.</param>
    /// <param name="k_">The k_.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public BatchNeuron(int numEn, int i_, int j_, int k_, bool random)
            : base(numEn, i_, j_, k_, random)
    {
      //
      // TODO: Add constructor logic here
      //


      Xvoronoi = new double[numEn];
    }

    /// <summary>
    /// Agrega un elemento al conjunto de voronoi de la neurona
    /// </summary>
    /// <param name="feature">The feature.</param>
    public void addFeature(object feature)
    {
      voronoiVectors.Add((double[])feature);
      voronoiActivations.Add(activacion);
      voronoiChanged = true;
    }

    /// <summary>
    /// Calculates the voronoi mean.
    /// </summary>
    public void calculaCnetroideVoronoi()
    {
      if (voronoiChanged)
      {
        double features = voronoiVectors.Count;
        if (features > 0)
        {
          //los datos y el vector de referencia tienen el mismo tamaño
          for (int i = 0; i < w.Length; i++)
          {

            double componenteSum = 0;
            for (int j = 0; j < features; j++)
            {
              componenteSum += ((double[])voronoiVectors[j])[i];
            }
            Xvoronoi[i] = componenteSum / features;
          }
        }
      }
    }


    /// <summary>
    /// Calcula la ectivacion de la neurona dado el patron
    /// </summary>
    /// <param name="x">el vector patron</param>
    /// <returns></returns>
    public override double getActiva(double[] x)
    {
      double act = 0;
      for (int i = 0; i < x.Length; i++)
      {
        act += Math.Pow((x[i] - w[i]), 2);
      }
      act = Math.Sqrt(act);
      activacion = act;
      return act;
    }

    public override double getActiva(double[] x, DistanciaMD distancia)
    {
      activacion = distancia.Calcula(this.w, x);
      return activacion;
    }




    /// <summary>
    /// Gets the distancia.
    /// </summary>
    /// <param name="n">The n.</param>
    /// <returns></returns>
    public double getDistancia(BatchNeuron n)
    {
      double d = 0;
      for (int i = 0; i < w.Length; i++)
      {
        d += Math.Pow((w[i] - n.w[i]), 2);
      }
      d = Math.Sqrt(d);
      return d;
    }



    #region Inicialización de los pesos

    /// <summary>
    /// inicializa los pesos entre cero y uno
    /// </summary>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public override void initializeW(bool random)
    {
      if (random)
      {
        double size = 1.0;
        Thread.Sleep(7);
        Random ri = new Random();
        for (int i = 0; i < w.Length; i++)
          w[i] = ((double)ri.Next((int)size));// -(size / 2.0);
      }
      else
      {
        for (int i = 0; i < w.Length; i++)
          w[i] = 0;
      }
    }
    #endregion

  }
}
