using System;
using System.Collections;
using System.Data;
using System.Diagnostics;

namespace ComponentesGraficosWPF
{
  /// <summary>
  /// Summary description for Util.
  /// </summary>

  public class Util
  {
    public Util()
    {
      //
      // TODO: Add constructor logic here
      //
    }

    public static string convierteACadenaConEstosDecimales(string numero, int decimales)
    {
      string[] divididoPorPunto = numero.Split('.', ',');
      string resultado = "";
      if (divididoPorPunto.Length == 2)
      {
        if (double.Parse(numero) < 0)
          Console.WriteLine("Negativo");

        if (divididoPorPunto[1].Length > decimales)
        {
          string parteDerecha = "";
          for (int i = 0; i < decimales; i++)
          {
            parteDerecha = parteDerecha + divididoPorPunto[1][i];
          }
          resultado = divididoPorPunto[0] + "." + parteDerecha;
          // Verificar exponente
          string[] divididoPorExp = numero.Split('E');
          if (divididoPorExp.Length > 1)
          {
            resultado = resultado + 'E' + divididoPorExp[1];
          }
        }
        else
        {//Si hay menos decimales de los requeridos sele ponen todos
          resultado = numero;
        }

      }//No se dividio correctqamente la cadena
      else { return "" + numero; }
      return resultado;
    }
  }

  //public class NeighborsNotInMyClustering
  //{

  //  #region fileds
  //  private bool haveNeighborsNotInMyClustering = false;

  //  private ArrayList neighborsNotInMyClustering = null;

  //  public int i;
  //  public int j;
  //  #endregion

  //  #region Constructors
  //  public NeighborsNotInMyClustering(int i_, int j_)
  //  {
  //    i = i_;
  //    j = j_;
  //  }
  //  #endregion

  //  #region Properties
  //   /// <summary>
  //  /// List of neighbors belonging to another cluster 
  //  /// </summary>
  //  public ArrayList NeighborsNotInMyClusteringList
  //  {
  //    get { return neighborsNotInMyClustering; }
  //  }

  //  public bool HaveNeighborsNotInMyClustering
  //  {
  //    get {return haveNeighborsNotInMyClustering;}
  //  }

  //  #endregion

  //  #region methods
  //  public void addNeighborsNotInMyClustering(string neighbor)
  //  {
  //    if (neighborsNotInMyClustering == null)
  //      neighborsNotInMyClustering = new ArrayList();
  //    haveNeighborsNotInMyClustering = true;
  //    neighborsNotInMyClustering.Add(neighbor);
  //  }

  //  public void ClearNeighbors()
  //  {
  //    haveNeighborsNotInMyClustering = false;
  //    neighborsNotInMyClustering.Clear();
  //  }
  //  #endregion
  //}

  ///// <summary>
  ///// Defines the neighbors and calculate de coords of them for a given i,j neuron
  ///// </summary>
  //public class Neighbors
  //{

  //  #region fields
  //  private const string n1 = "n1";
  //  private const string n2 = "n2";
  //  private const string n3 = "n3";
  //  private const string n4 = "n4";
  //  private const string n5 = "n5";
  //  private const string n6 = "n6";
  //  private static ArrayList neighborList;
  //  #endregion

  //  #region Constructors
  //  public Neighbors()
  //  {
  //    neighborList = new ArrayList();
  //    neighborList.Add(n1);
  //    neighborList.Add(n2);
  //    neighborList.Add(n3);
  //    neighborList.Add(n4);
  //    neighborList.Add(n5);
  //    neighborList.Add(n6);
  //  }
  //  #endregion

  //  #region properties

