using System;
using System.Diagnostics;
using System.Threading;
using System.Collections;
using System.Collections.Generic;
using SOM.Util;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET
{
  /// <summary>
  /// Represents a Neuron.
  /// </summary>
  [Serializable]
  public class Neuron
  {
    /// <summary>
    /// vector de pesos
    /// </summary>
    public double[] w = null;
    public double w_magnitud = 0;


    /// <summary>
    /// posicion grafica
    /// </summary>
    public CVector graphicalPos = null;
    /// <summary>
    /// nombre de la neurona(posicion i,j en la red)
    /// </summary>
    public string name { get; set; } = "Noname";
    public int nameUint = 1;
    /// <summary>
    /// activacion actual
    /// </summary>
    public double activacion = 0;
    /// <summary>
    /// renglon en el arregle de neuronas
    /// </summary>
    public int ia { get; set; }
    /// <summary>
    /// columna en el que se encuantra la neurona
    /// </summary>
    public int ja { get; set; }
    /// <summary>
    /// coordenada en z
    /// </summary>		
    public int ka;
    /// <summary>
    /// si los pesos se inicializaron aleatoriamente
    /// </summary>
    public bool isRandom = false;

    public double promUM;

    /// <summary>
    /// Conjunto de Voronoi
    /// </summary>
    public List<double[]> voronoiVectors = new List<double[]>();
    public List<string> voronoiLabels = new List<string>();
    /// <summary>
    /// Asociated features
    /// </summary>
    public List<double> voronoiActivations = new List<double>();

    /// <summary>
    /// Maped labels (strings)
    /// </summary>
    public List<string> mapedLabels { get; set; } = new List<string>();
    /// <summary>
    /// Lista temporar
    /// </summary>
    public List<string> newMapedLabels = new List<string>();

    /// <summary>
    /// Arreglo de double[]
    /// </summary>
    public List<double[]> vectorOfMappedLabels  = new List<double[]>();
    /// <summary>
    /// Arreglo de double[]
    /// </summary>
    public List<double[]> vectorOfNewMappedLabels = new List<double[]>();

    /// <summary>
    /// Para mapear los indicadores
    /// </summary>
    public ArrayList mapedIndicator;// = new ArrayList();



    public double qError;


    /// <summary>
    /// 
    /// </summary>
    /// <param name="numEn"></param>
    /// <param name="i_"></param>
    /// <param name="j_"></param>
    /// <param name="maxComponentData"></param>
    /// <param name="ns"></param>
    public Neuron(int numEn, int i_, int j_, double[] maxComponentData, int height, int width)
    {
      //
      // TODO: Add constructor logic here
      //
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;
      initializeWOrderly(maxComponentData, (height + width) / 2);
      ia = i_;
      ja = j_;



    }

    /// <summary>
    /// Funciones de correcion
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i_.</param>
    /// <param name="j_">The j_.</param>

    public Neuron(int numEn, int i_, int j_)
    {
      //
      // TODO: Add constructor logic here
      //
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;

      ia = i_;
      ja = j_;
    }

    /// <summary>
    /// Funciones de correcion
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i_.</param>
    /// <param name="j_">The j_.</param>

    public Neuron(int numEn, float i_, float j_)
    {
      //
      // TODO: Add constructor logic here
      //
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;

      ia = (int)i_;
      ja = (int)j_;
    }

    public Neuron(int numEn, float i_, float j_, string name_)
    {
      //
      // TODO: Add constructor logic here
      //
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = name_;

      ia = (int)i_;
      ja = (int)j_;
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="k_">The k cordinate.</param>
    public Neuron(int numEn, int i_, int j_, int k_)
    {
      //
      // TODO: Add constructor logic here
      //
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, k_);
      name = "" + i_ + "" + j_ + "" + k_;
      ia = i_;
      ja = j_;
      ka = k_;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="wp">Weight</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="k_">The k cordinate.</param>
    public Neuron(double[] wp, int i_, int j_, int k_)
    {
      //
      // TODO: Add constructor logic here
      //
      w = wp;
      graphicalPos = new CVector(i_, j_, k_);
      name = "" + i_ + "" + j_ + "" + k_;
      ia = i_;
      ja = j_;
      ka = k_;
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="k_">The k cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public Neuron(int numEn, int i_, int j_, int k_, bool random)
    {
      //
      // TODO: Add constructor logic here
      //
      isRandom = random;
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, k_);
      name = "" + i_ + "" + j_ + "" + k_;
      ia = i_;
      ja = j_;
      ka = k_;

      if (random)
        initializeW2(i_ * j_ * k_ + j_ + k_);
      else
        initializeW();
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="k_">The k cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    /// <param name="size">The size.</param>
    public Neuron(int numEn, int i_, int j_, int k_, bool random, double size)
    {
      //
      // TODO: Add constructor logic here
      //
      isRandom = random;
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, k_);
      name = "" + i_ + "" + j_ + "" + k_;
      ia = i_;
      ja = j_;
      ka = k_;

      if (random)
        initializeW2(i_ * j_ * k_ + j_ + k_, size);
      else
        initializeW();
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    /// <param name="size">The size.</param>
    public Neuron(int numEn, int i_, bool random, double size)
    {
      //
      // TODO: Add constructor logic here
      //
      isRandom = random;
      w = new double[numEn];
      graphicalPos = new CVector(i_, 0, 0);
      name = "" + i_;
      ia = i_;
      if (random)
        initializeW2(i_, size);
      else
        initializeW();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    /// <param name="size">The size.</param>
    public Neuron(int numEn, int i_, int j_, bool random, double size)
    {
      //
      // TODO: Add constructor logic here
      //
      isRandom = random;
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;
      ia = i_;
      ja = j_;
      if (random)
        initializeW2(i_ * j_ + j_, size);
      else
        initializeW();

    }
    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public Neuron(int numEn, int i_, int j_, bool random)
    {
      //
      // TODO: Add constructor logic here
      //
      isRandom = random;
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;
      ia = i_;
      ja = j_;
      if (random)
        initializeW2(i_ * j_ + j_);
      else
        initializeW();

    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public Neuron(double[] wp, int i_, int j_)
    {

      w = wp;
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;
      ia = i_;
      ja = j_;

    }

    /// <summary>
    /// Initializes a new instance of the <see cref="Neuron"/> class.
    /// </summary>
    /// <param name="numEn">The num en.</param>
    /// <param name="i_">The i cordinate.</param>
    /// <param name="j_">The j cordinate.</param>
    /// <param name="random">if set to <c>true</c> [random].</param>
    /// <param name="data">if set to <c>true</c> [data].</param>
    public Neuron(int numEn, int i_, int j_, bool random, bool data)
    {
      //
      // TODO: Add constructor logic here
      //
      isRandom = random;
      w = new double[numEn];
      graphicalPos = new CVector(i_, j_, 0);
      name = "" + i_ + "" + j_;
      ia = i_;
      ja = j_;
      if (random)
        initializeW(random);
      else
        initializeW();

    }


    /// <summary>
    /// Calculate the neuron's activation given the datum
    /// </summary>
    /// <param name="x">The datum</param>
    /// <returns></returns>
    public virtual double getActiva(double[] x)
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

    /// <summary>
    /// Calculate the neuron's activation given the datum
    /// </summary>
    /// <param name="x">The datum</param>
    /// <returns></returns>
    public virtual double getActiva(double[] x, DistanciaMD distancia)
    {
      activacion = distancia.Calcula(this.w, x);
      return activacion;
    }

    /// <summary>
    /// Calculate the neuron's activation given the datum
    /// </summary>
    /// <param name="x">The datum</param>
    /// <returns></returns>
    public virtual double getActiva(double[] x, DistanciaMD distancia, ArrayList components)
    {
      activacion = distancia.Calcula(this.w, x, components);
      return activacion;
    }



    #region Actualización de los vectores de referencia

    /// <summary>
    /// Actualiza w con la combinacion de cohonen y la ganadora
    /// </summary>
    /// <param name="x">The x.</param>
    /// <param name="h">The h.</param>
    /// <param name="win">The win.</param>
    /// <param name="t">The t.</param>
    public void actualizaW(double[] x, double h, Neuron win, int t)
    {
      if (t < 1000)
      {
        for (int i = 0; i < x.Length; i++)
        {
          w[i] = w[i] + h * (x[i] - w[i]);
        }
      }
      else
      {
        for (int i = 0; i < x.Length; i++)
        {
          w[i] = w[i] + h * (x[i] - win.w[i]);
        }
      }
    }

    /// <summary>
    /// Actualiza los pesos restando w al dato
    /// </summary>
    /// <param name="x">El dato</param>
    /// <param name="h">El velor que dio para la vecindad</param>
    /// <param name="win">Neurona ganadora</param>
    public void actualizaWCohonen(double[] x, double h, Neuron win)
    {
      for (int i = 0; i < x.Length; i++)
      {
        w[i] = w[i] + h * (x[i] - w[i]);
      }

      if (double.NaN.Equals(w[0]))
      {
        double valo = w[0];

      }
    }

    /// <summary>
    /// Actualiza los pesos restando w al dato
    /// </summary>
    /// <param name="x">El dato</param>
    /// <param name="h">El velor que dio para la vecindad</param>
    /// <param name="win">Neurona ganadora</param>
    public void actualizaWViSOM(double[] x, double h, Neuron win, double Xi, double deltavk, double lamda)
    {
      if (this.Equals(win))
      {
        actualizaWCohonen(x, h, win);
        return;
      }


      double dvk = getDistancia(win);

      double viSOMCoe = Xi + (1 - Xi) * ((dvk / (deltavk * lamda)) - 1);
      //double viSOMCoe = ((dvk / (deltavk * lamda)) - 1);

      for (int i = 0; i < x.Length; i++)
      {
        w[i] = w[i] + h * (x[i] - win.w[i] + viSOMCoe * (win.w[i] - w[i]));
      }

      if (double.NaN.Equals(w[0]))
      {
        double valo = w[0];
        Console.WriteLine("NAN");
      }
    }

    /// <summary>
    /// Actualiza los pesos usando siempre la neurona ganadora. restando el vector de
    /// referencia de la neurona ganadora al dato para todas las neuronas
    /// </summary>
    /// <param name="x">The x.</param>
    /// <param name="h">The h.</param>
    /// <param name="win">The win.</param>
    public void actualizaWYo1(double[] x, double h, Neuron win)
    {
      for (int i = 0; i < x.Length; i++)
      {
        w[i] = w[i] + h * (x[i] - win.w[i]);
      }
    }

    /// <summary>
    /// Actualiza los pesos usando siempre la neurona ganadora. restando el vector de
    /// referencia de la neurona ganadora al dato para todas las neuronas
    /// </summary>
    /// <param name="x">The x.</param>
    /// <param name="h">The h.</param>
    /// <param name="win">The win.</param>
    /// <param name="t">The t.</param>
    public void actualizaWYo2(double[] x, double h, Neuron win, int t)
    {

      if (t < 1000)
      {
        for (int i = 0; i < x.Length; i++)
        {
          w[i] = w[i] + h * (x[i] - w[i]);
        }
      }
      else
      {
        for (int i = 0; i < x.Length; i++)
        {
          if (this.activacion != 0)
            this.w[i] = this.w[i] + h * (x[i] - w[i]) * (win.activacion / this.activacion);
          else
            this.w[i] = this.w[i] + h * (x[i] - win.w[i]);
        }
      }

      /*
       * w[i]=w[i]+h*(x[i]-w[i]*(win.w_magnitud/this.w_magnitud))
       * * */
      /*for(int i=0;i<x.Length;i++)
      {
          if(this.activacion!=0)
              this.w[i]=this.w[i]+h*(x[i]-w[i]*win.activacion/this.activacion);
          else
              this.w[i]=this.w[i]+h*(x[i]-win.w[i]);
      }*/
    }

    /// <summary>
    /// Actualizas the W.
    /// </summary>
    /// <param name="x">The x.</param>
    /// <param name="h">The h.</param>
    /// <param name="win">The win.</param>
    /// <param name="t">The t.</param>
    /// <param name="mode">The mode.</param>
    public void actualizaW(double[] x, double h, Neuron win, int t, int mode)
    {
      if (t < 5 && isRandom)
      {
        for (int i = 0; i < x.Length; i++)
        {
          w[i] = w[i] + h * (x[i] - w[i]);
        }
      }
      else
      {
        for (int i = 0; i < x.Length; i++)
        {
          w[i] = w[i] + h * (x[i] - win.w[i]);
        }
      }
    }

    #endregion

    public double getDistancia(Neuron n)
    {
      double d = 0;
      for (int i = 0; i < w.Length; i++)
      {
        d += Math.Pow((w[i] - n.w[i]), 2);
      }
      d = Math.Sqrt(d);
      return d;
    }

    /// <summary>
    /// Reset the voronoi
    /// </summary>
    public void reSetVoronio()
    {
      this.voronoiVectors.Clear();
      this.voronoiLabels.Clear();
      this.voronoiActivations.Clear();
    }

    #region Inicialización de los pesos

    private int getSeed(int i)
    {
      int seed = 1;
      DateTime ahora = DateTime.Now;
      seed = ahora.Year + ahora.Month + ahora.Day + ahora.Hour + ahora.Minute + ahora.Second + ahora.Millisecond + i;
      return seed;
    }

    private void initializeWOrderly(double[] maxComponentData, int ns)
    {
      //Posicion de la neurona respecto a la  neurona que esta en el 0,0
      double distanciaMaxima = Math.Sqrt(2.0) * ns;
      double distanciaAlOrigen = Math.Sqrt(Math.Pow(ia, 2.0) + Math.Pow(ja, 2.0));
      for (int i = 0; i < w.Length; i++)
        w[i] = (distanciaAlOrigen * maxComponentData[i]) / distanciaMaxima;
    }

    /// <summary>
    /// inicializa los pesos entre cero y uno
    /// </summary>
    public void initializeW()
    {
      /*
      w[0]=((double)ia)/5000.0;
      w[1]=((double)ja)/5000.0;
      */
      for (int i = 0; i < w.Length; i++)
        w[i] = 0;
    }
    /// <summary>
    /// inicializa los pesos entre cero y uno
    /// </summary>
    /// <param name="random">if set to <c>true</c> [random].</param>
    public virtual void initializeW(bool random)
    {
      if (random)
      {
        double size = 10.0;
        Thread.Sleep(7);
        Random ri = new Random();
        for (int i = 0; i < w.Length; i++)
          w[i] = ((double)ri.Next((int)size)) - (size / 2.0);
      }
      else
      {
        for (int i = 0; i < w.Length; i++)
          w[i] = 0;
      }
    }


    /// <summary>
    /// inicializa los pesos entre cero y uno
    /// </summary>
    /// <param name="seed">The seed.</param>
    /// <param name="size">The size.</param>
    public void initializeW2(int seed, double size)
    {
      Thread.Sleep(10);
      Random ri = new Random(getSeed(seed));
      if (w.Length == 2)
      {
        w[0] = ((double)ri.Next((int)size)) - (size / 2.0);
        w[1] = ((double)ri.Next((int)size)) - (size / 2.0);
        //Debug.WriteLine(""+w[0]);
        //Debug.WriteLine(""+w[1]);
      }
      else if (w.Length == 3)
      {
        w[0] = ((double)ri.Next((int)size)) - (size / 2.0);
        w[1] = ((double)ri.Next((int)size)) - (size / 2.0);
        w[2] = ((double)ri.Next((int)size)) - (size / 2.0);
      }
      else if (w.Length == 1)
        w[0] = ((double)ri.Next((int)size)) - (size / 2.0);
    }

    /// <summary>
    /// Initializes the w2.
    /// </summary>
    /// <param name="seed">The seed.</param>
    public void initializeW2(int seed)
    {
      //double size=1.0;
      Random ri = new Random(getSeed(seed));

      for (int i = 0; i < w.Length; i++)
      {
        w[i] = ri.NextDouble();// *size - (size / 2.0);
      }

      /*
if(w.Length==2)
{
  w[0]=((double)ri.Next((int)size))-(size/2.0);
  w[1]=((double)ri.Next((int)size))-(size/2.0);
  //Debug.WriteLine(""+w[0]);
  //Debug.WriteLine(""+w[1]);
}
else if(w.Length==3)
{
  w[0]=((double)ri.Next((int)size))-(size/2.0);
  w[1]=((double)ri.Next((int)size))-(size/2.0);
  w[2]=((double)ri.Next((int)size))-(size/2.0);
}
      else if (w.Length == 1)
          w[0] = ((double)ri.Next((int)size)) - (size / 2.0);
      */
    }


    #endregion


    #region Overriding methods
    /// <summary>
    /// Returns a <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
    /// </summary>
    /// <returns>
    /// A <see cref="T:System.String"/> that represents the current <see cref="T:System.Object"/>.
    /// </returns>
    public override string ToString()
    {
      return "Name: " + name + "\n Activation: " + activacion + "\n Reference Vector: " + w.ToString();
    }

    /// <summary>
    /// Determines whether the specified <see cref="T:System.Object"/> is equal to the current <see cref="T:System.Object"/>.
    /// </summary>
    /// <param name="obj">The <see cref="T:System.Object"/> to compare with the current <see cref="T:System.Object"/>.</param>
    /// <returns>
    /// true if the specified <see cref="T:System.Object"/> is equal to the current <see cref="T:System.Object"/>; otherwise, false.
    /// </returns>
    /// <exception cref="T:System.NullReferenceException">The <paramref name="obj"/> parameter is null.</exception>
    public override bool Equals(object obj)
    {
      if (obj is Neuron)
        return name.Equals(((Neuron)obj).name);
      throw new ArgumentException("Object is not a ANeuron");
    }

    /// <summary>
    /// Serves as a hash function for a particular type.
    /// </summary>
    /// <returns>
    /// A hash code for the current <see cref="T:System.Object"/>.
    /// </returns>
    public override int GetHashCode()
    {
      return name.GetHashCode();
    }

    /// <summary>
    /// Clones this instance.
    /// </summary>
    /// <returns></returns>
    public Neuron Clone()
    {
      return (Neuron)this.MemberwiseClone();
    }
    #endregion
  }
}
