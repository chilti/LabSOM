using System;
using System.Collections;
using System.ComponentModel;
using System.Windows.Media;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using ComponentesGraficosWPF.Labels;
using ComponentesGraficosWPF;
using Utilidades;
using System.IO.Ports;
using System.Drawing;
using System.Windows.Markup;
using System.Security.Cryptography;


namespace LabSOM2D.Controls
{


  public partial class UCtrlMapaComponenteH : UserControl
  {
    public double valorMaximo;
    public double valorMinimo;

    /// <summary>
    /// 
    /// </summary>
    public bool valorMedioGlobalBool = false;
    /// <summary>
    /// Valor medio global
    /// </summary>
    public double valorMedioGlobal = 0;

    //private int[] lowerColor = { Colors.LightGreen.R, Colors.LightGreen.G, Colors.LightGreen.B};
    //private int[] middleColor = { Colors.Yellow.R, Colors.Yellow.G, Colors.Yellow.B };
    //private int[] upperColor = { Colors.Red.R, Colors.Red.G, Colors.Red.B };

    public int[] lowerColor = { 0, 255, 0, 255 };
    public int[] middleColor = { 255, 255, 0, 255 };
    public int[] upperColor = { 255, 0, 0, 255 };

    public int[] customlowerColor = { 0, 99, 65, 255 };
    public int[] custommiddleColor = { 255, 255, 255, 255 };
    public int[] customupperColor = { 200, 16, 46, 255 };


    private System.Windows.Media.Color green = Colors.LightGreen;
    private System.Windows.Media.Color yellow = Colors.Yellow;
    private System.Windows.Media.Color red = Colors.Red;

    private double valorMedio;
    private System.Windows.Media.Color[][] colores = null;
    private string nombreComponente = "No name";
    /// <summary>
    /// Component position in the vectors
    /// </summary>
    private int noComponent = -1;
    private double[][] valoresColoresOriginal;
    private double[][] valoresColoresLog = null;
    private int height;
    private int width;
    private bool invertColors = false;
    private int decimales = 3;

    private double[][] opacity = null;

    private double[][] minMeanMaxOriginalData = null;
    private double[][] minMeanMaxNetWeights = null;


    //Opacidad
    private double minOpacity = 1;
    private double lastMinOpacity = 1;

    public delegate void SelectedNeuronEventHandler(object sender, SelectedNeuronEventArgs e);
    public event SelectedNeuronEventHandler selectedNeuronEvent;

    private bool logarithm = false;
    private MapedLabels mapedLabels = null;

    private bool multiplyBy100 = false;

