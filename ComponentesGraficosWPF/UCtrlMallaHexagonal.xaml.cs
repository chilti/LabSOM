using System;
using System.IO;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections;
using ComponentesGraficosWPF.Labels;
using TestMySpline;
using Utilidades;

namespace ComponentesGraficosWPF
{
  /// <summary>
  /// Interaction logic for UCtrlMallaHexagonal.xaml
  /// </summary>
  public partial class UCtrlMallaHexagonal : UserControl
  {

    #region fileds

    private Point[][] centrosHexagonos = null;

    private Color[][] coloresHexagonos = null;

    public static double[][] umatrix = null;
    public bool umatrixOpacity = false;
   

    private double[][] opacityHexagonos = null;

    private MapedLabels labelsToMap = null;



    private ArrayList hexagonosSeleccionados = null;

    private ArrayList polygons = null;

    private bool strokeFilled = false;
    private static bool seleccionMultiple = false;
    private DrawingGroup dra = new DrawingGroup();
    private Color fontColor = Colors.Blue;
    private bool bold = false;
    private bool italic = false;
    private bool isComponentMap = false;
    private static bool seleccionNeuronas = true;
    private static bool drawLabels = false;
    private static bool drawLabelsOnComponentMaps = false;
    private static bool drawYearsLabels = false;
    
    private bool opacity = false;
    private bool newLineEachWord = false;
    private bool newLineDiagonal = false;
    private static bool firstThreeLetters = false;

    /// <summary>
    /// Se almacenan las etiquetas para agregarlas al canvas al final.
    /// </summary>
    private ArrayList objetosEtiquetas = null;

    /// <summary>
    /// Se alamacenan las lineas de contornos para apregarlas despues de los poligonos
    /// </summary>
    private ArrayList objetosContornos = null;

    private ArrayList objetosPrueba = null;

    public delegate void SelectedNeuronEventHandler(object sender, SelectedNeuronEventArgs e);
    public event SelectedNeuronEventHandler selectedNeuronEvent;

    public int[] Clustering;
    public ArrayList emptyClusters = null;
    public bool emptyClustersWhite;
    private int heightG;
    private int widthG;

    /// <summary>
    /// Dagging label
    /// </summary>
    TextBlock etiquetaGlyphsDragging = null;
    bool draggingLabel = false;

    //
    private bool showClusterContour = false;
    /// <summary>
    /// Arreglo de vecinos fuera del clustering. Usado para dibujar los contornos
    /// </summary>
    private NeighborsNotInMyClustering[][] neighborsNotInMyClustering = null;
    //private int[] clustering = null;

    
    private Hashtable LabelsListPoints = new Hashtable();


    #endregion

    #region Constructors
    /// <summary>
    /// Constructor que recibe los parámetros necesarios para dibujar la malla de hexagonos
    /// </summary>
    /// <param name="numeroDeHexagonosH">Numero de hexagonos horizontales </param>
    /// <param name="numeroDeHexagonosV">Numero de hexagonos verticales</param>
    /// <param name="colores"></param>
    public UCtrlMallaHexagonal(int height, int width, Color[][] colores)
    {
      InitializeComponent();
      hexagonosSeleccionados = new ArrayList();
      coloresHexagonos = colores;
      labelsToMap = MapedLabels.Instancia;
      drawPath = true;
      dibujaMalla(height, width, coloresHexagonos, opacityHexagonos);

    }

    /// <summary>
    /// Contructor por defecto
    /// </summary>
    public UCtrlMallaHexagonal()
    {
      InitializeComponent();
      hexagonosSeleccionados = new ArrayList();
      labelsToMap = MapedLabels.Instancia;
      drawPath = true;
    }
    #endregion

    #region Propiedades

    /// <summary>
    /// Gets or Sets if hexagons are filled with a gradient brush
    /// </summary>
    public bool StrokeFilled
    {
      get { return strokeFilled; }
      set
      {
        strokeFilled = value;
        dibujaMalla();
      }
    }

    public bool drawPath
    {
      get;
      set;
    }

    public bool IsComponentMap
    {
      get { return isComponentMap; }
      set { isComponentMap = value; }
    }
    /// <summary>
    /// Gets or Sets if opacity is drawn
    /// </summary>
    public bool OpacityN
    {
      get { return opacity; }
      set
      {
        opacity = value;
        dibujaMalla();
      }
    }

    public double[][] OpacityHexagonos
    {
      get { return opacityHexagonos; }
      set
      {
        opacityHexagonos = value;
        dibujaMalla();
      }
    }

    

    /// <summary>
    /// Sets or gets the propertie showClusterContour
    /// </summary>
    public bool ShowClusters
    {
      get { return showClusterContour; }
      set { showClusterContour = value; }
    }
    public bool NewLineWithSpacesInTheWord
    {
      get { return newLineEachWord; }
      set { newLineEachWord = value; }
    }

    public bool NewLineWithDiagonalInTheWord
    {
      get { return newLineDiagonal; }
      set { newLineDiagonal = value; }
    }

