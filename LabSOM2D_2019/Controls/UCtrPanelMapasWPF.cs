using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.NET;
using ComponentesGraficosWPF;
using SOM.NET.Mapas;
using SOMViBlioSOM.DistanciaMD;
using Utilidades;

namespace LabSOM2D.Controls
{
  public partial class UCtrPanelMapasWPF : UserControl
  {

    // This delegate enables asynchronous calls for removing 
    // the controls from de flowlayout.
    delegate void RemoveControlsCallback();
    SOM.NET.Net net = null;
    DistanciaMD distancia = Euclidiana.Instancia;
    private double[][] X = null;

    public delegate void SelectedNeuronEventHandler(object sender, SelectedNeuronEventArgs e);
    public event SelectedNeuronEventHandler selectedNeuronEvent;
    private ComponentesGraficosWPF.Labels.MapedLabels mapedLabels = null;
    public int[] clusterOrderFromAreferenceCluster = null;

    public UCtrPanelMapasWPF()
    {
      InitializeComponent();
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="net_">The net_.</param>
    /// <param name="dis">Tipo de distancia</param>
    public UCtrPanelMapasWPF(SOM.NET.Net net_, DistanciaMD dis, double[][] x_, Mapas maps)
    {
      InitializeComponent();
      net = net_;
      drawMaps(net_, dis, x_, maps);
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
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).DrawLabels = drawC;
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).Labels = mapLabels;
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).reDibujaMalla();
      }
    }


    public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).showClusterContours(neighborsNotInMyClustering);
      }
    }


    public void hideClusterContours()
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).hideClusterContours();
      }
    }

    public void updateLabelProperties()
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).updateLabelProperties();
      }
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
      if (flowLayoutPanel.Controls.Count < 1)
      {


        //Dibujar UMatrix
        agregaUMatrix(maps.ValoresUMatrix);


        //Dibujar el promedio de 
        agregaSumaPromediosComp(maps.promedioSumaComponentes, maps.minPromedioComp, maps.maxPromedioComp);

        //Dibujar Mapa de frecuencia
        agregaMapaFrecuencia(maps.ValoresFrec);

        agregaMapaQError(maps.ValoresQerror);

        //Dibujar el indicador
        if (maps.ValoresIndicador != null)
          agregaMapaIndicador(maps.ValoresIndicador);

        if (drawColorsMapToolStripMenuItem.Checked)
          agregaMapaColores();

      }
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
      //clearCrossThreadComponents();
      if (flowLayoutPanel.Controls.Count < 1)
      {
        net = Snet;
        UCtrlMapa compMap = new UCtrlMapa();
        compMap.NombreMapa = "Clustering";
        compMap.Labels = mapedLabels;
        compMap.Size = createSizeOfCompMap();
        compMap.dibujaMapaClustering(height, width, clustering, emptyClustersp, emptyClustersBlack, opacity);
        compMap.selectedNeuronEvent += new UCtrlMapa.SelectedNeuronEventHandler(uCtrlMallaHexagonal_selectedNeuronEvent);
        compMap.clusterOrderFromAreferenceCluster = clusterOrderFromAreferenceCluster;
        flowLayoutPanel.Controls.Add(compMap);
      }
      else
      {
        UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
        compMap.clusterOrderFromAreferenceCluster = clusterOrderFromAreferenceCluster;
        compMap.dibujaMapaClustering(height, width, clustering, emptyClustersp, emptyClustersBlack, opacity);
      }
    }

    public void agregaMapa(string mapName, double[][] valoresR, double[][] valoresG, double[][] valoresB)
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = mapName;
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaMapaValoresComoColores(net.height, net.width, valoresR, valoresG, valoresB);
      flowLayoutPanel.Controls.Add(compMap);
    }

    public void agregaMapa(string mapName, double[][] valoresR, double[][] valoresG, double[][] valoresB, Net Snet)
    {

      net = Snet;
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = mapName;
      compMap.Labels = mapedLabels;
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaMapaValoresComoColores(net.height, net.width, valoresR, valoresG, valoresB);
      flowLayoutPanel.Controls.Add(compMap);

    }

    /// <summary>
    /// 
    /// </summary>
    private void agregaMapaColores()
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = "Colores";
      compMap.Labels = mapedLabels;
      compMap.Size = createSizeOfCompMap();
      ArrayList coloresRGB = MapaColores.Instancia(net).getValoresColores();
      if (coloresRGB.Count == 2)
      {
        compMap.dibujaMapaValoresComoColores(net.height, net.width, (double[][])coloresRGB[0], (double[][])coloresRGB[1]);
      }
      else if (coloresRGB.Count >= 3)
        compMap.dibujaMapaValoresComoColores(net.height, net.width, (double[][])coloresRGB[0], (double[][])coloresRGB[1], (double[][])coloresRGB[2]);
      flowLayoutPanel.Controls.Add(compMap);
    }


    private void agregaMapaQError(double[][] valores)
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = "Q Error";
      compMap.Labels = mapedLabels;
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaQE(net.height, net.width, valores);
      flowLayoutPanel.Controls.Add(compMap);
    }

    private void agregaMapaIndicador(double[][] valores)
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = "Indicator";
      compMap.Labels = mapedLabels;
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaIndicadores(net.height, net.width, valores);
      flowLayoutPanel.Controls.Add(compMap);
    }

    private void agregaMapaFrecuencia(double[][] valores)
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = "Frecuencia";
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaFrecc(net.height, net.width, valores);
      flowLayoutPanel.Controls.Add(compMap);
    }

    private void agregaUMatrix(double[][] valores)
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = "UMatrix";
      compMap.Labels = mapedLabels;
      compMap.Size = createSizeOfCompMap();
      compMap.dibujaUMatrix(net.height, net.width, valores, net.minUM, net.maxUM, net.meanUM);
      flowLayoutPanel.Controls.Add(compMap);
    }



    public void agregaUMatrix(Net Snet, DistanciaMD dis, double[][] x_, Mapas maps)
    {
      ClearMaps();
      net = Snet;
      distancia = dis;
      X = x_;
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.Size = createSizeOfCompMap();
      compMap.Labels = mapedLabels;
      compMap.selectedNeuronEvent += new UCtrlMapa.SelectedNeuronEventHandler(uCtrlMallaHexagonal_selectedNeuronEvent);
      compMap.NombreMapa = "UMatrix";
      compMap.dibujaUMatrix(net.height, net.width, maps.ValoresUMatrix, net.minUM, net.maxUM, net.meanUM);
      flowLayoutPanel.Controls.Add(compMap);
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

    private void agregaSumaPromediosComp(double[][] valores, double min, double max)
    {
      UCtrlMapa compMap = new UCtrlMapa();
      compMap.NombreMapa = "Mean of components sum";
      compMap.Size = createSizeOfCompMap();
      compMap.Labels = mapedLabels;
      compMap.dibujaValores(valores, min, max);
      flowLayoutPanel.Controls.Add(compMap);
    }

    /// <summary>
    /// Limpia el control
    /// </summary>
    public void clearComponents()
    {
      if (flowLayoutPanel.InvokeRequired)
      {
        RemoveControlsCallback d = new RemoveControlsCallback(clearCrossThreadComponents);
        this.Invoke(d);
      }
      else
      {
        for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
        {
          UserControl comp = (UserControl)flowLayoutPanel.Controls[i];
          comp.Dispose();
        }
        flowLayoutPanel.Controls.Clear();
      }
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
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).reDibujaMalla();
      }

    }


    /// <summary>
    /// 
    /// </summary>
    public void ClearMaps()
    {
      clearCrossThreadComponents();
    }

    private void UCtrPanelMapasWPF_Scroll(object sender, ScrollEventArgs e)
    {
      //flowLayoutPanel.Refresh();
    }

    private void flowLayoutPanel_Scroll(object sender, ScrollEventArgs e)
    {
      //flowLayoutPanel.Refresh();
    }

    private void drawColorsMapToolStripMenuItem_Click(object sender, EventArgs e)
    {
      agregaMapaColores();
    }

    public void modificaTamaño(int incremento)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        flowLayoutPanel.Controls[i].Size = new System.Drawing.Size(flowLayoutPanel.Controls[i].Size.Width + incremento * 2, flowLayoutPanel.Controls[i].Size.Height + incremento);
        ((UCtrlMapa)flowLayoutPanel.Controls[i]).reDibujaMalla();
      }
    }



    private void flowLayoutPanel_MouseWheel(object sender, EventArgs e)
    {
      //flowLayoutPanel.Refresh();
    }

    private void saveAllToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        string fileName = saveFileDialog1.FileName;
        for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
        {
          string[] temp = fileName.Split('.');
          UCtrlMapa mapa = ((UCtrlMapa)flowLayoutPanel.Controls[i]);
          if (temp.Length == 2)
          {
            mapa.ExportToPng(temp[0] + "_" + mapa.NombreMapa + "." + temp[1]);
          }
          else
            mapa.ExportToPng(temp[0] + "" + mapa.NombreMapa + ".png");

        }
      }
    }

    private void updateMapsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      updateMaps();
    }

    public void updateUMatrix(Mapas maps)
    {
      UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
      compMap.dibujaUMatrix(net.height, net.width, maps.ValoresUMatrix, net.minUM, net.maxUM, net.meanUM);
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
      if (flowLayoutPanel.Controls.Count > 0)
      {
        UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
        compMap.selectClusterColor(cluster);
      }

    }

    public void selectClusterDefaulColor(int cluster)
    {
      if (flowLayoutPanel.Controls.Count > 0)
      {
        UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
        compMap.selectClusterFromDefaultColors(cluster);
      }
    }

    public int[,] PaletaColores
    {
      get
      {
        if (flowLayoutPanel.Controls.Count > 0)
        {
          UCtrlMapa compMap = (UCtrlMapa)flowLayoutPanel.Controls[0];
          return compMap.PaletaColores;
        }
        else
          return null;
      }
    }

  }
}
