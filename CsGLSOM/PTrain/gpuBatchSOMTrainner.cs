using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SOM.NET;
using SOM.NET.Batch;
using Cudafy;
using Cudafy.Host;
using Cudafy.Translator;
using Cudafy.DynamicParallelism;


namespace SOM.PTrain
{
  public class gpuBatchSOMTrainner: BatchSOMTrainer
  {
   
    CudafyModule km;
    GPGPU gpu;  

    [Cudafy]
    static float[, ,] W_d;
    static float[, ,] W_host;
    [Cudafy]
    static float[,] X_d;
    float[,] X_host;

    
    [Cudafy]
    static float[, ,] distances_d;
    static float[, ,] distances_host;

    [Cudafy]
    static int[,] ganadora_d;
    static int[,] ganadora_host;


    /// <summary>
    /// Constructor
    /// </summary>
    public gpuBatchSOMTrainner()
    {
      algorithm = "gpuBatch";
      km = CudafyTranslator.Cudafy();
      gpu = CudafyHost.GetDevice(CudafyModes.Target);
      gpu.LoadModule(km);
    }

    //W[i,j,k] almacena la neurona i,j y el vector de pesos
    //X[i,j] almacena los datos
    //distancias[dato,i,j] distancia de la neurona ij al dato
    //ganadora[dato,neurona] N x 2 ganadora[dato,0] reglon,  ganadora[dato,1]

    [Cudafy]
    public static void ganadorasKernel(GThread thread)
    {
      //Indice del hilo dentro del bloque. Corresponde al indice del dato.
      int dataIndex = thread.threadIdx.x + thread.blockDim.x * thread.blockIdx.x;
     
        //1. Lanzar el grid para calcular las distancias
       
         //2. Determinar la neurona ganadora con un doble loop. Alternativamente determinar la neurona con reducción en distancesKernel 
        float minDistance = distances_d[dataIndex, 0, 0];
        int[] WinnerNeuron = { 0, 0 };
        for(int i = 0; i <  W_d.GetLength(0); i++)
        {
          for(int j = 0; j < W_d.GetLength(1); j++)
          {
            if(distances_d[dataIndex,i,j] < minDistance)
            {//new winner
              minDistance = distances_d[dataIndex, i, j];
              WinnerNeuron[0] = i;
              WinnerNeuron[1] = j;
            }
          }
        }
        ganadora_d[dataIndex, 0] = WinnerNeuron[0];
        ganadora_d[dataIndex, 1] = WinnerNeuron[1];

        //Esperar a todos los hilos para tener la neurona ganadora para cada dato
        thread.SyncThreads();
    }
    
    [Cudafy]
    public static void distancesKernel(GThread thread, int iter, int dataIndex)
    {
      int dataSize = X_d.GetLength(1);    
      //Este kernel será lanzado con  n x m bloques de un solo hilo.
      int i = thread.blockIdx.x;
      int j = thread.blockIdx.y;    
      //Se calcula la distancia en este hilo. Otra opcion es llamar aqui cublas
      euclidianPowDifDistances(i, j, dataIndex);
      //Esperar a que todas las neuronas hayan calculado su distancia con el dato
      thread.SyncThreads();
    }

    [Cudafy]
    public static void euclidianPowDifDistances(int i, int j, int dataIndex)
    {
      int dataSize = X_d.GetLength(1);
      float temp = 0;
      for (int k = 0; k < dataSize; k++)
      {
        //result[i] = GMath.Pow((a[i] - b[i]), 2);
       temp += GMath.Pow((W_d[i,j,k] - X_d[dataIndex, k]), 2);      
      }
      distances_d[dataIndex, i, j] += temp;
    }

    /// <summary>
    /// Entrena la red
    /// </summary>
    public override void train(System.ComponentModel.BackgroundWorker worker, System.ComponentModel.DoWorkEventArgs e)
    {
      //N es el número de datos
      /**
       * 1. (Grid Datos) Ejecutar un kernel con N/512 Blocks de 512 hilos. Esto paralelisa en los datos. Enviar como
       * pará,etro  el número de iteraciones.
       * 2. (Grid Malla) Dentro de cada hilo ejecutar otro kernel con n x m bloques de un solo hilo. Esto cubrirá todas las neuronas.
    
       * La suma calcularla en el kernel padre. 
       * 
       * 
       * **/
      initDeviceMemry();
      quantizatioError = new ArrayList();
      for (int t = t_step; t < sharedData.net.iter - 1; t++)
      {
        stepAllSamples(t);
        calculateError();
        worker.ReportProgress((int)((t / sharedData.net.iter) * 100), "" + t);
        if (worker.CancellationPending)
        {
          e.Cancel = true;
          break;
        }
      }
      
      somEval.calculateIndividualsErrors(sharedData.net);
      t_step = 0;
      i_step = 0;
      sharedData.training = false;
    }

    private void copyDataToX_Host(double[][] X)
    {
      for (int i = 0; i < X.Length; i++)
      {
        for (int j = 0; j < X[i].Length; j++)
        {
          X_host[i, j] = (float)X[i][j];
        }
      }  
    }

    private void copyNet_WtoW_h(Net net)
    {
      for (int j = 0; j < net.width; j++)
      {
        for (int i = 0; i < net.height; i++)
        {
          for (int k = 0; k < sharedData.X.Length; k++)
          {
            W_host[i, j, k] = (float)net.neurons[i][j].w[k];
          }
        }
      }
    }

    private void copyW_hTo_Net_W(Net net)
    {      
      for (int j = 0; j < net.width; j++)
      {
        for (int i = 0; i < net.height; i++)
        {
          for (int k = 0; k < sharedData.X.Length; k++)
          {          
            net.neurons[i][j].w[k] = (double) W_host[i, j, k];
          }
        }
      }      
    }

    private void initDeviceMemry()
    {
      int N = sharedData.X.Length;
      int width = sharedData.net.width;
      int height = sharedData.net.height;
      int size =  sharedData.X[0].Length;
      //Crear datos en el host     
      X_host = new float[N, size];
      copyDataToX_Host(sharedData.X);
      X_d = gpu.CopyToDevice(X_host);

      //Crear pesos
      W_host = new float[width, height, size];
      copyNet_WtoW_h(sharedData.net);      
      W_d = gpu.CopyToDevice(W_host);

      //distances_d
      distances_host = new float[N, width, height];
      distances_d = gpu.Allocate(distances_host);
      
      //ganadora_d
      ganadora_host = new int[N, 2];
      ganadora_d = gpu.Allocate(ganadora_host);
    }


    public override void stepAllSamples(int t)
    {
      cleanVoronois();
      int N = sharedData.X.Length;
      //Ejecutar kernel
      gpu.Launch(N / 512, 512, "ganadorasKernel");

      //Generar voronois
      for(int i = 0; i < ganadora_host.GetLength(0); i++)
      {
        BatchNeuron win = (BatchNeuron)sharedData.net.neurons[ganadora_host[i, 0]][ganadora_host[i, 1]];
        win.voronoiVectors.Add(sharedData.X[i]);
      }
     // copyWToHost(sharedData.net, sharedData.net.width, sharedData.net.height, sharedData.X.Length);

      calculateXVoronoi();
      actualizaRed(t);
      i_step = 0;
      t_step += 1;
    }    

  }
}
