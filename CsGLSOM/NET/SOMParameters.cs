using System;
using System.Diagnostics;
using SOMViBlioSOM.DistanciaMD;

namespace SOM.NET
{
  /// <summary>
  /// Descripción breve de LearningFactor.
  /// </summary>
  [Serializable]
  public class SOMParameters
  {
    public string somType = "Basic";
    /// <summary>
    /// Valor maximo para alfa
    /// </summary>
    public double alfaMaxValue = 0.1;
    /// <summary>
    /// Tiempo en el que alfa deja de ser constante y se vuelve descendente
    /// </summary>
    public int alfaTimeToChange = 1000;
    /// <summary>
    /// Valor del factor con el que decrece Alfa
    /// </summary>
    public double alfaValueToChange = 0.01;
    /// <summary>
    /// Si es o no Continua Alfa
    /// </summary>
    public bool alfaContinious = true;


    /// <summary>
    /// Si es o no Continua sigma
    /// </summary>
    public bool sigmaContinious = true;
    /// <summary>
    /// Tiempo en el que sigma deja de ser constante y se vuelve descendente
    /// </summary>
    public int sigmaTimeToChange = 10;
    /// <summary>
    /// divisor del radio
    /// </summary>
    public double initialRadius = 2.0;
    public double radiusAfterChange = 2.0;


    public bool allowSigmaMinorToOne = false;

    /// <summary>
    /// Numero de iteraciones. Se tiene que poner le numero maximo de iteraciones
    /// en el el prececo
    /// </summary>
    public long MaxIter = 30;
    /// <summary>
    /// Variable en el que se guarda el numero de la funcion seleccionada
    /// </summary>
    public int selectedFunction = 0;

    //Parámetros para ViSOM
    private double Xi = 1; //Empieza en 1 y termina en cero
    public double lamda = 1.5;

    public DistanciaMD distance = Euclidiana.Instancia;

    /// <summary>
    /// Constructor
    /// </summary>
    public SOMParameters()
    {
      //
      // TODO: agregar aquí la lógica del constructor
      //

    }

    public DistanciaMD Distance
    {
      get
      {
        return distance;
      }
      set { distance = value; }
    }

    /// <summary>
    /// Calcula el factor de aprendizaje para el tiempo t
    /// </summary>
    /// <param name="t">Tiepo actual</param>
    /// <returns>El valor para el factor de aprendizaje</returns>
    public double getLearningF(int t)
    {
      if (alfaContinious)
        return alfaMaxValue * (1 - ((double)t) / ((double)(MaxIter + 1)));
      else
      {
        if (t < alfaTimeToChange)
        {
          //return alfaMaxValue;
          return alfaMaxValue * (1 - ((double)t) / ((double)alfaTimeToChange));
        }
        else
        {
          return alfaValueToChange;
        }
      }
    }

    /// <summary>
    /// Devuelve el parámetro Xi
    /// </summary>
    /// <param name="t"></param>
    /// <returns></returns>
    public double getXi(int t)
    {
      if (t > 0)
        Xi = (1 - ((double)t) / ((double)MaxIter));

      return Xi;
    }



    /// <summary>
    /// Devuelve el el radio de la vecindad actual
    /// Sigma depende del tiempo
    /// </summary>
    /// <param name="t">El tiempo actual</param>
    /// <param name="mode">Si se hace decrece de manera continua o no</param>
    /// <returns>El valor de Sigma</returns>
    public double getSigma(int t, double ns)
    {
      double result = 1;
      double sigmaMax = ns / (initialRadius);
      if (sigmaContinious)
      {
        //result = (sigmaMax) * (Math.Pow(1/sigmaMax, (t- 1) / (MaxIter -1)));
        result = (ns / (initialRadius)) * (1 - ((double)t) / (((double)MaxIter)));
        if (result < radiusAfterChange && !allowSigmaMinorToOne)
          result = radiusAfterChange;
      }
      else
      {

        if (t < sigmaTimeToChange)
        {
          result = (sigmaMax) * (Math.Pow(1 / sigmaMax, (t - 1) / (sigmaTimeToChange - 1)));
          //result = (ns / (radiusAfterChange)) * (1 - ((double)t) / (((double)sigmaTimeToChange+1)));
          //result = (ns)/initialRadius;
        }
        else
        {
          //Hacer decreser a sigma linealmente a uno
          //result = (ns / (radiusAfterChange)) * (1 - ((double)t) / (((double)MaxIter)));
          //if (result < 1 && !allowSigmaMinorToOne)
          //{
          //  result = 1;
          //}

          result = 1;
        }
      }
      return result;
    }


  }
}
