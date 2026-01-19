using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ComponentesGraficosWPF.graphs;


namespace LabSOM2D.Controls
{
  /// <summary>
  /// 
  /// </summary>
  public partial class crtlSOM : UserControl
  {

    /// <summary>
    /// 
    /// </summary>
    public crtlSOM()
    {
      InitializeComponent();
      CtrlSOM2D.Name = "";
    }
    /// <summary>
    /// 
    /// </summary>
    public crtlSOM(string name)
    {
      InitializeComponent();
      CtrlSOM2D.Name = name;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    public void cargarMAtriz(string fileName)
    {
      CtrlSOM2D.cargarMAtriz(fileName);
    }

    public void runPyScriptExploringData()
    {
      CtrlSOM2D.runPyScriptExploringData();
    }


    public void guardarMatriz(string fileName)
    {
      CtrlSOM2D.guardarMatriz(fileName);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    public void loadLabels(string fileName)
    {
      CtrlSOM2D.loadLabels(fileName);
    }

    public void loadLabelsPATH(string fileName)
    {
      CtrlSOM2D.loadLabelsPATH(fileName);
    }

    public void loadTrainedVectors(string fileName)
    {
      CtrlSOM2D.loadTrainedVEctors(fileName);
    }

    public void loadIndicator(string fileName)
    {
      CtrlSOM2D.loadIndicatorsData(fileName);
    }

    public void showClusteringContour()
    {
      CtrlSOM2D.showClusteringContour();
    }

    public void hideClusteringContour()
    {
      CtrlSOM2D.hideClusterContours();
    }

    public void convertSNNSDataWithOutO(string fileName)
    {
      CtrlSOM2D.convertSNNSDataWithOutO(fileName);
    }

    public void convertSNNSData(string fileName)
    {
      CtrlSOM2D.convertSNNSData(fileName);
    }


    public void convertSNNSData_451(string fileName)
    {
      CtrlSOM2D.convertSNNSData_451(fileName);
    }

    public void editLabelSettings()
    {
      CtrlSOM2D.editLabelSettings();
    }

    public void mapDataAsLabels()
    {
      CtrlSOM2D.mapDataAsLabelsaNDpath();
    }

    public void mapComponentsNamesAsLabels()
    {
      CtrlSOM2D.mapComponentsNamesAsLabels();

    }

    public void mapCanonicalComponentsNamesAsLabels()
    {

      CtrlSOM2D.mapCanonicalComponentsNamesAsLabels();

    }

    public void launchFormYearGen()
    {
      CtrlSOM2D.launchFormYearLabelGen();
    }

    public void mapDataAsLabels_ranking()
    {
      CtrlSOM2D.mapDataAsLabels_ranking();
    }

    /// <summary>
    /// 
    /// </summary>
    public LabSOM2D.Controls.crtlSOMG CtrlSOM2D
    {
      get { return crtlSOM2D1; }
      set { crtlSOM2D1 = value; }
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="X"></param>
    public void setPoints(double[][] X)
    {
      crtlSOM2D1.setPoints(X, true);
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public Bitmap[] getImages()
    {
      return crtlSOM2D1.getImages();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public double[][] getPoints()
    {
      return crtlSOM2D1.Data;
    }
    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    public SOM.NET.Net getNet()
    {
      return crtlSOM2D1.getNet();
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="somNet"></param>
    public void setNet(SOM.NET.Net somNet)
    {
      crtlSOM2D1.sharedData.net = somNet;
    }

    private LabSOM2D.projectSOM projectSOM = null;

    public LabSOM2D.projectSOM ProjectSOM
    {
      get { return projectSOM; }
      set { projectSOM = value; }
    }
    /// <summary>
    /// 
    /// </summary>
    /// <param name="s"></param>
    public void selectTab(int s)
    {
      CtrlSOM2D.selectTab(s);
    }

    public void temporalDataPreprocessing()
    {
      CtrlSOM2D.temporalDataPreprocessing();
    }

    public void temporalInCitesTrendsEctraction()
    {
      CtrlSOM2D.temporalInCitesTrendsEctraction();
    }



    #region Dialogs

    private void gslUserControlUM_DoubleClick(object sender, EventArgs e)
    {
      //showMap(mapsType.UMATRIX);   
    }

    private void gslUserControlFrec_DoubleClick(object sender, EventArgs e)
    {
      //showMap(mapsType.FRECUENCIA);   
    }

    private void gslUserControlColors_DoubleClick(object sender, EventArgs e)
    {
      //showMap(mapsType.RGBCOLORS);      
    }

    private void gslUserControlComp1_DoubleClick(object sender, EventArgs e)
    {
      //showMap(mapsType.COMPONENTE, 0);
    }

    private void gslUserControlComp2_DoubleClick(object sender, EventArgs e)
    {
      //showMap(mapsType.COMPONENTE, 1);
    }

    private void gslUserControlComp3_DoubleClick(object sender, EventArgs e)
    {
      //showMap(mapsType.COMPONENTE, 2);      
    }

    //private void showMap(mapsType mapType, int compType)
    //{
    //  //Frm.frmMap frmMap = new Frm.frmMap(mapType, crtlSOM2D1.Data, crtlSOM2D1.getNet(), compType);

    //  //frmMap.Show();
    //}

    //private void showMap(mapsType mapType)
    //{
    //  Frm.frmMap frmMap = new Frm.frmMap(mapType, crtlSOM2D1.Data, crtlSOM2D1.getNet());

    //  frmMap.Show();
    //}

    #endregion


    private void gslUserControlGraphVC_Load(object sender, EventArgs e)
    {

    }

    private void gslUserControlVEQ_Load(object sender, EventArgs e)
    {

    }

    private void gslUserControlUM_Load(object sender, EventArgs e)
    {

    }

    private void crtlSOM2D1_Load(object sender, EventArgs e)
    {

    }


  }
}
