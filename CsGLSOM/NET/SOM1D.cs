using System;
using System.Data;
using System.Diagnostics;

using SOM.Util;

namespace SOM.NET
{
  /// <summary>
  /// SOM 1D
  /// </summary>
  public class SOM1D
  {
    /// <summary>
    /// minimo promedio UMatrix
    /// </summary>
    public double minUM;
    /// <summary>
    /// maximo promedio umatrix
    /// </summary>
    public double maxUM;
    /// <summary>
    /// arreglo de neuronas
    /// </summary>
    public int maxFrec;
    public Neuron[] neurons = null;
    /// <summary>
    /// neuronas de entrada
    /// </summary>
    public int ne;
    public int ns;
    /// <summary>
    /// Numero de veces que se han presentado los ejemplos
    /// </summary>
    public int iterAllSamples;
    /// <summary>
    /// Total de iteraciones a realiza
    /// </summary>
    public int iter;
    public int iterOneSample;

    public int sigmaMo = 0;
    /// <summary>
    /// Initializes a new instance of the <see cref="SOM1D"/> class.
    /// </summary>
    /// <param name="numNE">The num NE.</param>
    /// <param name="numNS">The num NS.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    /// <param name="size">The size.</param>
    public SOM1D(int numNE, int numNS, bool random, double size)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;
      ns = numNS;
      neurons = new Neuron[numNS];
      //inicializa cada neurona
      for (int i = 0; i < numNS; i++)
      {
        neurons[i] = new Neuron(numNE, i, random, size);
      }
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="SOM1D"/> class.
    /// </summary>
    /// <param name="numNE">The num NE.</param>
    /// <param name="numNS">The num NS.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public SOM1D(int numNE, int numNS, bool random)
    {
      //
      // TODO: Add constructor logic here
      //
      //inicializa el arrglo de neuronas
      ne = numNE;
      ns = numNS;
      neurons = new Neuron[numNS];
      //inicializa cada neurona
      for (int i = 0; i < numNS; i++)
      {
        neurons[i] = new Neuron(numNE, i, random, 5);
      }
    }


    /// <summary>
    /// Actualizas the W.
    /// </summary>
    /// <param name="win">The win.</param>
    /// <param name="x">The x.</param>
    /// <param name="t">The t.</param>
    public void actualizaW(Neuron win, double[] x, int t)
    {
      double alfa = getLearningF(t);
      double sigma = getSigma(t, sigmaMo);
      for (int i = 0; i < ns; i++)
      {
        if (win != null && neurons[i] != null)
        {
          double dif = getDiference(win, neurons[i]);
          //	if( Math.Sqrt(dif) <= sigma)
          //	{
          double h = alfa * Math.Exp(-(dif) / (2 * Math.Pow(sigma, 2.0)));
          //Debug.WriteLine("h: "+h);
          neurons[i].actualizaW(x, h, win, t);
          //	}
        }
        else
          Debug.WriteLine("" + win + " \n " + neurons[i]);

      }
    }

    /// <summary>
    /// Gets the diference.
    /// </summary>
    /// <param name="win">The win.</param>
    /// <param name="other">The other.</param>
    /// <returns></returns>
    private double getDiference(Neuron win, Neuron other)
    {
      //||win-other||2  ||ri - rc||2
      //return (Math.Sqrt(win.w[0]-other.w[0])+ Math.Sqrt(win.w[1]-other.w[1]));
      //return (Math.Pow((win.ia-other.ia),2)+ Math.Pow((win.ja-other.ja),2));
      double dif = ((CVector)(win.graphicalPos - other.graphicalPos)).magnitude2();
      return dif;
    }

    private double getLearningF(int t)
    {
      //return (1/((double)(t+1)));
      if (t < 1000)
        return 0.9;//*(1-((double)t)/10000.0);
      else
        return 0.2 * (1 - ((double)t) / ((double)iter));
      //return 0.2*(1-((double)t)/1000);
    }


    /// <summary>
    /// Gets the sigma.
    /// </summary>
    /// <param name="t">The t.</param>
    /// <param name="mode">The mode.</param>
    /// <returns></returns>
    private double getSigma(int t, int mode)
    {
      double result = 1;
      double r = (double)this.ns;
      switch (mode)
      {
        case 0:
          result = (ns / ((double)(iterAllSamples + 1)));
          //result= r-((double)t/10.0);
          /*
            if(result<1)
            {
              result=1;
              //Debug.WriteLine("t: "+t+" "+r);
            }*/
          break;
        case 1:
          if (t < 1000)
            result = ((double)ns) / 2.0;
          else
          {
            result = ((double)ns / 2.0) - iterAllSamples;
            if (result < 1)
            {
              result = 1;
            }
          }

          break;
      }
      return result;
    }

    /// <summary>
    /// Calcula las activaciones de todas las neuronas
    /// y devuelve la ganadora
    /// </summary>
    /// <param name="x">The x.</param>
    /// <returns></returns>
    public Neuron getWinner(double[] x)
    {
      double temp = neurons[0].getActiva(x);
      Neuron win = neurons[0];
      for (int i = 0; i < ns; i++)
      {

        if (neurons[i].getActiva(x) < temp)
        {
          win = neurons[i];
          temp = neurons[i].activacion;
        }

      }
      return win;
    }

  }
}
