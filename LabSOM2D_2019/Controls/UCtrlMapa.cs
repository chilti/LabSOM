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

namespace LabSOM2D.Controls
{
  public partial class UCtrlMapa : UserControl
  {
    private double valorMaximo;
    private double valorMinimo;
    private Color[][] colores = null;
    private double[][] opacity = null;
    //Opacidad
    private double minOpacity = 0.9;
    private double lastMinOpacity = 0;

    public delegate void SelectedNeuronEventHandler(object sender, SelectedNeuronEventArgs e);
    public event SelectedNeuronEventHandler selectedNeuronEvent;

    //Clustering specific
    private ArrayList clusterNames;
    private int[] Clustering;
    private ArrayList emptyClusters = null;
    private bool emptyClustersWhite;
    public int[] clusterOrderFromAreferenceCluster = null;
    private bool clusterMapResize = true;
    private int[,] rgbs;

    //UMatrix
    private Color yellow = Colors.LightYellow;
    private Color red = Colors.Red;
    private double minUM;
    private double maxUM;
    private double meanUM;
    private double[][] valoresUM;
    private int H;
    private int W;

    Hashtable newColors = new Hashtable();
    Hashtable userSelectedColors = new Hashtable();
    private Form mapsImagesViewer = null;
    private MapedLabels mapedLabels = null;




