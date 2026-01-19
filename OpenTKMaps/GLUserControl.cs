using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using OpenTK.Graphics.OpenGL;
using OpenTK;
using System.Windows.Input;
using System.Collections;
using Utilidades;


namespace OpenTKMaps
{
  public unsafe partial class GLUserControl : UserControl
  {
    private bool loaded = false;
    private String nombreMapa = "No Name";
    private Punto[][] centrosHexagonos = null;
    private Color[][] coloresHexagonos = null;
    private double[][] valores = null;
    private ArrayList polygons = new ArrayList();


    //Mapas
    private double valorMaximo;
    private double valorMinimo;

    //Clustering specific
    private ArrayList clusterNames;
    private int[] Clustering;
    private ArrayList emptyClusters = null;
    private bool clusterMapResize = true;
    private int[,] rgbs;


    private Color[][] colores = null;

    private Color yellow = Color.LightYellow;
    private Color red = Color.Red;
    int heightM;
    int widthM;
    bool dibujar = false;
    double highFactor = 20;
    private bool strokeFilled = true;

    //
    private bool showClusterContour = false;
    /// <summary>
    /// Arreglo de vecinos fuera del clustering. Usado para dibujar los contornos
    /// </summary>
    private NeighborsNotInMyClustering[][] neighborsNotInMyClustering = null;




