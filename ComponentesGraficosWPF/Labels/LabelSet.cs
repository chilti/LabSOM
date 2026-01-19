using System;
using System.Drawing;
using System.Collections;
using System.Collections.Generic;


namespace ComponentesGraficosWPF.Labels
{
  [Serializable]
  public class LabelSet : System.Collections.CollectionBase
  {

    #region variables
    /// <summary>
    /// The font in which the labels are drawn
    /// </summary>
    Font font = new Font("Arial", 16);
    /// <summary>
    /// The color in which the labes are drawn
    /// </summary>
    Color fontColor = SystemColors.InfoText;

    private bool drawLabelSet = true;

    private bool drawn = false;

    private ArrayList specialLabels = new ArrayList();
    private string[] singleList;
    private string labelSetName = "no name";

    private int maxNoLabelToDraw = 1;

    /// <summary>
    /// Original list of labels. It is asumen used to determine the order of a profile path
    /// </summary>
    public string[] LabelsList = null;
  
    


    #endregion

    #region Properties
    /// <summary>
    /// Original list of labels. It is asumen used to determine the order of a profile path
    /// 
    /// </summary>
    public string[] LabelsListP
    {
      get { return LabelsList; }
      set { LabelsList = value;        
      }
    }

    public Color[] Colors { get; set; }
    /// <summary>
    /// 
    /// </summary>
    public Font LabelSetFont
    {
      get { return font; }
      set { font = value; }
    }

    public Color LabelSetColorFont
    {
      get { return fontColor; }
      set { fontColor = value; }
    }

    /// <summary>
    /// Gets and set if this set of labels is drawn
    /// </summary>
    public bool DrawLabelSet
    {
      get { return drawLabelSet; }
      set { drawLabelSet = value; }
    }

    /// <summary>
    /// Gets and set if this set of labels have been drawn
    /// </summary>
    public bool Drawn
    {
      get { return drawn; }
      set { drawn = value; }
    }

    /// <summary>
    /// Gets and sets the name of this set of labels
    /// </summary>
    public string LabelSetName
    {
      get { return labelSetName; }
      set { labelSetName = value; }
    }


    /// <summary>
    /// Gets and sets the name of this set of labels
    /// </summary>
    public int MaximunNumberLabelsToDraw
    {
      get { return maxNoLabelToDraw; }
      set { maxNoLabelToDraw = value; }
    }

    //public int Count
    //{
    //  get { return this.List.Count; }
    //}

    #endregion

    #region Constructors

    public LabelSet(List<string>[][] labelsParam, Font fontParam, Color fontColorParam)
    {

      for (int i = 0; i < labelsParam.Length; i++)
      {
        this.Add(labelsParam[i]);
      }
      font = fontParam;
      fontColor = fontColorParam;
      this.Colors = null;
    }

    public LabelSet(List<string>[][] labelsParam, string name)
    {

      for (int i = 0; i < labelsParam.Length; i++)
      {
        this.Add(labelsParam[i]);
      }

      labelSetName = name;
      this.Colors = null;
    }

    public LabelSet(List<string>[][] labelsParam, string name, Color[] colors_, string[] labelToMap)
    {

      for (int i = 0; i < labelsParam.Length; i++)
      {
        this.Add(labelsParam[i]);
      }
      singleList = labelToMap;
      labelSetName = name;
      this.Colors = colors_;
    }

    #endregion

    #region public methods

    /// <summary>
    /// Tries to find the color asigned to this label. If not, returns the font color asigned to the set
    /// </summary>
    /// <param name="label"></param>
    /// <returns></returns>
    public Color getFontColor(string label)
    {
      Color result = this.fontColor;
      if (Colors != null)
      {
        for (int i = 0; i < singleList.Length; i++)
        {
          if (label.Equals(singleList[i]))
          {
            result = Colors[i];
            return result;
          }
        }
      }
      return result;
    }



    public void addSpecialFont(int i, int j, Font fontParam, Color fontColorParam)
    {
      SpecialLabel specialL = new SpecialLabel(i, j, fontParam, fontColorParam);
      specialLabels.Add(specialL);
    }

    public virtual void Add(List<string>[] temp)
    {
      this.List.Add(temp);
    }

    public virtual List<string>[] this[int index]
    {
      get { return (List<string>[])this.List[index]; }
    }

    #endregion

  }
  [Serializable]
  class SpecialLabel
  {
    /// <summary>
    /// row in the array of labels
    /// </summary>
    public int i;
    /// <summary>
    /// column in the array of labels
    /// </summary>
    public int j;
    /// <summary>
    /// Selected font for this label
    /// </summary>
    public Font font;
    /// <summary>
    /// Selected color font for this label
    /// </summary>
    public Color fontColor;

    public SpecialLabel(int ip, int jp, Font fontParam, Color fontColorParam)
    {
      i = ip;
      j = jp;
      font = fontParam;
      fontColor = fontColorParam;
    }
  }

  /// <summary>
  /// 
  /// </summary>
  [Serializable]
  class LabelPositions : System.Collections.CollectionBase
  {
    public virtual void Add(ArrayList[] temp)
    {
      this.List.Add(temp);
    }

    public virtual ArrayList[] this[int index]
    {
      get { return (ArrayList[])this.List[index]; }
    }
  }
}
