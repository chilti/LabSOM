using System;

namespace SOM.NET.Batch
{
  /// <summary>
  /// Descripción breve de LearningFactor.
  /// </summary>
  [Serializable]
  public class BatchSOMParameters : SOMParameters
  {
    /// <summary>
    /// Valor maximo para alfa
    /// </summary>
    public new double alfaMaxValue = 0.9;
    /// <summary>
    /// Tiempo en el que alfa deja de ser constante y se vuelve descendente
    /// </summary>
    public new int alfaTimeToChange = 1;
    /// <summary>
    /// Valor del factor con el que decrece Alfa
    /// </summary>
    public new double alfaValueToChange = 0.02;
    /// <summary>
    /// Si es o no Continua Alfa
    /// </summary>
    public new bool alfaContinious = false;


    /// <summary>
    /// Si es o no Continua sigma
    /// </summary>
    public new bool sigmaContinious = false;
    /// <summary>
    /// Tiempo en el que sigma deja de ser constante y se vuelve descendente
    /// </summary>
    public new int sigmaTimeToChange = 1;
    /// <summary>
    /// divisor del radio
    /// </summary>
    public double sigmaDivRadio = 2.0;

    public bool normalizeBatch = false;

    /// <summary>
    /// Numero de iteraciones. Se tiene que poner le numero maximo de iteraciones
    /// en el el prececo
    /// </summary>
    public new long MaxIter = 20;
    /// <summary>
    /// Variable en el que se guarda el numero de la funcion seleccionada
    /// </summary>
    public new int selectedFunction = 0;

    /// <summary>
    /// Constructor
    /// </summary>
    public BatchSOMParameters()
    {
      //cordinate
      // TODO: agregar aquí la lógica del constructor
      //
      somType = "Batch";
    }

    /// <summary>
    /// Calcula el factor de aprendizaje para el tiempo t
    /// </summary>
    /// <param name="t">Tiepo actual</param>
    /// <returns>El valor para el factor de aprendizaje</returns>
    public double getLearningF(int t)
    {
      if (alfaContinious)
        return alfaMaxValue * (1 - ((double)t) / ((double)MaxIter));
      else
      {
        if (t < alfaTimeToChange)
          return alfaMaxValue * (1 - ((double)t) / ((double)alfaTimeToChange));
        else
          //return alfaValueToChange*(1-((double)t)/((double)MaxIter));		
          return alfaValueToChange;
      }
    }



    /// <summary>
    /// Devuelve el el radio de la vecindad actual
    /// Sigma depende del tiempo
    /// </summary>
    /// <param name="t">El tiempo actual</param>
    /// <param name="ns"></param>
    /// <returns>El valor de Sigma</returns>
    public double getSigma(int t, double ns)
    {
      double result = 1;
      if (sigmaContinious)
      {
        result = (ns / ((double)(t + 1)));
        if (result < 1)
        {
          result = 1;
        }
      }
      else
      {
        if (t < sigmaTimeToChange)
          result = (ns) / sigmaDivRadio;
        else
        {
          result = (ns / (sigmaDivRadio)) * (1 - ((double)t + 1.0 - sigmaTimeToChange) / (((double)MaxIter / 2.0)));
          if (result < 1)
          {
            result = 1;
          }


        }
      }
      return result;
    }


  }
}