    public GLUserControl()
    {
      InitializeComponent();
      rgbs = new int[,] {{255,0,0},
{89,24,0},
{51,36,26},
{89,67,22},
{179,176,134},
{61,153,0},
{191,255,217},
{121,242,234},
{38,115,153},
{102,143,204},
{83,83,166},
{45,38,51},
{140,105,138},
{255,64,140},
{229,0,0},
{64,17,0},
{242,206,182},
{255,213,128},
{140,138,105},
{70,128,32},
{115,153,130},
{77,153,148},
{29,86,115},
{77,107,153},
{32,32,64},
{145,0,217},
{166,0,133},
{191,48,105},
{217,0,0},
{51,14,0},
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

    }



    public String NombreMapa
    {
      get { return nombreMapa; }
      set
      {
        nombreMapa = value;
        labelName.Text = nombreMapa;
      }
    }

    /// Gets or Sets if hexagons are filled with a gradient brush
    /// </summary>
    public bool StrokeFilled
    {
      get { return strokeFilled; }
      set
      {
        strokeFilled = value;
      }
    }
    /// <summary>
    /// Actualiza el mapa
    /// </summary>
    public void updateMap()
    {

      SetupViewport();
      glControl.Invalidate();

    }

    public void showClusterContours(NeighborsNotInMyClustering[][] neig)
    {
      neighborsNotInMyClustering = neig;
      showClusterContour = true;
      glControl.Invalidate();
    }


    private void glControl_Resize(object sender, EventArgs e)
    {

      SetupViewport();
      glControl.Invalidate();

    }

    private void SetupViewport()
    {
      int w = glControl.Width;
      int h = glControl.Height;
      GL.MatrixMode(MatrixMode.Modelview);
      GL.LoadIdentity();
      //GL.Ortho(0, w, 0, h, -1000, 1000); // Bottom-left corner pixel has coordinate (0, 0)
      GL.Ortho(0, w, h, 0, -1000, 1000); // Bottom-left corner pixel has coordinate (0, 0)

      GL.Viewport(0, 0, w, h); // Use all of the glControl painting area
    }

    private void glControl_Load(object sender, EventArgs e)
    {
      loaded = true;
      GL.ClearColor(Color.Transparent);
      SetupViewport();
    }

    private void UserControl1_Load(object sender, EventArgs e)
    {

    }

    private void glControl_Paint(object sender, PaintEventArgs e)
    {
      if (!loaded) // Play nice
        return;

      glControl.MakeCurrent();

      GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
      GL.Rotate(x, Vector3.UnitX);
      GL.Rotate(y, Vector3.UnitY);
      GL.Rotate(z, Vector3.UnitZ);

      if (dibujar)
      {

        dibujaMalla(heightM, widthM, coloresHexagonos);
      }

      glControl.SwapBuffers();

    }


    #region Mapas

    /// <summary>
    /// Crea los centros de los hexagonos usando el tamaño actual del control
    /// </summary>
    /// <param name="numeroDeHexagonosH"></param>
    /// <param name="numeroDeHexagonosV"></param>
    public void dibujaMalla(int height, int width, Color[][] colores)
    {
      //Canvas areaDibujo = new Canvas();
      //objetosEtiquetas = new ArrayList();
      //objetosContornos = new ArrayList();

      polygons = new ArrayList();

      centrosHexagonos = new Punto[height][];

      coloresHexagonos = colores;

      double radio;
      double apotema;
      radio = glControl.Height / ((width) * 2);
      apotema = Math.Sqrt(Math.Pow(radio, 2) - Math.Pow(radio / 2, 2));

      //  //Radio maximo para hacer una cuadricula
      //  if (height > width)
      //      radio = areaDibujo.ActualHeight / ((height));
      //  else
      //      radio = areaDibujo.ActualWidth / ((width));
      //  radio = areaDibujo.ActualHeight / (height * 2);
      //   radio = (height < width ? areaDibujo.ActualHeight : areaDibujo.ActualWidth) / ((height) * 2);

      //   //Radio maximo porque se trata de hexagonos      
      //  radio = radio / Math.Cos(Math.PI / 6);
      //  radio = radio - radio / (height);

      //  //Apotema del hexagono
      //apotema = Math.Sqrt(3 * radio * radio / 4);
      //  //Coordenadas superiores izquierdas. Corresponden al primer hexagono


      double x0 = 2 * radio;
      double y0 = 2 * radio;
      //Avance en X: 2*apotema*cos30
      double avanceX = 2 * apotema * Math.Cos(Math.PI / 6);
      //Avance en Y
      double avanceY = 2 * apotema;

      for (int i = 0; i < height; i++)
      {
        centrosHexagonos[i] = new Punto[width];
      }

      for (int j = 0; j < width; j++)
      {
        for (int i = 0; i < height; i++)
        {

          //Centro del hexagono
          //double xc = x0 + j * avanceX;
          //double yc = !(j % 2 == 0) ? y0 + apotema + i * avanceY : y0 + i * avanceY;

          double xc = x0 + i * avanceX;
          double yc = !(i % 2 == 0) ? y0 + apotema + j * avanceY : y0 + j * avanceY;
          centrosHexagonos[i][j] = new Punto(xc, yc, 0);
          dibujaHexagono(centrosHexagonos[i][j], radio, i, j);
        }
      }



      ////Dibujar etiquetas despues para que queden sobre los hexagosno
      //foreach (TextBlock label in objetosEtiquetas)
      //  areaDibujo.Children.Add(label);
    }
    /// <summary>
    /// Calcula los vertices del hexagono a partir del centro y el radio y lo dibuja
    /// </summary>
    /// <param name="centro">CEntro del hexagon</param>
    /// <param name="radio">Radio del hexagono</param>
    /// <param name="i">Posición i del hexagono en la malla</param>
    /// <param name="j">Posición j del hexagono en la malla</param>
    public void dibujaHexagono(Punto centro, double radio, int i, int j)
    {
      /*
             P5---P6
       *    /       \
       *   P4       P1
       *    \       /
       *     P3---P2
       *        
       * */
      /*
       * El mapa corre de la izquierda superior izquierda. La "i" corre de izquierda a derecha y la "j" de arriba a bajo
       * */

      double[] zetas;
      zetas = getZetas(i, j);
      Poligono poligono = new Poligono();
      poligono.Points[0] = new Punto(centro.X + radio * Math.Cos(0), centro.Y + radio * Math.Sin(0), zetas[0]);
      poligono.Points[1] = new Punto(centro.X + radio * Math.Cos(Math.PI / 3), centro.Y + radio * Math.Sin(Math.PI / 3), zetas[1]);
      poligono.Points[2] = new Punto(centro.X + radio * Math.Cos(2 * Math.PI / 3), centro.Y + radio * Math.Sin(2 * Math.PI / 3), zetas[2]);
      poligono.Points[3] = new Punto(centro.X + radio * Math.Cos(Math.PI), centro.Y + radio * Math.Sin(Math.PI), zetas[3]);
      poligono.Points[4] = new Punto(centro.X + radio * Math.Cos(4 * Math.PI / 3), centro.Y + radio * Math.Sin(4 * Math.PI / 3), zetas[4]);
      poligono.Points[5] = new Punto(centro.X + radio * Math.Cos(5 * Math.PI / 3), centro.Y + radio * Math.Sin(5 * Math.PI / 3), zetas[5]);


      GL.Color3(coloresHexagonos[i][j].R, coloresHexagonos[i][j].G, coloresHexagonos[i][j].B);
      GL.Begin(BeginMode.Polygon);


      GL.Vertex3(poligono.Points[0].X, poligono.Points[0].Y, poligono.Points[0].Z);
      GL.Vertex3(poligono.Points[1].X, poligono.Points[1].Y, poligono.Points[1].Z);
      GL.Vertex3(poligono.Points[2].X, poligono.Points[2].Y, poligono.Points[2].Z);
      GL.Vertex3(poligono.Points[3].X, poligono.Points[3].Y, poligono.Points[3].Z);
      GL.Vertex3(poligono.Points[4].X, poligono.Points[4].Y, poligono.Points[4].Z);
      GL.Vertex3(poligono.Points[5].X, poligono.Points[5].Y, poligono.Points[5].Z);


      GL.End();

      if (strokeFilled)
      {
        //GL.Color3(Color.LightGray);
        GL.Color3(Color.Black);
        GL.Begin(BeginMode.LineLoop);
        GL.Vertex3(poligono.Points[0].X, poligono.Points[0].Y, poligono.Points[0].Z);
        GL.Vertex3(poligono.Points[1].X, poligono.Points[1].Y, poligono.Points[1].Z);
        GL.Vertex3(poligono.Points[2].X, poligono.Points[2].Y, poligono.Points[2].Z);
        GL.Vertex3(poligono.Points[3].X, poligono.Points[3].Y, poligono.Points[3].Z);
        GL.Vertex3(poligono.Points[4].X, poligono.Points[4].Y, poligono.Points[4].Z);
        GL.Vertex3(poligono.Points[5].X, poligono.Points[5].Y, poligono.Points[5].Z);
        GL.End();
      }

      poligono.Name = "Polygon_" + i + "_" + j;
      polygons.Add(poligono);




      //polygon.MouseLeftButtonUp += new MouseButtonEventHandler(ellipse1_MouseUp);

      ////polygon.MouseDown

      //fillPolygon(polygon, i, j, polygon.Points);




      ////addToolTip(i, j, polygon);

      ////Agregarlo al area de dibujo
      //areaDibujo.Children.Add(polygon);
      //polygons.Add(polygon);

      if (showClusterContour)
      {
        ArrayList clusterContours = getClusterContoursLines(poligono, i, j);
        if (clusterContours != null)
        {
          foreach (Linea linea in clusterContours)
          {
            GL.Color3(Color.Black);
            GL.Begin(BeginMode.Lines);
            GL.Vertex3(linea.from.X, linea.from.Y, linea.from.Z);
            GL.Vertex3(linea.to.X, linea.to.Y, linea.to.Z);
            GL.End();
          }
        }
      }


      ////Build the label objects
      //Point puntoEtiqueta = new Point(p5.X, p5.Y);

      //if (drawLabels && labelsToMap != null)
      //{
      //  for (int d = 0; d < labelsToMap.Count; d++)
      //  {
      //    LabelSet tempLS = labelsToMap[d];
      //    if (tempLS.DrawLabelSet && !tempLS.Drawn)
      //    {
      //      //Etiqueta
      //      TextBlock txtB = getTextBlockForLabel(puntoEtiqueta, i, j, tempLS, d);
      //      if (txtB != null)
      //        objetosEtiquetas.Add(txtB);
      //    }
      //  }
      //}



    }

    private double[] getZetas(int i, int j)
    {

      /*          N5
                P5---P6
          *  N4/       \N6
          *   P4       P1
          *  N3\       /N1
          *     P3---P2
          *        N2
* */

      /*
       * El mapa corre de la izquierda superior izquierda. La "i" corre de zquierda a derecha y la "j" de arriba a bajo
       * */

      double[] result = new double[6];
      for (int k = 0; k < result.Length; k++)
        result[k] = valores[i][j];

      if (i % 2 == 0)
      {//Par
        if (i - 1 >= 0)
        {
          //N3 - Promedia con P3 y P4
          result[2] += valores[i - 1][j];
          result[3] += valores[i - 1][j];
          if (j - 1 >= 0)
          {
            //N4 - Promedia con P4 y P5
            result[3] += valores[i - 1][j - 1];
            result[4] += valores[i - 1][j - 1];
          }
        }
        if (i + 1 < heightM && j - 1 >= 0)
        {
          //N6 - Promedia con P6 y P1
          result[5] += valores[i + 1][j - 1];
          result[0] += valores[i + 1][j - 1];
        }
        if (j - 1 >= 0)
        {
          //N5 - Promedia con P5 y P6
          result[4] += valores[i][j - 1];
          result[5] += valores[i][j - 1];
        }
        if (j + 1 < widthM)
        {
          //N2 - Primedia con P2 y P3
          result[1] += valores[i][j + 1];
          result[2] += valores[i][j + 1];

        }
        if (i + 1 < heightM)
        {
          //N1 - Promedia con P1 y P2
          result[0] += valores[i + 1][j];
          result[1] += valores[i + 1][j];
        }
      }
      else
      {//Impar
        if (j - 1 >= 0)
        {
          //N5 Promedia con P5 y P6
          result[4] += valores[i][j - 1];
          result[5] += valores[i][j - 1];

        }
        if (j + 1 < widthM)
        {
          //N2 Promedia con P2 y P3
          result[1] += valores[i][j + 1];
          result[2] += valores[i][j + 1];
        }
        if (i - 1 >= 0)
        {
          //N4 Promedia con P4 y P5
          result[3] += valores[i - 1][j];
          result[4] += valores[i - 1][j];
        }
        if (i + 1 < heightM)
        {
          //N6 promedia con p1 y p6
          result[0] += valores[i + 1][j];
          result[5] += valores[i + 1][j];
          if (j + 1 < widthM && i + 1 < heightM)
          {
            //N1 promedia con p1 y p2
            result[0] += valores[i + 1][j + 1];
            result[1] += valores[i + 1][j + 1];
          }
        }
        if (i - 1 >= 0 && j + 1 < widthM)
        {
          //N3 promedia con p3 y 4
          result[2] += valores[i - 1][j + 1];
          result[3] += valores[i - 1][j + 1];
        }
      }
      for (int k = 0; k < result.Length; k++)
        result[k] = (result[k] / 3) * highFactor;
      return result;
    }


    private ArrayList getClusterContoursLines(Poligono polygon, int i, int j)
    {
      if (neighborsNotInMyClustering[i][j].HaveNeighborsNotInMyClustering)
      {
        ArrayList result = new ArrayList();
        foreach (string neighbor in neighborsNotInMyClustering[i][j].NeighborsNotInMyClusteringList)
        { //Dibujar una linea por cada vecino que no esta en mi clustering

          int[] coord = Neighbors.getNeighborCoords(i, j, neighbor);

          if (coord != null)
          {
            Punto[] points = Neighbors.getPoints(polygon, neighbor);
            if (points != null)
            {
              Linea linea = getLinea(points);
              result.Add(linea);
            }
          }
        }
        return result;
      }
      return null;
    }

    private Linea getLinea(Punto[] points)
    {
      Linea linea = new Linea();
      linea.from = points[0];
      linea.to = points[1];
      return linea;
    }

    private Linea getLinea(Punto[] points, Color color)
    {
      Linea linea = new Linea();

      linea.from = points[0];
      linea.to = points[1];

      return linea;
    }


    public void dibujaComponente(int height, int width, double[][] valoresColores)
    {
      valores = valoresColores;
      buscaValorresMaximoYMinimo(valoresColores);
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
          if (valoresColores[i][j] < mitad)
          {
            //De verde a amarillo
            double valorColor = ((valoresColores[i][j] - valorMinimo) / diferenciaAbajo) * 255;
            color = Color.FromArgb(255, (byte)(valorColor), 255, 0);
          }
          else
          {
            double valorColor = ((valoresColores[i][j] - mitad) / diferenciaArriba) * 255;
            color = Color.FromArgb(255, 255, (byte)(255 - valorColor), 0);
          }
          colores[i][j] = color;
        }
      }

