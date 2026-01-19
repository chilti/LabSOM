using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace SOM.NET
{
    /// <summary>
    /// Som trainer. This does not uses graphic objects
    /// </summary>
  public class SOMTrainer2:System.Object
  {

      /// <summary>
      /// the data
      /// </summary>
    public double[][] X = null;

    private int t_step = 0;

    private int i_step = 0;
    /// <summary>
    /// Vartiable global para saber si se presentan todos los ejemplos o no antes de dibujar la red
    /// durenate el entrenamiento
    /// </summary>
    public bool allSamples = false;

    /// <summary>
    /// if true, prepared top train
    /// </summary>
    public bool preparedToTraining = false;

    /// <summary>
    /// the net to train
    /// </summary>
    private SOM.NET.Net net = null;

    /// <summary>
    /// the evaluator
    /// </summary>
    private SOM.NET.SOMEvaluator somEval = new SOMEvaluator();

    /// <summary>
    /// to keep the quatization erros
    /// </summary>
    private ArrayList quantizatioError = null;


    /// <summary>
    /// Initializes a new instance of the <see cref="SOMTrainer2"/> class.
    /// </summary>
    public SOMTrainer2()
    {

    }


    /// <summary>
    /// Vector Quantization Errors during training
    /// </summary>
    /// <value>The VQE.</value>
    public ArrayList VQE
    {
      get { return quantizatioError; }      
    }

    /// <summary>
    /// Prepars the traning.
    /// </summary>
    /// <param name="iter">The iter.</param>
    /// <param name="allSmp">if set to <c>true</c> [all SMP].</param>
    public void preparTraning(int iter, bool allSmp)
    {
      allSamples = false;
      allSamples = allSmp;    
      net.iterAllSamples = 0;
      preparedToTraining = true;
      net.iter = iter;
      net.reSetVoronios();
    }

    /// <summary>
    /// Presenta el i-esimo ejemplo a la red y actualiza los pesos
    /// </summary>
    /// <param name="t">El timepo actual</param>
    /// <param name="i">El ejemplo que se presentará</param>
    public void trainNext(int t, int i)
    {
      Neuron win_ = net.getWinner(X[i]);
      //Asociar el ejemplo a la neurona ganadora
      win_.voronoiVectors.Add(i);
      win_.voronoiActivations.Add(win_.activacion);
      Neuron win = new Neuron(win_.w.Length, win_.graphicalPos.x, win_.graphicalPos.y);
      for (int k = 0; k < win.w.Length; k++)
        win.w[k] = win_.w[k];
      win.getActiva(X[i]);
      net.actualizaW2(win, X[i], t);
    }

    /// <summary>
    /// Steps all samples.
    /// </summary>
    /// <param name="t">The t.</param>
    public void stepAllSamples(int t)
    {
      
      for (int i = i_step; i < X.Length; i++)
      {
        trainNext(t, i);
        t++;
        net.iterOneSample = t;    
      }   
      net.iterAllSamples++;
    }



    /// <summary>
    /// Entrena la red
    /// </summary>
    public void train()
    {
      quantizatioError = new ArrayList();
      for (int t = t_step; t < net.iter; t += X.Length)
      {
        //Reset voronois sets
        net.reSetVoronios();
        stepAllSamples(t);
        calculateError();
      }
      somEval.calculateIndividualsErrors(net);      
    }
    /// <summary>
    /// Calculates the quantization errors.
    /// </summary>
    private void calculateError()
    {
      double y = somEval.getQuatizationError(net, X);
      quantizatioError.Add(y);
    }

   
  
  }
}