    public UCtrlMapaComponenteH()
    {
      InitializeComponent();
      uCtrlMallaHexagonal1.IsComponentMap = true;
      WhiteCeroValue = false;
      lowerColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)customlowerColor[3], (byte)customlowerColor[0], (byte)customlowerColor[1], (byte)customlowerColor[2]);
      middleColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)custommiddleColor[3], (byte)custommiddleColor[0], (byte)custommiddleColor[1], (byte)custommiddleColor[2]);
      upperColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)customupperColor[3], (byte)customupperColor[0], (byte)customupperColor[1], (byte)customupperColor[2]);
    }

    public UCtrlMapaComponenteH(int NoComp, double[][] minMeanMaxOriginalData_, double[][] minMeanMaxNetWeights_, bool sB)
    {
      InitializeComponent();
      uCtrlMallaHexagonal1.IsComponentMap = true;
      WhiteCeroValue = false;

      noComponent = NoComp;
      minMeanMaxOriginalData = minMeanMaxOriginalData_;
      minMeanMaxNetWeights = minMeanMaxNetWeights_;
      showBar(sB);

      setReferenceTextWieghts();
      setReferenceTextData();

      lowerColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)customlowerColor[3], (byte)customlowerColor[0], (byte)customlowerColor[1], (byte)customlowerColor[2]);
      middleColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)custommiddleColor[3], (byte)custommiddleColor[0], (byte)custommiddleColor[1], (byte)custommiddleColor[2]);
      upperColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)customupperColor[3], (byte)customupperColor[0], (byte)customupperColor[1], (byte)customupperColor[2]);

    }

    public bool ValorMedioGlobalBool
    {
      get { return valorMedioGlobalBool; }
      set {
        valorMedioGlobalBool = value;
        updateMap();
        updateMinMaxText();
      }
    }

    public int[] LowerColor
    {
      get { 
        if (customColorsToolStripMenuItem.Checked)
        {
          return customlowerColor;
        }
        else
        {
          return lowerColor;
        }
      }
      set {
        customlowerColor = value;
      }
     }

    public int[] MiddleColor
    {
      get
      {
        if (customColorsToolStripMenuItem.Checked)
        {
          return custommiddleColor;
        }
        else
        {
          return middleColor;
        }
      }
      set
      {
        custommiddleColor = value;
      }
    }

    public int[] UpperColor
    {
      get
      {
        if (customColorsToolStripMenuItem.Checked)
        {
          return customupperColor;
        }
        else
        {
          return upperColor;
        }
      }
      set
      {
        customupperColor = value;
      }
    }



    private void showBar(bool sb)
    {
      uCtrlBarraComponentes1.Opacity = sb ? 1 : 0;
    }

    /// <summary>
    /// Sets the min, mean and max in the in the text box
    /// </summary>
    private void setReferenceTextWieghts()
    {
      if (minMeanMaxNetWeights != null && noComponent != -1)
      {
        string minT = ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + minMeanMaxNetWeights[noComponent][0], decimales);
        string meanT = ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + minMeanMaxNetWeights[noComponent][1], decimales);
        string maxT = ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + minMeanMaxNetWeights[noComponent][2], decimales);
        toolStripTextBox_Referencia.Text = "" + minT + "," + meanT + "," + maxT;
        toolStripTextBoxManualRange.Text = "" + minT + "," + meanT + "," + maxT;
      }
    }

    private void setReferenceTextData()
    {
      if (minMeanMaxOriginalData != null && noComponent != -1)
      {
        string minT = ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + minMeanMaxOriginalData[noComponent][0], decimales);
        string meanT = ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + minMeanMaxOriginalData[noComponent][1], decimales);
        string maxT = ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + minMeanMaxOriginalData[noComponent][2], decimales);
        toolStripTextBoxOriginalData.Text = "" + minT + "," + meanT + "," + maxT;
      }
    }

    #region Properties

    public bool MultiplyBy100
    {
      set { multiplyBy100 = value;
        updateMinMaxText();
      }
    }

    public bool WhiteCeroValue
    {
      set;
      get;
    }
    public string ValorMaximoS
    {
      get
      {
        float factor = 1;
        if (multiplyBy100)
          factor = 100;

        if (dataReferenceLabelsToolStripMenuItem.Checked)          
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + setedMax*factor, decimales);
        else
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + valorMaximo * factor, decimales);
      }      
    }
    public double ValorMaximo
    {
      get
      {
        if (dataReferenceLabelsToolStripMenuItem.Checked)
          return setedMax;
        else
          return valorMaximo;
      }      
    }
    public string ValorMinimoS
    {
      get
      {
        float factor = 1;
        if (multiplyBy100)
          factor = 100;
        if (dataReferenceLabelsToolStripMenuItem.Checked)
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + setedMin * factor, decimales);
        else
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + valorMinimo * factor, decimales);
      }
      //get { return ""  + valorMinimo; }
    }

    public double ValorMinimo
    {
      get
      {
       
        if (dataReferenceLabelsToolStripMenuItem.Checked)
          return setedMin;
        else
          return valorMinimo;
      }
      
    }


    public string ValorMedioS
    {
      //get { return "" + Util.convierteACadenaConEstosDecimales("" + (valorMaximo + valorMinimo) / 2.0, decimales); }
      //get { return "" +  (valorMaximo + valorMinimo) / 2.0; }

      get
      {
        float factor = 1;
        if (multiplyBy100)
          factor = 100;

        if (valorMedioGlobalBool)
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + valorMedio * factor, decimales);

        if (dataReferenceLabelsToolStripMenuItem.Checked)
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + setedAvg * factor, decimales);
        else
          return "" + ComponentesGraficosWPF.Util.convierteACadenaConEstosDecimales("" + valorMedio * factor, decimales);
      }
    }

    /// <summary>
    /// Set the labels to map
    /// </summary>
    public MapedLabels Labels
    {
      set
      {
        mapedLabels = value;
        uCtrlMallaHexagonal1.LabelsToMap = value;
      }
    }

    #endregion

    #region Public Methods

    /// <summary>
    /// 
    /// </summary>
    /// <param name="value"></param>
    public void stroke(bool value)
    {
      uCtrlMallaHexagonal1.StrokeFilled = value;
      updateMap();
    }

    public void labelsNewLine(bool value)
    {
      uCtrlMallaHexagonal1.NewLineWithSpacesInTheWord = value;
      uCtrlMallaHexagonal1.NewLineWithDiagonalInTheWord = value;
      updateMap();
    }

    public void invertColorsM(bool invertColorsP)
    {
      invertColors = !invertColorsP;
      updateMap();
    }

    public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
    {
      uCtrlMallaHexagonal1.ShowClusters = true;
      uCtrlMallaHexagonal1.NeighborsNotInMyClustering = neighborsNotInMyClustering;
      uCtrlMallaHexagonal1.dibujaMalla();
    }

    public void hideClusterContours()
    {
      uCtrlMallaHexagonal1.ShowClusters = false;
      uCtrlMallaHexagonal1.dibujaMalla();
    }

    /// <summary>
    /// Update labels properites
    /// </summary>
    public void updateLabelProperties()
    {
      uCtrlMallaHexagonal1.updateLabelSetProperties();
    }

    public void drawLabels(bool drawC)
    {
      uCtrlMallaHexagonal1.DrawLabels = drawC;
      drawLabelsToolStripMenuItem.Checked = drawC;
    }

    public void drawYearsLabels(bool drawC)
    {
      uCtrlMallaHexagonal1.DrawYearsLabels = drawC;
      drawLabelsToolStripMenuItem.Checked = drawC;
    }

    public string NombreComponente
    {
      get { return nombreComponente; }
      set
      {
        nombreComponente = value;
        lbNombreComponente.Text = value;
      }
    }

    public void ExportToPng(string fileName)
    {
      uCtrlMallaHexagonal1.ExportToPng(fileName);
    }


    private System.Windows.Media.Color getInvertedLColor(double valorColor)
    {
      System.Windows.Media.Color color = new System.Windows.Media.Color();
      color.R = (byte)(UpperColor[0] + (int)(valorColor * (MiddleColor[0] - UpperColor[0])));
      color.G = (byte)(UpperColor[1] + (int)(valorColor * (MiddleColor[1] - UpperColor[1])));
      color.B = (byte)(UpperColor[2] + (int)(valorColor * (MiddleColor[2] - UpperColor[2])));
      color.A = 255;
      return color;
    }

    private System.Windows.Media.Color getInvertedUColor(double valorColor)
    {
      System.Windows.Media.Color color = new System.Windows.Media.Color();
      color.R = (byte)(MiddleColor[0] + (int)(valorColor * (LowerColor[0] - MiddleColor[0])));
      color.G = (byte)(MiddleColor[1] + (int)(valorColor * (LowerColor[1] - MiddleColor[1])));
      color.B = (byte)(MiddleColor[2] + (int)(valorColor * (LowerColor[2] - MiddleColor[2])));
      color.A = 255;
      return color;
    }

    

    private System.Windows.Media.Color getLColor(double valorColor)
    {
      System.Windows.Media.Color color = new System.Windows.Media.Color();
      color.R = (byte)(LowerColor[0] + (int)(valorColor * (MiddleColor[0] - LowerColor[0])));
      color.G = (byte)(LowerColor[1] + (int)(valorColor * (MiddleColor[1] - LowerColor[1])));
      color.B = (byte)(LowerColor[2] + (int)(valorColor * (MiddleColor[2] - LowerColor[2])));
      color.A = 255;
      return color;
    }

    private System.Windows.Media.Color getMiddleColor()
    {
      int[] mc = MiddleColor;
      System.Windows.Media.Color middleC = new System.Windows.Media.Color();
      middleC.R = (byte)mc[0];
      middleC.G = (byte)mc[1];
      middleC.B = (byte)mc[2];
      middleC.A = (byte)mc[3];
      return middleC;
    }

    private System.Windows.Media.Color getUColor(double valorColor)
    {
      System.Windows.Media.Color color = new System.Windows.Media.Color();
      color.R = (byte)(MiddleColor[0] + (int)(valorColor * (UpperColor[0] - MiddleColor[0])));
      color.G = (byte)(MiddleColor[1] + (int)(valorColor * (UpperColor[1] - MiddleColor[1])));
      color.B = (byte)(MiddleColor[2] + (int)(valorColor * (UpperColor[2] - MiddleColor[2])));
      color.A = 255;
      return color;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="valoresColores"></param>
    public void dibujaMalla(int height, int width, double[][] valoresColores)
    {
      this.height = height;
      this.width = width;
      if (!logarithm)
        this.valoresColoresOriginal = valoresColores;

      buscaValorresMaximoYMinimo(valoresColores);
      //Crear los colores
      colores = new System.Windows.Media.Color[valoresColores.Length][];
      
      double mitad = (valorMaximo + valorMinimo) / 2.0;

      if (valorMedioGlobalBool)
        mitad = valorMedioGlobal;

      valorMedio = mitad;

      double diferenciaAbajo = mitad - valorMinimo;
      double diferenciaArriba = valorMaximo - mitad;

      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new System.Windows.Media.Color[valoresColores[i].Length];        
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          System.Windows.Media.Color color = new System.Windows.Media.Color();
          if (invertColors)
          {
            if (valoresColores[i][j] < mitad)
            {
              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo);
              color = getInvertedLColor(valorColor);
              if (valoresColores[i][j] == valorMinimo)
              {
                green = color;
              }
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba);
              color=getInvertedUColor( valorColor);
              if (valoresColores[i][j] >= valorMaximo)
              {
                red = color;
              }
            }
          }
          else
          {

            if (valoresColores[i][j] < mitad)
            {
              //De verde a amarillo
              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo);

              color = getLColor(valorColor);

              if (valoresColores[i][j] == valorMinimo)
              {
                green = color;
              }
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba);

              
              color = getUColor(valorColor);
              if (valoresColores[i][j] >= valorMaximo)
              {
                red = color;
              }
            }
          }
          if (WhiteCeroValue && valoresColores[i][j] < 0.001)
            colores[i][j] = Colors.White;
          else
            colores[i][j] = color;
        }
      }
      
      uCtrlMallaHexagonal1.dibujaMalla(height, width, colores, opacity);
      

      uCtrlBarraComponentes1.setRG(red, getMiddleColor(), green);

      uCtrlBarraComponentes1.redibujaRectangulo(0, 0.5);


      updateMinMaxText();
    }


    /// <summary>
    /// Dibuja el mapa de componentes con una escala de colores centrada en la referencia dada y no a la mitad del máximo y el mínimo
    /// </summary>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="valoresColores"></param>
    /// <param name="SOM_opac"></param>
    /// <param name="referencia"></param>
    private void dibujaMalla_Centrada(int height, int width, double[][] valoresColores, double[][] SOM_opac, double referencia)
    {
      this.height = height;
      this.width = width;
      if (!logarithm)
        this.valoresColoresOriginal = valoresColores;

      buscaValorresMaximoYMinimo(valoresColores);
      //Crear los colores
      colores = new System.Windows.Media.Color[valoresColores.Length][];
      opacity = new double[valoresColores.Length][];
      double mitad;
      if (valorMedioGlobalBool)
        mitad = valorMedioGlobal;
      else
        mitad = referencia;
      valorMedio = mitad;


      double diferenciaAbajo = mitad - valorMinimo;
      double diferenciaArriba = valorMaximo - mitad;

      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new System.Windows.Media.Color[valoresColores[i].Length];
        opacity[i] = new double[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          System.Windows.Media.Color color = new System.Windows.Media.Color();
          if (invertColors)
          {
            if (valoresColores[i][j] < mitad)
            {

              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo);
              opacity[i][j] = valorColor;

              color = getInvertedLColor(valorColor);

              if (valoresColores[i][j] == valorMinimo)
              {
                green = color;
              }
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba);
              opacity[i][j] = valorColor;

              color = getInvertedUColor(valorColor);

              if (valoresColores[i][j] == valorMaximo)
              {
                red = color;

              }
            }
          }
          else
          {

            if (valoresColores[i][j] < mitad)
            {
              //De verde a amarillo
              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo);
              opacity[i][j] = valorColor;

              color = getLColor(valorColor);

              if (valoresColores[i][j] == valorMinimo)
              {
                green = color;
              }
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba);
              opacity[i][j] = valorColor;
              color = getUColor(valorColor);
              if (valoresColores[i][j] == valorMaximo)
              {
                red = color;

              }
            }
          }
          colores[i][j] = color;
        }
      }
      if (SOM_opac != null)
        opacity = SOM_opac;
      uCtrlMallaHexagonal1.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraComponentes1.setRG(red, getMiddleColor(), green);
      //Dibujar la barra cromática
      if (valorMinimo>0)
        uCtrlBarraComponentes1.redibujaRectangulo(0, ((valorMaximo - valorMinimo) / (2 * referencia)));
      else////Si el valor minimo es negativo, seguramente el 0 es la referencia. Para calcular el stop en el rectangulode la barra
          //// hay que sumarle a la referencia (o mid) el valor absoluto del mínimo
        uCtrlBarraComponentes1.redibujaRectangulo(0, ((valorMaximo - valorMinimo) / (2 * referencia + Math.Abs(valorMinimo))));
      updateMinMaxText();
    }

    /// <summary>
    /// Updates the min, mid and max text on the chromatic bar
    /// </summary>
    private void updateMinMaxText()
    {
      
      
      lbMedio.Text = ValorMedioS;

      if (valorMedio < ValorMinimo) //El valor mínimo está arriba del valor de referencia medio
      {
        lbMin.Text = "";
        lbMax.Text = ValorMinimoS + " , "+ValorMaximoS;
        return;
      }
      else
        lbMin.Text = ValorMinimoS;

      if (valorMedio > ValorMaximo)// E lvalor máximo esta debajo del valore de referencia medio
      {
        lbMax.Text = "";
        lbMin.Text = ValorMinimoS+" , "+ ValorMaximoS;
      }
      else
        lbMax.Text = ValorMaximoS;

    }


    /// <summary>
    /// Dibuja el mapa de componentes con una escala de colores centrada en la referencia dada y no a la mitad del máximo y el mínimo
    /// </summary>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="valoresColores"></param>
    /// <param name="SOM_opac"></param>
    /// <param name="referencia"></param>
    public void dibujaMalla_Centrada(int height, int width, double[][] valoresColores, double[][] SOM_opac, double min, double mid, double max)
    {
      this.height = height;
      this.width = width;
      if (!logarithm)
        this.valoresColoresOriginal = valoresColores;


      //Crear los colores
      colores = new System.Windows.Media.Color[valoresColores.Length][];
      opacity = new double[valoresColores.Length][];

      valorMinimo = min;
      valorMaximo = max;
      double mitad;
      if (valorMedioGlobalBool)
        mitad = valorMedioGlobal;
      else
        mitad = mid;
      valorMedio = mitad;

      double diferenciaAbajo = mitad - valorMinimo;
      double diferenciaArriba = valorMaximo - mitad;

      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new System.Windows.Media.Color[valoresColores[i].Length];
        opacity[i] = new double[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          System.Windows.Media.Color color = new System.Windows.Media.Color();
          if (invertColors)
          {
            if (valoresColores[i][j] < mitad)
            {

              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo);
              opacity[i][j] = valorColor;

              color = getInvertedLColor(valorColor);

              if (valoresColores[i][j] <= valorMinimo)
              {
                color = green;
              }
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba);
              opacity[i][j] = valorColor;

              color = getInvertedUColor(valorColor);

              if (valoresColores[i][j] >= valorMaximo)
              {
                color = red;

              }
            }
          }
          else
          {

            if (valoresColores[i][j] < mitad)
            {
              //De verde a amarillo
              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo);
              opacity[i][j] = valorColor;

              color = getLColor(valorColor);

              if (valoresColores[i][j] <= valorMinimo)
              {
                color = green;
              }
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba);
              opacity[i][j] = valorColor;

              color = getUColor(valorColor);

              if (valoresColores[i][j] >= valorMaximo)
              {//Se pasa del valor máximo establecido
                color = red;
              }
            }
          }
          colores[i][j] = color;
        }
      }
      if (SOM_opac != null)
        opacity = SOM_opac;
      uCtrlMallaHexagonal1.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraComponentes1.setRG(red, getMiddleColor(), green);

      if (valorMinimo > 0)
        uCtrlBarraComponentes1.redibujaRectangulo(0, (mid / (valorMaximo + valorMinimo)));
      else//Si el valor minimo es negativo, seguramente el 0 es la referencia. Para calcular el stop en el rectangulode la barra
          //// hay que sumarle a la referencia (o mid) el valor absoluto del mínimo
        uCtrlBarraComponentes1.redibujaRectangulo(0, ((mid + +Math.Abs(valorMinimo)) / (valorMaximo + Math.Abs(valorMinimo))));

      

      

      updateMinMaxText();
    }

    private void logRescaling()
    {
      valoresColoresLog = new double[valoresColoresOriginal.Length][];
      for (int i = 0; i < valoresColoresOriginal.Length; i++)
      {
        valoresColoresLog[i] = new double[valoresColoresOriginal[i].Length];
        for (int j = 0; j < valoresColoresOriginal[i].Length; j++)
        {
          if (valoresColoresOriginal[i][j] >= 0)
            valoresColoresLog[i][j] = Math.Log(valoresColoresOriginal[i][j] + 1, 2);
          else
            valoresColoresLog[i][j] = -Math.Log(-valoresColoresOriginal[i][j] + 1, 2);
        }
      }
    }


    public void dibujaMallaAmarilloRojo(int height, int width, double[][] valoresColores)
    {
      this.height = height;
      this.width = width;

      if (!logarithm)
        this.valoresColoresOriginal = valoresColores;

      buscaValorresMaximoYMinimo(valoresColores);
      //Crear los colores
      colores = new System.Windows.Media.Color[valoresColores.Length][];
      opacity = new double[valoresColores.Length][];
      double diferencia = valorMaximo - valorMinimo;

      uCtrlBarraComponentes1.redibujaRectangulo(1, 0.5);

      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new System.Windows.Media.Color[valoresColores[i].Length];
        opacity[i] = new double[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          System.Windows.Media.Color color = new System.Windows.Media.Color();
          double valorColor = ((valoresColores[i][j] - valorMinimo) / diferencia);
          opacity[i][j] = valorColor;
          color.R = 254;
          color.G = (byte)(254 - valorColor * 254);
          color.B = 0;
          color.A = 254;
          colores[i][j] = color;
        }
      }

      uCtrlMallaHexagonal1.dibujaMalla(height, width, colores, opacity);

      updateMinMaxText();
    }



    public void dibujaMalla_Gray(int height, int width, int minGray, int maxGray, double[][] valoresColores)
    {
      if (minGray > 0 && maxGray < 255)
      {

        this.height = height;
        this.width = width;

        if (!logarithm)
          this.valoresColoresOriginal = valoresColores;

        buscaValorresMaximoYMinimo(valoresColores);
        double diferenciaValores = valorMaximo - valorMinimo;
        double diferenciaColres = maxGray - minGray;
        //Crear los colores
        colores = new System.Windows.Media.Color[valoresColores.Length][];
        opacity = new double[valoresColores.Length][];
        for (int i = 0; i < valoresColores.Length; i++)
        {
          colores[i] = new System.Windows.Media.Color[valoresColores[i].Length];
          opacity[i] = new double[valoresColores[i].Length];
          for (int j = 0; j < valoresColores[i].Length; j++)
          {
            System.Windows.Media.Color color = new System.Windows.Media.Color();
            double valorColor = minGray + (Math.Abs(valoresColores[i][j] - valorMinimo) / diferenciaValores) * diferenciaColres;
            opacity[i][j] = valorColor;
            color.R = (byte)(254 - valorColor);
            color.G = (byte)(254 - valorColor);
            color.B = (byte)(254 - valorColor);
            color.A = 255;
            colores[i][j] = color;
          }
        }


        uCtrlMallaHexagonal1.dibujaMalla(height, width, colores, opacity);

        System.Windows.Media.Color minGrayColor = new System.Windows.Media.Color();
        minGrayColor.R = (byte)(minGray);
        minGrayColor.G = (byte)(minGray);
        minGrayColor.B = (byte)(minGray);
        minGrayColor.A = 255;
        System.Windows.Media.Color maxGrayColor = new  System.Windows.Media.Color();
        maxGrayColor.R = (byte)(maxGray);
        maxGrayColor.G = (byte)(maxGray);
        maxGrayColor.B = (byte)(maxGray);
        maxGrayColor.A = 255;

        uCtrlBarraComponentes1.setMinMayGray(minGrayColor, maxGrayColor);
        uCtrlBarraComponentes1.redibujaRectangulo(2, 0.5);

        updateMinMaxText();
      }
    }



    //public void dibujaMalla(int numeroDeCuadradosH, int numeroDeCuadradosV, double[,] valoresColores)
    //{
    //  buscaValorresMaximoYMinimo(valoresColores);
    //  //Crear los colores
    //  colores = new Color[valoresColores.Length][];
    //  double mitad = (valorMaximo + valorMinimo) / 2.0;
    //  valorMedio = mitad;

    //  double diferenciaAbajo = mitad - valorMinimo;
    //  double diferenciaArriba = valorMaximo - mitad;



    //  for (int i = 0; i < valoresColores.GetLength(0); i++)
    //  {
    //    colores[i] = new Color[valoresColores.GetLength(1)];
    //    for (int j = 0; j < valoresColores.GetLength(1); j++)
    //    {
    //      Color color = new Color();
    //      if (valoresColores[i,j] < mitad)
    //      {
    //        double valorColor = ((valoresColores[i,j] - valorMinimo) / diferenciaAbajo) * 255;

    //        color.R = (byte)(valorColor);
    //        color.G = 255;
    //        color.B = 0;
    //        color.A = 255;
    //      }
    //      else
    //      {
    //        double valorColor = ((valoresColores[i,j] - mitad) / diferenciaArriba) * 255;

    //        color.R = 255;
    //        color.G = (byte)(255 - valorColor);
    //        color.B = 0;
    //        color.A = 255;
    //      }
    //      colores[i][j] = color;
    //    }
    //  }

    //  uCtrlMallaHexagonal1.dibujaMalla(numeroDeCuadradosH, numeroDeCuadradosV, colores);

    //  lbMax.Text = ValorMaximoS;
    //  lbMin.Text = ValorMinimoS;
    //  lbMedio.Text = ValorMedioS;
    //}

    #endregion

    #region Events

    private void gradientDrawingToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.StrokeFilled = gradientDrawingToolStripMenuItem.Checked;

    }

    protected void OnSelectedNeuronEvent(SelectedNeuronEventArgs e)
    {
      if (this.selectedNeuronEvent != null)
        this.selectedNeuronEvent(this, e);
    }

    private void uCtrlMallaHexagonal_selectedNeuronEvent(Object sender, SelectedNeuronEventArgs e)
    {
      //Pass the event to the rising event method of this control
      OnSelectedNeuronEvent(e);
    }

    #endregion

    #region private methods

    private void buscaValorresMaximoYMinimo(double[][] valoresColores)
    {
      valorMaximo = valoresColores[0][0];
      valorMinimo = valoresColores[0][0];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          if (valoresColores[i][j] > valorMaximo)
            valorMaximo = valoresColores[i][j];
          if (valoresColores[i][j] < valorMinimo)
            valorMinimo = valoresColores[i][j];
        }
      }
    }



    //private void buscaValorresMaximoYMinimo(double[,] valoresColores)
    //{
    //  valorMaximo = valorMinimo = valoresColores[0, 0];
    //  for (int i = 0; i < valoresColores.GetLength(0); i++)
    //  {
    //    for (int j = 0; j < valoresColores.GetLength(1); j++)
    //    {
    //      if (valoresColores[i, j] > valorMaximo)
    //        valorMaximo = valoresColores[i, j];
    //      if (valoresColores[i, j] < valorMinimo)
    //        valorMinimo = valoresColores[i, j];
    //    }
    //  }
    //}

    private void drawLabelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.DrawLabelsOnComponentMaps = drawLabelsToolStripMenuItem.Checked;
    }

    private void multipleSelectionToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.SeleccionMultiple = multipleSelectionToolStripMenuItem.Checked;
    }

    private void clearSelectionToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.clearHexagonosSeleccionados();
    }

    private void guardarImagenToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        ExportToPng(saveFileDialog1.FileName);
      }
    }

    private void drawYearsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.DrawYearsLabels = drawLabelsToolStripMenuItem.Checked;
    }
    #endregion

    private void logToolStripMenuItem_Click(object sender, EventArgs e)
    {
      updateMap();
    }

    private void updateMap()
    {
      logarithm = logToolStripMenuItem.Checked;
      if (logarithm)
      {
        if (valoresColoresLog == null)
          logRescaling();
        dibujaMalla(height, width, valoresColoresLog);
      }
      else
        dibujaMalla(height, width, valoresColoresOriginal);
    }

    private void invertColorsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      invertColors = !invertColors;
      updateMap();
    }

    private void opacityToolStripMenuItem_Click(object sender, EventArgs e)
    {
      equalOpacity(opacityToolStripMenuItem.Checked);     
    }

    private void toolStripTextBoxMinOpacity_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        try
        {
          double temp = Double.Parse(toolStripTextBoxMinOpacity.Text);
          if (temp > 1)
          {
            toolStripTextBoxMinOpacity.Text = "" + lastMinOpacity;
          }
          else if (temp < 0)
          {
            toolStripTextBoxMinOpacity.Text = "" + lastMinOpacity;
          }
          else
          {
            lastMinOpacity = minOpacity;
            minOpacity = temp;
            opacity = reScaleOpacity(opacity);
            uCtrlMallaHexagonal1.OpacityHexagonos = opacity;
          }
        }
        catch (Exception exce) { Console.WriteLine("" + exce.Message); }
      }
    }

    /// <summary>
    /// Set equal opacity to all neurons 
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    public void equalOpacity(bool op)
    {

      double[][] result;

      result = new double[height][];
      for (int i = 0; i < height; i++)
      {
        result[i] = new double[width];
        for (int j = 0; j < width; j++)
        {
          result[i][j] = minOpacity;
        }
      }
      opacity = result;

      uCtrlMallaHexagonal1.OpacityHexagonos = opacity;
      uCtrlMallaHexagonal1.OpacityN = op;
    }

    private double[][] reScaleOpacity(double[][] op)
    {
      double[][] result;
      result = new double[op.Length][];
      for (int i = 0; i < op.Length; i++)
      {
        result[i] = new double[op[i].Length];
        for (int j = 0; j < op[i].Length; j++)
        {
          result[i][j] = minOpacity;// + (1 - minOpacity) * (op[i][j] - lastMinOpacity) / (1 - lastMinOpacity);
        }
      }

      return result;
    }


    public void dibujaMalla_Centrada(double min, double max)
    {
      double mid = (min + max) / 2.0;
      dibujaMalla_Centrada(height, width, valoresColoresOriginal, opacity, min, mid, max);
    }

    public void dibujaMalla_Centrada(double min, double mean, double max)
    {
      dibujaMalla_Centrada(height, width, valoresColoresOriginal, opacity, min, mean, max);
    }

    private void labelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.NewLineWithSpacesInTheWord = labelsToolStripMenuItem.Checked;
    }

    private void ToolStripMenuItem2_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        try
        {
          decimales = int.Parse(toolStripMenuItemNoDecimales.Text);
          updateMinMaxText();

        }
        catch (Exception sed)
        {
          MessageBox.Show("Ingrese un enterio", "Error" + sed.Message);
          toolStripMenuItemNoDecimales.Text = "2";
        }
      }
    }

    double setedMin = -1;
    double setedAvg;
    double setedMax;

    public void dataReferenceLabels(bool check)
    {
      dataReferenceLabelsToolStripMenuItem.Checked = check;
      dataReferenceLabels();
    }

      private void dataReferenceLabels()
    {
      if (dataReferenceLabelsToolStripMenuItem.Checked)
      {
        weigthsAndAVGReferenciaToolStripMenuItem.Checked = false;
        manualRangeToolStripMenuItem.Checked = false;

        string[] input = toolStripTextBoxOriginalData.Text.Split(',');
        //Weights data is used to color the map
        string[] input2 = toolStripTextBox_Referencia.Text.Split(',');

        if (input.Length == 3)
        {
          double min = double.Parse(input2[0]);
          double mid = double.Parse(input2[1]);
          double max = double.Parse(input2[2]);
          dibujaMalla_Centrada(height, width, valoresColoresOriginal, opacity, min, mid, max);

          setedMin = double.Parse(input[0]);
          setedAvg = double.Parse(input[1]);
          setedMax = double.Parse(input[2]);
          uCtrlBarraComponentes1.ToolTip = "Data range";
          updateMinMaxText();
        }
        else { MessageBox.Show("Please enter min,mid,max, i.e. 1,50,100 OR enter mid, i.e. 50 "); }
      }
      else
      {
        normalReferenceBar();
      }
    }

    private void SetReferenceLabelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      dataReferenceLabels();
    }

    private void WhiteCeroValueToolStripMenuItem_Click(object sender, EventArgs e)
    {
      WhiteCeroValue = whiteCeroValueToolStripMenuItem.Checked;
      updateMap();
    }

    /// <summary>
    /// El mapa de componentes pue el color amarillo a la mitad del maximo y el minimo. Este procedimiento permite cambiar la 
    /// referencia minima para que el amarillo se mueva de ligar
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void changeReferenciaToolStripMenuItem_Click(object sender, EventArgs e)
    {
      weigthsAndAVGReferencia();
    }


    public void weigthsAndAVGReferencia(bool check)
    {
      weigthsAndAVGReferenciaToolStripMenuItem.Checked = check;
      weigthsAndAVGReferencia();
    }

    private void weigthsAndAVGReferencia()
    {
      // Weight range with min and max average as yellow - None toolstrip selected
      // Weight range with average as yellow weigthsAndAVGReferenciaToolStripMenuItem
      // Data Range dataReferenceLabelsToolStripMenuItem
      // Manual Range manualRangeToolStripMenuItem

      if (weigthsAndAVGReferenciaToolStripMenuItem.Checked)
      {
        dataReferenceLabelsToolStripMenuItem.Checked = false;
        manualRangeToolStripMenuItem.Checked = false;

        string[] input = toolStripTextBox_Referencia.Text.Split(',');
        if (input.Length == 3)
        {
          double min = double.Parse(input[0]);
          double mid = double.Parse(input[1]);
          double max = double.Parse(input[2]);
          dibujaMalla_Centrada(height, width, valoresColoresOriginal, opacity, min, mid, max);

          uCtrlBarraComponentes1.ToolTip = "Weight range and Weight Avg";
        }
        else { MessageBox.Show("Please enter min,mid,max, i.e. 1,50,100"); }
      }
      else
      {
        normalReferenceBar();
      }
    }

    private void normalReferenceBar()
    {
      if (weigthsAndAVGReferenciaToolStripMenuItem.Checked == false & dataReferenceLabelsToolStripMenuItem.Checked == false && manualRangeToolStripMenuItem.Checked == false)
      {
        dibujaMalla(height, width, valoresColoresOriginal);
        uCtrlBarraComponentes1.ToolTip = "Weight range";
      }
    }

    public void manualRange(bool check)
    {
      manualRangeToolStripMenuItem.Checked = check;
      manualRange();
    }
    private void manualRange()
    {
      if (manualRangeToolStripMenuItem.Checked)
      {
        weigthsAndAVGReferenciaToolStripMenuItem.Checked = false;
        dataReferenceLabelsToolStripMenuItem.Checked = false;


        string[] input = toolStripTextBoxManualRange.Text.Split(',');
        if (input.Length == 3)
        {
          double min = double.Parse(input[0]);
          double mid = double.Parse(input[1]);
          double max = double.Parse(input[2]);
          dibujaMalla_Centrada(height, width, valoresColoresOriginal, opacity, min, mid, max);
          uCtrlBarraComponentes1.ToolTip = "Manual Seting";
        }
        else if (input.Length == 1)
        {
          double mid = double.Parse(input[0]);
          dibujaMalla_Centrada(height, width, valoresColoresOriginal, opacity, mid);
          uCtrlBarraComponentes1.ToolTip = "Manual Seting";
        }
        else { MessageBox.Show("Please enter min,mid,max, i.e. 1,50,100, or mid, i.e. 50 "); }

      }
      else
      {
        normalReferenceBar();
      }
    }

    private void manualRangeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      manualRange();
    }

    private void multiplyBy100ToolStripMenuItem_Click(object sender, EventArgs e)
    {
      multiplyBy100 = multiplyBy100ToolStripMenuItem.Checked;
    }

    private void lowerColorToolStripMenuItem_Click(object sender, EventArgs e)
    {
      colorDialog1.Color = System.Drawing.Color.FromArgb((byte)customlowerColor[3], (byte)customlowerColor[0], (byte)customlowerColor[1], (byte)customlowerColor[2]);
      colorDialog1.ShowDialog(this);
      customlowerColor[3] = colorDialog1.Color.A;
      customlowerColor[0] = colorDialog1.Color.R;
      customlowerColor[1] = colorDialog1.Color.G;
      customlowerColor[2] = colorDialog1.Color.B;
      lowerColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)customlowerColor[3], (byte)customlowerColor[0], (byte)customlowerColor[1], (byte)customlowerColor[2]);
    }

    private void middleColorToolStripMenuItem_Click(object sender, EventArgs e)
    {
      colorDialog1.Color = System.Drawing.Color.FromArgb((byte)custommiddleColor[3], (byte)custommiddleColor[0], (byte)custommiddleColor[1], (byte)custommiddleColor[2]);
      colorDialog1.ShowDialog(this);
      custommiddleColor[3] = colorDialog1.Color.A;
      custommiddleColor[0] = colorDialog1.Color.R;
      custommiddleColor[1] = colorDialog1.Color.G;
      custommiddleColor[2] = colorDialog1.Color.B;
      middleColorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb((byte)custommiddleColor[3], (byte)custommiddleColor[0], (byte)custommiddleColor[1], (byte)custommiddleColor[2]);
    }

    private void upperColorToolStripMenuItem_Click(object sender, EventArgs e)
    {
      colorDialog1.Color = System.Drawing.Color.FromArgb((byte)customupperColor[3], (byte)customupperColor[0], (byte)customupperColor[1], (byte)customupperColor[2]);
      colorDialog1.ShowDialog(this);
      customupperColor[3] = colorDialog1.Color.A;
      customupperColor[0] = colorDialog1.Color.R;
      customupperColor[1] = colorDialog1.Color.G;
      customupperColor[2] = colorDialog1.Color.B;
      upperColorToolStripMenuItem.BackColor= System.Drawing.Color.FromArgb((byte)customupperColor[3], (byte)customupperColor[0], (byte)customupperColor[1], (byte)customupperColor[2]);
         
    }

    public void useCustomColors(bool val, int[] clowColor, int[] cmiddleColor, int[] cupColor)
    {
      customColorsToolStripMenuItem.Checked = val;
      if (val = true)
      {
        LowerColor = clowColor;
        MiddleColor = cmiddleColor;
        UpperColor = cupColor;
      }
      updateMap();
    }

    private void customColorsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      updateMap();
    }
    public void blackBackGround(bool val)
    {
      uCtrlMallaHexagonal1.blackAndWhiteBackgroud(val);
    }
    private void blackBackgroundToolStripMenuItem_Click(object sender, EventArgs e)
    {
      blackBackGround(blackBackgroundToolStripMenuItem.Checked);
    }

    private void lettesOnlyToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal1.FirstThreeLetters = lettesOnlyToolStripMenuItem.Checked;
    }

    private void toolStripTextBoxManualRange_Click(object sender, EventArgs e)
    {

    }
  }
}
