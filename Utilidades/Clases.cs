using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilidades
{
  public class Linea
  {
    public Punto from;
    public Punto to;
  }

  public class Poligono
  {
    public Punto[] Points = new Punto[6];
    public String Name = "No name";
    public String Tag = null;
  }


  public class Punto
  {
    public double X;
    public double Y;
    public double Z;
    /// <summary>
    /// 
    /// </summary>
    public Punto()
    {
      X = 0;
      Y = 0;
      Z = 0;
    }

    public Punto(double xp, double yp, double zp)
    {
      X = xp;
      Y = yp;
      Z = zp;
    }
  }


  public class NeighborsNotInMyClustering
  {

    #region fileds
    private bool haveNeighborsNotInMyClustering = false;

    private ArrayList neighborsNotInMyClustering = null;

    public int i;
    public int j;
    #endregion

    #region Constructors
    public NeighborsNotInMyClustering(int i_, int j_)
    {
      i = i_;
      j = j_;
    }
    #endregion

    #region Properties
    /// <summary>
    /// List of neighbors belonging to another cluster 
    /// </summary>
    public ArrayList NeighborsNotInMyClusteringList
    {
      get { return neighborsNotInMyClustering; }
    }

    public bool HaveNeighborsNotInMyClustering
    {
      get { return haveNeighborsNotInMyClustering; }
    }

    #endregion

    #region methods
    public void addNeighborsNotInMyClustering(string neighbor)
    {
      if (neighborsNotInMyClustering == null)
        neighborsNotInMyClustering = new ArrayList();
      haveNeighborsNotInMyClustering = true;
      neighborsNotInMyClustering.Add(neighbor);
    }

    public void ClearNeighbors()
    {
      haveNeighborsNotInMyClustering = false;
      neighborsNotInMyClustering.Clear();
    }
    #endregion
  }

  /// <summary>
  /// Defines the neighbors and calculate de coords of them for a given i,j neuron
  /// </summary>
  public class Neighbors
  {

    #region fields
    private const string n1 = "n1";
    private const string n2 = "n2";
    private const string n3 = "n3";
    private const string n4 = "n4";
    private const string n5 = "n5";
    private const string n6 = "n6";
    private static ArrayList neighborList = new ArrayList(){
                    n1, n2,n3,n4,n5,n6
                };

    #endregion

    #region Constructors
    public Neighbors()
    {
      
    }
    #endregion

    #region properties

    /*          N5
             P5---P6
       *  N4/       \N6
       *   P4       P1
       *  N3\       /N1
       *     P3---P2
       *        N2
       * */
    /// <summary>
    /// P1-P2
    /// </summary>
    public string N1 { get { return n1; } }
    /// <summary>
    /// P2-P3
    /// </summary>
    public string N2 { get { return n2; } }
    /// <summary>
    /// P3-P4
    /// </summary>
    public string N3 { get { return n3; } }
    /// <summary>
    /// P4-P5
    /// </summary>
    public string N4 { get { return n4; } }
    /// <summary>
    /// P5-P6
    /// </summary>
    public string N5 { get { return n5; } }
    /// <summary>
    /// P6-P1
    /// </summary>
    public string N6 { get { return n6; } }

    /// <summary>
    /// Lista de todos los vecinos posibles
    /// </summary>
    public static ArrayList NeighborList
    {
      get {
        
        return neighborList; }
    }

    #endregion

    #region public methods

    public static Punto[] getPoints(Poligono polygon, string neighbor)
    {
      Punto[] result = null;
      switch (neighbor)
      {
        case n1:
          result = new Punto[2];
          result[0] = polygon.Points[0];
          result[1] = polygon.Points[1];
          break;
        case n2:
          result = new Punto[2];
          result[0] = polygon.Points[1];
          result[1] = polygon.Points[2];
          break;
        case n3:
          result = new Punto[2];
          result[0] = polygon.Points[2];
          result[1] = polygon.Points[3];
          break;
        case n4:
          result = new Punto[2];
          result[0] = polygon.Points[3];
          result[1] = polygon.Points[4];
          break;
        case n5:
          result = new Punto[2];
          result[0] = polygon.Points[4];
          result[1] = polygon.Points[5];
          break;
        case n6:
          result = new Punto[2];
          result[0] = polygon.Points[5];
          result[1] = polygon.Points[0];
          break;
      }
      return result;
    }

    public static int[] getNeighborCoords(int i, int j, string neighbor)
    {
      int[] result = null;
      switch (neighbor)
      {
        case n1:
          if (i % 2 == 0)//Par
          {
            result = new int[2];
            result[0] = i + 1;
            result[1] = j;
          }
          else
          {
            result = new int[2];
            result[0] = i + 1;
            result[1] = j + 1;
          }
          break;
        case n2:
          result = new int[2];
          result[0] = i;
          result[1] = j + 1;
          break;
        case n3:
          if (i % 2 == 0)//Par
          {
            result = new int[2];
            result[0] = i - 1;
            result[1] = j;
          }
          else
          {
            result = new int[2];
            result[0] = i - 1;
            result[1] = j + 1;
          }
          break;
        case n4:
          if (i % 2 == 0)//Par
          {
            result = new int[2];
            result[0] = i - 1;
            result[1] = j - 1;
          }
          else
          {
            result = new int[2];
            result[0] = i - 1;
            result[1] = j;
          }
          break;
        case n5:
          result = new int[2];
          result[0] = i;
          result[1] = j - 1;
          break;
        case n6:
          if (i % 2 == 0)//Par
          {
            result = new int[2];
            result[0] = i + 1;
            result[1] = j - 1;
          }
          else
          {
            result = new int[2];
            result[0] = i + 1;
            result[1] = j;
          }
          break;
      }
      return result;
    }

    #endregion

  }
}
