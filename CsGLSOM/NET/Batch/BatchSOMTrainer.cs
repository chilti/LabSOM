using System;
using System.Collections.Generic;
using System.Text;

using SOM.NET;
using System.Collections;
using System.Threading;
using System.Threading.Tasks;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET.Batch
{
  /// <summary>
  /// Esta clase es la interfaz hacia la red neuronal y el componente de visualización
  /// </summary>
  [Serializable]
  public class BatchSOMTrainer : SOMTrainer
  {

    /// <summary>
    /// Initializes a new instance of the <see cref="BatchSOMTrainer"/> class.
    /// </summary>
    public BatchSOMTrainer()
    {
      algorithm = "Batch";
    }


    /// <summary>
    /// Dibuja la red en cada paso.
    /// </summary>
    /// <param name="t">El tiempo actual</param>
    /// <param name="i">Elejemplo que se esta presentando</param>
    private void drawNet(int t, int i)
    {
      //sharedData.iteracion = t + 1;
      //sharedData.datoPresentado = i;
      //
    }


    /// <summary>
    /// Steps all samples with out draw.
    /// </summary>
    /// <param name="t">The t.</param>
    public void stepAllSamplesWithOutDrawLastTime(int t)
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
      {
        addToWinnerLastTime(sharedData.SelectedData.X[j], j);
      }
      calculateXVoronoi();
      actualizaRed(t);
    }


    /// <summary>
    /// Entrena la red
    /// </summary>
    public override void train(System.ComponentModel.BackgroundWorker worker, System.ComponentModel.DoWorkEventArgs e)
    {

      if (!sharedData.continuingTraining)
      {//Resetear la iteracion
        t_step = 0;
        i_step = 0;
      }
      else//Se esta continuando. No se resetea la iteración y se cambia la bandera.
      {
        sharedData.continuingTraining = false;
        t_step = (int)sharedData.net.iterAllSamples;
        i_step = (int)sharedData.net.iterAllSamples; ;
      }

      quantizatioError = new List<double>();

      for (int t = t_step; t < sharedData.net.iter - 1; t++)
      {
        if (MixDataAtEveryEpoc)
          sharedData.SelectedData.X_mixed = revuelve(sharedData.SelectedData.X, t);
        stepAllSamples(t);
        calculateError();
        worker.ReportProgress((int)((t / sharedData.net.iter) * 100), "" + t);
        if (worker.CancellationPending)
        {
          e.Cancel = true;
          break;
        }
      }


      if (doKmeans)
      {
        for (int i = 0; i < doKameasIter; i++)
        {
          stepAllSamplesAsKMeans();
        }
      }

      stepAllSamplesLastTime((int)sharedData.net.iter - 1);

      somEval.calculateIndividualsErrors(sharedData.net);
      sharedData.training = false;
    }



    /// <summary>
    /// Entrena la red
    /// </summary>
    public override void Train()
    {

      if (!sharedData.continuingTraining)
      {//Resetear la iteracion
        t_step = 0;
        i_step = 0;
      }
      else//Se esta continuando. No se resetea la iteración y se cambia la bandera.
      {
        sharedData.continuingTraining = false;
        t_step = (int)sharedData.net.iterAllSamples;
        i_step = (int)sharedData.net.iterAllSamples; ;
      }

      quantizatioError = new List<double>();
      for (int t = t_step; t < sharedData.net.iter - 1; t++)
      {
        Console.WriteLine(" Start: " + t + "  "+DateTime.Now );
        stepAllSamples(t);
        Console.WriteLine(" End: " + t + "  " + DateTime.Now);
        calculateError();
      }


      if (doKmeans)
      {
        for (int i = 0; i < doKameasIter; i++)
        {
          stepAllSamplesAsKMeans();
        }
      }

      stepAllSamplesLastTime((int)sharedData.net.iter - 1);

      somEval.calculateIndividualsErrors(sharedData.net);
      sharedData.training = false;
    }



    /// <summary>
    /// Entrena la red
    /// </summary>
    public override void trainShowingProgessivelyComponents(System.ComponentModel.BackgroundWorker worker, System.ComponentModel.DoWorkEventArgs e)
    {
      if (!sharedData.continuingTraining)
      {//Resetear la iteracion
        t_step = 0;
        i_step = 0;
      }
      else//Se esta continuando. No se resetea la iteración y se cambia la bandera.
        sharedData.continuingTraining = false;

      quantizatioError = new List<double>();
      ArrayList components = new ArrayList();

      int t = t_step;
      int maxNumberIterationsPerComponent = (int)(sharedData.net.iter - 1) / sharedData.net.ne;
      components.Add(0);
      for (int i = 0; i < sharedData.net.ne; i++)
      {
        t = stepAllSamplesWithThisComponents(maxNumberIterationsPerComponent, t, components);
        components.Add(components.Count);

        worker.ReportProgress((int)((t / sharedData.net.iter) * 100), "" + t);
        if (worker.CancellationPending)
        {
          e.Cancel = true;
          break;
        }
      }

      stepAllSamplesLastTime((int)sharedData.net.iter - 1);

      if (doKmeans)
      {
        for (int i = 0; i < doKameasIter; i++)
        {
          stepAllSamplesAsKMeans();
          if (worker.CancellationPending)
          {
            e.Cancel = true;
          }
        }
      }

      //ATENCIÓN. EL ERROR SE CALCULA CON TODAS LAS COMPONENTES
      calculateError();
      somEval.calculateIndividualsErrors(sharedData.net);

      sharedData.training = false;
    }

    /// <summary>
    /// Entrena la red
    /// </summary>
    public override void trainShowingProgessivelyComponents()
    {
      if (!sharedData.continuingTraining)
      {//Resetear la iteracion
        t_step = 0;
        i_step = 0;
      }
      else//Se esta continuando. No se resetea la iteración y se cambia la bandera.
        sharedData.continuingTraining = false;

      quantizatioError = new List<double>();
      ArrayList components = new ArrayList();


      //components.Add(0);
      ////Counter of the timer that a componente have been showed
      //int counterOfNumberIter = 0;

      //for (int t = t_step; t < sharedData.net.iter - 1; t++)
      //{

      //  setToolTextBatch("" + t);
      //  stepAllSamples(t, components);
      //  //calculateError();

      //  counterOfNumberIter ++;

      //  //Cuando ya se agragaron todas las componentes no s ehace nada
      //  if (counterOfNumberIter >= maxNumberIterationsPerComponent && components.Count < sharedData.net.ne)
      //  {
      //    counterOfNumberIter = 0;
      //    //Cuando la lista tiene a la componente 0, la propiedad devuelve qye la lista tiene 1 elemento
      //    // Esto sirve para agragar la siguieten componente
      //    components.Add(components.Count);
      //  }

      //}

      int t = t_step;
      int maxNumberIterationsPerComponent = (int)(sharedData.net.iter - 1) / sharedData.net.ne;
      components.Add(0);
      for (int i = 0; i < sharedData.net.ne; i++)
      {
        t = stepAllSamplesWithThisComponents(maxNumberIterationsPerComponent, t, components);
        components.Add(components.Count);
      }

      stepAllSamplesLastTime((int)sharedData.net.iter - 1);

      if (doKmeans)
      {
        for (int i = 0; i < doKameasIter; i++)
        {
          stepAllSamplesAsKMeans();
        }
      }

      somEval.calculateIndividualsErrors(sharedData.net);

      sharedData.training = false;
    }

    private int stepAllSamplesWithThisComponents(int stepsToDo, int t, ArrayList components)
    {
      for (int i = 0; i < stepsToDo; i++)
      {
        stepAllSamples(t, components);
        //ATENCIÓN. EL ERROR SE CALCULA CON TODAS LAS COMPONENTES
        calculateError();
        t++;
      }
      return t;
    }


    /// <summary>
    /// Steps all samples.
    /// </summary>
    /// <param name="t">The t.</param>
    public override void stepAllSamples(int t)
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois

      if (sharedData.ParallelFor)
      {
        Parallel.For(0, sharedData.SelectedData.X.Length, j =>
          {

                  //Investigar porque habia puesto que aqui se creara una nueva isntancia.
                  DistanciaMD distancia = sharedData.net.somParameters.Distance.newInstance();
            addToWinnerForParallel(sharedData.SelectedData.X[j], j, distancia);
          });
      }
      else
      {
        for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
        {
          addToWinner(sharedData.SelectedData.X[j], j);
        }
      }

      calculateXVoronoi();
      actualizaRed(t);
      i_step = 0;
      t_step += 1;

    }

    /// <summary>
    /// Steps all samples.
    /// </summary>
    /// <param name="t">The t.</param>
    public override void stepAllSamples(int t, ArrayList components)
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
      {
        if (sharedData.SelectedData.X[j][components.Count - 1] != 0)
          addToWinner(sharedData.SelectedData.X[j], j, components);
      }
      calculateXVoronoi();
      actualizaRed(t);
      i_step = 0;
      t_step += 1;

    }


    /// <summary>
    /// Steps all samples.
    /// </summary>
    /// <param name="t">The t.</param>
    public void stepAllSamplesLastTime(int t)
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
      {
        addToWinnerLastTime(sharedData.SelectedData.X[j], j);
      }
      calculateXVoronoi();
      // actualizaRed(t);
      i_step = 0;
      t_step += 1;

    }


    /// <summary>
    /// Steps all samples.
    /// </summary>
    public override void stepAllSamples()
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
      {
        addToWinner(sharedData.SelectedData.X[j], j);
      }
      calculateXVoronoi();
      actualizaRed(t_step);
      i_step = 0;
      t_step += 1;

    }

    /// <summary>
    /// Steps all samples as K means.
    /// </summary>
    protected void stepAllSamplesAsKMeans()
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
      {
        addToWinnerLastTime(sharedData.SelectedData.X[j], j);
      }
      calculateXVoronoi();
      upDateRedAsKameans();
      i_step = 0;
      t_step += 1;

    }

    /// <summary>
    /// Steps all samples as K means with out draw.
    /// </summary>
    protected void stepAllSamplesAsKMeansWithOutDraw()
    {
      cleanVoronois();
      //Calculas lo conjuntos de voronois
      for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
      {
        addToWinnerLastTime(sharedData.SelectedData.X[j], j);
      }
      calculateXVoronoi();
      upDateRedAsKameans();
      i_step = 0;
      t_step += 1;
    }



    /// <summary>
    /// Calculates the X voronoi.
    /// </summary>
    protected void calculateXVoronoi()
    {
      if (sharedData.ParallelFor)
      {
        //Versión Paralela

        Parallel.For(0, sharedData.net.height, i =>
        {

          for (int j = 0; j < sharedData.net.width; j++)
          {
            ((BatchNeuron)sharedData.net.neurons[i][j]).calculaCnetroideVoronoi();
          }
        });
      }
      else
      {
        //Versión Secuencial
        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            ((BatchNeuron)sharedData.net.neurons[i][j]).calculaCnetroideVoronoi();
          }
        }
      }


    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="i"></param>
    /// <param name="j"></param>
    private void distanciaDiscreta(int i, int j)
    {

    }

    /// <summary>
    /// Cleans the voronois.
    /// </summary>
    protected void cleanVoronois()
    {
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          //vaciar los conjuntos voronois
          sharedData.net.neurons[i][j].voronoiVectors.Clear();
          //Vaciar las activaciones
          sharedData.net.neurons[i][j].voronoiActivations.Clear();
          //Vaciar etiquetas
          sharedData.net.neurons[i][j].voronoiLabels.Clear();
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
      double sigma = sharedData.net.somParameters.getSigma(t, (sharedData.net.height + sharedData.net.width) / 2);

      if (sharedData.ParallelFor)
      {
        Parallel.For(0, sharedData.net.height, i =>
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            actualizaBatchNeurona((BatchNeuron)sharedData.net.neurons[i][j], sigma);
          }
        });
      }
      else
      {
        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            actualizaBatchNeurona((BatchNeuron)sharedData.net.neurons[i][j], sigma);
          }
        }
      }
    }

    /// <summary>
    /// Updates the net as kmeas
    /// </summary>
    private void upDateRedAsKameans()
    {
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          actualizaBatchNeuronaAsKMeans((BatchNeuron)sharedData.net.neurons[i][j]);
        }
      }
    }

    /// <summary>
    /// Update the net as batch algortimh
    /// </summary>
    /// <param name="n1">The n1.</param>
    /// <param name="sigma">The sigma.</param>
    private void actualizaBatchNeurona(BatchNeuron n1, double sigma)
    {
      double[] sumaVihijXi_1 = new double[n1.w.Length];
      double sumaVihij_1 = 0;
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          if (sharedData.net.neurons[i][j].voronoiVectors.Count > 0)
          {
            double dif1 = getDiference(n1, (BatchNeuron)sharedData.net.neurons[i][j]);
            double h1 = Math.Exp(-(dif1) / (2 * Math.Pow(sigma, 2.0)));

            //sumaVihij_1 += neurons[i][j].Asociatedfeatures.Count;
            sumaVihij_1 += sharedData.net.neurons[i][j].voronoiVectors.Count * h1;
            //suma ni*hij*x
            for (int k = 0; k < ((BatchNeuron)sharedData.net.neurons[i][j]).Xvoronoi.Length; k++)
            {
              //sumaVihijXi_1[k]+=neurons[i][j].Asociatedfeatures.Count*neurons[i][j].Xvoronoi[k];
              sumaVihijXi_1[k] += sharedData.net.neurons[i][j].voronoiVectors.Count * h1 * ((BatchNeuron)sharedData.net.neurons[i][j]).Xvoronoi[k];
            }
          }
        }
      }


      double maxComp = double.MinValue;
      for (int k = 0; k < sumaVihijXi_1.Length; k++)
      {
        n1.w[k] = sumaVihijXi_1[k] / sumaVihij_1;
        if (n1.w[k] > maxComp)
          maxComp = n1.w[k];
      }

      if (maxComp != 0 && ((BatchSOMParameters)sharedData.net.somParameters).normalizeBatch)
      {
        for (int k = 0; k < n1.w.Length; k++)
        {
          n1.w[k] = n1.w[k] / maxComp;
        }
      }
    }

    /// <summary>
    /// Actualizas the batch neurona as K means.
    /// </summary>
    /// <param name="n1">The n1.</param>
    private void actualizaBatchNeuronaAsKMeans(BatchNeuron n1)
    {
      if (n1.voronoiVectors.Count > 0)
      {
        //Make w equals tu the voronois set's mean
        for (int i = 0; i < n1.w.Length; i++)
        {
          n1.w[i] = n1.Xvoronoi[i];
        }
      }
    }


    /// <summary>
    /// Calcula la distanci entre las dos BatchNeuronas, tomando sus vectores de localiz
    /// acione en el grid
    /// </summary>
    /// <param name="win">The winner.</param>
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
      double dif = ((Util.CVector)(win.graphicalPos - other.graphicalPos)).magnitude2();
      return dif;
    }



    /// <summary>
    /// Calcula las activaciones de todas las BatchNeuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La BatchNeurona ganadora</returns>
    public void addToWinner(double[] x, int indiceDato)
    {

      double temp = sharedData.net.neurons[0][0].getActiva(x, sharedData.net.somParameters.Distance);
      BatchNeuron win = (BatchNeuron)sharedData.net.neurons[0][0];
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          if (sharedData.net.neurons[i][j].getActiva(x, sharedData.net.somParameters.Distance) < temp)
          {
            win = (BatchNeuron)sharedData.net.neurons[i][j];
            temp = sharedData.net.neurons[i][j].activacion;
          }
        }
      }

      //Para evitar colisiones entre los hilos
      lock (win.voronoiVectors)
      {
        win.voronoiVectors.Add(x);
        win.voronoiLabels.Add(sharedData.SelectedData.X_names[indiceDato]);
      };
      win.voronoiChanged = true;
      lock (win.voronoiActivations) { win.voronoiActivations.Add(temp); };

    }

    /// <summary>
    /// Calcula las activaciones de todas las BatchNeuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La BatchNeurona ganadora</returns>
    public void addToWinnerForParallel(double[] x, int indiceDato, SOMViBlioSOM.DistanciaMD.DistanciaMD distancia)
    {
      distancia = sharedData.net.somParameters.Distance;
      double temp = sharedData.net.neurons[0][0].getActiva(x, distancia);
      BatchNeuron win = (BatchNeuron)sharedData.net.neurons[0][0];
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          if (sharedData.net.neurons[i][j].getActiva(x, distancia) < temp)
          {
            win = (BatchNeuron)sharedData.net.neurons[i][j];
            temp = sharedData.net.neurons[i][j].activacion;
          }
        }
      }

      //Para evitar colisiones entre los hilos
      lock (win.voronoiVectors)
      {
        win.voronoiVectors.Add(x);
        win.voronoiLabels.Add(sharedData.SelectedData.X_names[indiceDato]);
      };
      win.voronoiChanged = true;
      lock (win.voronoiActivations)
      {
        win.voronoiActivations.Add(temp);
      };

    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="x"></param>
    /// <param name="indiceDato"></param>
    /// <param name="components"></param>
    public void addToWinner(double[] x, int indiceDato, ArrayList components, DistanciaMD distancia)
    {
      //double temp = sharedData.net.neurons[0][0].getActiva(x, sharedData.net.somParameters.Distance, components);
      distancia = sharedData.net.somParameters.Distance;
      double temp = sharedData.net.neurons[0][0].getActiva(x, distancia);

      BatchNeuron win = (BatchNeuron)sharedData.net.neurons[0][0];
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          //if (sharedData.net.neurons[i][j].getActiva(x, sharedData.net.somParameters.Distance, components) < temp)
          if (sharedData.net.neurons[i][j].getActiva(x, sharedData.net.somParameters.Distance) < temp)
          {
            win = (BatchNeuron)sharedData.net.neurons[i][j];
            temp = sharedData.net.neurons[i][j].activacion;
          }
        }
      }

      win.voronoiVectors.Add(x);
      win.voronoiChanged = true;
      win.voronoiLabels.Add(sharedData.SelectedData.X_names[indiceDato]);
      win.voronoiActivations.Add(temp);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="x"></param>
    /// <param name="indiceDato"></param>
    /// <param name="components"></param>
    public void addToWinner(double[] x, int indiceDato, ArrayList components)
    {
      double temp = sharedData.net.neurons[0][0].getActiva(x, sharedData.net.somParameters.Distance, components);

      //double temp = sharedData.net.neurons[0][0].getActiva(x, sharedData.net.somParameters.Distance);

      BatchNeuron win = (BatchNeuron)sharedData.net.neurons[0][0];
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          if (sharedData.net.neurons[i][j].getActiva(x, sharedData.net.somParameters.Distance, components) < temp)
          //if (sharedData.net.neurons[i][j].getActiva(x, sharedData.net.somParameters.Distance) < temp)
          {
            win = (BatchNeuron)sharedData.net.neurons[i][j];
            temp = sharedData.net.neurons[i][j].activacion;
          }
        }
      }

      win.voronoiVectors.Add(x);
      win.voronoiChanged = true;
      win.voronoiLabels.Add(sharedData.SelectedData.X_names[indiceDato]);
      win.voronoiActivations.Add(temp);
    }

    /// <summary>
    /// Calcula las activaciones de todas las BatchNeuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">El dato</param>
    /// <returns>La BatchNeurona ganadora</returns>
    public void addToWinnerLastTime(double[] x, int indiceDato)
    {
      double temp = sharedData.net.neurons[0][0].getActiva(x, sharedData.net.somParameters.Distance);
      BatchNeuron win = (BatchNeuron)sharedData.net.neurons[0][0];
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          if (sharedData.net.neurons[i][j].getActiva(x, sharedData.net.somParameters.Distance) < temp)
          {
            win = (BatchNeuron)sharedData.net.neurons[i][j];
            temp = sharedData.net.neurons[i][j].activacion;
          }
        }
      }

      win.voronoiVectors.Add(x);
      win.voronoiChanged = true;
      win.voronoiLabels.Add(sharedData.SelectedData.X_names[indiceDato]);
      win.voronoiActivations.Add(temp);

    }




  }
}
