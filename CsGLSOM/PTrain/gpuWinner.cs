using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SOM.NET;
using Cudafy;
using Cudafy.Host;
using Cudafy.Translator;
using Cudafy.Maths.BLAS;

namespace SOM.PTrain
{
  

  public class gpuWinner: IWinner
  {
    public gpuWinner()
    {

    }

    /// <summary>
    /// Calcula la distancia del dato a todos las neuronas
    /// </summary>
    /// <param name="W"></param>
    /// <param name="x"></param>
    /// <returns></returns>
    public double[][] calculateDistance(double[][] W, double[] x)
    {
      GPGPU gpu = CudafyHost.GetDevice(CudafyModes.Target);
      // Create GPGPUBLAS (CUBLAS Wrapper)
           GPGPUBLAS blas = GPGPUBLAS.Create(gpu);

      double[][] result = null;
      //sum(W.^2)-(2W*x')+(ones(nn,1)*(x*x'))

      //(2W*x') nm x N * N x 1
      
      return result;
    }

   
   

    public static void Execute()
    {
      CudafyModule km = CudafyTranslator.Cudafy();

      GPGPU gpu = CudafyHost.GetDevice(CudafyModes.Target);
      gpu.LoadModule(km);

     
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="thread"></param>
    /// <param name="W"></param>
    /// <param name="W2"></param>
    /// <param name="size"></param>
    [Cudafy]
    public static void cuadradoDeCadaEntrada(GThread thread, float[] W, float[] W2, float[] dosW, float[] x, int size)
    {      
      int tid = thread.threadIdx.x + thread.blockDim.x * thread.threadIdx.x;
      if(tid<size)
      {
        W2[tid] = W[tid] * W[tid];
      }


    }
  }
}
