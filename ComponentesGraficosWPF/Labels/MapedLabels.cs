using System;
using System.Drawing;
using System.Collections;
using System.Linq;
using System.Text;


namespace ComponentesGraficosWPF.Labels
{
  /// <summary>
  /// A collection of labelSet
  /// </summary>
  [Serializable]
  public class MapedLabels : System.Collections.CollectionBase
  {

    #region variables

    private static MapedLabels instancia = null;

    #endregion

    #region Constructores


    public MapedLabels()
    {

    }
    #endregion

    #region Propiedades

    public static MapedLabels Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new MapedLabels();
        return instancia;
      }
      set { instancia = value; }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// Adds a set of labels to the collection
    /// </summary>
    /// <param name="labelS">The LabelSet to be added</param>
    public virtual void Add(LabelSet labelS)
    {
      this.List.Add(labelS);
    }

    /// <summary>
    /// Remove the first apearence of the specified LAbelSet
    /// </summary>
    /// <param name="labelS">The LAbelSet</param>
    public virtual void Remove(LabelSet labelS)
    {
      this.List.Remove(labelS);
    }

    /// <summary>
    /// Returns the LabelSet at this index
    /// </summary>
    /// <param name="index">The index</param>
    /// <returns>The LabelSet at this index</returns>
    public virtual LabelSet this[int index]
    {
      get { return (LabelSet)this.List[index]; }
    }

    /// <summary>
    /// Verify by name if this collection has a set with the given name
    /// </summary>
    /// <param name="labelName"></param>
    /// <returns></returns>
    public bool Contains(string labelName)
    {
      bool result = false;
      foreach (LabelSet lb in this)
      {
        if (lb.LabelSetName.Equals(labelName))
          return true;
      }
      return result;
    }

    #endregion

  }
}