    public UCtrlMapa()
    {
      InitializeComponent();
      this.uCtrlMallaHexagonal.selectedNeuronEvent += new UCtrlMallaHexagonal.SelectedNeuronEventHandler(uCtrlMallaHexagonal_selectedNeuronEvent);

      #region Definicion de los colores
      rgbs = new int[,] {{195,174,141},
{220,242,172},
{162,242,197},
{174,216,242},
{180,162,242},
{242,162,206},
{191,255,217},
{121,242,234},
{38,115,153},
{102,143,204},
{83,83,166},
{45,138,51},
{140,105,138},
{255,64,140},
{229,0,0},
{64,17,240},
{242,206,182},
{255,213,128},
{140,138,105},
{70,128,32},
{115,153,130},
{77,153,148},
{29,86,115},
{77,107,153},
{32,32,164},
{145,0,217},
{166,0,133},
{191,48,105},
{217,0,0},
{151,14,0},
{191,163,143},
{204,170,102},
{167,179,0},
{134,191,96},
{0,255,136},
{45,89,86},
{22,67,89},
{32,45,64},
{163,163,217},
{85,0,128},
{51,0,41},
{153,38,84},
{140,0,0},
{255,115,64},
{153,130,115},
{166,138,83},
{71,77,0},
{89,128,64},
{0,217,116},
{134,179,176},
{13,38,51},
{191,217,255},
{105,105,140},
{68,0,102},
{230,57,195},
{115,29,63},
{89,0,0},
{204,92,51},
{89,76,67},
{127,106,64},
{242,255,64},
{71,102,51},
{0,153,82},
{67,89,88},
{128,213,255},
{134,152,179},
{26,0,191},
{51,0,77},
{102,26,87},
{179,89,125},
{242,61,61},
{166,75,41},
{64,54,48},
{89,74,45},
{206,217,54},
{217,255,191},
{0,115,61},
{0,202,217},
{96,159,191},
{86,98,115},
{20,0,153},
{191,64,255},
{64,16,54},
{128,64,89},
{191,48,48},
{127,57,32},
{242,129,0},
{204,187,153},
{109,115,29},
{27,102,0},
{35,140,91},
{0,119,128},
{77,128,153},
{38,43,51},
{71,51,204},
{96,32,128},
{230,115,207},
{255,191,217},
{140,35,35},
{102,46,26},
{204,109,0},
{153,140,115},
{234,242,121},
{92,204,51},
{26,102,66},
{0,83,89},
{51,85,102},
{0,68,255},
{36,25,102},
{48,16,64},
{191,96,172},
{64,48,54},
{115,29,29},
{76,34,19},
{153,82,0},
{77,70,57},
{148,153,77},
{32,51,26},
{128,255,195},
{0,48,51},
{38,64,77},
{0,24,89},
{18,13,51},
{213,128,255},
{153,77,138},
{229,0,61},
{89,22,22},
{255,162,128},
{115,61,0},
{204,163,0},
{86,89,45},
{94,115,86},
{108,217,166},
{64,242,255},
{191,234,255},
{54,98,217},
{140,134,179},
{128,77,153},
{89,45,80},
{178,0,48},
{64,16,16},
{178,113,89},
{89,48,0},
{166,133,0},
{163,204,0},
{144,255,128},
{45,89,68},
{45,170,179},
{124,152,166},
{32,57,128},
{63,35,140},
{152,124,166},
{230,172,218},
{115,0,31},
{217,108,108},
{127,81,64},
{64,34,0},
{127,102,0},
{133,166,0},
{150,191,143},
{32,64,49},
{115,222,230},
{86,105,115},
{128,162,255},
{34,19,77},
{143,0,179},
{153,0,102},
{89,0,24},
{153,77,77},
{89,57,45},
{255,166,64},
{89,71,0},
{51,64,0},
{110,140,105},
{0,230,153},
{57,111,115},
{0,136,255},
{102,129,204},
{145,115,230},
{112,0,140},
{89,0,60},
{255,64,115},
{76,38,38},
{51,32,26},
{217,141,54},
{64,51,0},
{119,140,35},
{70,89,67},
{0,179,119},
{38,74,77},
{0,61,115},
{83,105,166},
{113,89,179},
{41,0,51},
{255,64,191},
{127,32,57},
{51,26,26},
{255,208,191},
{178,116,45},
{255,217,64},
{184,204,102},
{57,230,57},
{32,128,96},
{182,238,242},
{0,27,51},
{26,32,51},
{89,70,140},
{173,51,204},
{217,54,163},
{76,19,34},
{255,191,191},
{204,167,153},
{140,91,35},
{153,130,38},
{103,115,57},
{22,89,22},
{83,166,138},
{86,113,115},
{45,116,179},
{172,187,230},
{73,57,115},
{141,41,166},
{128,32,96},
{51,13,23},
{191,143,143},
{166,135,124},
{102,66,26},
{115,98,29},
{46,51,26},
{96,191,96},
{64,128,106},
{0,204,255},
{29,75,115},
{115,125,153},
{57,45,89},
{184,102,204},
{128,64,106},
{217,108,137},
{115,86,86},
{128,104,96},
{76,50,19},
{255,230,128},
{218,230,172},
{77,153,77},
{163,217,199},
{0,163,204},
{22,58,89},
{67,73,89},
{208,191,255},
{69,38,77},
{64,32,53},
{153,77,97},
{64,48,48},
{255,102,0},
{229,176,115},
{178,161,89},
{109,115,86},
{57,115,57},
{134,179,164},
{0,92,115},
{128,196,255},
{0,34,255},
{62,57,77},
{230,182,242},
{102,77,94},
{77,38,48},
{166,22,0},
{217,87,0},
{191,147,96},
{102,92,51},
{85,89,67},
{32,64,32},
{86,115,105},
{41,141,166},
{102,156,204},
{0,8,64},
{87,0,217},
{109,86,115},
{217,0,116},
{51,26,32},
{115,15,0},
{178,71,0},
{140,108,70},
{51,46,26},
{191,255,64},
{182,242,182},
{0,153,122},
{19,65,77},
{83,127,166},
{64,89,255},
{51,0,128},
{238,0,255},
{127,0,68},
{204,153,167},
{242,85,61},
{140,56,0},
{102,78,51},
{230,218,172},
{76,102,26},
{0,255,34},
{0,102,82},
{13,43,51},
{64,98,128},
{51,71,204},
{41,0,102},
{202,0,217},
{64,0,34},
{89,67,73},
{153,54,38},
{89,36,0},
{76,59,38},
{115,109,86},
{149,179,89},
{0,64,9},
{0,64,51},
{121,218,242},
{51,78,102},
{35,49,140},
{140,64,255},
{95,0,102},
{255,64,166},
{255,0,34},
{102,36,26},
{64,26,0},
{51,39,26},
{51,48,38},
{64,77,38},
{0,128,34},
{0,51,41},
{96,172,191},
{172,203,230},
{29,40,115},
{119,54,217},
{71,0,77},
{204,51,133},
{204,0,27},
{255,145,128},
{51,20,0},
{255,225,191},
{242,226,0},
{140,153,115},
{0,51,14},
{64,255,217},
{64,115,128},
{105,124,140},
{121,137,242},
{63,29,115},
{234,121,242},
{77,19,50},
{153,0,20},
{204,116,102},
{242,133,61},
{115,101,86},
{127,119,0},
{136,255,0},
{121,242,153},
{48,191,163},
{163,206,217},
{67,79,89},
{102,116,204},
{36,26,51},
{160,83,166},
{51,13,33},
{64,0,9},
{166,94,83},
{191,105,48},
{242,162,0},
{102,95,0},
{116,217,0},
{89,179,113},
{128,255,229},
{105,133,140},
{48,56,64},
{77,87,153},
{173,153,204},
{123,64,128},
{242,121,186},
{51,0,7},
{115,65,57},
{140,77,35},
{178,119,0},
{217,206,54},
{41,77,0},
{163,217,177},
{26,51,46},
{57,73,77},
{0,97,242},
{57,65,115},
{119,105,140},
{99,51,102},
{204,102,156},
{204,51,71},
{89,51,45},
{115,63,29},
{140,94,0},
{166,157,41},
{27,51,0},
{57,77,62},
{191,255,242},
{38,48,51},
{0,66,166},
{45,51,89},
{87,77,102},
{49,26,51},
{89,45,68},
{140,35,49},
{217,170,163},
{89,49,22},
{76,51,0},
{76,73,19},
{133,204,51},
{38,51,42},
{105,140,133},
{0,170,255},
{0,41,102},
{191,200,255},
{136,0,255},
{188,143,191},
{191,143,169},
{255,128,145},
{153,120,115},
{64,35,16},
{51,34,0},
{51,48,13},
{99,153,38},
{0,255,102},
{48,64,61},
{0,136,204},
{0,26,64},
{86,90,115},
{88,0,166},
{63,48,64},
{153,115,135},
{191,96,108},
{89,70,67},
{217,152,108},
{255,191,64},
{204,197,102},
{41,64,16},
{0,217,87},
{0,230,214},
{0,94,140},
{51,112,204},
{48,50,64},
{34,0,64},
{179,0,167},
{217,0,87},
{127,64,72},
{242,65,0},
{178,125,89},
{204,153,51},
{115,111,57},
{176,230,115},
{0,179,71},
{0,77,71},
{0,43,64},
{41,91,166},
{0,0,77},
{116,45,179},
{128,0,119},
{178,0,71},
{102,51,58},
{204,54,0},
{115,80,57},
{166,124,41},
{64,62,32},
{180,204,153},
{19,77,42},
{41,166,157},
{57,172,230},
{19,42,77},
{41,41,166},
{58,22,89},
{242,61,230},
{102,0,41},
{140,105,110},
{127,34,0},
{89,62,45},
{115,86,29},
{255,251,191},
{56,64,48},
{13,51,28},
{32,128,121},
{48,143,191},
{128,179,255},
{108,108,217},
{147,96,191},
{77,19,73},
{51,0,20}};

      #endregion

    }



    #region Propiedades
    public int[,] PaletaColores
    {
      get { return rgbs; }
    }

    public string NombreMapa
    {
      set
      {
        lbNombreMapa.Text = value;
      }
      get { return lbNombreMapa.Text; }
    }

    /// <summary>
    /// 
    /// </summary>
    public bool DrawLabels
    {
      get { return uCtrlMallaHexagonal.DrawLabels; }
      set
      {
        drawLabelsToolStripMenuItem1.Checked = value;
        uCtrlMallaHexagonal.DrawLabels = value;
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
        uCtrlMallaHexagonal.LabelsToMap = value;
      }
    }