    public bool FirstThreeLetters
    {
      get { return firstThreeLetters; }
      set { firstThreeLetters = value; }
    }

    /// <summary>
    /// Array with de lists of neighbors belonging to another cluster
    /// </summary>
    public NeighborsNotInMyClustering[][] NeighborsNotInMyClustering
    {
      get { return neighborsNotInMyClustering; }
      set { neighborsNotInMyClustering = value; }
    }

    /// <summary>
    /// get and set if bold
    /// </summary>
    public bool Bold
    {
      get { return bold; }
      set { bold = value; }
    }
    /// <summary>
    /// get and sets if italic
    /// </summary>
    public bool Italic
    {
      get { return italic; }
      set { italic = value; }
    }

    /// <summary>
    /// 
    /// </summary>
    public Color FontColor
    {
      get { return fontColor; }
      set
      {
        fontColor = value;
        this.UpdateLayout();
      }
    }

    /// <summary>
    /// Regresa o establece la lista de hexagonos seleccionados
    /// </summary>
    public ArrayList HexagonosSeleccionados
    {
      get { return hexagonosSeleccionados; }
      set { hexagonosSeleccionados = value; }
    }

    /// <summary>
    /// Regresa o estable los colores de los hexagonos
    /// </summary>
    public Color[][] ColoresHexagonos
    {
      get { return coloresHexagonos; }
      set
      {
        Color[][] coloresT = value;
        if (coloresHexagonos.Length == coloresT.Length && coloresHexagonos[0].Length == coloresT[0].Length)
          coloresHexagonos = value;
        else
          MessageBox.Show("La matriz de colores que intenta establecer no tiene las mismas dimensiones que la actual", "Dimensiones diferentes", MessageBoxButton.OK, MessageBoxImage.Error);
      }
    }

    /// <summary>
    /// Devuleve o establece el tipo de seleccion: Multiple o simple
    /// </summary>
    public bool SeleccionMultiple
    {
      get { return seleccionMultiple; }
      set { seleccionMultiple = value; }
    }

    /// <summary>
    /// Seleccion de neuronas o de etiquetas
    /// </summary>
    public bool SeleccionDeNeuronas
    {
      get { return seleccionNeuronas; }
      set { seleccionNeuronas = value; }
    }

    /// <summary>
    /// Set of label sets to map
    /// </summary>
    public MapedLabels LabelsToMap
    {
      get { return labelsToMap; }
      set { labelsToMap = value; }
    }

    public double[][] UMATRIX
    {     
      set { umatrix = value; }
    }

    public bool DrawLabels
    {
      get { return drawLabels; }
      set
      {
        drawLabels = value;

        dibujaMalla();

      }
    }

    public bool DrawLabelsOnComponentMaps
    {
      get { return drawLabelsOnComponentMaps; }
      set
      {
        drawLabelsOnComponentMaps = value;

        dibujaMalla();

      }
    }

    public bool DrawYearsLabels
    {
      get { return drawYearsLabels; }
      set
      {
        drawYearsLabels = value;
        dibujaMalla();
      }
    }
    #endregion

    #region Eventos

    protected void etiqueta_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
      etiquetaGlyphsDragging = sender as TextBlock;
      draggingLabel = true;
    }

    protected void OnSelectedNeuronEvent(SelectedNeuronEventArgs e)
    {
      if (selectedNeuronEvent != null)
        selectedNeuronEvent(this, e);
    }


    private void ellipse1_MouseUp(object sender, MouseButtonEventArgs e)
    {
      Polygon selectedN = sender as Polygon;
      string[] name = selectedN.Name.Split('_');
      if (name[0] == "Polygon")
      {
        OnSelectedNeuronEvent(new SelectedNeuronEventArgs(int.Parse(name[1]), int.Parse(name[2]), e.ClickCount));
      }
      agregaHexagonoASeleccion(selectedN);
      dibujaHexagonosSeleccionados();

      if (draggingLabel)
      {
        dibujaEtiqueMovida(selectedN, name);
      }
    }

    private void dibujaEtiqueMovida(Polygon selectedN, string[] name)
    {
      //Put it int the new neuron
      etiquetaGlyphsDragging.Margin = new Thickness(selectedN.Points[2].X, selectedN.Points[3].Y, 0, 0);

      //Remove it from the array
      string[] temp = etiquetaGlyphsDragging.Tag.ToString().Split(';');

      int inueva = int.Parse(name[1]);
      int jnueva = int.Parse(name[2]);
      etiquetaGlyphsDragging.Tag = "Label;" + inueva + ";" + jnueva + ";" + temp[3];

      int ivieja = int.Parse(temp[1]);
      int jvieja = int.Parse(temp[2]);

      //Add it to the droped neuron
      labelsToMap[int.Parse(temp[3])][inueva][jnueva].Add(labelsToMap[int.Parse(temp[3])][ivieja][jvieja][0]);
      labelsToMap[int.Parse(temp[3])][ivieja][jvieja].RemoveAt(0);

      etiquetaGlyphsDragging = null;

      draggingLabel = false;
    }

