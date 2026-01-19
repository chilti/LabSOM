using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using SOM.NET;
using System.Collections;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET
{
  /// <summary>
  /// Esta clase es la interfaz hacia la red neuronal y el componente de visualización
  /// </summary>
  [Serializable]
  public class SOMTrainer : System.Object
  {

    [NonSerialized]
    public SharedData sharedData = null;



    ///// <summary>
    ///// Vartiable global para saber si se presentan todos los ejemplos o no antes de dibujar la red
    ///// durenate el entrenamiento
    ///// </summary>
    //public bool allSamples = false;
    /// <summary>
    /// Numero de ejemplos(datos) que se prensentan a la red antees de volverla
    /// a dibujar
    /// </summary>
    public int samples = 0;

    /// <summary>
    ///
    /// </summary>
    public int samplesCount = 0;

    public int t_step = 0;

    public int i_step = 0;

    public bool preparedToTraining = false;

    /// <summary>
    /// The som evaluator
    /// </summary>
    public SOM.NET.SOMEvaluator somEval = new SOMEvaluator();

    /// <summary>
    /// The quatization errors
    /// </summary>
    public List<double> quantizatioError = null;

    public string algorithm = "Basic";

    /// <summary>
    /// if true do kmeans and the end of training
    /// </summary>
    public bool doKmeans = false;
    /// <summary>
    /// Number of iterations to do with kmeans
    /// </summary>
    public int doKameasIter = 2;

    /// <summary>
    /// Initializes a new instance of the <see cref="SOMTrainer"/> class.
    /// </summary>
    public SOMTrainer()
    {

    }


    private bool mixDataAtEveryEpoc = false;
    /// <summary>
    /// Mix Data At Every Epoc
    /// </summary>
    public bool MixDataAtEveryEpoc
    {
      get { return mixDataAtEveryEpoc; }
      set { mixDataAtEveryEpoc = value; }
    }

    /// <summary>
    /// Vector Quantization Errors during training
    /// </summary>
    /// <value>The VQE.</value>
    public List<double> VQE
    {
      get { return quantizatioError; }
    }

    /// <summary>
    /// Prepars the traning.
    /// </summary>
    /// <param name="iter">The iter.</param>
    /// <param name="allSmp">if set to <c>true</c> [all SMP].</param>
    /// <param name="sam">The sam es</param>
    public void preparTraning(int iter)
    {
      //allSamples = false;

      //allSamples = allSmp;      


      sharedData.training = true;


      //t es el tiempo(iteraciones)
      if (!sharedData.continuingTraining)
      {
        sharedData.net.iterAllSamples = 0;
        sharedData.net.iter = iter;
      }
      else
      {
        sharedData.net.iter += iter;
      }
      preparedToTraining = true;
      sharedData.net.somParameters.MaxIter = sharedData.net.iter;
      sharedData.net.reSetVoronios();
    }



    /// <summary>
    /// Presenta el i-esimo ejemplo a la red y actualiza los pesos
    /// </summary>
    /// <param name="t">El timepo actual</param>
    /// <param name="i">El ejemplo que se presentará</param>
    public void trainNext(int t, int i)
    {
      Neuron win_ = sharedData.net.getWinner(sharedData.SelectedData.X[i], sharedData.net.somParameters.Distance);
      //Asociar el ejemplo a la neurona ganadora
      //win_.Asociatedfeatures.Add(i); Asi era en el basico
      win_.voronoiVectors.Add(sharedData.SelectedData.X[i]);//asi se hizo despues en el batch y en el mapa del promedio
      win_.voronoiActivations.Add(win_.activacion);
      win_.voronoiLabels.Add(sharedData.SelectedData.X_names[i]);
      Neuron win = new Neuron(win_.w.Length, win_.graphicalPos.x, win_.graphicalPos.y, win_.name);
      for (int k = 0; k < win.w.Length; k++)
        win.w[k] = win_.w[k];
      win.getActiva(sharedData.SelectedData.X[i], sharedData.net.somParameters.Distance);
      sharedData.net.actualizaW2(win, sharedData.SelectedData.X[i], t);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="t"></param>
    /// <param name="vector"></param>
    public void trainNext(int t, double[] vector)
    {
      Neuron win_ = sharedData.net.getWinner(vector, sharedData.net.somParameters.Distance);
      //Asociar el ejemplo a la neurona ganadora
      //win_.Asociatedfeatures.Add(i); Asi era en el basico
      win_.voronoiVectors.Add(vector);//asi se hizo despues en el batch y en el mapa del promedio
      win_.voronoiActivations.Add(win_.activacion);
      win_.voronoiLabels.Add(vector.ToString());
      Neuron win = new Neuron(win_.w.Length, win_.graphicalPos.x, win_.graphicalPos.y, win_.name);
      for (int k = 0; k < win.w.Length; k++)
        win.w[k] = win_.w[k];
      win.getActiva(vector, sharedData.net.somParameters.Distance);
      sharedData.net.actualizaW2(win, vector, t);
    }

    /// <summary>
    /// Presenta el i-esimo ejemplo a la red y actualiza los pesos
    /// </summary>
    /// <param name="t">El timepo actual</param>
    /// <param name="i">El ejemplo que se presentará</param>
    public void trainNext(int t, int i, ArrayList components)
    {
      Neuron win_ = sharedData.net.getWinner(sharedData.SelectedData.X[i], sharedData.net.somParameters.Distance, components);
      //Asociar el ejemplo a la neurona ganadora
      //win_.Asociatedfeatures.Add(i); Asi era en el basico
      win_.voronoiVectors.Add(sharedData.SelectedData.X[i]);//asi se hizo despues en el batch y en el mapa del promedio
      win_.voronoiActivations.Add(win_.activacion);
      win_.voronoiLabels.Add(sharedData.SelectedData.X_names[i]);
      Neuron win = new Neuron(win_.w.Length, win_.graphicalPos.x, win_.graphicalPos.y, win_.name);
      for (int k = 0; k < win.w.Length; k++)
        win.w[k] = win_.w[k];
      win.getActiva(sharedData.SelectedData.X[i], sharedData.net.somParameters.Distance, components);
      sharedData.net.actualizaW2(win, sharedData.SelectedData.X[i], t);
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="label"></param>
    /// <param name="vector"></param>
    /// <param name="indicator"></param>
    public void mapVectorIndicator(double indicator, double[] vector)
    {
      Neuron win_ = sharedData.net.getWinner(vector);
      win_.mapedIndicator.Add(indicator);
    }






    /// <summary>
    /// Steps all samples.
    /// </summary>
    public virtual void stepAllSamples()
    {
      //Se debe preparar(llamar el metodo preparTraning) antes de llamar este metodo
      //if (!preparedToTraining)
      //preparTraning();
      sharedData.net.reSetVoronios();
      stepAllSamples(t_step);
      Console.WriteLine(" Epoch - " + t_step);
      i_step = 0;
      t_step += sharedData.SelectedData.X.Length;
    }

    /// <summary>
    /// Steps all samples.
    /// </summary>
    /// <param name="t">The t.</param>
    public virtual void stepAllSamples(int t)
    {

      for (int i = i_step; i < sharedData.SelectedData.X.Length; i++)
      {
        Console.WriteLine(" Start " + t);
        trainNext(t, i);
        Console.WriteLine(" End " + t);
        t++;
        sharedData.net.iterOneSample = t;
        samplesCount++;
      }
      samplesCount = 0;

      sharedData.net.iterAllSamples++;
    }

    /// <summary>
    /// Steps all samples.
    /// </summary>
    /// <param name="t">The t.</param>
    public virtual void stepAllSamples(int t, ArrayList components)
    {

      for (int i = i_step; i < sharedData.SelectedData.X.Length; i++)
      {
        if (sharedData.SelectedData.X[i][components.Count - 1] != 0)
        {
          trainNext(t, i, components);
          //Thread.Sleep(1000);
          t++;
          sharedData.net.iterOneSample = t;
          samplesCount++;
        }
      }
      samplesCount = 0;

      sharedData.net.iterAllSamples++;
    }


    /// <summary>
    /// Pasa los puntos al arreglo para ser presentado a la red neuronal, pero los revuelve.
    /// La manera que opera es la siguiente: Se genera un numero entero
    /// aleatorio que es menor o igual a la longitud del arraylist, para meter el elemento que esta en 
    /// esa pocision al arreglo X. Se elimina ese elemento del arraylis. Esto se repite hasta que ya no hay
    ///  elementos en el arraylist
    /// </summary>
    /// <param name="p"></param>
    private double[][] revuelve(ArrayList p, int t)
    {

      double[][] result = new double[p.Count][];
      Random r = new Random(t);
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


    public double[][] revuelve(double[][] X, int t)
    {
      ArrayList points = new ArrayList();
      for (int i = 0; i < X.Length; i++)
        points.Add(X[i]);
      return revuelve(points, t);
    }



    /// <summary>
    /// Entrena la red
    /// </summary>
    public virtual void train(System.ComponentModel.BackgroundWorker worker, System.ComponentModel.DoWorkEventArgs e)
    {
      quantizatioError = new List<double>();
      for (int t = t_step; t < sharedData.net.iter; t += sharedData.SelectedData.X.Length)
      {
        //Reset voronois sets
        sharedData.net.reSetVoronios();
        if (MixDataAtEveryEpoc)
          sharedData.SelectedData.X_mixed = revuelve(sharedData.SelectedData.X, t);
        stepAllSamples(t);

        calculateError();

        worker.ReportProgress((int)((t / sharedData.net.iter) * 100), "" + t);
        //Thread.Sleep(250);
        if (worker.CancellationPending)
        {
          e.Cancel = true;
          break;
        }
      }
      somEval.calculateIndividualsErrors(sharedData.net);
      sharedData.training = false;
    }

    /// <summary>
    /// Ejecuta entrenamiento de principio a fin
    /// </summary>
    public virtual void Train()
    {
      quantizatioError = new List<double>();
      for (int t = t_step; t < sharedData.net.iter; t += sharedData.SelectedData.X.Length)
      {
        //Reset voronois sets
        sharedData.net.reSetVoronios();
        stepAllSamples(t);
        calculateError();
      }
      somEval.calculateIndividualsErrors(sharedData.net);
      sharedData.training = false;
    }


    /// <summary>
    /// Entrena la red
    /// </summary>
    public virtual void trainShowingProgessivelyComponents(System.ComponentModel.BackgroundWorker worker, System.ComponentModel.DoWorkEventArgs e)
    {
      quantizatioError = new List<double>();

      ArrayList components = new ArrayList();

      int maxNumberIterationsPerComponent = (int)sharedData.net.iter / sharedData.net.ne;

      components.Add(0);
      //Counter of the timer that a componente have been showed
      int counterOfNumberIter = 0;


      for (int t = t_step; t < sharedData.net.iter; t += sharedData.SelectedData.X.Length)
      {
        //Reset voronois sets
        sharedData.net.reSetVoronios();

        stepAllSamples(t, components);
        //calculateError();
        counterOfNumberIter += sharedData.SelectedData.X.Length;

        //Cuando ya se agragaron todas las componentes no s ehace nada
        if (counterOfNumberIter >= maxNumberIterationsPerComponent && components.Count < sharedData.net.ne)
        {
          counterOfNumberIter = 0;
          //Cuando la lista tiene a la componente 0, la propiedad devuelve qye la lista tiene 1 elemento
          // Esto sirve para agragar la siguieten componente
          components.Add(components.Count);
        }

        worker.ReportProgress((int)((t / sharedData.net.iter) * 100), "" + t);
        if (worker.CancellationPending)
        {
          e.Cancel = true;
          break;
        }
      }
      //calculateError();
      somEval.calculateIndividualsErrors(sharedData.net);
      sharedData.training = false;
    }

    /// <summary>
    /// Entrena la red
    /// </summary>
    public virtual void trainShowingProgessivelyComponents()
    {
      quantizatioError = new List<double>();

      ArrayList components = new ArrayList();

      int maxNumberIterationsPerComponent = (int)sharedData.net.iter / sharedData.net.ne;

      components.Add(0);
      //Counter of the timer that a componente have been showed
      int counterOfNumberIter = 0;


      for (int t = t_step; t < sharedData.net.iter; t += sharedData.SelectedData.X.Length)
      {
        //Reset voronois sets
        sharedData.net.reSetVoronios();

        stepAllSamples(t, components);
        //ATENCIÓN. EL ERROR SE CALCULA CON TODAS LAS COMPONENTES
        calculateError();
        counterOfNumberIter += sharedData.SelectedData.X.Length;

        //Cuando ya se agragaron todas las componentes no s ehace nada
        if (counterOfNumberIter >= maxNumberIterationsPerComponent && components.Count < sharedData.net.ne)
        {
          counterOfNumberIter = 0;
          //Cuando la lista tiene a la componente 0, la propiedad devuelve qye la lista tiene 1 elemento
          // Esto sirve para agragar la siguieten componente
          components.Add(components.Count);
        }
      }

      calculateError();//ATENCIÓN. EL ERROR SE CALCULA CON TODAS LAS COMPONENTES
      somEval.calculateIndividualsErrors(sharedData.net);
      sharedData.training = false;
    }






    /// <summary>
    /// Calculates the error.
    /// </summary>
    public void calculateError()
    {
      double y = somEval.getQuatizationError(sharedData.net, sharedData.SelectedData.X);
      quantizatioError.Add(y);
    }

  }



}