    #endregion

    #region Métodos públicos

    public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
    {
      uCtrlMallaHexagonal.ShowClusters = true;
      uCtrlMallaHexagonal.NeighborsNotInMyClustering = neighborsNotInMyClustering;
      uCtrlMallaHexagonal.dibujaMalla();
    }

    public void hideClusterContours()
    {
      uCtrlMallaHexagonal.ShowClusters = false;
      uCtrlMallaHexagonal.dibujaMalla();
    }

    /// <summary>
    /// Update labels properites
    /// </summary>
    public void updateLabelProperties()
    {
      uCtrlMallaHexagonal.updateLabelSetProperties();
    }

    public void ExportToPng(string fileName)
    {
      uCtrlMallaHexagonal.ExportToPng(fileName);
    }

    public void reDibujaMalla()
    {
      if (colores != null)
      {
        uCtrlMallaHexagonal.clearArea();
        uCtrlMallaHexagonal.dibujaMalla(colores.Length, colores[0].Length, colores, opacity);
      }
    }

    public void dibujaMalla(int height, int width, double[][] valoresColores)
    {
      buscaValorresMaximoYMinimo(valoresColores);
      H = height;
      W = width;
      //Crear los colores
      colores = new Color[valoresColores.Length][];
      double diferencia = valorMaximo - valorMinimo;
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valorColor = ((valoresColores[i][j] - valorMinimo) / diferencia) * 255;

          Color color = new Color();
          color.R = (byte)(0 + valorColor);// valorColor < 0 ? (byte)Math.Abs(valorColor) : (byte)0;
          color.G = 0;
          color.B = (byte)(255 - valorColor);//valorColor > 0 ? (byte)valorColor : (byte)0;
          color.A = 255;
          colores[i][j] = color;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }


    /// <summary>
    /// Envuentra los valores minimo y máximo de los promedios y copia el arreglo unidimensional a uno bidimensional
    /// </summary>
    /// <param name="numeroDeCuadradosH"></param>
    /// <param name="numeroDeCuadradosV"></param>
    /// <param name="promedios"></param>
    public void dibujaUMatrix(int height, int width, float[] promedios)
    {
      H = height;
      W = width;
      double[][] valores = new double[height][];
      double min = promedios[0];
      double max = promedios[0];
      double mean = 0;
      for (int i = 0; i < height; i++)
      {
        valores[i] = new double[width];
        for (int j = 0; j < width; j++)
        {
          valores[i][j] = (double)promedios[j + i * width];
          mean += valores[i][j];

          if (valores[i][j] < min)
          {
            min = valores[i][j];
          }
          if (valores[i][j] > max)
          {
            max = valores[i][j];
          }
        }
      }
      mean = mean / (height * width);

      dibujaUMatrix(height, width, valores, min, max, mean);
      uCtrlBarraCromatica.redibujaRectangulo(1, 0.5);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;

    }

    public void dibujaUMatrix(int height, int width, double[][] valoresColores, double minUMp, double maxUMp)
    {
      minUM = minUMp;
      maxUM = maxUMp;
      valoresUM = valoresColores;

      H = height;
      W = width;

      if (logarithmToolStripMenuItem.Checked)
        dibujaUMatrixLog(height, width, valoresColores, minUM, maxUM);
      else
        dibujaUMatrixN(height, width, valoresColores, minUM, maxUM);
    }

    public void dibujaUMatrix(int height, int width, double[][] valoresColores, double minUMp, double maxUMp, double meanUMp)
    {
      minUM = minUMp;
      maxUM = maxUMp;
      valoresUM = valoresColores;
      H = height;
      W = width;

      if (logarithmToolStripMenuItem.Checked)
        dibujaUMatrixLog(height, width, valoresColores, minUM, maxUM);
      else if (meanUMatrixToolStripMenuItem.Checked)
        dibujaUMatrixMean(height, width, valoresColores, minUM, maxUM, meanUMp);
      else
        dibujaUMatrixN(height, width, valoresColores, minUM, maxUM);
    }

    public void dibujaUMatrixN(int height, int width, double[][] valoresColores, double minUM, double maxUM)
    {
      H = height;
      W = width;
      double dif = maxUM - minUM;
      colores = new Color[valoresColores.Length][];
      double[][] umatrixI = new double[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        umatrixI[i] = new double[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = ((valoresColores[i][j] - minUM) / dif) * 255;
          Color col = new Color();
          col.R = 255;
          col.G = (byte)valor;
          col.B = 0;
          col.A = 255;//(byte)(255 - valor);

          colores[i][j] = col;
          umatrixI[i][j] = 1 - (maxUM - valoresColores[i][j])/maxUM;
          if (valoresColores[i][j] == minUM)
            red = col;
          if (valoresColores[i][j] == maxUM)
            yellow = col;
        }
      }
      uCtrlMallaHexagonal.UMATRIX = umatrixI;
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      lbMax.Text = "" + maxUM;
      lbMin.Text = "" + minUM;

      uCtrlBarraCromatica.setRG(red, yellow);
      uCtrlBarraCromatica.redibujaRectangulo(3, 0.5);
    }

    public void dibujaUMatrixMean(int height, int width, double[][] valoresColores, double minUM, double maxUM, double meanUM)
    {
      H = height;
      W = width;
      double difUp = maxUM - meanUM;
      double difdown = meanUM - minUM;

      colores = new Color[valoresColores.Length][];
      double[][] umatrixI = new double[valoresColores.Length][];

      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        umatrixI[i] = new double[valoresColores[i].Length];

        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = 0;
          if (valoresColores[i][j] <= meanUM)
            valor = ((valoresColores[i][j] - minUM) / difdown) * 122;
          else
            valor = ((valoresColores[i][j] - meanUM) / difUp) * 255;

          Color col = new Color();
          col.R = 255;
          col.G = (byte)valor;
          col.B = 0;
          col.A = 255;//(byte)(255 - valor);

          colores[i][j] = col;
          umatrixI[i][j] = 1 - (maxUM - valoresColores[i][j]) / maxUM;
          if (valoresColores[i][j] == minUM)
            red = col;
          if (valoresColores[i][j] == maxUM)
            yellow = col;
        }
      }
      uCtrlMallaHexagonal.UMATRIX = umatrixI;
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      lbMax.Text = "" + maxUM;
      lbMin.Text = "" + minUM;