    /// <summary>
    /// Metodo que ejecuta el redibujado despues de un cambio en el tamaño del control
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
      dibujaMalla();
    }
    #endregion

    #region metodos

    public void blackAndWhiteBackgroud(bool blackB)
    {
      if (blackB)
        this.Background = new SolidColorBrush(Colors.Black);
      else
        this.Background = new SolidColorBrush(Colors.White);
    }

    private bool isInMayClustering(int i, int j, int ii, int jj)
    {
      bool result = true;

      return result;
    }

    private void actualizaDibujo()
    {
      areaDibujo.UpdateLayout();
    }
    /// <summary>
    /// Metodo para redibujar la malla cuando cambia el tamaño del control
    /// </summary>
    public void dibujaMalla()
    {
      if (centrosHexagonos != null)
      {
        areaDibujo.Children.Clear();
        dibujaMalla(centrosHexagonos.Length, centrosHexagonos[0].Length, coloresHexagonos, opacityHexagonos);
      }
    }

    public void clearArea()
    {
      areaDibujo.Children.Clear();
    }
    

    /// <summary>
    /// Crea los centros de los hexagonos usando el tamaño actual del control
    /// </summary>
    /// <param name="numeroDeHexagonosH"></param>
    /// <param name="numeroDeHexagonosV"></param>
    public void dibujaMalla(int height, int width, Color[][] colores, double[][] opacity)
    {
      //Canvas areaDibujo = new Canvas();
      objetosEtiquetas = new ArrayList();
      objetosContornos = new ArrayList();
      polygons = new ArrayList();
      heightG = height;
      widthG = width;
      centrosHexagonos = new Point[height][];

      coloresHexagonos = colores;
      opacityHexagonos = opacity;

      double radio;
      double apotema;
      radio = areaDibujo.ActualHeight / ((width) * 2);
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


      initiateHashtableForPATH();

      for (int i = 0; i < height; i++)
      {
        centrosHexagonos[i] = new Point[width];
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
          centrosHexagonos[i][j] = new Point(xc, yc);
          dibujaHexagono(centrosHexagonos[i][j], radio, i, j);
        }
      }


 

      //Agregar los contornos de los clusters
      foreach (Line linea in objetosContornos)
        areaDibujo.Children.Add(linea);


      ///PATH
      if (labelsToMap != null && drawPath)//Por alguna razón si no se dibijan las etqietas, no se dibujanm bien los splines
      {
        if (isComponentMap)
        {
          if (drawLabelsOnComponentMaps)
          {
            AddPathToAreaDibujo(getPathSpline());
          }
        }
        else
        {
          AddPathToAreaDibujo(getPathSpline());
        }

      }

      //Dibujar etiquetas despues para que queden sobre los hexagosno
      foreach (TextBlock label in objetosEtiquetas)
        areaDibujo.Children.Add(label);
    }

    private void initiateHashtableForPATH()
    {
      if(labelsToMap != null)
      {
        foreach (LabelSet tempLS in labelsToMap)
        {
          if (tempLS.LabelSetName.Contains("PATH") && tempLS.DrawLabelSet)
          {
            LabelsListPoints[tempLS.LabelSetName] = new Point[tempLS.LabelsList.Length];
          }
        }
      }
      
    }

    /// <summary>
    /// Agrega las polilinbeas al área de dibujo
    /// </summary>
    /// <param name="path"></param>
    private void AddPathToAreaDibujo(ArrayList path)
    {
      foreach(Polyline myPolyline in path)
      {
        areaDibujo.Children.Add(myPolyline);
      }
    }

    private ArrayList  getPathSpline()
    {
      ArrayList path = new ArrayList();
      foreach(LabelSet tempLS in labelsToMap)
      {        
        if (tempLS.LabelSetName.Contains("PATH") && tempLS.DrawLabelSet)
        {
          Polyline myPolyline = null;
          ArrayList pointsToBeFittedx = new ArrayList();
          ArrayList pointsToBeFittedy = new ArrayList();

          Point[] labelPoints = (Point[])LabelsListPoints[tempLS.LabelSetName];
          //Copy points to arrays
          foreach (Point point in labelPoints)
          {
            if (pointsToBeFittedx.Count==0)
            {
              pointsToBeFittedx.Add((float)point.X);
              pointsToBeFittedy.Add((float)point.Y);
            } else
            {
              float lastX = (float)pointsToBeFittedx[pointsToBeFittedx.Count - 1];
              float lastY = (float)pointsToBeFittedy[pointsToBeFittedy.Count - 1];
              //Si hay datos consecutivos que cayeron en la misma neurona no los agregamos a la lista
              //Si los agregáramos el método que calcula las splines no funciona porque le sale una pendiente cero
              if(lastX != (float)point.X || lastY != (float)point.Y)
              {
                pointsToBeFittedx.Add((float)point.X);
                pointsToBeFittedy.Add((float)point.Y);
              }
              else
              {
                Console.WriteLine("Dato omitido");
              }
            }
            
          }
          // Create the data to be fitted
          float[] x = (float[])pointsToBeFittedx.ToArray(typeof(float));
          float[] y = (float[])pointsToBeFittedy.ToArray(typeof(float));

          if(x.Length>1)
          {
            float[] xs, ys;
            CubicSpline.FitParametric(x, y, labelPoints.Length * 10, out xs, out ys);
            //Copy arrays to points
            PointCollection myPointCollection2 = new PointCollection();
            for (int i = 0; i < xs.Length; i++)
            {
              myPointCollection2.Add(new Point((double)xs[i], (double)ys[i]));
            }
            myPolyline = new Polyline();

            myPolyline.StrokeThickness = 2;
            //myPolyline.FillRule = FillRule.EvenOdd;
            myPolyline.Points = myPointCollection2;

            Color co = new Color();
            System.Drawing.Color labelColor = tempLS.getFontColor("");
            co.R = labelColor.R;
            co.G = labelColor.G;
            co.B = labelColor.B;
            co.A = labelColor.A;

            myPolyline.Stroke = new SolidColorBrush(co);
            path.Add(myPolyline);
          }
     
        }
       
      }
      return path;
    }




  /// <summary>
  /// Calcula los vertices del hexagono a partir del centro y el radio y lo dibuja
  /// </summary>
  /// <param name="centro">CEntro del hexagon</param>
  /// <param name="radio">Radio del hexagono</param>
  /// <param name="i">Posición i del hexagono en la malla</param>
  /// <param name="j">Posición j del hexagono en la malla</param>
  public void dibujaHexagono(Point centro, double radio, int i, int j)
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
       * El mapa corre de la izquierda superior izquierda. La "i" corre de zquierda a derecha y la "j" de arriba a bajo
       * */

      //Generar los vertices
      Point p1 = new Point(centro.X + radio * Math.Cos(0), centro.Y + radio * Math.Sin(0));
      Point p2 = new Point(centro.X + radio * Math.Cos(Math.PI / 3), centro.Y + radio * Math.Sin(Math.PI / 3));
      Point p3 = new Point(centro.X + radio * Math.Cos(2 * Math.PI / 3), centro.Y + radio * Math.Sin(2 * Math.PI / 3));
      Point p4 = new Point(centro.X + radio * Math.Cos(Math.PI), centro.Y + radio * Math.Sin(Math.PI));
      Point p5 = new Point(centro.X + radio * Math.Cos(4 * Math.PI / 3), centro.Y + radio * Math.Sin(4 * Math.PI / 3));
      Point p6 = new Point(centro.X + radio * Math.Cos(5 * Math.PI / 3), centro.Y + radio * Math.Sin(5 * Math.PI / 3));
      Polygon polygon = new Polygon();
      polygon.Points.Add(p1);
      polygon.Points.Add(p2);
      polygon.Points.Add(p3);
      polygon.Points.Add(p4);
      polygon.Points.Add(p5);
      polygon.Points.Add(p6);
      polygon.Points.Add(p1);

      polygon.Tag = new Point(i, j);
      polygon.Name = "Polygon_" + i + "_" + j;

      polygon.MouseLeftButtonUp += new MouseButtonEventHandler(ellipse1_MouseUp);

      //polygon.MouseDown

      fillPolygon(polygon, i, j, polygon.Points);


      //addToolTip(i, j, polygon);

      //Agregarlo al area de dibujo
      areaDibujo.Children.Add(polygon);
      polygons.Add(polygon);



      if (showClusterContour)
        addContoursLines(polygon, i, j);


      //Build the label objects
      Point puntoEtiqueta = new Point(p5.X, p5.Y);

      //Labels on component maps
      if (isComponentMap && drawLabelsOnComponentMaps && labelsToMap != null)
      {
        for (int d = 0; d < labelsToMap.Count; d++)
        {
          LabelSet tempLS = labelsToMap[d];
          if (tempLS.DrawLabelSet && !tempLS.Drawn)
          {
            //Etiqueta
            TextBlock txtB = getTextBlockForLabel(puntoEtiqueta, i, j, tempLS, d);
            if (txtB != null)
              objetosEtiquetas.Add(txtB);
          }
        }
      }

      //Labels on non component maps
      if (!isComponentMap && drawLabels && labelsToMap != null)
      {
        for (int d = 0; d < labelsToMap.Count; d++)
        {
          LabelSet tempLS = labelsToMap[d];
          if (tempLS.DrawLabelSet && !tempLS.Drawn)
          {
            //Etiqueta
            TextBlock txtB = getTextBlockForLabel(puntoEtiqueta, i, j, tempLS, d);
            if (txtB != null)
              objetosEtiquetas.Add(txtB);
          }
        }
      }

    }



    private void fillPolygon(Polygon polygon, int i, int j, PointCollection pointC)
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
       * El mapa corre de la izquierda superior izquierda. La "i" corre de zquierda a derecha y la "j" de arriba a bajo
       * */

      if (strokeFilled)
      {      

        //Establecer el color
        SolidColorBrush mySolidColorBrush = new SolidColorBrush();
        mySolidColorBrush.Color = coloresHexagonos[i][j];

        polygon.Fill = mySolidColorBrush;

        //Establecer la linea de contorno
        SolidColorBrush colorContornoBrush = new SolidColorBrush();
        colorContornoBrush.Color = Color.FromRgb(220, 220, 220);
        polygon.Stroke = colorContornoBrush;
        polygon.StrokeThickness = 0.1;         
      }
      else
      {
        //Establecer el color
        SolidColorBrush mySolidColorBrush = new SolidColorBrush();
        mySolidColorBrush.Color = coloresHexagonos[i][j];
        
        polygon.Fill = mySolidColorBrush;
        //Establecer la linea de contorno
        SolidColorBrush colorContornoBrush = new SolidColorBrush();
        colorContornoBrush.Color = coloresHexagonos[i][j];
        polygon.Stroke = colorContornoBrush;      
      }

      //Opacidad del poligono (se vuelve transparente)
      if (opacityHexagonos != null && opacity)
      {
        if (umatrix != null && umatrixOpacity)
        {
          double opac = opacityHexagonos[i][j] - Math.Pow(umatrix[i][j], 3);
          if (opac > 1)
            opac = 1;
          if (opac <= 0)
            opac = 0.1;
          polygon.Opacity = opac;

        }
        else
        {
          double opac = opacityHexagonos[i][j];
          if (opac > 1)
            opac = 1;
          if (opac <= 0)
            opac = 0.1;
          polygon.Opacity = opac;

        }

      }
    }
       

    private string getStringSub(string s)
    {
      if (firstThreeLetters)
      {
        if (s.Length > 3)
          return s.Substring(0, 3);
        else
          return s;
      }
      else return s;
    }

    private TextBlock getTextBlockForLabel(Point centro, int i, int j, LabelSet tempLS, int d)
    {
      TextBlock textBlockLabel = null;

      List<string> NeuronlabelsSet = tempLS[i][j];


      string etiqueta = "";

      if (NeuronlabelsSet != null && NeuronlabelsSet.Count > 0)
      {

        //////////PATH drawing. Set the corresponging point to later draw the curve
        if (tempLS.LabelSetName.Contains("PATH"))
        {
          foreach (string label in NeuronlabelsSet)
          {
            int index = getindex(tempLS.LabelsList, label);
            if (index >= 0)
              ((Point[])LabelsListPoints[tempLS.LabelSetName])[index] = centro;
          }
        }
        else
        {
          textBlockLabel = new TextBlock();

          //Dibujar hasta el maximo indicado en el conjunto
          for (int g = 0; (g < NeuronlabelsSet.Count && g < tempLS.MaximunNumberLabelsToDraw); g++)
          {
            if (newLineEachWord)
            {
              string[] LAbelDivide;
              if (newLineDiagonal)
              {
                LAbelDivide = NeuronlabelsSet[g].ToString().Split(' ', '/');
              }
              else
              {
                LAbelDivide = NeuronlabelsSet[g].ToString().Split(' ');
              }

              for (int k = 0; k < LAbelDivide.Length; k++)
              {
                if ((k + 1) < LAbelDivide.Length && VerifyArticles(LAbelDivide[k + 1]))
                {
                  etiqueta = etiqueta + " " + LAbelDivide[k] + " ";//No agregar salto de linea porque la siguiente palabra es un articulo
                }
                else
                  etiqueta = etiqueta + LAbelDivide[k] + "\n";
              }
            }
            else  //Usar la primera etiqueta del conjunto
              etiqueta = etiqueta + getStringSub(NeuronlabelsSet[g].ToString()) + "\n";
          }

          textBlockLabel.Margin = new Thickness(centro.X, centro.Y, 0, 0);
          textBlockLabel.Text = etiqueta;
          //Guardar en el tag las coordenadas de la neurona 
          textBlockLabel.Tag = "Label;" + i + ";" + j + ";" + d;
          textBlockLabel.Name = "Label_" + i + "_" + j;
          Color co = new Color();
          System.Drawing.Color labelColor = tempLS.getFontColor(NeuronlabelsSet[0]);
          co.R = labelColor.R;
          co.G = labelColor.G;
          co.B = labelColor.B;
          co.A = labelColor.A;

          textBlockLabel.Foreground = new SolidColorBrush(co);
          textBlockLabel.FontSize = tempLS.LabelSetFont.Size;
          textBlockLabel.FontFamily = new FontFamily(tempLS.LabelSetFont.FontFamily.Name);
          textBlockLabel.MouseLeftButtonDown += new MouseButtonEventHandler(etiqueta_MouseLeftButtonDown);
         
        }
      }
      return textBlockLabel;
    }

    private int getindex(string[] LabelsList, string label)
    {
      int result = -1;
      for(int i=0;i<LabelsList.Length;i++)
      {
        if (LabelsList[i] == label)
        {
          result = i;
          return result;
        }
      }
      return result;
    }


    private bool VerifyArticles(string word)
    {
      bool result = word.ToLower().Equals("of") || word.ToLower().Equals("and") || word.ToLower().Equals("the") ||
           word.ToLower().Equals("del") || word.ToLower().Equals("de") || word.ToLower().Equals("la") || word.ToLower().Equals("los") || word.ToLower().Equals("las") ||
          word.ToLower().Equals("el") || word.ToLower().Equals("y") || word.ToLower().Equals("the") || word.ToLower().Equals("do") || word.ToLower().Equals("&");
      return result;
    }


    public void updateLabelSetProperties()
    {
      if (objetosEtiquetas != null && labelsToMap.Count > 0)
      {
        foreach (TextBlock textBlockLabel in objetosEtiquetas)
        {
          string[] inform = textBlockLabel.Tag.ToString().Split(';');
          LabelSet tempLS = labelsToMap[int.Parse(inform[3])];

          Color co = new Color();
          co.R = tempLS.LabelSetColorFont.R;
          co.G = tempLS.LabelSetColorFont.G;
          co.B = tempLS.LabelSetColorFont.B;
          co.A = tempLS.LabelSetColorFont.A;

          textBlockLabel.Foreground = new SolidColorBrush(co);
          textBlockLabel.FontSize = tempLS.LabelSetFont.Size;
          textBlockLabel.FontFamily = new FontFamily(tempLS.LabelSetFont.FontFamily.Name);
        }
      }
    }

    private void dibujaContornoVecinosPrueba(int i, int j)
    {
      objetosPrueba = new ArrayList();
   
      foreach (string neighbor in Neighbors.NeighborList)
      {
        int[] coord = Neighbors.getNeighborCoords(i, j, neighbor);
        dibujaContornoPrueba(getPolygon(coord[0], coord[1]));
      }
    }



    private Polygon getPolygon(int i, int j)
    {
      Polygon pol = null;
      foreach (Polygon po in polygons)
      {
        if (po.Name.Equals("Polygon_" + i + "_" + j))
        {
          pol = po;
          break;
        }
      }
      return pol;
    }

    private void dibujaContornoPrueba(Polygon polygon)
    {
      
      int k = 0;
      foreach (string neighbor in Neighbors.NeighborList)
      {
        Point[] points = getPoints(polygon, neighbor);
        if (points != null)
        {
          Line linea = getLinea(points, Color.FromRgb((byte)(20 * k), (byte)(20 * k), (byte)(20 * k)));
          objetosPrueba.Add(linea);
        }
        k++;
      }
    }

    public Point[] getPoints(Polygon polygon, string neighbor)
    {
      Point[] result = null;
      switch (neighbor)
      {
        case "n1":
          result = new System.Windows.Point[2];
          result[0] = polygon.Points[0];
          result[1] = polygon.Points[1];
          break;
        case "n2":
          result = new System.Windows.Point[2];
          result[0] = polygon.Points[1];
          result[1] = polygon.Points[2];
          break;
        case "n3":
          result = new System.Windows.Point[2];
          result[0] = polygon.Points[2];
          result[1] = polygon.Points[3];
          break;
        case "n4":
          result = new System.Windows.Point[2];
          result[0] = polygon.Points[3];
          result[1] = polygon.Points[4];
          break;
        case "n5":
          result = new System.Windows.Point[2];
          result[0] = polygon.Points[4];
          result[1] = polygon.Points[5];
          break;
        case "n6":
          result = new System.Windows.Point[2];
          result[0] = polygon.Points[5];
          result[1] = polygon.Points[0];
          break;
      }
      return result;
    }


    private void addContoursLines(Polygon polygon, int i, int j)
    {
      //Add lines with neighborsNotInMyClustering
      if (neighborsNotInMyClustering[i][j].HaveNeighborsNotInMyClustering)
      {
        if (emptyClustersWhite && emptyClusters != null && Clustering != null)
        {
          int cluster = Clustering[j + i * widthG];
          if (emptyClusters.Contains(cluster))
          {
            return;
          }
        }

        foreach (string neighbor in neighborsNotInMyClustering[i][j].NeighborsNotInMyClusteringList)
        { //Dibujar una linea por cada vecino que no esta en mi clustering

          int[] coord = Neighbors.getNeighborCoords(i, j, neighbor);

          if (coord != null)
          {
            Point[] points = getPoints(polygon, neighbor);
            if (points != null)
            {
              Line linea = getLinea(points);
              objetosContornos.Add(linea);
            }
          }

        }      

      }

      // Adda lines on the map frontier
      foreach (string neighbor in Neighbors.NeighborList)
      {
        int[] coord = Neighbors.getNeighborCoords(i, j, neighbor);

        if (coord != null)
        {
          if (coord[0] < 0 || coord[0] >= heightG)
          {
            Point[] points = getPoints(polygon, neighbor);
            if (points != null)
            {
              Line linea = getLinea(points);
              objetosContornos.Add(linea);
            }
          }

          if (coord[1] < 0 || coord[1] >= widthG)
          {
            Point[] points = getPoints(polygon, neighbor);
            if (points != null)
            {
              Line linea = getLinea(points);
              objetosContornos.Add(linea);
            }
          }
        }
        else
        {
          Console.WriteLine("Vecino nulo");
        }
      }
    }

    private Line getLinea(Point[] points)
    {
      Line linea = new Line();
      linea.X1 = points[0].X;
      linea.Y1 = points[0].Y;
      linea.X2 = points[1].X;
      linea.Y2 = points[1].Y;
      linea.Stroke = Brushes.Black;
      linea.StrokeThickness = 0.5;
      return linea;
    }

    private Line getLinea(Point[] points, Color color)
    {
      Line linea = new Line();
      linea.X1 = points[0].X;
      linea.Y1 = points[0].Y;
      linea.X2 = points[1].X;
      linea.Y2 = points[1].Y;
      SolidColorBrush colorContornoBrush = new SolidColorBrush();
      colorContornoBrush.Color = color;
      linea.Stroke = colorContornoBrush;
      linea.StrokeThickness = 0.5;
      return linea;
    }

    private void addToolTip(int i, int j, Polygon polygon)
    {

      //if (etiquetas != null && (etiquetas[i][j]).Count > 0)
      //{
      //  //Usar la primera etiqueta del conjunto
      //  string toolTipContent = ((etiquetas[i][j])[0]).ToString();
      //  ToolTip tooltip = new ToolTip();

      //  int k = 1;
      //  while (k < 15 && k < etiquetas[i][j].Count)
      //  {
      //    toolTipContent += "\n" + etiquetas[i][j][k].ToString();
      //    k++;
      //  }

      //  toolTipContent += "\n";
      //  toolTipContent += "\n";
      //  //Agregar los años

      //  if (etiquetasAños != null && etiquetasAños[i][j] != null && (etiquetasAños[i][j]).Count > 0)
      //  {
      //    for (k = 0; k < (etiquetasAños[i][j]).Count; k++)
      //    {
      //      toolTipContent += "\n" + etiquetasAños[i][j][k];
      //    }
      //  }

      //  if (k <= etiquetas[i][j].Count)
      //  {
      //    toolTipContent += "\n \n not shown: " + (etiquetas[i][j].Count - k);
      //  }

      //  tooltip.Content = toolTipContent;
      //  polygon.ToolTip = tooltip;
      //}
      //else if (etiquetasAños != null && etiquetasAños[i][j] != null && (etiquetasAños[i][j]).Count > 0)
      //{
      //  string toolTipContent = ((etiquetasAños[i][j])[0]).ToString();
      //  ToolTip tooltip = new ToolTip();
      //  for (int k = 1; k < (etiquetasAños[i][j]).Count; k++)
      //  {
      //    toolTipContent += "\n" + etiquetasAños[i][j][k];
      //  }
      //  tooltip.Content = toolTipContent;
      //  polygon.ToolTip = tooltip;
      //}
    }


    public void agregaHexagonoASeleccion()
    {
      int childs = areaDibujo.Children.Count;
      for (int i = 0; i < childs; i++)
      {

      }
    }



    /// <summary>
    /// Metodo para agregar y quitar hexagonos de la selección
    /// </summary>
    /// <param name="hexa"></param>
    private void agregaHexagonoASeleccion(Polygon hexa)
    {
      if (seleccionMultiple)
      {
        if (hexagonosSeleccionados.Contains(hexa))
        {
          regresaColorHexagono(hexa);
          hexagonosSeleccionados.Remove(hexa);
        }
        else
        {
          hexagonosSeleccionados.Add(hexa);
        }
      }
      else
      {
        if (hexagonosSeleccionados.Contains(hexa))
        {
          regresaColorHexagono(hexa);
          hexagonosSeleccionados.Remove(hexa);
        }
        else
        {
          regresaColorHexagonoSeleccionados();
          hexagonosSeleccionados.Clear();
          hexagonosSeleccionados.Add(hexa);
        }
      }
    }
    /// <summary>
    /// Regresa el color original los hexagonos que se deseleccionan
    /// </summary>
    private void regresaColorHexagonoSeleccionados()
    {
      for (int i = 0; i < hexagonosSeleccionados.Count; i++)
      {
        Polygon poligonoTemp = (Polygon)hexagonosSeleccionados[i];
        regresaColorHexagono(poligonoTemp);
      }
    }
    /// <summary>
    /// Regresa el el color al hexagono dado
    /// </summary>
    /// <param name="poligonoTemp">Hexago para regresarle el color</param>
    private void regresaColorHexagono(Polygon poligonoTemp)
    {
      /*
       * 
      Originalmente se uso un gradiente gris en el poligono, pero para simplificar, se cambio
      a dibjar de negro el contorno

        Point ptemp = (Point)poligonoTemp.Tag;
        SolidColorBrush relleno = new SolidColorBrush();
        relleno.Color = coloresHexagonos[(int)ptemp.X][(int)ptemp.Y];
        poligonoTemp.Fill = relleno;
      */
      //Establecer la linea de contorno
      SolidColorBrush colorContornoBrush = new SolidColorBrush();
      colorContornoBrush.Color = Color.FromRgb(220, 220, 220);
      poligonoTemp.Stroke = colorContornoBrush;
      poligonoTemp.StrokeThickness = 0.5;

    }
    /// <summary>
    /// Dibuja los hexagonos que estan en la lista de seleccion
    /// </summary>
    private void dibujaHexagonosSeleccionados()
    {
      for (int i = 0; i < hexagonosSeleccionados.Count; i++)
      {
        dibujaHexagonoSeleccionado((Polygon)hexagonosSeleccionados[i]);
      }
    }
    /// <summary>
    /// Dibuja el hexagono dado
    /// </summary>
    /// <param name="poligonoTemp"></param>
    private void dibujaHexagonoSeleccionado(Polygon poligonoTemp)
    {
      /*
       * 
      Originalmente se uso un gradiente gris en el poligono, pero para simplificar, se cambio
      a dibjar de negro el contorno

      RadialGradientBrush gradiente = new RadialGradientBrush();
      Point ptemp = (Point)poligonoTemp.Tag;
      gradiente.GradientOrigin = new Point(0.5, 0.5);
      gradiente.GradientStops.Add(new GradientStop(Colors.DarkGray, 0.0));
     // gradiente.GradientStops.Add(new GradientStop(Colors.DarkRed, 0.5));
      gradiente.GradientStops.Add(new GradientStop(coloresHexagonos[(int)ptemp.X][(int)ptemp.Y], 1.0));
      poligonoTemp.Fill = gradiente;
       * 
       * 
       */

      //Establecer la linea de contorno
      SolidColorBrush colorContornoBrush = new SolidColorBrush();
      colorContornoBrush.Color = Color.FromRgb(0, 0, 0);
      poligonoTemp.Stroke = colorContornoBrush;
      poligonoTemp.StrokeThickness = 1;

    }

    public void clearHexagonosSeleccionados()
    {
      foreach (Polygon hexa in hexagonosSeleccionados)
      {
        regresaColorHexagono(hexa);
      }
      hexagonosSeleccionados.Clear();
    }


    public void ExportToPng(string fileName)
    {
      if (fileName == null) return;

      // Save current canvas transform
      Transform transform = areaDibujo.LayoutTransform;
      // reset current transform (in case it is scaled or rotated)
      areaDibujo.LayoutTransform = null;

      // Get the size of canvas
      Size size = new Size(areaDibujo.ActualWidth, areaDibujo.ActualHeight);
      // Measure and arrange the surface
      // VERY IMPORTANT
      areaDibujo.Measure(size);
      areaDibujo.Arrange(new Rect(size));

      // Create a render bitmap and push the surface to it
      RenderTargetBitmap renderBitmap =
        new RenderTargetBitmap(
          (int)size.Width,
          (int)size.Height,
          96d,
          96d,
          PixelFormats.Pbgra32);
      renderBitmap.Render(areaDibujo);

      // Create a file stream for saving image
      using (FileStream outStream = new FileStream(fileName, FileMode.Create))
      {
        // Use png encoder for our data
        PngBitmapEncoder encoder = new PngBitmapEncoder();

        // push the rendered bitmap to it
        encoder.Frames.Add(BitmapFrame.Create(renderBitmap));
        // save the data to the stream
        encoder.Save(outStream);


      }

      // Restore previously saved layout
      areaDibujo.LayoutTransform = transform;
    }

    //public void Export(Uri path, Canvas surface)
    //{
    //  if (path == null) return;

    //  // Save current canvas transorm
    //  Transform transform = surface.LayoutTransform;
    //  // Temporarily reset the layout transform before saving
    //  surface.LayoutTransform = null;

    //  // Get the size of the canvas
    //  Size size = new Size(surface.Width, surface.Height);
    //  // Measure and arrange elements
    //  surface.Measure(size);
    //  surface.Arrange(new Rect(size));

    //  // Open new package
    //  Package package = Package.Open(path.LocalPath, FileMode.Create);
    //  // Create new xps document based on the package opened
    //  XpsDocument doc = new XpsDocument(package);
    //  // Create an instance of XpsDocumentWriter for the document
    //  XpsDocumentWriter writer = XpsDocument.CreateXpsDocumentWriter(doc);
    //  // Write the canvas (as Visual) to the document
    //  writer.Write(surface);
    //  // Close document
    //  doc.Close();
    //  // Close package
    //  package.Close();

    //  // Restore previously saved layout
    //  surface.LayoutTransform = transform;
    //}

    #endregion

  }
}
