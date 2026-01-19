using System;
using System.Collections.Generic;
using System.Text;
using SOM.gsl;
using SOM.NET;  
using System.Collections;

namespace SOM.NET
{
  /// <summary>
  /// Esta clase es la interfaz hacia la red neuronal y el componente de visualización
  /// </summary>
  [Serializable]
  public class BatchSOMTrainer: System.Object
  {

    [NonSerialized]
    public GSLUserBatchControl gslUserControl=null;

    [NonSerialized]
    private System.Windows.Forms.ToolStripStatusLabel toolLabelBatch = null;

    public double[][] X = null;
    
    /// <summary>
    /// Vartiable global para saber si se presentan todos los ejemplos o no antes de dibujar la red
    /// durenate el entrenamiento
    /// </summary>
    public bool allSamples = false;
    /// <summary>
    /// Numero de ejemplos(datos) que se prensentan a la red antees de volverla
    /// a dibujar
    /// </summary>
    public int samples = 0;
    
    private int samplesCount = 0;
    
    private int t_step = 0;
    
    private int i_step = 0;

    public bool preparedToTraining = false;
    
    private SOM.NET.SOMEvaluator somEval = new SOMEvaluator();

    private ArrayList quantizatioError = null;


    public BatchSOMTrainer()
    {

    }

    private void setToolTextBatch(string text)
    {
      toolLabelBatch.Text = text;
    }

    public void setToolLabels( System.Windows.Forms.ToolStripStatusLabel toolLBatch)
    {
      toolLabelBatch = toolLBatch;
    }


    /// <summary>
    /// Vector Quantization Errors during training
    /// </summary>
    public ArrayList VQE
    {
      get { return quantizatioError; }      
    }

    public void preparTraning(int iter, bool allSmp, int sam)
    {
      allSamples = false;

      allSamples = allSmp;
      
      samples = Convert.ToInt16(sam);
      
      gslUserControl.training = true;
          
      
      //t es el tiempo(iteraciones)
      gslUserControl.net.iterAllSamples = 0;
      gslUserControl.glDraw();
      preparedToTraining = true;
      gslUserControl.net.iter = iter;
      gslUserControl.net.somParameters.MaxIter = iter;
      gslUserControl.net.reSetVoronios();
    }




    /// <summary>
    /// Presenta el i-esimo ejemplo a la red y actualiza los pesos
    /// </summary>
    /// <param name="t">El timepo actual</param>
    /// <param name="i">El ejemplo que se presentará</param>
    public void trainNext(int t, int i)
    {
      Neuron win_ = gslUserControl.net.getWinner(X[i]);
      //Asociar el ejemplo a la neurona ganadora
      win_.Asociatedfeatures.Add(i);
      win_.AsociatedfeaturesActivations.Add(win_.activacion);
      Neuron win = new Neuron(win_.w.Length, win_.ia, win_.ja);
      for (int k = 0; k < win.w.Length; k++)
        win.w[k] = win_.w[k];
      win.getActiva(X[i]);
      gslUserControl.net.actualizaW2(win, X[i], t);
    }

    /// <summary>
    /// Dibuja la red en cada paso.
    /// </summary>
    /// <param name="t">El tiempo actual</param>
    /// <param name="i">Elejemplo que se esta presentando</param>
    private void drawNet(int t, int i)
    {
      gslUserControl.iteracion = t + 1;
      gslUserControl.i = i;
      gslUserControl.glDraw();
    }

    public void stepOneSample()
    {
      //Se debe preparar(llamar el metodo preparTraning) antes de llamar este metodo
      //if (!preparedToTraining)
      //preparTraning();
      trainNext(t_step, i_step);
      t_step++;
      if (i_step == X.Length - 1)
        i_step = 0;
      else
        i_step++;
      drawNet(t_step, i_step);
    }

    public void stepAllSamples()
    {
      //Se debe preparar(llamar el metodo preparTraning) antes de llamar este metodo
      //if (!preparedToTraining)
        //preparTraning();
      gslUserControl.net.reSetVoronios();
      stepAllSamples(t_step);
      i_step = 0;
      t_step += X.Length;
    }

    public void stepAllSamples(int t)
    {
      int con = 0;
      for (int i = i_step; i < X.Length; i++)
      {
        trainNext(t, i);
        if (!allSamples && con > samples)// && t<1)
        {
          drawNet(t, i);
          gslUserControl.glDraw();
          con = 0;
        }
        
        con++;
        t++;
        gslUserControl.net.iterOneSample = t;
        samplesCount++;
      }
      samplesCount = 0;
      if (t > 0)
      {
        gslUserControl.glDraw();       
      }
      gslUserControl.net.iterAllSamples++;
    }

    public void stepAllSamplesWithOutDraw(int t)
    {      
      for (int i = i_step; i < X.Length; i++)
      {
        trainNext(t, i);
        t++;
        gslUserControl.net.iterOneSample = t;
        samplesCount++;
      }
      samplesCount = 0;
      gslUserControl.net.iterAllSamples++;     
    }

    

    /// <summary>
    /// Entrena la red
    /// </summary>
    /// <param name="iter">Numero de iteraciones a realizar</param>
    /// <param name="X">Ejemplos de entrenamiento</param>
    public void train()
    {
      quantizatioError = new ArrayList();
      for (int t = t_step; t < gslUserControl.net.iter; t += X.Length)
      {
        //Reset voronois sets
        gslUserControl.net.reSetVoronios();
        setToolTextBatch("" + gslUserControl.net.iterAllSamples);
        stepAllSamples(t);
        calculateError();
      }
      somEval.calculateIndividualsErrors(gslUserControl.net);
      gslUserControl.training = false;
    }

    public void trainWithOutDraw()
    {
      quantizatioError = new ArrayList();
      for (int t = t_step; t < gslUserControl.net.iter; t += X.Length)
      {
        //Reset voronois sets
        gslUserControl.net.reSetVoronios();
        setToolTextBatch("" + gslUserControl.net.iterAllSamples);
        stepAllSamplesWithOutDraw(t);
        calculateError();
      }
      somEval.calculateIndividualsErrors(gslUserControl.net);
      gslUserControl.training = false;
    }

    


    private void calculateError()
    {
      double y = somEval.getQuatizationError(gslUserControl.net, X);
      quantizatioError.Add(y);
    }

  }
}
