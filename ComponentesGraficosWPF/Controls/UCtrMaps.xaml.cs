using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using SOM.NET;
using SOM.NET.Mapas;
using SOMViBlioSOM.DistanciaMD;
using ComponentesGraficosWPF;
using Utilidades;

namespace ComponentesGraficosWPF.Controls
{
  /// <summary>
  /// Lógica de interacción para UCtrMaps.xaml
  /// </summary>
  public partial class UCtrMaps : UserControl
  {
    SOM.NET.Net net = null;
    DistanciaMD distancia = Euclidiana.Instancia;
    private double[][] X = null;

    public delegate void SelectedNeuronEventHandler(object sender, SelectedNeuronEventArgs e);
    public event SelectedNeuronEventHandler selectedNeuronEvent;
    private ComponentesGraficosWPF.Labels.MapedLabels mapedLabels = null;


    public UCtrMaps()
    {
      InitializeComponent();
    }

    public UCtrMaps(SOM.NET.Net net_, DistanciaMD dis, double[][] x_, Mapas maps)
    {
      InitializeComponent();
      net = net_;
      //drawMaps(net_, dis, x_, maps);
      distancia = dis;
      X = x_;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="drawC"></param>
    public void drawLabels(bool drawC, ComponentesGraficosWPF.Labels.MapedLabels mapLabels)
    {
      mapedLabels = mapLabels;
      UMatrix.DrawLabels = drawC;
      Clustering.Labels = mapLabels;
    }


    public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
    {

      UMatrix.showClusterContours(neighborsNotInMyClustering);
      Clustering.showClusterContours(neighborsNotInMyClustering);

    }


    public void hideClusterContours()
    {

      UMatrix.hideClusterContours();
      Clustering.hideClusterContours();

    }

    public void updateLabelProperties()
    {
      //for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      //{
      //  ((UCtrlMapa)flowLayoutPanel.Controls[i]).updateLabelProperties();
      //}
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

      //Dibujar UMatrix
      agregaUMatrix(maps.ValoresUMatrix);
    }

    private System.Drawing.Size createSizeOfCompMap()
    {
      System.Drawing.Size size;
      if (net.height > net.width)
      {
        float ratio = (float)net.height / (float)net.width;
        size = new System.Drawing.Size(Convert.ToInt32(600 * ratio), 610);
      }
      else
      {
        float ratio = (float)net.width / (float)net.height;
        size = new System.Drawing.Size(600, Convert.ToInt32(610 * ratio));
      }
      return size;
    }

    public void dibujaMapaClustering(int height, int width, int[] clustering, ArrayList emptyClustersp, Net Snet, bool emptyClustersBlack, double[][] opacity)
    {

      UMatrix.NombreMapa = "Clustering";
      //compMap.Size = createSizeOfCompMap();
      UMatrix.dibujaMapaClustering(height, width, clustering, emptyClustersp, emptyClustersBlack, opacity);
      UMatrix.selectedNeuronEvent += new UCtrMap.SelectedNeuronEventHandler(uCtrlMallaHexagonal_selectedNeuronEvent);

    }


    private void agregaUMatrix(double[][] valores)
    {

      UMatrix.NombreMapa = "UMatrix";
      UMatrix.Labels = mapedLabels;

      UMatrix.dibujaUMatrix(net.height, net.width, valores, net.minUM, net.maxUM);

    }



    public void agregaUMatrix(Net Snet, DistanciaMD dis, double[][] x_, Mapas maps)
    {
      ClearMaps();
      net = Snet;
      distancia = dis;
      X = x_;

      UMatrix.Labels = mapedLabels;
      UMatrix.selectedNeuronEvent += new UCtrMap.SelectedNeuronEventHandler(uCtrlMallaHexagonal_selectedNeuronEvent);
      UMatrix.NombreMapa = "UMatrix";
      UMatrix.dibujaUMatrix(net.height, net.width, maps.ValoresUMatrix, net.minUM, net.maxUM);

    }

    protected void OnSelectedNeuronEvent(ComponentesGraficosWPF.SelectedNeuronEventArgs e)
    {
      if (this.selectedNeuronEvent != null)
        this.selectedNeuronEvent(this, e);
    }

    private void uCtrlMallaHexagonal_selectedNeuronEvent(Object sender, ComponentesGraficosWPF.SelectedNeuronEventArgs e)
    {
      //Pass the event to the rising event method of this control
      OnSelectedNeuronEvent(e);
    }

    private void agregaVI(double[][] colores)
    {

    }


    /// <summary>
    /// Limpia el control
    /// </summary>
    public void clearComponents()
    {
      //if (flowLayoutPanel.InvokeRequired)
      //{
      //  RemoveControlsCallback d = new RemoveControlsCallback(clearCrossThreadComponents);
      //  this.Invoke(d);
      //}
      //else
      //{
      //  for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      //  {
      //    UserControl comp = (UserControl)flowLayoutPanel.Controls[i];
      //    comp.Dispose();
      //  }
      //  flowLayoutPanel.Controls.Clear();
      //}
    }

    /// <summary>
    /// Clears the cross thread components.
    /// </summary>
    public void clearCrossThreadComponents()
    {
      this.clearComponents();
    }

    private void updateToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      //{
      //  ((UCtrlMapa)flowLayoutPanel.Controls[i]).reDibujaMalla();
      //}

    }