      heightM = height;
      widthM = width;
      coloresHexagonos = colores;
      dibujar = true;
      glControl.Invalidate();

    }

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

    public void dibujaUMatrix(int height, int width, double[][] valoresColores, double minUM, double maxUM)
    {
      double dif = maxUM - minUM;
      valores = valoresColores;
      colores = new Color[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = ((valoresColores[i][j] - minUM) / dif) * 255;
          Color col = Color.FromArgb(255, (byte)valor, 0);

          colores[i][j] = col;
          if (valoresColores[i][j] == minUM)
            red = col;
          if (valoresColores[i][j] == maxUM)
            yellow = col;

          //colores[i][j]= Color.FromArgb(255, 255, 255);
        }
      }

      heightM = height;
      widthM = width;
      coloresHexagonos = colores;
      dibujar = true;
      glControl.Invalidate();


      //lbMax.Text = "" + maxUM;
      //lbMin.Text = "" + minUM;

      //uCtrlBarraCromatica.setRG(red, yellow);
      //uCtrlBarraCromatica.redibujaRectangulo(3);
    }


    public void dibujaQE(int height, int width, double[][] valoresColores)
    {
      valores = valoresColores;
      colores = new Color[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = valoresColores[i][j] * 255;

          Color col = Color.FromArgb(255, valor == 0 ? (byte)0 : (byte)(255), valor == 0 ? (byte)0 : (byte)(255 - valor), valor == 0 ? (byte)0 : (byte)(255 - valor));

          colores[i][j] = col;
        }
      }
      heightM = height;
      widthM = width;
      coloresHexagonos = colores;
      dibujar = true;
      glControl.Invalidate();
    }

    public void dibujaFrecc(int height, int width, double[][] valoresColores)
    {
      valores = valoresColores;
      colores = new Color[valoresColores.Length][];
      for (int i = 0; i < valoresColores.Length; i++)
      {
        colores[i] = new Color[valoresColores[i].Length];
        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          double valor = valoresColores[i][j] * 255;
          Color col = Color.FromArgb(255, (byte)valor, (byte)(255 - valor), 0);

          colores[i][j] = col;
        }
      }
      heightM = height;
      widthM = width;
      coloresHexagonos = colores;
      dibujar = true;
      glControl.Invalidate();
    }

    public void dibujaMapaClustering(int height, int width, int[] clustering, ArrayList emptyClustersp)
    {

      emptyClusters = emptyClustersp;


      //uCtrlMallaHexagonal.LabelsToMap = MapedLabels.Instancia;

      colores = new Color[height][];
      Clustering = clustering;
      if (greyToolStripMenuItem.Checked)
      {
        actualizaMapaClustering(height, width, clustering, emptyClusters);
      }
      else
      {
        for (int i = 0; i < height; i++)
        {
          colores[i] = new Color[width];
          for (int j = 0; j < width; j++)
          {
            int cluster = Clustering[j + i * width];
            if (emptyClustersp != null && emptyClustersp.Contains(cluster))
              colores[i][j] = Color.Black;
            else
              colores[i][j] = getClusterColor(clustering[j + i * width]);
          }
        }
        dibujaMalla(height, width, colores);
      }

    }

    public void actualizaMapaClustering(int height, int width, int[] clustering, ArrayList emptyClustersp)
    {

      //uCtrlMallaHexagonal.LabelsToMap = MapedLabels.Instancia;
      Clustering = clustering;
      countClusters();
      colores = new Color[height][];
      for (int i = 0; i < colores.Length; i++)
      {
        colores[i] = new Color[width];
        for (int j = 0; j < colores[i].Length; j++)
        {
          int cluster = Clustering[j + i * width];
          if (emptyClustersp != null && emptyClustersp.Contains(cluster))
            colores[i][j] = Color.Black;
          else
            colores[i][j] = getClusterGreyColor(cluster);
        }
      }
      dibujaMalla(height, width, colores);


    }

    private Color getClusterGreyColor(int cluster)
    {
      Color valor = Color.Black;
      int colorValue = (200 / clusterNames.Count) * cluster + 40;
      valor = Color.FromArgb(colorValue, colorValue, colorValue);

      return valor;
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

    private Color getClusterColor(int temp)
    {
      Color valor = Color.Black;

      //if (temp > 50)
      //{
      Random rand = new Random();
      int ind = rand.Next(490);
      valor = Color.FromArgb(rgbs[ind, 0], rgbs[ind, 1], rgbs[ind, 0]);
      //}
      //switch (temp)
      //{
      //  case 50:
      //    valor = Color.FromArgb(160, 214, 212);
      //    break;
      //  case 49:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 160;
      //    valor.G = 214;
      //    valor.B = 121;

      //    break;
      //  case 48:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 160;
      //    valor.G = 183;
      //    valor.B = 214;

      //    break;
      //  case 47:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 169;
      //    valor.G = 160;
      //    valor.B = 214;

      //    break;
      //  case 46:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 201;
      //    valor.G = 160;
      //    valor.B = 214;

      //    break;
      //  case 45:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 214;
      //    valor.G = 160;
      //    valor.B = 194;

      //    break;
      //  case 44:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 214;
      //    valor.G = 160;


      //    break;
      //  case 43:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 204;
      //    valor.G = 190;
      //    valor.B = 160;

      //    break;
      //  case 42:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 204;
      //    valor.G = 214;
      //    valor.B = 160;

      //    break;
      //  case 41:
      //    valor = Color.FromArgb(160, 214, 212);
      //    valor.R = 172;
      //    valor.G = 214;
      //    valor.B = 160;


      //    break;

      //  case 40:

      //    valor.R = 128;
      //    valor.G = 255;
      //    valor.B = 255;

      //    break;
      //  case 39:
      //    valor.R = 169;
      //    valor.G = 108;
      //    valor.B = 222;

      //    break;
      //  case 38:
      //    valor.R = 108;
      //    valor.G = 116;
      //    valor.B = 222;

      //    break;
      //  case 37:
      //    valor.R = 108;
      //    valor.G = 184;
      //    valor.B = 222;

      //    break;
      //  case 36:
      //    valor.R = 108;
      //    valor.G = 222;
      //    valor.B = 191;

      //    break;
      //  case 35:
      //    valor.R = 108;
      //    valor.G = 222;
      //    valor.B = 123;

      //    break;
      //  case 34:
      //    valor.R = 161;
      //    valor.G = 222;
      //    valor.B = 108;

      //    break;
      //  case 33:
      //    valor.R = 222;
      //    valor.G = 214;
      //    valor.B = 108;

      //    break;
      //  case 32:
      //    valor.R = 222;
      //    valor.G = 146;
      //    valor.B = 108;

      //    break;
      //  case 31:
      //    valor.R = 222;
      //    valor.G = 108;
      //    valor.B = 139;

      //    break;
      //  case 30:
      //    valor.R = 222;
      //    valor.G = 146;
      //    valor.B = 214;

      //    break;
      //  case 29:
      //    valor.R = 184;
      //    valor.G = 146;
      //    valor.B = 222;

      //    break;
      //  case 28:
      //    valor.R = 146;
      //    valor.G = 153;
      //    valor.B = 222;

      //    break;
      //  case 27:
      //    valor.R = 146;
      //    valor.G = 198;
      //    valor.B = 222;

      //    break;
      //  case 26:
      //    valor.R = 146;
      //    valor.G = 222;
      //    valor.B = 199;

      //    break;
      //  case 25:
      //    valor.R = 146;
      //    valor.G = 222;
      //    valor.B = 154;

      //    break;
      //  case 24:
      //    valor.R = 183;
      //    valor.G = 222;
      //    valor.B = 146;

      //    break;
      //  case 23:
      //    valor.R = 222;
      //    valor.G = 214;
      //    valor.B = 146;

      //    break;
      //  case 22:
      //    valor.R = 222;
      //    valor.G = 169;
      //    valor.B = 146;

      //    break;
      //  case 21:
      //    valor.R = 222;
      //    valor.G = 146;
      //    valor.B = 168;

      //    break;
      //  case 20:
      //    valor.R = 184;
      //    valor.G = 146;
      //    valor.B = 222;

      //    break;
      //  case 19:
      //    valor.R = 146;
      //    valor.G = 153;
      //    valor.B = 222;

      //    break;
      //  case 18:
      //    valor.R = 146;
      //    valor.G = 199;
      //    valor.B = 222;

      //    break;
      //  case 17:
      //    valor.R = 146;
      //    valor.G = 222;
      //    valor.B = 199;

      //    break;
      //  case 16:
      //    valor.R = 146;
      //    valor.G = 222;
      //    valor.B = 153;

      //    break;
      //  case 15:
      //    valor.R = 255;
      //    valor.G = 61;
      //    valor.B = 127;

      //    break;
      //  case 14:
      //    valor.R = 255;
      //    valor.G = 158;
      //    valor.B = 157;

      //    break;
      //  case 13:
      //    valor.R = 218;
      //    valor.G = 216;
      //    valor.B = 167;
      //    break;

      //  case 12:
      //    valor.R = 127;
      //    valor.G = 199;
      //    valor.B = 175;

      //    break;
      //  case 11:
      //    valor.R = 63;
      //    valor.G = 184;
      //    valor.B = 175;

      //    break;

      //  case 10:
      //    valor.R = 143;
      //    valor.G = 206;
      //    valor.B = 214;

      //    break;
      //  case 9:
      //    valor.R = 107;
      //    valor.G = 172;
      //    valor.B = 201;

      //    break;
      //  case 8:
      //    valor.R = 45;
      //    valor.G = 95;
      //    valor.B = 115;

      //    break;
      //  case 7:
      //    valor.R = 242;
      //    valor.G = 82;
      //    valor.B = 96;

      //    break;
      //  case 6:
      //    valor.R = 195;
      //    valor.G = 174;
      //    valor.B = 141;

      //    break;
      //  case 5:
      //    valor.R = 220;
      //    valor.G = 242;
      //    valor.B = 172;

      //    break;
      //  case 4:
      //    valor.R = 162;
      //    valor.G = 242;
      //    valor.B = 197;

      //    break;
      //  case 3:
      //    valor.R = 174;
      //    valor.G = 216;
      //    valor.B = 242;
      //    break;

      //  case 2:
      //    valor.R = 180;
      //    valor.G = 162;
      //    valor.B = 242;

      //    break;
      //  case 1:
      //    valor.R = 242;
      //    valor.G = 162;
      //    valor.B = 206;

      //    break;
      //}
      return valor;
    }


    #endregion

    private void strokeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      strokeFilled = strokeToolStripMenuItem.Checked;
      glControl.Invalidate();
    }

    //Camera

    int x = 0;
    int y = 0;
    int z = 0;

    private void glControl_KeyDown(object sender, KeyEventArgs e)
    {
      if (e.KeyCode == Keys.X && e.Shift)
      {
        x = -1;
        y = 0;
        z = 0;
        glControl.Invalidate();
      }
      else if (e.KeyCode == Keys.X)
      {
        x = 1;
        y = 0;
        z = 0;
        glControl.Invalidate();
      }

      if (e.KeyCode == Keys.Y && e.Shift)
      {
        y = -1;
        x = 0;
        z = 0;
        glControl.Invalidate();
      }
      else if (e.KeyCode == Keys.Y)
      {
        y = 1;
        x = 0;
        z = 0;
        glControl.Invalidate();
      }

      if (e.KeyCode == Keys.Z && e.Shift)
      {
        z = -1;
        y = 0;
        x = 0;
        glControl.Invalidate();
      }
      else if (e.KeyCode == Keys.Z)
      {
        z = 1;
        y = 0;
        x = 0;
        glControl.Invalidate();
      }

    }

    private void glControl_KeyUp(object sender, KeyEventArgs e)
    {

    }

    private void glControl_MouseMove(object sender, MouseEventArgs e)
    {

    }

    private void glControl_MouseDown(object sender, MouseEventArgs e)
    {
      x = 0;
      y = 0;
      z = 0;

      glControl.Invalidate();
    }

    private void glControl_MouseUp(object sender, MouseEventArgs e)
    {

    }

    private void glControlMouseWheel(object sender, MouseEventArgs e)
    {

    }

    private void greyToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

  }


}
