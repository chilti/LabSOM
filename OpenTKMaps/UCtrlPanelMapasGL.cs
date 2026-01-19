using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SOM.NET.Mapas;
using SOMViBlioSOM.DistanciaMD;
using SOM.NET;
using Utilidades;


namespace OpenTKMaps
{
  public partial class UCtrlPanelMapasGL : UserControl
  {

    Net net = null;
    DistanciaMD distancia = Euclidiana.Instancia;
    private double[][] X = null;

    /// <summary>
    /// DEfault constructor
    /// </summary>
    public UCtrlPanelMapasGL()
    {
      InitializeComponent();
      flowLayoutPanel.MouseWheel += flowLayoutPanel_MouseWheel;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="net_">The net_.</param>
    public UCtrlPanelMapasGL(SOM.NET.Net net_, DistanciaMD dis, double[][] x_, Mapas maps)
    {
      InitializeComponent();
      net = net_;
      drawMaps(net_, dis, x_, maps);
      distancia = dis;
      X = x_;
    }


    /// <summary>
    /// Draws the components.
    /// </summary>
    /// <param name="Snet">The snet.</param>
    public void drawMaps(Net Snet, DistanciaMD dis, double[][] x_, Mapas maps)
    {
      net = Snet;
      distancia = dis;
      X = x_;
      flowLayoutPanel.Controls.Clear();
      //Dibujar el indicador
      //if (net.indicator)
      //  agregaMapaIndicador(maps.ValoresIndicador);

      //Dibujar UMatrix
      agregaUMatrix(maps.ValoresUMatrix);


      ////Dibujar el promedio de 
      //agregaSumaPromediosComp(maps.promedioSumaComponentes, maps.minPromedioComp, maps.maxPromedioComp);

      //Dibujar Mapa de frecuencia

      agregaMapaFrecuencia(maps.ValoresFrec);

      agregaMapaQError(maps.ValoresQerror);

      //if (drawColorsMapToolStripMenuItem.Checked)
      //  agregaMapaColores();



    }

    /// <summary>
    /// Draws the components.
    /// </summary>
    /// <param name="Snet">The snet.</param>
    public void drawComponents(Net Snet)
    {
      net = Snet;
      flowLayoutPanel.Controls.Clear();

      for (int i = 0; i < net.ne; i++)
      {
        addComponente(net.ComponentNames[i], net.height, net.width, getComponentValuesM(i));
      }
    }

    /// <summary>
    /// Gets the component color M.
    /// </summary>
    /// <returns></returns>
    private double[][] getComponentValuesM(int noComponente)
    {
      double[][] result = new double[net.neurons.Length][];

      for (int i = 0; i < net.neurons.Length; i++)
      {
        result[i] = new double[net.neurons[i].Length];
        for (int j = 0; j < net.neurons[i].Length; j++)
        {
          result[i][j] = net.neurons[i][j].w[noComponente];
        }
      }

      return result;
    }

    private void addComponente(string name, double height, double width, double[][] valores)
    {
      GLUserControl compMap = new GLUserControl();

      compMap.Size = createSizeOfCompMap();
      compMap.dibujaComponente(net.height, net.width, valores);
      compMap.NombreMapa = name;
      flowLayoutPanel.Controls.Add(compMap);
    }


    private void agregaUMatrix(double[][] valores)
    {
      GLUserControl compMap = new GLUserControl();
      compMap.NombreMapa = "UMatrix";
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaUMatrix(net.height, net.width, valores, net.minUM, net.maxUM);
      flowLayoutPanel.Controls.Add(compMap);
    }

    private void agregaMapaQError(double[][] valores)
    {
      GLUserControl compMap = new GLUserControl();
      compMap.NombreMapa = "Q Error";
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaQE(net.height, net.width, valores);
      flowLayoutPanel.Controls.Add(compMap);
    }


    private void agregaMapaFrecuencia(double[][] valores)
    {
      GLUserControl compMap = new GLUserControl();
      compMap.NombreMapa = "Frecuencia";
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaFrecc(net.height, net.width, valores);
      flowLayoutPanel.Controls.Add(compMap);
    }

    public void dibujaMapaClustering(int height, int width, int[] clustering, ArrayList emptyClustersp, Net net_)
    {
      net = net_;
      GLUserControl compMap = new GLUserControl();
      compMap.NombreMapa = "Clustering";
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaMapaClustering(net.height, net.width, clustering, emptyClustersp);
      flowLayoutPanel.Controls.Add(compMap);
    }


    private System.Drawing.Size createSizeOfCompMap()
    {
      System.Drawing.Size size;
      if (net.height > net.width)
      {
        float ratio = (float)net.height / (float)net.width;
        //size = new System.Drawing.Size(400, Convert.ToInt32(410 * ratio));
        size = new System.Drawing.Size(Convert.ToInt32(800 * ratio), 810);
      }
      else
      {
        float ratio = (float)net.width / (float)net.height;
        //size = new System.Drawing.Size(Convert.ToInt32(400 * ratio), 410);
        size = new System.Drawing.Size(800, Convert.ToInt32(810 * ratio));
      }
      return size;
    }

    /// <summary>
    /// Modifica el tamaño de los controles contenidos en el panel
    /// </summary>
    /// <param name="incremento"></param>
    public void modificaTamaño(int incremento)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        flowLayoutPanel.Controls[i].Size = new System.Drawing.Size(flowLayoutPanel.Controls[i].Size.Width + incremento, flowLayoutPanel.Controls[i].Size.Height + incremento);
      }
    }


    private void flowLayoutPanel_Scroll(object sender, ScrollEventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((GLUserControl)flowLayoutPanel.Controls[i]).Invalidate();
      }
    }

    public void flowLayoutPanel_MouseWheel(object sender, MouseEventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((GLUserControl)flowLayoutPanel.Controls[i]).Invalidate();
      }
    }


    private void flowLayoutPanel_MouseClick(object sender, MouseEventArgs e)
    {

    }

    private void flowLayoutPanel_MouseDown(object sender, MouseEventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((GLUserControl)flowLayoutPanel.Controls[i]).Invalidate();
      }
    }

    private void UCtrlPanelMapasGL_Scroll(object sender, ScrollEventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((GLUserControl)flowLayoutPanel.Controls[i]).Invalidate();
      }
    }

    private void flowLayoutPanel_MouseHover(object sender, EventArgs e)
    {
      flowLayoutPanel.Focus();
    }

    public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((GLUserControl)flowLayoutPanel.Controls[i]).showClusterContours(neighborsNotInMyClustering);
      }
    }

  }
}
