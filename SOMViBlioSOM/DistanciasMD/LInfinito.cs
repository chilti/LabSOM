using System;
using System.Linq;
using System.Text;
using System.Collections;

namespace SOMViBlioSOM.DistanciaMD
{

  [Serializable]
  public enum ArgsDistType
  {
    UNO = 1,
    MEAN = 2,
    SINGLE = 3,
    RELAXEDSINGLE = 4,
    COMPLETE = 5
  }

  /// <summary>
  /// Non metric temporal Dissimilarity index
  /// </summary>
  [Serializable]
  public class LInfinito : DistanciaMD
  {


    #region variables

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static LInfinito instancia = null;

    private Maximos maximosV1 = null;
    private Maximos maximosV2 = null;
    private double maxDiference = 0;
    private ArgsDistType argDist = ArgsDistType.RELAXEDSINGLE;

    #endregion


    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected LInfinito()
    {
      NombreDistancia = "LInfinito";
      maximosV1 = new Maximos();
      maximosV2 = new Maximos();
    }

    #endregion

    #region propiedades
    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static LInfinito Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new LInfinito();
        return instancia;
      }
    }

    public ArgsDistType ArgDistT
    {
      get { return argDist; }
      set { argDist = value; }
    }

    #endregion

    #region métodos (públicos)

    public override DistanciaMD newInstance()
    {
      return new LInfinito();
    }

    /// <summary>
    /// Calcula la distancia LInfinito entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      double distance = -1;
      ArrayList indicesIguales = new ArrayList();
      findMaxsAndIndexs(_X_, _Y_);

      //VErificar si alcanzan el máximo en el mismo indice o en varios indices
      foreach (int indexTemp in maximosV1.MaxsIndexs)
      {
        foreach (int indexTemp2 in maximosV2.MaxsIndexs)
        {
          if (indexTemp == indexTemp2)
          {
            indicesIguales.Add(indexTemp);
          }
        }
      }

      //Alcanzaron su máximo en el mismo indice o en varios indices
      if (indicesIguales.Count > 0)
      {
        distance = maxDiference;
        /*

        if(indicesIguales.Count == 1)
        {
          int indexTemp = (int)indicesIguales[0];
          distance = _X_[indexTemp] - _Y_[indexTemp];
        }else
        {
          Random r = new Random();
          int indexTemp = r.Next(indicesIguales.Count);
        }
         * */
      }
      else
      {
        distance = DistanceAlterna();
      }

      return distance;
    }

    ///// <summary>
    ///// Calcula la distancia LInfinito entre dos vectores de números flotantes.
    ///// </summary>
    ///// <param name="_X_">Primer vector de números flotantes.</param>
    ///// <param name="_Y_">Segundo vector de números flotantes.</param>
    ///// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    //public override double Calcula(double[] _X_, double[] _Y_)
    //{
    //  double distance = -1;
    //  ArrayList indicesIguales = new ArrayList();

    //  foreach (int indexTemp in maximosV1.MaxsIndexs)
    //  {
    //    foreach (int indexTemp2 in maximosV2.MaxsIndexs)
    //    {
    //      if (indexTemp == indexTemp2)
    //      {
    //        indicesIguales.Add(indexTemp);
    //      }
    //    }
    //  }
    //  if (indicesIguales.Count > 0)
    //  {
    //    if (indicesIguales.Count == 1)
    //    {
    //      int indexTemp = (int)indicesIguales[0];
    //      distance = _X_[indexTemp] - _Y_[indexTemp];
    //    }
    //    else
    //    {
    //      Random r = new Random();
    //      int indexTemp = r.Next(indicesIguales.Count);
    //    }
    //  }
    //  else
    //  {
    //    distance = DistanceAlterna();
    //  }

    //  return distance;

    //}

    /// <summary>
    /// Calcula la distancia LInfinito entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      double distance = -1;
      findMaxsAndIndexs(_X_, _Y_, componentesDefinidas);
      ArrayList indicesIguales = new ArrayList();

      foreach (int indexTemp in maximosV1.MaxsIndexs)
      {
        foreach (int indexTemp2 in maximosV2.MaxsIndexs)
        {
          if (indexTemp == indexTemp2)
          {
            indicesIguales.Add(indexTemp);
          }
        }
      }

      if (indicesIguales.Count > 0)
      {
        if (indicesIguales.Count == 1)
        {
          int indexTemp = (int)indicesIguales[0];
          distance = _X_[indexTemp] - _Y_[indexTemp];
        }
        else
        {
          Random r = new Random();
          int indexTemp = r.Next(indicesIguales.Count);
        }
      }
      else
      {
        distance = DistanceAlterna();
      }

      return distance;

    }


    private double DistanceAlterna()
    {
      double result = 1;
      switch (argDist)
      {
        case ArgsDistType.UNO:
          result = 1;
          break;
        case ArgsDistType.MEAN:
          result = MeanDistance();
          break;
        case ArgsDistType.SINGLE:
          result = SingleDistance();
          break;
        case ArgsDistType.RELAXEDSINGLE:
          result = RelaxedSingleDistance();
          break;
        case ArgsDistType.COMPLETE:
          result = CompleteDistance();
          break;
      }
      return result;
    }

    private double MeanDistance()
    {
      double promArg1 = 0;
      double promArg2 = 0;
      //Sumar todos los indices
      for (int i = 0; i < maximosV1.MaxsIndexs.Count; i++)
      {
        promArg1 = promArg1 + (int)maximosV1.MaxsIndexs[i];
      }
      for (int i = 0; i < maximosV2.MaxsIndexs.Count; i++)
      {
        promArg2 = promArg2 + (int)maximosV2.MaxsIndexs[i];
      }
      //PRomedio

      promArg1 = promArg1 / maximosV1.MaxsIndexs.Count;
      promArg2 = promArg2 / maximosV2.MaxsIndexs.Count;

      //Distancia. Valor absoluto par si el segundo es una componente mayor
      return Math.Abs(promArg1 - promArg2);
    }

    private double SingleDistance()
    {
      double min = int.MaxValue;
      for (int i = 0; i < maximosV1.MaxsIndexs.Count; i++)
      {
        for (int j = 0; j < maximosV2.MaxsIndexs.Count; j++)
        {
          double disTemp = Math.Abs((int)maximosV1.MaxsIndexs[i] - (int)maximosV2.MaxsIndexs[j]);
          if (disTemp < min)
            min = disTemp;
        }
      }

      return min;
    }

    private double RelaxedSingleDistance()
    {
      return Math.Abs((int)maximosV1.MaxsIndexs[0] - (int)maximosV2.MaxsIndexs[0]);
    }

    private double CompleteDistance()
    {
      double max = int.MinValue;
      for (int i = 0; i < maximosV1.MaxsIndexs.Count; i++)
      {
        for (int j = 0; j < maximosV2.MaxsIndexs.Count; j++)
        {
          double disTemp = Math.Abs((int)maximosV1.MaxsIndexs[i] - (int)maximosV2.MaxsIndexs[j]);
          if (disTemp > max)
            max = disTemp;
        }
      }

      return max;
    }


    /// <summary>
    /// Search for the max values in the components. If there are several maxima with the same value
    /// then this method returns all that indces
    /// </summary>
    /// <param name="_X_"></param>
    /// <returns></returns>
    public void findMaxsAndIndexs(double[] _X_, double[] _Y_)
    {
      double maxX = _X_[0]; ;
      double maxY = _Y_[0]; ;
      //Buscar máximos en cada vector
      for (int i = 0; i < _X_.Length; i++)
      {
        maxX = _X_[i] > maxX ? _X_[i] : maxX;
        maxY = _Y_[i] > maxY ? _Y_[i] : maxY;
      }

      maximosV1 = new Maximos();
      maximosV2 = new Maximos();
      //Agregar el primer elemento como el máxoimo en el vector X
      double max = _X_[0] / maxX;
      int maxIndex = 0;
      maximosV1.addMax(max, maxIndex);
      //Agregar el primer elemento como el maximo del vector Y
      double maxV2 = _Y_[0] / maxY;
      int maxIndexV2 = 0;
      maximosV2.addMax(maxV2, maxIndexV2);

      maxDiference = 0;

      for (int i = 0; i < _X_.Length; i++)
      {
        double compValueV1 = _X_[i] / maxX;
        if (compValueV1 > max)
        {
          max = compValueV1;
          maxIndex = i;
          maximosV1.ClearArrays();//Al eliminar todos los elementos de la lista se van todos los maximos anteriores
          maximosV1.addMax(max, maxIndex);
        }
        else if (compValueV1 == max)
        {
          maximosV1.addMax(compValueV1, i);
        }

        double compValueV2 = _Y_[i] / maxY;
        if (compValueV2 > maxV2)
        {
          maxV2 = compValueV2;
          maxIndexV2 = i;
          maximosV2.ClearArrays();
          maximosV2.addMax(maxV2, maxIndexV2);
        }
        else if (compValueV2 == maxV2)
        {
          maximosV2.addMax(maxV2, i);
        }

        double actualDif = _X_[i] - _Y_[i];
        if (actualDif > maxDiference)
          maxDiference = actualDif;
      }
    }

    /// <summary>
    /// Search for the max values in the components. If there are several maxima with the same value
    /// then this method returns all that indces
    /// </summary>
    /// <param name="_X_"></param>
    /// <returns></returns>
    public void findMaxsAndIndexs(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      maximosV1 = new Maximos();
      maximosV2 = new Maximos();
      double max = _X_[0];
      int maxIndex = 0;
      maximosV1.addMax(max, maxIndex);

      double maxV2 = _Y_[0];
      int maxIndexV2 = 0;
      maximosV2.addMax(maxV2, maxIndexV2);

      maxDiference = 0;

      for (int i = 0; i < componentesDefinidas.Count; i++)
      {
        double compValueV1 = _X_[(int)componentesDefinidas[i]];

        if (compValueV1 > max)
        {
          max = compValueV1;
          maxIndex = (int)componentesDefinidas[i];
          maximosV1.ClearArrays();
          maximosV1.addMax(max, maxIndex);
        }
        else if (compValueV1 == max)
        {
          maximosV1.addMax(max, (int)componentesDefinidas[i]);
        }

        double compValueV2 = _Y_[(int)componentesDefinidas[i]];

        if (compValueV2 > maxV2)
        {
          maxV2 = compValueV2;
          maxIndexV2 = (int)componentesDefinidas[i];
          maximosV2.ClearArrays();
          maximosV2.addMax(maxV2, maxIndexV2);
        }
        else if (compValueV2 == maxV2)
        {
          maximosV2.addMax(maxV2, (int)componentesDefinidas[i]);
        }

        double actualMaxDif = Math.Abs(_X_[(int)componentesDefinidas[i]] - _Y_[(int)componentesDefinidas[i]]);
        if (actualMaxDif > maxDiference)
          maxDiference = actualMaxDif;
      }
    }


    #endregion

  }

  /// <summary>
  /// Auxiliar Class for keeping the max components and their indexs
  /// </summary>
  [Serializable]
  public class Maximos
  {
    private ArrayList maxs = null;
    private ArrayList maxsIndexs = null;

    public Maximos()
    {
      maxs = new ArrayList();
      maxsIndexs = new ArrayList();
    }

    /// <summary>
    /// Maxs
    /// </summary>
    public ArrayList Maxs
    {
      get { return maxs; }
      set { maxs = value; }
    }

    /// <summary>
    /// Max indexes
    /// </summary>
    public ArrayList MaxsIndexs
    {
      get { return maxsIndexs; }
      set { maxsIndexs = value; }
    }

    /// <summary>
    /// Deletes all elements in the arraylits
    /// </summary>
    public void ClearArrays()
    {
      maxs.Clear();
      maxsIndexs.Clear();
    }

    /// <summary>
    /// Add a new max
    /// </summary>
    /// <param name="max"></param>
    /// <param name="maxIndex"></param>
    public void addMax(double max, int maxIndex)
    {
      maxs.Add(max);
      maxsIndexs.Add(maxIndex);
    }
  }
}