      uCtrlBarraCromatica.setRG(red, yellow);
      uCtrlBarraCromatica.redibujaRectangulo(3, 0.5);
    }


    public void dibujaUMatrixLog(int height, int width, double[][] valoresColores, double minUM, double maxUM)
    {
      H = height;
      W = width;
      maxUM = Math.Log(maxUM);
      minUM = Math.Log(minUM);

      double dif = maxUM - minUM;
      colores = new Color[valoresColores.Length][];
      double[][] umatrixI = new double[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        umatrixI[i] = new double[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = ((Math.Log(valoresColores[i][j]) - minUM) / dif) * 255;
          Color col = new Color();
          col.R = 255;
          col.G = (byte)valor;
          col.B = 0;
          col.A = 255;//(byte)(255 - valor);

          colores[i][j] = col;
          umatrixI[i][j] = 1 - (maxUM - valoresColores[i][j]) / maxUM;
          if (valoresColores[i][j] == minUM)
            red = col;
          if (valoresColores[i][j] == maxUM)
            yellow = col;
        }
      }
      uCtrlMallaHexagonal.UMATRIX = umatrixI;
  
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      lbMax.Text = "" + maxUM;
      lbMin.Text = "" + minUM;

      uCtrlBarraCromatica.setRG(red, yellow);
      uCtrlBarraCromatica.redibujaRectangulo(3, 0.5);
    }

    public void dibujaFrecc(int height, int width, double[][] valoresColores)
    {
      H = height;
      W = width;
      colores = new Color[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = valoresColores[i][j] * 255;
          Color col = new Color();
          col.R = (byte)valor;
          col.G = (byte)(255 - valor);
          col.B = 0;
          col.A = 255;
          colores[i][j] = col;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }

    public void dibujaQE(int height, int width, double[][] valoresColores)
    {
      H = height;
      W = width;
      colores = new Color[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = valoresColores[i][j] * 255;
          Color col = new Color();
          col.R = valor == 0 ? (byte)0 : (byte)(255);
          col.G = valor == 0 ? (byte)0 : (byte)(255 - valor);//Color Negro en caso de que no tenga valor
          col.B = valor == 0 ? (byte)0 : (byte)(255 - valor);
          col.A = 255;
          colores[i][j] = col;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }

    public void dibujaMapaValoresComoColores(int height, int width, double[][] valoresR, double[][] valoresG, double[][] valoresB)
    {
      H = height;
      W = width;
      if (clusterMapResize)
      {
        resizeThisControl(height, width);
        clusterMapResize = false;
      }
      colores = new Color[valoresR.Length][];
      for (int i = 0; i < valoresR.Length; i++)
      {
        colores[i] = new Color[valoresR[i].Length];
        for (int j = 0; j < valoresR[i].Length; j++)
        {
          Color col = new Color();
          col.R = (byte)(valoresR[i][j] * 255);
          col.G = (byte)(valoresG[i][j] * 255);
          col.B = (byte)(valoresB[i][j] * 255);
          col.A = 255;
          colores[i][j] = col;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }

    public void dibujaMapaValoresComoColores(int height, int width, double[][] valoresR, double[][] valoresG)
    {
      H = height;
      W = width;
      colores = new Color[valoresR.Length][];
      for (int i = 0; i < valoresR.Length; i++)
      {
        colores[i] = new Color[valoresR[i].Length];
        for (int j = 0; j < valoresR[i].Length; j++)
        {
          Color col = new Color();
          col.R = (byte)(valoresR[i][j] * 255);
          col.G = (byte)(valoresG[i][j] * 255);
          col.B = 0;
          col.A = 255;
          colores[i][j] = col;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }

    private void resizeThisControl(int height, int width)
    {
      // System.Drawing.Size size = new System.Drawing.Size(Convert.ToInt32((float)this.Size.Height * (float)width / (float)height), this.Size.Height);            
      System.Drawing.Size size;
      if (height > width)
      {
        float ratio = (float)height / (float)width;
        //size = new System.Drawing.Size(400, Convert.ToInt32(410 * ratio));
        size = new System.Drawing.Size(Convert.ToInt32(400 * ratio), 410);
      }
      else
      {
        float ratio = (float)width / (float)height;
        //size = new System.Drawing.Size(Convert.ToInt32(400 * ratio), 410);
        size = new System.Drawing.Size(400, Convert.ToInt32(410 * ratio));
      }
      this.Size = size;
    }

    public void dibujaMapaClustering(int height, int width, int[] clustering, ArrayList emptyClustersp, bool emptyClustersBlack_, double[][] opacity_)
    {
      H = height;
      W = width;
      if (clusterMapResize)
      {
        resizeThisControl(height, width);
        clusterMapResize = false;
      }
      emptyClusters = emptyClustersp;
      emptyClustersWhite = emptyClustersBlack_;
      uCtrlMallaHexagonal.clearArea();
      uCtrlMallaHexagonal.LabelsToMap = mapedLabels;
      colores = new Color[height][];
      Clustering = clustering;
      opacity = reScaleOpacity(opacity_);
      uCtrlMallaHexagonal.emptyClusters = emptyClusters;
      uCtrlMallaHexagonal.LabelsToMap = mapedLabels;
      uCtrlMallaHexagonal.emptyClustersWhite = emptyClustersWhite;
      uCtrlMallaHexagonal.Clustering = Clustering;
      if (greyToolStripMenuItem.Checked)
      {
        actualizaMapaClustering_EnGris(height, width, clustering, emptyClusters, emptyClustersWhite, opacity);
      }if (blueToolStripMenuItem.Checked)
      {
        actualizaMapaClustering_EnAzul(height, width, clustering, emptyClusters, emptyClustersWhite, opacity);
      }
      else
      {
        for (int i = 0; i < height; i++)
        {
          colores[i] = new Color[width];
          for (int j = 0; j < width; j++)
          {
            int cluster = Clustering[j + i * width];

            if (emptyClustersWhite && emptyClustersp != null && emptyClustersp.Contains(cluster))
              colores[i][j] = Colors.White;
            else
              colores[i][j] = getClusterColor(clustering[j + i * width]);
          }
        }
        uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      }
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }


    public void dibujaMapaClusteringF()
    {

    }

    public void actualizaMapaClustering_EnGris(int height, int width, int[] clustering, ArrayList emptyClustersp, bool emptyClustersBlack_, double[][] opacity)
    {
      uCtrlMallaHexagonal.clearArea();

      uCtrlMallaHexagonal.LabelsToMap = mapedLabels;
      Clustering = clustering;
      emptyClustersWhite = emptyClustersBlack_;
      countClusters();
      colores = new Color[height][];
      for (int i = 0; i < colores.Length; i++)
      {
        colores[i] = new Color[width];
        for (int j = 0; j < colores[i].Length; j++)
        {
          int cluster = Clustering[j + i * width];
          if (emptyClustersWhite && emptyClustersp != null && emptyClustersp.Contains(cluster))
            colores[i][j] = Colors.White;
          else
            colores[i][j] = getClusterGreyColor(cluster);
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;

    }

    public void actualizaMapaClustering_EnAzul(int height, int width, int[] clustering, ArrayList emptyClustersp, bool emptyClustersBlack_, double[][] opacity)
    {
      uCtrlMallaHexagonal.clearArea();

      uCtrlMallaHexagonal.LabelsToMap = mapedLabels;
      Clustering = clustering;
      emptyClustersWhite = emptyClustersBlack_;
      countClusters();
      colores = new Color[height][];
      for (int i = 0; i < colores.Length; i++)
      {
        colores[i] = new Color[width];
        for (int j = 0; j < colores[i].Length; j++)
        {
          int cluster = Clustering[j + i * width];
          if (emptyClustersWhite && emptyClustersp != null && emptyClustersp.Contains(cluster))
            colores[i][j] = Colors.White;
          else
            colores[i][j] = getClusterBlueColor(cluster);
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;

    }

    public void actualizaMapaClustering_EnBlanco(int height, int width, int[] clustering, ArrayList emptyClustersp, bool emptyClustersBlack_, double[][] opacity)
    {
      uCtrlMallaHexagonal.clearArea();

      uCtrlMallaHexagonal.LabelsToMap = mapedLabels;
      Clustering = clustering;
      emptyClustersWhite = emptyClustersBlack_;
      countClusters();
      colores = new Color[height][];
      for (int i = 0; i < colores.Length; i++)
      {
        colores[i] = new Color[width];
        for (int j = 0; j < colores[i].Length; j++)
        {
          int cluster = Clustering[j + i * width];
          if (emptyClustersWhite && emptyClustersp != null && emptyClustersp.Contains(cluster))
            colores[i][j] = Colors.White;
          else
            colores[i][j] = Colors.White;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;

    }


    /// <summary>
    /// Count and save clusters names
    /// </summary>
    /// <param name="clustering"></param>
    private void countClusters()
    {
      //Checar si puede borrarse siempre
      clusterNames = new ArrayList();
      for (int i = 0; i < Clustering.Length; i++)
      {
        if (!clusterNames.Contains(Clustering[i]))
          clusterNames.Add(Clustering[i]);
      }
    }


    private Color getClusterGreyColor(int cluster)
    {
      //Encontrar la posición del cluster en la lista de orden
      //En el clustering los clusters se numeran desde 1
      cluster--;
      for(int i = 0;i < clusterOrderFromAreferenceCluster.Length;i++)
      {
        if ( cluster == clusterOrderFromAreferenceCluster[i])
        {
          Color valor = Colors.Black;
          int colorValue = (200 / clusterNames.Count) * i + 40;
          valor.R = (byte)colorValue;
          valor.G = (byte)colorValue;
          valor.B = (byte)colorValue;
          return valor;
        }
       
      }
      return Colors.Pink;     
    }

    private Color getClusterBlueColor(int cluster)
    {
      //Encontrar la posición del cluster en la lista de orden
      //En el clustering los clusters se numeran desde 1
      cluster--;
      for (int i = 0; i < clusterOrderFromAreferenceCluster.Length; i++)
      {
        if (cluster == clusterOrderFromAreferenceCluster[i])
        {
          Color valor = Colors.Black;
          int colorValue = (255 / (clusterNames.Count-1)) * i;
          if (colorValue == 0)
            colorValue = 5;

          valor.R = (byte)colorValue;
          valor.G = (byte)colorValue;
          valor.B = (byte)255;// (byte)colorValue;
          return valor;
        }

      }
      return Colors.Pink;
    }

    private Color getClusterColor(int temp)
    {
      Color valor = Colors.Black;

      #region Colores viejos
      //if (temp > 50)
      //{
      //  temp = 51;
      //}
      //  switch (temp)
      //  {
      //    case 51:
      //       Random rand = new Random((int)DateTime.Now.Ticks);
      //      int ind = rand.Next(489);
      //      valor.R = (byte)rgbs[ind, 0];
      //      valor.G = (byte)rgbs[ind, 1];
      //     valor.B = (byte)rgbs[ind, 2];
      //     break;

      //      case 50:
      //          valor.R = 160;
      //          valor.G = 214;
      //          valor.B = 212;

      //          break;
      //      case 49:
      //          valor.R = 160;
      //          valor.G = 214;
      //          valor.B = 121;

      //          break;
      //      case 48:
      //          valor.R = 160;
      //          valor.G = 183;
      //          valor.B = 214;

      //          break;
      //      case 47:
      //          valor.R = 169;
      //          valor.G = 160;
      //          valor.B = 214;

      //          break;
      //      case 46:
      //          valor.R = 201;
      //          valor.G = 160;
      //          valor.B = 214;

      //          break;
      //      case 45:
      //          valor.R = 214;
      //          valor.G = 160;
      //          valor.B = 194;

      //          break;
      //      case 44:
      //          valor.R = 214;
      //          valor.G = 160;


      //          break;
      //      case 43:
      //          valor.R = 204;
      //          valor.G = 190;
      //          valor.B = 160;

      //          break;
      //      case 42:

      //          valor.R = 204;
      //          valor.G = 214;
      //          valor.B = 160;

      //          break;
      //      case 41:
      //          valor.R = 172;
      //          valor.G = 214;
      //          valor.B = 160;


      //          break;

      //      case 40:
      //          valor.R = 128;
      //          valor.G = 255;
      //          valor.B = 255;

      //          break;
      //      case 39:
      //          valor.R = 169;
      //          valor.G = 108;
      //          valor.B = 222;

      //          break;
      //      case 38:
      //          valor.R = 108;
      //          valor.G = 116;
      //          valor.B = 222;

      //          break;
      //      case 37:
      //          valor.R = 108;
      //          valor.G = 184;
      //          valor.B = 222;

      //          break;
      //      case 36:
      //          valor.R = 108;
      //          valor.G = 222;
      //          valor.B = 191;

      //          break;
      //      case 35:
      //          valor.R = 108;
      //          valor.G = 222;
      //          valor.B = 123;

      //          break;
      //      case 34:
      //          valor.R = 161;
      //          valor.G = 222;
      //          valor.B = 108;

      //          break;
      //      case 33:
      //          valor.R = 222;
      //          valor.G = 214;
      //          valor.B = 108;

      //          break;
      //      case 32:
      //          valor.R = 222;
      //          valor.G = 146;
      //          valor.B = 108;

      //          break;
      //      case 31:
      //          valor.R = 222;
      //          valor.G = 108;
      //          valor.B = 139;

      //          break;
      //      case 30:
      //          valor.R = 222;
      //          valor.G = 146;
      //          valor.B = 214;

      //          break;
      //      case 29:
      //          valor.R = 184;
      //          valor.G = 146;
      //          valor.B = 222;

      //          break;
      //      case 28:
      //          valor.R = 146;
      //          valor.G = 153;
      //          valor.B = 222;

      //          break;
      //      case 27:
      //          valor.R = 146;
      //          valor.G = 198;
      //          valor.B = 222;

      //          break;
      //      case 26:
      //          valor.R = 146;
      //          valor.G = 222;
      //          valor.B = 199;

      //          break;
      //      case 25:
      //          valor.R = 146;
      //          valor.G = 222;
      //          valor.B = 154;

      //          break;
      //      case 24:
      //          valor.R = 183;
      //          valor.G = 222;
      //          valor.B = 146;

      //          break;
      //      case 23:
      //          valor.R = 222;
      //          valor.G = 214;
      //          valor.B = 146;

      //          break;
      //      case 22:
      //          valor.R = 222;
      //          valor.G = 169;
      //          valor.B = 146;

      //          break;
      //      case 21:
      //          valor.R = 222;
      //          valor.G = 146;
      //          valor.B = 168;

      //          break;
      //      case 20:
      //          valor.R = 184;
      //          valor.G = 146;
      //          valor.B = 222;

      //          break;
      //      case 19:
      //          valor.R = 146;
      //          valor.G = 153;
      //          valor.B = 222;

      //          break;
      //      case 18:
      //          valor.R = 146;
      //          valor.G = 199;
      //          valor.B = 222;

      //          break;
      //      case 17:
      //          valor.R = 146;
      //          valor.G = 222;
      //          valor.B = 199;

      //          break;
      //      case 16:
      //          valor.R = 146;
      //          valor.G = 222;
      //          valor.B = 153;

      //          break;
      //      case 15:
      //          valor.R = 255;
      //          valor.G = 61;
      //          valor.B = 127;

      //          break;
      //      case 14:
      //          valor.R = 255;
      //          valor.G = 158;
      //          valor.B = 157;

      //          break;
      //      case 13:
      //          valor.R = 218;
      //          valor.G = 216;
      //          valor.B = 167;
      //          break;

      //      case 12:
      //          valor.R = 127;
      //          valor.G = 199;
      //          valor.B = 175;

      //          break;
      //      case 11:
      //          valor.R = 63;
      //          valor.G = 184;
      //          valor.B = 175;

      //          break;

      //      case 10:
      //          valor.R = 143;
      //          valor.G = 206;
      //          valor.B = 214;

      //          break;
      //      case 9:
      //          valor.R = 107;
      //          valor.G = 172;
      //          valor.B = 201;

      //          break;
      //      case 8:
      //          valor.R = 45;
      //          valor.G = 95;
      //          valor.B = 115;

      //          break;
      //      case 7:
      //          valor.R = 242;
      //          valor.G = 82;
      //          valor.B = 96;

      //          break;
      //      case 6:
      //          valor.R = 195;
      //          valor.G = 174;
      //          valor.B = 141;

      //          break;
      //      case 5:
      //          valor.R = 220;
      //          valor.G = 242;
      //          valor.B = 172;

      //          break;
      //      case 4:
      //          valor.R = 162;
      //          valor.G = 242;
      //          valor.B = 197;

      //          break;
      //      case 3:
      //          valor.R = 174;
      //          valor.G = 216;
      //          valor.B = 242;
      //          break;

      //      case 2:
      //          valor.R = 180;
      //          valor.G = 162;
      //          valor.B = 242;

      //          break;
      //      case 1:
      //          valor.R = 242;
      //          valor.G = 162;
      //          valor.B = 206;

      //          break;
      //  }           
      #endregion


      if (temp < 489)
      {
        if (userSelectedColors.Contains(temp))
        {
          int[] intRGB = (int[])userSelectedColors[temp];
          valor.R = (byte)intRGB[0];
          valor.G = (byte)intRGB[1];
          valor.B = (byte)intRGB[2];
        }
        else
        {
          valor.R = (byte)rgbs[temp, 0];
          valor.G = (byte)rgbs[temp, 1];
          valor.B = (byte)rgbs[temp, 2];
        }
        return valor;
      }
      else
      {
        if (newColors.ContainsKey(temp))
          valor = (Color)newColors[temp];
        else
        {
          Random rand = new Random((int)DateTime.Now.Ticks);
          int indR = rand.Next(255);
          int indG = rand.Next(255);
          int indB = rand.Next(255);
          valor = Color.FromRgb((byte)indR, (byte)indG, (byte)indB);
          newColors.Add(temp, valor);

        }
        return valor;
      }
    }



    public void dibujaValores(double[][] valores, double min, double max)
    {
      colores = new Color[valores.Length][];
      double dif = max - min;

      double mitad = (max + min) / 2.0;

      double diferenciaAbajo = mitad - min;
      double diferenciaArriba = max - mitad;


      for (int i = 0; i < valores.Length; i++)
      {
        colores[i] = new Color[valores[i].Length];
        for (int j = 0; j < valores[i].Length; j++)
        {
          Color col = new Color();

          if (valores[i][j] == 0)
          {
            col.R = 0;
            col.G = 0;
            col.B = 0;
            col.A = 255;
          }
          else
          {
            if (valores[i][j] < mitad)
            {
              double valorColor = ((valores[i][j] - valorMinimo) / diferenciaAbajo) * 255;

              col.R = 0;
              col.G = (byte)(valorColor);
              col.B = 255;
              col.A = 255;
            }
            else
            {
              double valorColor = ((valores[i][j] - mitad) / diferenciaArriba) * 255;

              col.R = 0;
              col.G = 255;
              col.B = (byte)(255 - valorColor);
              col.A = 255;
            }

          }
          colores[i][j] = col;
        }
      }
      H = valores.Length;
      W = valores[0].Length;

      uCtrlMallaHexagonal.dibujaMalla(valores.Length, valores[0].Length, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }


    public void dibujaIndicadores(int height, int width, double[][] valoresColores)
    {
      H = height;
      W = width;

      buscaValorresMaximoYMinimoSinCero(valoresColores);
      //Crear los colores
      colores = new Color[valoresColores.Length][];
      double mitad = (valorMaximo + valorMinimo) / 2.0;
      double valorMedio = mitad;

      double diferenciaAbajo = mitad - valorMinimo;
      double diferenciaArriba = valorMaximo - mitad;



      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          Color color = new Color();
          if (valoresColores[i][j] != 0)
          {
            if (valoresColores[i][j] < mitad)
            {
              double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo) * 255;

              color.R = (byte)(valorColor);
              color.G = 255;
              color.B = 0;
              color.A = 255;
            }
            else
            {
              double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba) * 255;

              color.R = 255;
              color.G = (byte)(255 - valorColor);
              color.B = 0;
              color.A = 255;
            }
          }
          else
          {
            color.R = 0;
            color.G = 0;
            color.B = 0;
          }
          colores[i][j] = color;
        }
      }
      uCtrlMallaHexagonal.dibujaMalla(height, width, colores, opacity);
      uCtrlBarraCromatica.Visibility = System.Windows.Visibility.Hidden;
    }


    #endregion

    #region Métodos privados

    private void buscaValorresMaximoYMinimoSinCero(double[][] valoresColores)
    {
      valorMaximo = valorMinimo = valoresColores[0][0];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          if (valoresColores[i][j] != 0)
          {
            if (valoresColores[i][j] > valorMaximo)
              valorMaximo = valoresColores[i][j];
            if (valoresColores[i][j] < valorMinimo)
              valorMinimo = valoresColores[i][j];
          }
        }
      }
    }


    private void buscaValorresMaximoYMinimo(double[][] valoresColores)
    {
      valorMaximo = valorMinimo = valoresColores[0][0];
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

    private void fuenteToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void multipleSelectionToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.SeleccionMultiple = multipleSelectionToolStripMenuItem.Checked;
    }

    private void clearSelectionToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.clearHexagonosSeleccionados();
    }
    #endregion


    #region Eventos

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


    private void saveImageToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        ExportToPng(saveFileDialog1.FileName);
      }
    }
    #endregion



    private void backColorToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void greyToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (lbNombreMapa.Text == "Clustering" && colores != null && Clustering != null)
      {
        if (greyToolStripMenuItem.Checked)
        {
          actualizaMapaClustering_EnGris(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
        }
        else
        {
          dibujaMapaClustering(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
        }
      }
    }

       private void UCtrlMapa_Load(object sender, EventArgs e)
    {

    }

    private void strokeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.StrokeFilled = strokeToolStripMenuItem.Checked;
    }

    #region Opacity


    private void opacityToolStripMenuItem_Click(object sender, EventArgs e)
    {      
      setOpacity(opacityToolStripMenuItem.Checked);
    }



    private bool clusterBasedOpacity = false;

    private void clusterBToolStripMenuItem_Click(object sender, EventArgs e)
    {
      
      clusterBasedOpacity = clusterBToolStripMenuItem.Checked;
      if (clusterBasedOpacity && umatrixBasedToolStripMenuItem.Checked)
      {
        umatrixBasedToolStripMenuItem.Checked = false;
        uCtrlMallaHexagonal.umatrixOpacity = false;
      }

      setOpacity(clusterBToolStripMenuItem.Checked);
    }

    /// <summary>
    /// Opacidad 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void toolStripTextBox1_KeyPress(object sender, KeyPressEventArgs e)
    {

    }

    private void toolStripTextBoxMinOpacity_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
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
          setOpacity(clusterBToolStripMenuItem.Checked);
      }
    }

    /// <summary>
    /// Set Opacity
    /// </summary>
    /// <param name="opacityB">Bollean param</param>
    public void setOpacity(bool opacityB)
    {
      try
      {
        
        double temp = Double.Parse(toolStripTextBoxMinOpacity.Text);
        
        lastMinOpacity = minOpacity;
        minOpacity = temp;
        if (clusterBasedOpacity)
          opacity = reScaleOpacity(opacity);
        else
          opacity = equalOpacity();
        uCtrlMallaHexagonal.OpacityHexagonos = opacity;
        uCtrlMallaHexagonal.OpacityN = opacityB;
      }
      catch (Exception exce) { Console.WriteLine("" + exce.Message); }
    }

    /// <summary>
    /// Set diferent opacity
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    private double[][] reScaleOpacity(double[][] op)
    {
      double[][] result;
      result = new double[op.Length][];
      for (int i = 0; i < op.Length; i++)
      {
        result[i] = new double[op[i].Length];
        for (int j = 0; j < op[i].Length; j++)
        {
          result[i][j] = minOpacity + (1 - minOpacity) * (op[i][j] - lastMinOpacity) / (1 - lastMinOpacity);
        }
      }

      return result;
    }



    /// <summary>
    /// Set equal opacity to all neurons 
    /// </summary>
    /// <param name="op"></param>
    /// <returns></returns>
    private double[][] equalOpacity()
    {
      double[][] result;

      result = new double[H][];
      for (int i = 0; i < H; i++)
      {
        result[i] = new double[W];
        for (int j = 0; j < W; j++)
        {
          result[i][j] = minOpacity;
        }
      }

      return result;
    }



    #endregion

    private void changeClusterColorToolStripMenuItem_Click(object sender, EventArgs e)
    {
      colorDialog.ShowDialog(this);
    }

    public void selectClusterFromDefaultColors(int cluster)
    {
      frmSelectClusterColor frm = new frmSelectClusterColor(rgbs, cluster);
      frm.ShowDialog();
      int intSelected = frm.indexOfselectedColor;
      if (intSelected != -1)
      {
        int[] selectedColor = new int[3];

        selectedColor[0] = rgbs[intSelected, 0];
        selectedColor[1] = rgbs[intSelected, 1];
        selectedColor[2] = rgbs[intSelected, 2];

        if (userSelectedColors.Contains(cluster))
          userSelectedColors[cluster] = selectedColor;
        else
          userSelectedColors.Add(cluster, selectedColor);
        dibujaMapaClustering(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
      }
    }

    public void selectClusterColor(int cluster)
    {
      if (DialogResult.OK.Equals(colorDialog.ShowDialog()))
      {
        int[] selectedColor = new int[3];

        selectedColor[0] = colorDialog.Color.R;
        selectedColor[1] = colorDialog.Color.G;
        selectedColor[2] = colorDialog.Color.B;
        if (userSelectedColors.Contains(cluster))
          userSelectedColors[cluster] = selectedColor;
        else
          userSelectedColors.Add(cluster, selectedColor);

        dibujaMapaClustering(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);

      }
    }

    private void newLineForSpacesToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.NewLineWithSpacesInTheWord = newLineForSpacesToolStripMenuItem.Checked;
    }

    private void drawLabelsToolStripMenuItem1_Click(object sender, EventArgs e)
    {

      uCtrlMallaHexagonal.DrawLabels = drawLabelsToolStripMenuItem1.Checked;
    }

    private void fontToolStripMenuItem_Click(object sender, EventArgs e)
    {

      if ((fontDialog1.ShowDialog(this)).Equals(DialogResult.OK))
      {
        System.Drawing.Font font = fontDialog1.Font;

        uCtrlMallaHexagonal.FontFamily = new FontFamily(font.FontFamily.Name);
        uCtrlMallaHexagonal.FontSize = font.Size;
        uCtrlMallaHexagonal.Bold = font.Bold;
        uCtrlMallaHexagonal.Italic = font.Italic;
        uCtrlMallaHexagonal.FontColor = new Color();

        //uCtrlMallaHexagonal.FontColor.R = fontDialog1.Color.R;
        //uCtrlMallaHexagonal.FontColor.G = fontDialog1.Color.G;
        //uCtrlMallaHexagonal.FontColor.B = fontDialog1.Color.B;
        //uCtrlMallaHexagonal.FontColor.A = fontDialog1.Color.A;

      }
    }

    private void WhiteToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (lbNombreMapa.Text == "Clustering" && colores != null && Clustering != null)
      {
        if (whiteToolStripMenuItem.Checked)
        {
          actualizaMapaClustering_EnBlanco(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
        }
        else
        {
          dibujaMapaClustering(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
        }
      }
    }

    private void LogarithmToolStripMenuItem_Click(object sender, EventArgs e)
    {
      dibujaUMatrix(H, W, valoresUM, minUM, maxUM);
    }

    private void LabelsToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void blueToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (lbNombreMapa.Text == "Clustering" && colores != null && Clustering != null)
      {
        if (blueToolStripMenuItem.Checked)
        {
          actualizaMapaClustering_EnAzul(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
        }
        else
        {
          dibujaMapaClustering(colores.Length, colores[0].Length, Clustering, emptyClusters, emptyClustersWhite, opacity);
        }
      }
    }

    private void meanUMatrixToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (meanUMatrixToolStripMenuItem.Checked == true) { dibujaUMatrix(H, W, valoresUM, minUM, maxUM, meanUM); }
      else { dibujaUMatrix(H, W, valoresUM, minUM, maxUM); }
      
    }

    private void newLineForDiagonalToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.NewLineWithDiagonalInTheWord = newLineForDiagonalToolStripMenuItem.Checked;
    }

    private void blackBackToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.blackAndWhiteBackgroud(blackBackToolStripMenuItem.Checked);
    }

    private void lettersOnlyToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.FirstThreeLetters = lettersOnlyToolStripMenuItem.Checked;
    }

    private void umatrixBasedToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uCtrlMallaHexagonal.umatrixOpacity = umatrixBasedToolStripMenuItem.Checked;
      if (umatrixBasedToolStripMenuItem.Checked && clusterBToolStripMenuItem.Checked)
      {
        clusterBToolStripMenuItem.Checked = false;
        clusterBasedOpacity = false;
      }
      setOpacity(umatrixBasedToolStripMenuItem.Checked);
    }
  }
}