    /// <summary>
    /// 
    /// </summary>
    public void ClearMaps()
    {
      //clearCrossThreadComponents();
    }

    //private void UCtrPanelMapasWPF_Scroll(object sender, ScrollEventArgs e)
    //{
    //  //flowLayoutPanel.Refresh();
    //}

    //private void flowLayoutPanel_Scroll(object sender, ScrollEventArgs e)
    //{
    //  //flowLayoutPanel.Refresh();
    //}

    private void drawColorsMapToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //agregaMapaColores();
    }

    public void modificaTamaño(int incremento)
    {
      //for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      //{
      //  flowLayoutPanel.Controls[i].Size = new System.Drawing.Size(flowLayoutPanel.Controls[i].Size.Width + incremento * 2, flowLayoutPanel.Controls[i].Size.Height + incremento);
      //}
    }



    private void flowLayoutPanel_MouseWheel(object sender, EventArgs e)
    {
      //flowLayoutPanel.Refresh();
    }

    private void saveAllToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      //{
      //  string fileName = saveFileDialog1.FileName;
      //  for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      //  {
      //    string[] temp = fileName.Split('.');
      //    UCtrlMapa mapa = ((UCtrlMapa)flowLayoutPanel.Controls[i]);
      //    if (temp.Length == 2)
      //    {
      //      mapa.ExportToPng(temp[0] + "_" + mapa.NombreMapa + "." + temp[1]);
      //    }
      //    else
      //      mapa.ExportToPng(temp[0] + "" + mapa.NombreMapa + ".png");

      //  }
      //}
    }

    private void updateMapsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      updateMaps();
    }

    public void updateUMatrix(Mapas maps)
    {
      UMatrix.dibujaUMatrix(net.height, net.width, maps.ValoresUMatrix, net.minUM, net.maxUM);
    }

    public void updateMaps()
    {
      clearCrossThreadComponents();
      drawMaps(net, distancia, X, new Mapas(net, distancia));
    }
    /// <summary>
    /// Select color
    /// </summary>
    /// <param name="cluster"></param>
    public void selectClusterColor(int cluster)
    {
      //if (flowLayoutPanel.Controls.Count > 0)
      //{
      //  UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
      //  compMap.selectClusterColor(cluster);
      //}

    }

    public void selectClusterDefaulColor(int cluster)
    {
      //if (flowLayoutPanel.Controls.Count > 0)
      //{
      //  UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
      //  compMap.selectClusterFromDefaultColors(cluster);
      //}
    }

    //public int[,] PaletaColores
    //{
    //  get
    //  {
    //    if (flowLayoutPanel.Controls.Count > 0)
    //    {
    //      UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
    //      return compMap.PaletaColores;
    //    }
    //    else
    //      return null;
    //  }
    //}
  }
}