  //  /*          N5
  //           P5---P6
  //     *  N4/       \N6
  //     *   P4       P1
  //     *  N3\       /N1
  //     *     P3---P2
  //     *        N2
  //     * */
  //  /// <summary>
  //  /// P1-P2
  //  /// </summary>
  //  public string N1 { get { return n1; } }
  //  /// <summary>
  //  /// P2-P3
  //  /// </summary>
  //  public string N2 { get { return n2; } }
  //  /// <summary>
  //  /// P3-P4
  //  /// </summary>
  //  public string N3 { get { return n3; } }
  //  /// <summary>
  //  /// P4-P5
  //  /// </summary>
  //  public string N4 { get { return n4; } }
  //  /// <summary>
  //  /// P5-P6
  //  /// </summary>
  //  public string N5 { get { return n5; } }
  //  /// <summary>
  //  /// P6-P1
  //  /// </summary>
  //  public string N6 { get { return n6; } }

  //  /// <summary>
  //  /// Lista de todos los vecinos posibles
  //  /// </summary>
  //  public ArrayList NeighborList
  //  {
  //    get { return neighborList; }
  //  }

  //  #endregion

  //  #region public methods

  //  public static System.Windows.Point[] getPoints(System.Windows.Shapes.Polygon polygon, string neighbor)
  //  {
  //    System.Windows.Point[] result = null;
  //    switch (neighbor)
  //    {
  //      case n1:
  //        result = new System.Windows.Point[2];
  //        result[0] = polygon.Points[0];
  //        result[1] = polygon.Points[1];
  //        break;
  //      case n2:
  //        result = new System.Windows.Point[2];
  //        result[0] = polygon.Points[1];
  //        result[1] = polygon.Points[2];
  //        break;
  //      case n3:
  //       result = new System.Windows.Point[2];
  //        result[0] = polygon.Points[2];
  //        result[1] = polygon.Points[3];
  //        break;
  //      case n4:
  //       result = new System.Windows.Point[2];
  //        result[0] = polygon.Points[3];
  //        result[1] = polygon.Points[4];
  //        break;
  //      case n5:
  //       result = new System.Windows.Point[2];
  //        result[0] = polygon.Points[4];
  //        result[1] = polygon.Points[5];
  //        break;
  //      case n6:
  //      result = new System.Windows.Point[2];
  //        result[0] = polygon.Points[5];
  //        result[1] = polygon.Points[0];
  //        break;
  //    }
  //    return result;
  //  }

  //  public static int[] getNeighborCoords(int i, int j, string neighbor)
  //  {
  //    int[] result = null;
  //    switch (neighbor)
  //    {
  //      case n1:
  //        if (i % 2 == 0)//Par
  //        {
  //          result = new int[2];
  //          result[0] = i + 1;
  //          result[1] = j;
  //        }
  //        else
  //        {
  //          result = new int[2];
  //          result[0] = i + 1;
  //          result[1] = j + 1;
  //        }
  //        break;
  //      case n2:
  //        result = new int[2];
  //        result[0] = i;
  //        result[1] = j + 1;
  //        break;
  //      case n3:
  //        if (i % 2 == 0)//Par
  //        {
  //          result = new int[2];
  //          result[0] = i - 1;
  //          result[1] = j;
  //        }
  //        else
  //        {
  //          result = new int[2];
  //          result[0] = i - 1;
  //          result[1] = j + 1;
  //        }
  //        break;
  //      case n4:
  //        if (i % 2 == 0)//Par
  //        {
  //          result = new int[2];
  //          result[0] = i - 1;
  //          result[1] = j - 1;
  //        }
  //        else
  //        {
  //          result = new int[2];
  //          result[0] = i - 1;
  //          result[1] = j;
  //        }
  //        break;
  //      case n5:
  //        result = new int[2];
  //        result[0] = i;
  //        result[1] = j - 1;
  //        break;
  //      case n6:
  //        if (i % 2 == 0)//Par
  //        {
  //          result = new int[2];
  //          result[0] = i + 1;
  //          result[1] = j - 1;
  //        }
  //        else
  //        {
  //          result = new int[2];
  //          result[0] = i + 1;
  //          result[1] = j;
  //        }
  //        break;
  //    }
  //    return result;
  //  }

  //  #endregion

  //}

}
