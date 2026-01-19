using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using SOM.NET;
using SOM.Util;
using LabSOM2D.Forms;
using Clustering;
using System.Threading.Tasks;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using Utilidades;
using System.Windows.Shell;
using Accord.MachineLearning;
using SOMViBlioSOM.DistanciaMD;
using System.IO;
using System.Diagnostics;
using RDotNet;
using System.Windows.Markup;
//using FuzzierSharp; //https://github.com/JakeBayer/FuzzySharp


namespace LabSOM2D.Controls
{

  public partial class crtlSOMG : UserControl
  {

    #region Fields

    public bool trained = false;

    /// <summary>
    /// La clase entrenadora
    /// </summary>
    private SOM.NET.SOMTrainer somTrainer = new SOMTrainer();
    public SharedData sharedData = null;
    public string dataStruncture = "none";
    /// <summary>
    /// Numero de ejemplos(datos) que se prensentan a la red antees de volverla
    /// a dibujar
    /// </summary>
    private int samples = 0;

    //private SOM.NET.MultiSOM.MultiSOM multiSOM = null;

    private SOM.NET.Mapas.Mapas mapas = null;

    /// <summary>
    /// Las coordenadas que hay que graficar de los datos n dimencionales 
    /// </summary>
    private int[] coordToGraph = { 0, 1, 2 };

    //LAyers in the GHRBatchMap
    //ArrayList layersOfGHRBatchMap = null;

    //Clustering fields
    private bool showClusteringContours = true;
    private int[] clustering = null;
    private bool vibliosomClustering = false;
    private NeighborsNotInMyClustering[][] neighborsNotInMyClustering = null;
    ArrayList emptyClusters = null;
    private double[] clusteringsEvaluationAll = null;
    private double[] clusteringsEvaluationMean = null;
    private double[][] trainnedWeights = null;
    private object[] clusterNumbers = null;
    private object[] userClusterNumbers = null;
    private int[] clusterOrderFromAreferenceCluster = null;
    private Double[][] SOM_opacity = null;
    private int selectedCluster = -1;


    PlatformID pid = Environment.OSVersion.Platform;

    private bool drawErrorChart = false;

    /// <summary>
    /// Cluster collection
    /// </summary>
    private ClusterCollection cc = null;

    private ComponentesGraficosWPF.Labels.MapedLabels mapedLabels = new ComponentesGraficosWPF.Labels.MapedLabels();
    #endregion


    public crtlSOMG()
    {
      InitializeComponent();
      comboBoxAccordClusteringMethod.SelectedIndex = 0;
      sharedData = SharedData.Instance;
    }


    #region Properties




    /// <summary>
    /// Sets or gets the show Clustering Contours propertie
    /// </summary>
    public bool ShowClusteringContours
    {
      get { return showClusteringContours; }
      set { showClusteringContours = value; }
    }

    /// <summary>
    /// Returns the Quantization Error
    /// </summary>
    /// <returns></returns>
    public List<double> getVQE()
    {
      return somTrainer.VQE;
    }

    /// <summary>
    /// Returns de Net
    /// </summary>
    /// <returns></returns>
    public Net getNet()
    {
      return sharedData.net;
    }

    public void selectTab(int s)
    {
      if (s < tabControl.TabCount)
        tabControl.SelectedIndex = s;
    }
    /// <summary>
    /// La red
    /// </summary>
    public SharedData SharedData
    {
      get { return sharedData; }
      set
      {
        sharedData = value;
        if (sharedData.fileName != null)
          uCtrlTextDataImporter1.FileName = sharedData.fileName;
        if (somTrainer != null)
          somTrainer.sharedData = sharedData;
      }
    }


    /// <summary>
    /// The X
    /// </summary>

    public double[][] Data
    {
      get { return (sharedData != null && sharedData.SelectedData != null && sharedData.SelectedData.X != null) ? sharedData.SelectedData.X : null; }
      set
      {
        if (sharedData != null && sharedData.SelectedData != null)
          sharedData.SelectedData.X = value;
      }
    }

    public SOM.NET.Mapas.Mapas Mapas
    {
      get { return mapas; }
      set { mapas = value; }
    }


    public void setSOMTrainer(SOM.NET.SOMTrainer SOMTrainer_)
    {
      somTrainer = SOMTrainer_;
    }


    public SOM.NET.SOMTrainer SOMTrainer
    {
      get { return somTrainer; }
      /*set { somTrainer = value; }*/
    }

    #endregion

    public void setParametersOnInterface()
    {
      if (sharedData != null && sharedData.net != null)
      {
        toolStripTextBoxWidth.Text = "" + sharedData.net.height;
        toolStripTextBoxHeight.Text = "" + sharedData.net.width;
        setSOMInformation();
      }
    }

    private void setSOMInformation()
    {
      lbNoRefVEctorDim.Text = "" + sharedData.net.ComponentNames.Length;
      lbNoTotalNeurons.Text = "" + sharedData.net.width * sharedData.net.height;
      lbNoHeight.Text = "" + sharedData.net.height;
      lbNoWidth.Text = "" + sharedData.net.width;
    }
    public void setPoints(double[][] puntos, bool initNet)
    {
      if (puntos != null)
      {
        if (sharedData.net != null)
        {
          if (validateDimension(puntos))
          {
            //No se revuelven de manera predeterminada los datos.
            //sharedData.SelectedData.X = (new LabSOM2D.Util.dataGenerator()).revuelve(puntos);
            sharedData.SelectedData.X = puntos;

            /** NO HACE FALTA AGREGAR NOMBRES
            if (sharedData.net != null)
            {
              sharedData.net.ComponentNames = new string[sharedData.SelectedData.X[0].Length];
              for (int i = 0; i < sharedData.SelectedData.X[0].Length; i++)
                sharedData.net.ComponentNames[i] = "Component_" + i;
            }
            sharedData.SelectedData.X_names = new string[sharedData.SelectedData.X.Length];
            for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
              sharedData.SelectedData.X_names[i] = "Row_" + i;
          **/
          }


        }
      }
    }

    private bool validateDimension(double[][] puntos)
    {
      if (sharedData.net != null && puntos[0].Length != sharedData.net.ne)
      {
        DialogResult result = MessageBox.Show(this, "The data's dimension is diferent of the net's. If you continue I have to delete the network, ¿Do you want to continue?", "Diferente dimension", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result.Equals(DialogResult.Yes))
        {
          sharedData.net = null;
          return true;
        }
        else
          return false;
      }
      return true;
    }


    private bool validateContext()
    {
      if (sharedData.SelectedData.X != null)
      {
        if (sharedData.net != null)
        {
          if (sharedData.net.ne == sharedData.SelectedData.X[0].Length)
          {
            return true;
          }
          else
          { MessageBox.Show("The dimension of reference vectors and the data does not correspond", "Validating", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return false; }
        }
        else
        { MessageBox.Show("The net have not been initialized", "Validating", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return false; }
      }
      else
      { MessageBox.Show("There is not data loaded", "Validating", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return false; }
    }





    private void toolStripButtonInit_Click(object sender, EventArgs e)
    {
      if (this.trained)
      {
        toolStripTextBoxHeight.Enabled = true;
        toolStripTextBoxWidth.Enabled = true;
        MessageBox.Show("You can now choose new net size\nOnce finished click button to initiate again", "Net reset", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
      if (sharedData.SelectedData != null && sharedData.SelectedData.X != null)
      {
        this.Cursor = Cursors.WaitCursor;

        init();
        labelStep4.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
        this.Cursor = Cursors.Default;

        //tabControl.SelectedIndex = 0;
        //hacerHexagonalLaMalla();
      }
      else
      {
        MessageBox.Show("You must load or Generate data first", "Data Needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
    }

    private void init()
    {
      int ne = sharedData.SelectedData.X[0].Length;

      ////int width = Convert.ToInt32(toolStripTextBoxWidth.Text);
      ////int height = Convert.ToInt32(toolStripTextBoxHeight.Text);

      //26 de nov 2014 - JL Dado que en el componente grafico se dibuja al reves, invertí 
      int height = Convert.ToInt32(toolStripTextBoxWidth.Text);
      int width = Convert.ToInt32(toolStripTextBoxHeight.Text);
      int somType = getSOMType();
      sharedData.initNet(ne, height, width, randomToolStripMenuItem.Checked, somType);
      hacerHexagonalLaMalla();
      if (somType == 0)
      {
        somTrainer = new SOM.NET.SOMTrainer();
        // ViSOM Asume que los datos están escalados a cero y uno
        sharedData.net.somParameters.lamda = 1.5 / (height > width ? height : width);
        Console.WriteLine("Lambda: " + sharedData.net.somParameters.lamda);

      }
      else if (somType == 1)
      {
        somTrainer = new SOM.NET.Batch.BatchSOMTrainer();
      }

      somTrainer.sharedData = sharedData;

      sharedData.net.dataStruncture = dataStruncture;
      sharedData.net.ComponentNames = sharedData.SelectedData.ComponentNames;

      setSOMInformation();
    }

    private int getSOMType()
    {
      if (basicSOMToolStripMenuItem.Checked)
        return 0;
      if (batchSOMToolStripMenuItem.Checked)
        return 1;
      return 1;
    }

    private void toolStripButtonParameters_Click(object sender, EventArgs e)
    {
      if (sharedData.net != null)
      {
        LabSOM2D.Forms.frmParametersSOM frmParametersSOM = new LabSOM2D.Forms.frmParametersSOM(sharedData.net);
        frmParametersSOM.ShowDialog(this);
        if (sharedData.net.somParameters.Distance.NombreDistancia == "FourierDistance" || sharedData.net.somParameters.Distance.NombreDistancia == "DTWDistance")
          parallelForToolStripMenuItem.Checked = false;
      }
      else
        MessageBox.Show("The net is not initialized", "Null", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    }


    #region Training


    private void toolStripButtonTrain_Click(object sender, EventArgs e)
    {

      this.Cursor = Cursors.WaitCursor;
      tabControl.SelectedIndex = 2;
      train();
      labelStep5.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
      this.Cursor = Cursors.Default;
    }

    /// <summary>
    /// Contininuing training
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void toolStripButton2_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;
      sharedData.continuingTraining = true;
      train();
      this.Cursor = Cursors.Default;
    }

    private void train()
    {
      if (validateContext())
      {
        if (backgroundToolStripMenuItem.Checked)
        {
          preparTrain();
          DateTime inicio = DateTime.Now;
          sharedData.ParallelFor = parallelForToolStripMenuItem.Checked;
          backgroundWorker1.RunWorkerAsync(somTrainer);
          //mapas = new SOM.NET.Mapas.Mapas(sharedData.net, (sharedData.net.somParameters.Distance));
        }
        else
        {
          preparTrain();
          DateTime inicio = DateTime.Now;
          sharedData.ParallelFor = parallelForToolStripMenuItem.Checked;
          somTrainer.Train();

          toolStripStatusLabelBatchIteration.Text = "Finished training";

          mapas = new SOM.NET.Mapas.Mapas(sharedData.net, (sharedData.net.somParameters.Distance));


          this.trained = true;
          toolStripTextBoxHeight.Enabled = false;
          toolStripTextBoxWidth.Enabled = false;

        }
      }
    }


    private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
    {
      // This event handler is where the actual work is done.
      // This method runs on the background thread.

      // Get the BackgroundWorker object that raised this event.
      System.ComponentModel.BackgroundWorker worker;
      worker = (System.ComponentModel.BackgroundWorker)sender;

      // Get the Words object and call the main method.
      SOMTrainer somTrann = (SOMTrainer)e.Argument;
      if (progresiveToolStripMenuItem.Checked)
        somTrainer.trainShowingProgessivelyComponents(worker, e);
      else
        somTrann.train(worker, e);
    }

    private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
    {
      String cState = (String)e.UserState;
      toolStripStatusLabelBatchIteration.Text = cState;
      putVQErros(getVQE());
      toolStripProgressBar2.PerformStep();

      //Re-draw
      if (reDrawWhileTrainingToolStripMenuItem.Checked)
      {
        mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
        uCtrPanelMapasWPF.updateUMatrix(mapas);
      }
    }

    private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
    {
      // This event handler is called when the background thread finishes.
      // This method runs on the main thread.

      if (e.Error != null)
      {
        toolStripStatusLabelBatchIteration.Text = "Error";
        toolStripStatusLabelBatchIteration.ToolTipText = e.Error.Message;
        MessageBox.Show("Error" + e.Error.Message + "\n \n" + e.Error.StackTrace, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      else if (e.Cancelled)
      {
        toolStripStatusLabelBatchIteration.Text = "Training canceled";

        //tabControl.SelectedIndex = 2;
        mapas = new SOM.NET.Mapas.Mapas(sharedData.net, (sharedData.net.somParameters.Distance));
        MessageBox.Show("Training canceled. The last iteration was finished, but the training was no completed. The results are not trustworthy", "Training canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }
      else
      {
        toolStripStatusLabelBatchIteration.Text = "Finished training";

        mapas = new SOM.NET.Mapas.Mapas(sharedData.net, (sharedData.net.somParameters.Distance));
        // tabControl.SelectedIndex = 2;
        MessageBox.Show("Finished training", "Finished training", MessageBoxButtons.OK, MessageBoxIcon.Information);
        this.trained = true;
        toolStripTextBoxHeight.Enabled = false;
        toolStripTextBoxWidth.Enabled = false;
        tabControl.SelectedIndex = 3;
        tabControl.SelectedIndex = 4;
        tabControl.SelectedIndex = 0;
      }

      // Set the initial value of the ProgressBar.
      toolStripProgressBar2.Value = 1;
    }

    private void toolStripButtonStop_Click(object sender, EventArgs e)
    {
      backgroundWorker1.CancelAsync();
    }



    private void preparTrain()
    {
      int iter = Convert.ToInt32(toolStripTextBoxIter.Text);
      somTrainer.preparTraning(iter);


      //mixData();

      // Set Minimum to 1 to represent the first file being copied.
      toolStripProgressBar2.Minimum = 1;
      // Set Maximum to the total number of files to copy.
      toolStripProgressBar2.Maximum = iter;
      // Set the initial value of the ProgressBar.
      toolStripProgressBar2.Value = 1;
      // Set the Step property to a value of 1 to represent each file being copied.
      toolStripProgressBar2.Step = 1;

      if (batchSOMToolStripMenuItem.Checked)
      {
        //Check if is seelected de kmeans an stablish the iterations
        if (kMeansToolStripMenuItem.Checked)
        {
          int doKMeansIter = Convert.ToInt16(toolStripTextBoxIterOfKMeans.Text);
          ((SOM.NET.Batch.BatchSOMTrainer)somTrainer).doKameasIter = doKMeansIter;
          ((SOM.NET.Batch.BatchSOMTrainer)somTrainer).doKmeans = true;
        }
        else
          ((SOM.NET.Batch.BatchSOMTrainer)somTrainer).doKmeans = false;
      }

      //somTrainer.MixDataAtEveryEpoc = mixDataEveryEpocToolStripMenuItem.Checked;

      //if (mixDataToolStripMenuItem.Checked)
      //{
      //  sharedData.SelectedData.X_mixed = (new LabSOM2D.Util.dataGenerator()).revuelve(sharedData.SelectedData.X);
      //}

      /* No hace falta porque los datos se normalizan antes
      if (sharedData.net.somParameters.Distance.NombreDistancia.Equals("LInfinito"))
        precalculaIndicesDatos();
        */
    }

    private void precalculaIndicesDatos()
    {
      //Primero normalizar cada vector de datos dividiendo cada componente por la componente de mayor valor
      Parallel.For(0, sharedData.X.Length, j =>
        {

        });

    }



    #endregion

    private void toolStripButtonMix_Click(object sender, EventArgs e)
    {
      mixData();
    }

    /// <summary>
    /// Mix Data
    /// </summary>
    public void mixData()
    {
      if (sharedData.SelectedData.X != null)
      {

        var temp = new LabSOM2D.Util.dataGenerator();
        sharedData.SelectedData.X_mixed = temp.revuelve(sharedData.SelectedData.X, sharedData.SelectedData.X_names);
        sharedData.SelectedData.X_names = temp.newLabels;
        setPoints(sharedData.SelectedData.X, false);
      }
      else
      {
        MessageBox.Show("There is not data loaded", "Null", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
      }
    }


    private void blackWhiteToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }



    private void rGBModeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      setPoints(sharedData.SelectedData.X, false);
    }

    private void toolStripTextBoxSamplesToRepaint_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        toolStripDropDownButton1.HideDropDown();
        //contextMenuStrip.Close(ToolStripDropDownCloseReason.Keyboard);
      }
    }

    private void rotateDuringTrainingToolStripMenuItem1_Click(object sender, EventArgs e)
    {

    }



    private void toolStripButton1_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        this.Cursor = Cursors.WaitCursor;


        this.Cursor = Cursors.Default;
      }
    }

    private void uncheckNotSelectedAlgorithms(object sender)
    {
      foreach (ToolStripMenuItem toolStrimMItem in toolStripSplitButton1.DropDownItems)
      {
        if (!toolStrimMItem.Equals(sender))
          toolStrimMItem.Checked = false;
      }
    }

    private void basicSOMToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //if (fuzzyBatchSOMToolStripMenuItem.Checked)
      //  fuzzyBatchSOMToolStripMenuItem.Checked = false;
      //else if(batchSOMToolStripMenuItem.Checked)
      //  batchSOMToolStripMenuItem.Checked = false;

      uncheckNotSelectedAlgorithms(sender);
      setIter();
      label3Step3.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
    }

    private void batchSOMToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //if (fuzzyBatchSOMToolStripMenuItem.Checked)
      //  fuzzyBatchSOMToolStripMenuItem.Checked = false;
      //else if (basicSOMToolStripMenuItem.Checked)
      //  basicSOMToolStripMenuItem.Checked = false;

      uncheckNotSelectedAlgorithms(sender);
      setIter();
      label3Step3.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
    }

    private void mGBatchToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uncheckNotSelectedAlgorithms(sender);
      setIter();
    }

    /// <summary>
    /// This method sincronize the iterations
    /// </summary>
    private void setIter()
    {
      if (basicSOMToolStripMenuItem.Checked)
        toolStripTextBoxIter.Text = "" + 50000;
      else
        toolStripTextBoxIter.Text = "" + 50;
    }

    private void toolStripTextBoxIterOfKMeans_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        toolStripDropDownButton1.HideDropDown();
        //int doKMeansIter = Convert.ToInt16(toolStripTextBoxIterOfKMeans.Text);

      }
    }

    private void kMeansToolStripMenuItem_CheckStateChanged(object sender, EventArgs e)
    {
      if (kMeansToolStripMenuItem.Checked && !batchSOMToolStripMenuItem.Checked)
      {
        if (DialogResult.Yes.Equals(MessageBox.Show("You have chosen k-means refinenment but you have not chosen the Batch SOM, do you want to select it?", "K-Means applys only to Batch SOM", MessageBoxButtons.YesNo, MessageBoxIcon.Question)))
        {
          batchSOMToolStripMenuItem.Checked = true;
          basicSOMToolStripMenuItem.Checked = false;
          setIter();
        }
        else
        {
          kMeansToolStripMenuItem.Checked = false;
          basicSOMToolStripMenuItem.Checked = true;
          setIter();
        }

      }
      toolStripDropDownButton1.HideDropDown();
    }



    #region Carga de matriz

    public void cargarMAtriz(string fileName)
    {
      try
      {
        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD.X = f.readM_ReadToEnd(fileName);
        tempD.ComponentNames = f.labels;
        tempD.X_names = f.dataLabels;
        sharedData.Data.Add(tempD);

        MessageBox.Show("Imported " + sharedData.SelectedData.X.Length + " rows", "Imported", MessageBoxButtons.OK, MessageBoxIcon.Information);


      }
      catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
      GC.Collect();
    }


    public void guardarMatriz(string fileName)
    {
      try
      {
        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        f.labels = sharedData.Data.SelectedDataSet.ComponentNames;
        f.dataLabels = sharedData.Data.SelectedDataSet.X_names;
        f.saveMatriz(fileName, sharedData.Data.SelectedDataSet.X);
      }
      catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }

    }



    public void loadIndicatorsData(string fileName)
    {
      try
      {

        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        double[][] vectors = f.readM_ReadToEndIndicators(fileName);
        double[] indicators = f.dataIndicators;
        sharedData.net.reSetMapedIndicators();
        sharedData.net.mapIndicators(vectors, indicators);
        sharedData.net.indicator = true;


      }
      catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
      GC.Collect();
    }

    public void convertSNNSData(string fileName)
    {
      LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
      f.readM_SNNSData_WithOutput(fileName);
    }

    public void convertSNNSData_451(string fileName)
    {
      LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
      f.readM_SNNSData_WithOutput_451_clases(fileName);
    }

    public void convertSNNSDataWithOutO(string fileName)
    {
      LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
      f.readM_SNNSData(fileName);
    }

    /// <summary>
    /// Generate Labels for components
    /// </summary>
    /// <param name="NoLabels">Number </param>
    /// <returns></returns>
    private string[] generateLabels(int NoLabels)
    {
      string[] labels = new string[NoLabels];
      for (int i = 0; i < NoLabels; i++)
      {
        labels[i] = "Comp_" + i;
      }
      return labels;
    }





    #endregion

    #region Labels

    private void toolStripButton4_Click(object sender, EventArgs e)
    {

      DialogResult re = openFile.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        try
        {
          loadLabels(openFile.FileName);
        }
        catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    public void loadLabels(string fileName)
    {
      try
      {
        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        double[][] vectors = f.readM_ReadToEnd(fileName);
        string[] LabelsNames = f.dataLabels;

        sharedData.net.mapLabels(vectors, LabelsNames);

        mapedLabels.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "Set" + mapedLabels.Count));

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1]);

        frmFontS.ShowDialog(this);

        //uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        //uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        //uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);

        //ADD PATH
        sharedData.net.mapLabels(vectors, LabelsNames);

        ComponentesGraficosWPF.Labels.LabelSet lbSet = new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "PATH" + mapedLabels.Count);

        lbSet.LabelsListP = LabelsNames;

        mapedLabels.Add(lbSet);

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS2 = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1], "Set the PATH font");

        frmFontS2.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);

      }
      catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
      GC.Collect();
    }



    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    public void loadLabelsPATH(string fileName)
    {
      try
      {
        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        double[][] vectors = f.readM_ReadToEnd(fileName);
        string[] LabelsNames = f.dataLabels;

        sharedData.net.mapLabels(vectors, LabelsNames);
        ComponentesGraficosWPF.Labels.LabelSet lbSet = new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "PATH" + mapedLabels.Count);
        lbSet.LabelsListP = LabelsNames;
        mapedLabels.Add(lbSet);

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1]);

        frmFontS.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_DataSelector.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_ClusteringF.drawLabels(true, mapedLabels);

      }
      catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
      GC.Collect();
    }


    public void launchFormYearLabelGen()
    {
      frmYearLabelGenerator frmYG = new frmYearLabelGenerator(sharedData, mapedLabels);
      frmYG.Show();


      uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
      uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
      uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);
      //uCtrPanelMapasWPF_DataSelector.drawLabels(true, mapedLabels);
      //uCtrPanelMapasWPF_ClusteringF.drawLabels(true, mapedLabels);

      uCtrPanelComponentesWPF.updateLabelProperties();
      uCtrPanelMapasWPF.updateLabelProperties();
      uCtrlPanelMapasWPF_Clustering.updateLabelProperties();
      //uCtrPanelMapasWPF_DataSelector.updateLabelProperties();
      //uCtrPanelMapasWPF_ClusteringF.updateLabelProperties();


    }


    private void splitDataBySimilarity()
    {
      //Normally, the data is ordered by date. It is spected that the data's label come with the year or date as: 1990_Name

      bool newEntity = true;
      ArrayList vectors = new ArrayList();
      ArrayList labels = new ArrayList();

      //string WDirectory = Path.Combine(Environment.CurrentDirectory, "Scripts");

     

      string WDirectory = Path.Combine(uCtrlTextDataImporter1.currentDirectory.Split('.')[0],"");

      Directory.CreateDirectory(WDirectory);

      for (int i = 0; i < (sharedData.Data.SelectedDataSet.X_names.Length - 1); i++)
      {
        vectors.Add(sharedData.Data.SelectedDataSet.X[i]);
        labels.Add(sharedData.Data.SelectedDataSet.X_names[i]);

        //Test the next label
        string[] temp;// = sharedData.Data.SelectedDataSet.X_names[i].Split('_');
        string[] temp2 = sharedData.Data.SelectedDataSet.X_names[i + 1].Split('_');
        string entity = temp2[1];
        int score = 100;// FuzzierSharp.Fuzz.PartialRatio(temp[1], temp2[1]);

        while (score == 100 && (i+1)< sharedData.Data.SelectedDataSet.X_names.Length)
        {
          //Test the next label            
          temp = sharedData.Data.SelectedDataSet.X_names[i].Split('_');
          temp2 = sharedData.Data.SelectedDataSet.X_names[i + 1].Split('_');
          score = FuzzierSharp.Fuzz.PartialRatio(temp[1], temp2[1]);

          if (score == 100) // Agrega la siguiente
          {
            vectors.Add(sharedData.Data.SelectedDataSet.X[i + 1]);
            labels.Add(sharedData.Data.SelectedDataSet.X_names[i + 1]);
            i++;
          }
        }
        // Save data
        string fName = Path.Combine(WDirectory, entity + ".txt");

        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        f.labels = sharedData.Data.SelectedDataSet.ComponentNames;
        f.dataLabels = (string[])labels.ToArray(typeof(string));

        f.saveMatriz(fName, (double[][])vectors.ToArray(typeof(double[])));
        
        
        vectors = new ArrayList();
        labels = new ArrayList();

      }
    }
  


    /// <summary>
    /// Mapea los datos para que sean visibles en los mapas
    /// </summary>
    public void mapDataAsLabelsaNDpath()
    {

      if (sharedData.Data != null && sharedData.Data.SelectedDataSet != null && sharedData.Data.SelectedDataSet.Data != null)
      {
        // ADD LABELS
        sharedData.net.mapLabels(sharedData.Data.SelectedDataSet.Data, sharedData.Data.SelectedDataSet.X_names);
        mapedLabels.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "Set" + mapedLabels.Count));
        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1], "Set the data labels font");
        frmFontS.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);


        //ADD PATH
        sharedData.net.mapLabels(sharedData.Data.SelectedDataSet.Data, sharedData.Data.SelectedDataSet.X_names);
        ComponentesGraficosWPF.Labels.LabelSet lbSet = new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "PATH" + mapedLabels.Count);
        lbSet.LabelsListP = sharedData.Data.SelectedDataSet.X_names;
        mapedLabels.Add(lbSet);

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS2 = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1], "Set the PATH font");

        frmFontS2.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);
      }
    }



    /// <summary>
    /// Mapea los datos para que sean visibles en los mapas.
    /// </summary>
    public void mapComponentsNamesAsLabels()
    {

      if (sharedData.Data != null && sharedData.Data.SelectedDataSet != null && sharedData.Data.SelectedDataSet.Data != null)
      {
        sharedData.net.mapComponentNamesLanbels();

        mapedLabels.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "Set - Components Names by max"));

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1]);

        frmFontS.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_DataSelector.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_ClusteringF.drawLabels(true, mapedLabels);
      }
    }

    /// <summary>
    /// Mapea los datos para que sean visibles en los mapas.
    /// </summary>
    public void mapCanonicalComponentsNamesAsLabels()
    {

      if (sharedData.Data != null && sharedData.Data.SelectedDataSet != null && sharedData.Data.SelectedDataSet.Data != null)
      {
        sharedData.net.mapLabelsByCanonical();

        mapedLabels.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "Set - Canonical Components Names"));

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1]);

        frmFontS.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_DataSelector.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_ClusteringF.drawLabels(true, mapedLabels);

      }
    }

    public void mapDataAsLabels_ranking()
    {

      if (sharedData.Data != null && sharedData.Data.SelectedDataSet != null && sharedData.Data.SelectedDataSet.Data != null)
      {
        sharedData.net.mapLabels_ranking(sharedData.Data.SelectedDataSet.Data, sharedData.Data.SelectedDataSet.X_names);
        
        mapedLabels.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "Set" + mapedLabels.Count));

        ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(mapedLabels[mapedLabels.Count - 1]);

        frmFontS.ShowDialog(this);

        uCtrPanelMapasWPF.drawLabels(true, mapedLabels);
        uCtrPanelComponentesWPF.drawLabels(true, mapedLabels);
        uCtrlPanelMapasWPF_Clustering.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_DataSelector.drawLabels(true, mapedLabels);
        //uCtrPanelMapasWPF_ClusteringF.drawLabels(true, mapedLabels);

      }
    }

    /// <summary>
    /// Load trained vectors
    /// </summary>
    /// <param name="fileName"></param>
    public void loadTrainedVEctors(string fileName)
    {
      try
      {
        if (Data != null && sharedData.net != null)
        {

          LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
          ArrayList vectors = f.readTrainedVectors(fileName);
          if (vectors != null)
          {
            //Copy reference vectors to the network
            for (int i = 0; i < sharedData.net.height; i++)
            {
              for (int j = 0; j < sharedData.net.width; j++)
              {
                sharedData.net.neurons[i][j].w = ((double[])vectors[i * sharedData.net.width + j]);
              }
            }
            //Map the data
            sharedData.net.mapData(Data, sharedData.SelectedData.X_names);

          }
        }
        else
        {
          if (Data == null)
          {
            MessageBox.Show("Firts load data, then create a SOM with the desire size", "Missing data", MessageBoxButtons.OK, MessageBoxIcon.Information);
          }
          else
            MessageBox.Show("Firts create a SOM with the desire size", "Missing SOM", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
      }
      catch (Exception ex) { MessageBox.Show("Error opening file \n " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private List<string>[][] getLabelSets()
    {
      List<string>[][] etiquetas = new List<string>[sharedData.net.neurons.Length][];
      for (int i = 0; i < sharedData.net.neurons.Length; i++)
      {
        etiquetas[i] = new List<string>[sharedData.net.neurons[i].Length];
        for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
        {
          etiquetas[i][j] = sharedData.net.neurons[i][j].newMapedLabels;
        }
      }

      return etiquetas;
    }


    public void editLabelSettings()
    {
      ComponentesGraficosWPF.Labels.FrmLabelSetPropertiesEdition frm = new ComponentesGraficosWPF.Labels.FrmLabelSetPropertiesEdition(mapedLabels);
      frm.ShowDialog(this);

      uCtrPanelComponentesWPF.updateLabelProperties();
      uCtrPanelMapasWPF.updateLabelProperties();
      uCtrlPanelMapasWPF_Clustering.updateLabelProperties();
      //uCtrPanelMapasWPF_DataSelector.updateLabelProperties();
      //uCtrPanelMapasWPF_ClusteringF.updateLabelProperties();


    }

    #endregion


    #region Mapas Windows Presentation Foundation

    public void showClusteringContour()
    {

      if (clustering != null)
      {
        try
        {
          showClusteringContours = true;
          neighborsNotInMyClustering = new NeighborsNotInMyClustering[sharedData.net.height][];
          
          //para cada neurona Determinar que neuronas no estan en su clustering
          for (int i = 0; i < sharedData.net.height; i++)
          {
            neighborsNotInMyClustering[i] = new NeighborsNotInMyClustering[sharedData.net.width];
            for (int j = 0; j < sharedData.net.width; j++)
            {
              //Genera la instancia del NeighborsNotInMyClustering
              neighborsNotInMyClustering[i][j] = new NeighborsNotInMyClustering(i, j);

              foreach (string neighbor in Neighbors.NeighborList)
              {
                int[] neighborCoord = Neighbors.getNeighborCoords(i, j, neighbor);
                //Verificar que no este fuera de rango el vecino
                if (neighborCoord != null && neighborCoord[0] < sharedData.net.height && neighborCoord[1] < sharedData.net.width && neighborCoord[0] >= 0 && neighborCoord[1] >= 0)
                {
                  int ii = neighborCoord[0];
                  int jj = neighborCoord[1];
                  int neighborClusterCoord = jj + ii * sharedData.net.width;
                  //Verificar si pertenecen o no al mismo cluster
                  if (neighborClusterCoord >= 0 && neighborClusterCoord < clustering.Length)
                  {
                    if (clustering[j + i * sharedData.net.width] != clustering[neighborClusterCoord])
                      neighborsNotInMyClustering[i][j].addNeighborsNotInMyClustering(neighbor);
                  }
                }
              }
            }
          }
        }
        catch (Exception es)
        {
          string error = es.StackTrace;
          MessageBox.Show(this, "Error" + error);
        }

        //uCtrlClusteringMap.showClusterContours(neighborsNotInMyClustering);
        uCtrlPanelMapasWPF_Clustering.showClusterContours(neighborsNotInMyClustering);
        //uCtrPanelMapasWPF_ClusteringF.showClusterContours(neighborsNotInMyClustering);
        uCtrPanelComponentesWPF.showClusterContours(neighborsNotInMyClustering);
        uCtrPanelMapasWPF.showClusterContours(neighborsNotInMyClustering);
        //uCtrPanelMaximaComponentesWPF.showClusterContours(neighborsNotInMyClustering);
        //uCtrPanelMapasWPF_DataSelector.showClusterContours(neighborsNotInMyClustering);
        //uCtrlPanelMapasGL.showClusterContours(neighborsNotInMyClustering);
      }
    }

    public void hideClusterContours()
    {
      uCtrlPanelMapasWPF_Clustering.hideClusterContours();
      //uCtrPanelMapasWPF_ClusteringF.hideClusterContours();
      uCtrPanelComponentesWPF.hideClusterContours();

      uCtrPanelMapasWPF.hideClusterContours();
      //uCtrPanelMaximaComponentesWPF.hideClusterContours();
      //uCtrPanelMapasWPF_DataSelector.hideClusterContours();
    }

    public void addMapsAfterLoadingProject()
    {
      if (sharedData.net != null)
      {
        agregaMapasWPF();

        addNetData();
        addDataToClusterControl();
      }
    }

    /// <summary>
    /// Add the maps of the components
    /// </summary>
    private void agregaComponentesDPF()
    {
      //numericUpDownFrom.Maximum = net.ne;
      //      numericUpDownTo.Maximum = numericUpDownFrom.Value - 1;
      //    numericUpDownFrom.Minimum = numericUpDownFrom.Value + 1;
      if (mapas == null)
        mapas = new SOM.NET.Mapas.Mapas(sharedData.net);

      uCtrPanelComponentesWPF.Name = this.Name;
      if (rButton_Some.Checked)
        uCtrPanelComponentesWPF.drawComponents(sharedData.net, (int)numericUpDownFrom.Value, (int)numericUpDownTo.Value, UMatrixArray());//uCtrPanelComponentesWPF.drawComponents(sharedData.net, (int)numericUpDownFrom.Value, (int)numericUpDownTo.Value, SOM_opacity);
      else
        uCtrPanelComponentesWPF.drawComponents(sharedData.net, UMatrixArray()); //uCtrPanelComponentesWPF.drawComponents(sharedData.net, SOM_opacity);

    }

    private void minMidMaxByComponent()
    {

    }

    public double[][] UMatrixArray()
    {
      double[][] valoresColores = mapas.ValoresUMatrix;
      double minUM = mapas.net.minUM;
      double maxUM = mapas.net.maxUM;
      double dif = maxUM - minUM;

      for (int i = 0; i < valoresColores.Length; i++)
      {

        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          valoresColores[i][j] = ((valoresColores[i][j] - minUM) / dif);
          //Voltear los valores
          valoresColores[i][j] = Math.Abs(valoresColores[i][j] - 1);
        }
      }
      return valoresColores;


    }

    private void agregaMaximaComponentesDPF()
    {
      //uCtrPanelMaximaComponentesWPF.drawMaximaComponents(sharedData.net, SOM_opacity);
    }

    private void agregaMapasWPF()
    {
      if (mapas != null)
        uCtrPanelMapasWPF.drawMaps(sharedData.net, sharedData.net.somParameters.Distance, sharedData.SelectedData.X, mapas);
      else
      {
        mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
        uCtrPanelMapasWPF.drawMaps(sharedData.net, sharedData.net.somParameters.Distance, sharedData.SelectedData.X, mapas);
      }
    }

    private void agregaMapasGL()
    {

      mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
      //uCtrlPanelMapasGL.drawMaps(sharedData.net, sharedData.net.somParameters.Distance, sharedData.SelectedData.X, mapas);

    }


    #endregion


    private void toolStripButtonComponents_Click(object sender, EventArgs e)
    {
      frmSeleccionCoordenadas frmSelec = new frmSeleccionCoordenadas(coordToGraph, sharedData.SelectedData.X[0].Length);
      if (frmSelec.ShowDialog(this).Equals(DialogResult.OK))
      {
        coordToGraph = frmSelec.CoordSelected;

        drawPointsND();
      }
    }

    private bool isWindows()
    {
      if (pid == PlatformID.Win32NT || pid == PlatformID.Win32S || pid == PlatformID.Win32Windows || pid == PlatformID.WinCE)
        return true;
      else
        return false;
    }

    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
      bool windows = isWindows();

      if ((tabControl.SelectedTab).Text.ToString().Equals("Errors") && sharedData.net != null)
      {
        //gslUserControlGraphVC.PointsToDraw = getVQE();

        putVQErros(getVQE());
        //gslUserControlVEQ.X = Data;
        //gslUserControlVEQ.net = net;
        //gslUserControlVEQ.setMapType(gsl.mapsType.QE);


      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Components"))
      {
        if (sharedData.net != null && windows)
        {
          agregaComponentesDPF();
        }
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Maxima Components"))
      {
        if (sharedData.net != null && windows)
        {
          agregaMaximaComponentesDPF();

        }
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Maps"))
      {
        if (sharedData.net != null && windows)
        {
          agregaMapasWPF();

        }
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Maps GL"))
      {
        if (sharedData.net != null)
        {
          agregaMapasGL();
        }
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Net Data"))
      {
        if (sharedData.net != null && windows)
          addNetData();
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Clustering") || (tabControl.SelectedTab).Text.ToString().Equals("SOM"))
      {
        if (sharedData.net != null)
        {
          addDataToClusterControl();
          cbxClusteringEval.SelectedIndex = 0;
        }
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("Data"))
      {
        if (!isWindows())
          uCtrlTextDataImporter1.Enabled = false;
      }
      else if ((tabControl.SelectedTab).Text.ToString().Equals("CompGL"))
      {
        //uCtrlPanelMapasGL_Comp.drawComponents(sharedData.net);
      }

    }

    /// <summary>
    /// Devuelve las imagenes de la Red entrenada + EQ + UM + componentes
    /// </summary>
    /// <returns></returns>
    public Bitmap[] getImages()
    {
      //Red entrenada + EQ + UM + componentes
      Bitmap[] images = new Bitmap[3 + sharedData.net.ne];

      ////images[1] = gslUserControlGraphVC.getImage();
      //images[2] = usrCtrlMapWithSelectionOption1.getMapImage();
      //Bitmap[] comp = usrCtrlMaps.getMapImages();
      //for (int i = 0; i < comp.Length; i++)
      //{
      //    images[3 + i] = comp[i];
      //}
      return images;
    }

    private void putVQErros(List<double> vqE)
    {
      if (vqE != null)
      {
        if (drawErrorChart)
        {
          //Aqui se usaba un componente para graficar que no funciona en mono
          //chart1.Series[0].Points.AddXY(somTrainer.t_step, vqE[vqE.Count - 1]);
          //chart1.Invalidate();
        }
        if (listBoxVQ.Items.Count < 20)
        {
          listBoxVQ.Items.Add(vqE[vqE.Count - 1]);

          /* //Si se descomenta esta parte se agregará la lista completa de errores
          listBoxVQ.Items.Clear();
          object[] temp = new object[vqE.Count];
          vqE.CopyTo(temp);
          listBoxVQ.Items.AddRange(temp);
           * */
        }
        else
        {
          listBoxVQ.Items.RemoveAt(0);
          listBoxVQ.Items.Add(vqE[vqE.Count - 1]);

          /*
          listBoxVQ.Items.Clear();
          object[] temp = new object[20];
          int min = vqE.Count - 20;
          int ind = 0;
          for(int i = vqE.Count - 1; i >= min ; i--)
          {
            temp[ind] = vqE[i];
            ind++;
          }
          listBoxVQ.Items.AddRange(temp);
          */
        }
      }
    }

    private void btnShowAllErrors_Click(object sender, EventArgs e)
    {
      List<double> vqE = getVQE();
      if (vqE != null)
      {
        listBoxVQ.Items.Clear();
        double[] temp = new double[vqE.Count];
        vqE.CopyTo(temp);
        //listBoxVQ.Items.AddRange(temp);
        listBoxVQ.DataSource = temp;
      }
    }

    #region Components of data to draw

    /// <summary>
    //   Draws the data with the selected compoents
    /// </summary>
    private void drawPointsND()
    {

      ////if (Data.Length < 20001)
      ////{
      //if (listPoints != 0)
      //    gslUserControl.delLista(listPoints);
      //uint list = gslUserControl.Initlista();
      //double[] temp = new double[3];

      //for (int i = 0; i < X.Length; i++)
      //{
      //    try
      //    {
      //        temp[0] = X[i][coordToGraph[0]];
      //        temp[1] = X[i][coordToGraph[1]];
      //        if (X[i].Length > 2)
      //            temp[2] = X[i][coordToGraph[2]];

      //        CVector v = new CVector(temp);
      //        gslUserControl.drawPoint(v);
      //    }
      //    catch (Exception ex)
      //    {
      //        MessageBox.Show("" + ex.Message);
      //    }
      //}
      //gslUserControl.coordToGraph = coordToGraph;
      //gslUserControl.endLista(list);
      //gslUserControl.Refresh();
      //listPoints = list;
      ////cbBoxInputNeurons.Enabled=false;
      //drawPointsND2();
      ////}
      ////else
      ////  MessageBox.Show("Too many points","Too many points",MessageBoxButtons.OK,MessageBoxIcon.Asterisk);
    }




    private void fillCombosAndSelected()
    {
      //cbX1.Items.Clear();
      //cbX2.Items.Clear();
      //cbX3.Items.Clear();
      //for (int i = 0; i < Data[0].Length; i++)
      //{
      //    cbX1.Items.Add("X" + i);
      //    cbX2.Items.Add("X" + i);
      //    cbX3.Items.Add("X" + i);
      //}

      //if (Data[0].Length >= 3)
      //{
      //    //Selectcoordinates
      //    cbX1.SelectedIndex = coordToGraph[0];
      //    cbX2.SelectedIndex = coordToGraph[1];
      //    cbX3.SelectedIndex = coordToGraph[2];
      //}
    }
    private void cbX1_SelectedIndexChanged(object sender, EventArgs e)
    {
      //coordToGraph[0] = Convert.ToInt16(((string)cbX1.SelectedItem).Trim('X'));
      //drawPointsND();
    }
    private void cbX2_SelectedIndexChanged(object sender, EventArgs e)
    {
      //coordToGraph[1] = Convert.ToInt16(((string)cbX2.SelectedItem).Trim('X'));
      //drawPointsND();
    }

    private void cbX3_SelectedIndexChanged(object sender, EventArgs e)
    {
      //coordToGraph[2] = Convert.ToInt16(((string)cbX3.SelectedItem).Trim('X'));
      //drawPointsND();
    }

    #endregion


    private void button1_Click(object sender, EventArgs e)
    {
      //
    }

    /// <summary>
    /// Ecuentra el centroide
    /// </summary>
    /// <returns></returns>
    private double[] findTheMean()
    {
      if (sharedData.SelectedData.X != null)
      {
        double[] mean = new double[sharedData.SelectedData.X[0].Length];
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
          {
            mean[j] += sharedData.SelectedData.X[i][j];
          }
        }
        for (int j = 0; j < mean.Length; j++)
        {
          mean[j] = mean[j] / sharedData.SelectedData.X.Length;
        }
        return mean;
      }
      else
        return null;
    }

    private void toolStripButton4_Click_1(object sender, EventArgs e)
    {
      hacerHexagonalLaMalla();
    }

    private void hacerHexagonalLaMalla()
    {
      //
      float FactorAngulo = (float)Math.Cos(Math.PI / 6);// 30 grados
                                                        //Hacer la red hexagonal
      for (int i = 0; i < sharedData.net.neurons.Length; i++)
      {
        for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
        {
          sharedData.net.neurons[i][j].graphicalPos.x = i * FactorAngulo;
          if (!(i % 2 == 0))
            sharedData.net.neurons[i][j].graphicalPos.y += 0.5f;
        }
      }
    }

    private void fuzzyBatchSOMToolStripMenuItem_Click(object sender, EventArgs e)
    {

      //if (basicSOMToolStripMenuItem.Checked)
      //  basicSOMToolStripMenuItem.Checked = false;
      //else if(batchSOMToolStripMenuItem.Checked)
      //  batchSOMToolStripMenuItem.Checked = false;

      uncheckNotSelectedAlgorithms(sender);
      setIter();
    }

    private void tabControlSoms_SelectedIndexChanged(object sender, EventArgs e)
    {
      if (tabControlSoms.SelectedIndex == 0)
        toolStrip1.Enabled = true;
      else
      {
        toolStrip1.Enabled = false;
      }
    }

    /* private void som1_Changed(object sender, EventArgs e)
    {
      string mensaje;
      if ((mensaje = this.som1.Proceso) != null)
      {
        Application.DoEvents();
      }
      else
      {

        double[,][] Vectores = som1.VectoresReferencia();
        sharedData.initNet(sharedData.SelectedData.X[0].Length, som1.Renglones(), som1.Columnas(), false);
        sharedData.net.dataStruncture = dataStruncture;

        for (int i = 0; i < som1.Renglones(); i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            sharedData.net.neurons[i][j].w = Vectores[i, j];
          }
        }


        //Save vector references
        if (MessageBox.Show("Would you like to save the reference vectors?", "Vectors", MessageBoxButtons.YesNo, MessageBoxIcon.Question).Equals(DialogResult.Yes))
        {
          if (saveFileDialog1.ShowDialog(this).Equals(DialogResult.OK))
          {
            (new Util.ReadSavePoints()).saveVectors(saveFileDialog1.FileName, Vectores, som1.Renglones(), sharedData.net.width, sharedData.net.ComponentNames);
          }
        }
      }

    } * */

    /* private void comboBoxAlgoritmos_SelectedIndexChanged(object sender, EventArgs e)
    {
      this.som1.TipoSOM = comboBoxAlgoritmos.SelectedIndex + 1;
    } * */

    private void iBatchToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uncheckNotSelectedAlgorithms(sender);
      setIter();
    }

    private void labelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //gslUserControl.drawLabels = labelsToolStripMenuItem.Checked;
    }


    private void toolStripButtonMasAll_Click(object sender, EventArgs e)
    {
      int inc = 100;
      try
      {
        inc = Int16.Parse(txtIncrOrDec.Text);
        uCtrPanelMapasWPF.modificaTamaño(inc);
        uCtrPanelComponentesWPF.modificaTamaño(inc);
        //uCtrPanelMaximaComponentesWPF.modificaTamaño(inc);
        uCtrlPanelMapasWPF_Clustering.modificaTamaño(inc);

        tabPageClustering.Refresh();
      }
      catch { }
    }

    private void toolStripButton5_Click(object sender, EventArgs e)
    {
      int inc = 100;
      try
      {
        inc = Int16.Parse(txtIncrOrDec.Text);
        if ((tabControl.SelectedTab).Text.ToString().Equals("Maps"))
        {
          uCtrPanelMapasWPF.modificaTamaño(inc);
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Maps GL"))
        {
          //uCtrlPanelMapasGL.modificaTamaño(inc);
        }
        //else if ((tabControl.SelectedTab).Text.ToString().Equals("Maxima Components"))
        //  uCtrPanelMaximaComponentesWPF.modificaTamaño(inc);
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Components"))
          uCtrPanelComponentesWPF.modificaTamaño(inc);
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Clustering"))
        {
          //uCtrlClusteringMap.Size = new System.Drawing.Size(uCtrlClusteringMap.Size.Width + inc, uCtrlClusteringMap.Size.Height + inc);
          if (tabControlClusteringMaps.SelectedTab.Text.ToString().Equals("Clustering"))
            uCtrlPanelMapasWPF_Clustering.modificaTamaño(inc);
          //else
          //  uCtrPanelMapasWPF_ClusteringF.modificaTamaño(inc);
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Net Data"))
        {
          //uCtrPanelMapasWPF_DataSelector.modificaTamaño(inc);
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("CompGL"))
        {
          //uCtrlPanelMapasGL_Comp.modificaTamaño(inc);
        }

      }
      catch { }

    }

    private void toolStripButtonMinusAll_Click(object sender, EventArgs e)
    {
      int inc = 100;
      try
      {
        inc = Int16.Parse(txtIncrOrDec.Text);

        uCtrPanelMapasWPF.modificaTamaño(-inc);
        uCtrPanelComponentesWPF.modificaTamaño(-inc);
        //uCtrPanelMaximaComponentesWPF.modificaTamaño(-inc);
        //uCtrlClusteringMap.Size = new System.Drawing.Size(uCtrlClusteringMap.Size.Width - inc, uCtrlClusteringMap.Size.Height - inc);
        uCtrlPanelMapasWPF_Clustering.modificaTamaño(-inc);
        //uCtrlPanelMapasGL.modificaTamaño(-inc);
        tabPageClustering.Refresh();
      }
      catch { }
    }

    private void toolStripButton6_Click(object sender, EventArgs e)
    {
      int inc = 100;
      try
      {
        inc = Int16.Parse(txtIncrOrDec.Text);
        if ((tabControl.SelectedTab).Text.ToString().Equals("Maps"))
        {
          uCtrPanelMapasWPF.modificaTamaño(-inc);
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Maps GL"))
        {
          //uCtrlPanelMapasGL.modificaTamaño(-inc);
        }
        //else if ((tabControl.SelectedTab).Text.ToString().Equals("Maxima Components"))
        //  uCtrPanelMaximaComponentesWPF.modificaTamaño(-inc);
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Components"))
          uCtrPanelComponentesWPF.modificaTamaño(-inc);
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Clustering"))
        {
          if (tabControlClusteringMaps.SelectedTab.Text.ToString().Equals("Clustering"))
            uCtrlPanelMapasWPF_Clustering.modificaTamaño(-inc);
          //else
          //  uCtrPanelMapasWPF_ClusteringF.modificaTamaño(-inc);
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("CompGL"))
        {
          //uCtrlPanelMapasGL_Comp.modificaTamaño(-inc);
        }
      }
      catch { }

    }

    private void toolStripComboBoxMultiSOMLevelSelector_Click(object sender, EventArgs e)
    {

    }

    #region Clustering

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private ArrayList bringAllClustering()
    {
      ArrayList result = new ArrayList();
      int maxNumberClusters_PlusOne = sharedData.net.width * sharedData.net.height + 1;
      if (vibliosomClustering)
      {
        for (int i = 1; i < maxNumberClusters_PlusOne; i++)
        {
          int[] res = uCtrlClustering1.ClusteringA(i);
          if (res != null)
            result.Add(res);
        }
      }
      else
      {
        result = uCtrl_AglomeraClustering1.bringAllClusterings();
      }

      return result;
    }

    private void btnSaveClusteredAllClusters_Click(object sender, EventArgs e)
    {

      if (clustering != null)
      {
        ArrayList allClustering = bringAllClustering();
        saveFileDialog1.DefaultExt = ".txt";

        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          ArrayList clusteredMappedLAbels = new ArrayList();

          for (int i = 0; i < sharedData.net.height; i++)
          {
            for (int j = 0; j < sharedData.net.width; j++)
            {
              for (int k = 0; k < sharedData.net.neurons[i][j].voronoiVectors.Count; k++)
              {
                ArrayList mappedLabel = new ArrayList();
                //Add the label
                if (sharedData.net.neurons[i][j].voronoiLabels.Count > 0)
                  mappedLabel.Add(sharedData.net.neurons[i][j].voronoiLabels[k]);
                //Adda the Data
                mappedLabel.AddRange((double[])sharedData.net.neurons[i][j].voronoiVectors[k]);

                //add the clusters
                for (int c = 0; c < allClustering.Count; c++)
                {
                  int[] clusteringl = (int[])allClustering[c];
                  mappedLabel.Add(clusteringl[j + i * sharedData.net.width]);
                }
                clusteredMappedLAbels.Add(mappedLabel);
              }
            }
          }

            (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredMappedLAbels);
        }
        //Regresar la extensión por defecto
        saveFileDialog1.DefaultExt = ".labS";
      }
    }
    private void buttonPlotRadar_Click(object sender, EventArgs e)
    {
      plotRadar();
    }

    private void plotRadar()
    {
      if (selectedCluster != -1)
      {
        ArrayList dataLabel = new ArrayList();
        ArrayList dataValues = new ArrayList();

        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            if (clustering[j + i * sharedData.net.width] == selectedCluster)
            {
              for (int k = 0; k < sharedData.net.neurons[i][j].voronoiVectors.Count; k++)
              {
                dataLabel.Add(sharedData.net.neurons[i][j].voronoiLabels[k]);
                dataValues.Add(sharedData.net.neurons[i][j].voronoiVectors[k]);
              }
            }
          }
        }
        if (dataLabel.Count > 0)
        {
          frmRadarChart radar = new frmRadarChart("Cluster " + selectedCluster);
          radar.addSeries(dataLabel, dataValues, sharedData.net.ComponentNames, coloresRadar(dataLabel.Count));
          radar.Show(this);
        }
      }
    }

    private ArrayList coloresRadar(int numColores)
    {
      ArrayList result = new ArrayList();
      int[,] paleta = uCtrlPanelMapasWPF_Clustering.PaletaColores;
      if (paleta != null)
      {

        for (int i = 0; i < numColores; i++)
        {
          int[] color = new int[3];
          color[0] = paleta[i, 0];
          color[1] = paleta[i, 1];
          color[2] = paleta[i, 2];
          result.Add(color);
        }

      }
      return result;
    }



    private void btnSaveWeightsClustering_Click(object sender, EventArgs e)
    {
      ArrayList allClustering = bringAllClustering();
      if (allClustering != null)
      {
        saveFileDialog1.DefaultExt = ".txt";

        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          ArrayList clusteredWs = new ArrayList();
          for (int i = 0; i < sharedData.net.height; i++)
          {
            for (int j = 0; j < sharedData.net.width; j++)
            {
              ArrayList ws = new ArrayList();
              ws.AddRange(sharedData.net.neurons[i][j].w);
              //add the cluster
              for (int c = 0; c < allClustering.Count; c++)
              {
                int[] clusteringl = (int[])allClustering[c];
                ws.Add(clusteringl[j + i * sharedData.net.width]);
              }
              clusteredWs.Add(ws);
            }

          }
            (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredWs);
        }

        saveFileDialog1.DefaultExt = ".labS";
      }
    }

    int totalClusterings;
    private double[] evaluteClusterings()
    {
      ArrayList allClustering = bringAllClustering(); ;
      totalClusterings = allClustering.Count;
      ArrayList clusterings = null;
      double[] clusteringEval = null;

      clusterings = new ArrayList();
      //Copiar todos los datos al objeto clustering
      for (int c = 0; c < allClustering.Count; c++)
      {
        cc = new ClusterCollection(c + 1, sharedData.net.ne);

        int[] clusteringl = (int[])allClustering[c];

        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            //Cluster al que pertenece este vector de referencia y por lo tanto dodos los datos que estan en su voronoi
            int cluster = clusteringl[j + i * sharedData.net.width];

            //Agregar los datos al clustering
            for (int k = 0; k < sharedData.net.neurons[i][j].voronoiVectors.Count; k++)
            {
              //El cluster i esta en la i-1 posicion de la coleccion
              cc[cluster - 1].Add(((double[])sharedData.net.neurons[i][j].voronoiVectors[k]));
            }
          }
        }
        //El cluster i quedará en la i-1 posicíón de la coleccion
        clusterings.Add(cc);
      }
      //Calcular la evaluacion de cada clustering
      clusteringEval = new double[clusterings.Count];

      if (cbxClusteringEval.SelectedIndex == 0)
      {
        Parallel.For(0, clusteringEval.Length, i =>
        {
          clusteringEval[i] = ((ClusterCollection)clusterings[i]).clusteringEvalAllData(sharedData.net.somParameters.Distance);
        }
     );
      }
      else
      {
        Parallel.For(0, clusteringEval.Length, i =>
        {
          clusteringEval[i] = ((ClusterCollection)clusterings[i]).clusteringEvalBasedOnMean(sharedData.net.somParameters.Distance);
        }
       );
      }
      return clusteringEval;
    }

    private void btnClusteringEval_Click(object sender, EventArgs e)
    {
      ComponentesGraficosWPF.graphs.winSelector winS;
      int numMAxClus = SharedData.SelectedData.X.Length;
      if (cbxClusteringEval.SelectedIndex == 0)
      {
        if (clusteringsEvaluationAll == null)
          clusteringsEvaluationAll = evaluteClusterings();
        winS = new ComponentesGraficosWPF.graphs.winSelector(clusteringsEvaluationAll, numMAxClus);
      }
      else
      {
        if (clusteringsEvaluationAll == null)
          clusteringsEvaluationMean = evaluteClusterings();

        winS = new ComponentesGraficosWPF.graphs.winSelector(clusteringsEvaluationMean, numMAxClus);
      }

      winS.ShowDialog();
      if (winS.lastSelectedPath != null)
      {
        string[] ind = winS.lastSelectedPath.Name.Split('_');
        int index = Int16.Parse(ind[1]) + 1;

        uCtrlClustering1.NoClusters = index;
        clustering = uCtrlClustering1.ClusteringA();
        if (clustering != null)
        {
          showClusterMap(clustering);
        }
      }
    }

    private void uCtrlTextDataImporter1_Changed(object sender, EventArgs e)
    {
      if (uCtrlTextDataImporter1.Data != null)
      {
        //Se han cargado datos
        if (uCtrlTextDataImporter1.Transpose)
        {
          SOM.NET.DataSet tempD = new SOM.NET.DataSet();
          tempD.X = uCtrlTextDataImporter1.Datat;
          tempD.OriginalData = uCtrlTextDataImporter1.Data;
          tempD.X_names = uCtrlTextDataImporter1.RowNamest;
          tempD.ComponentNames = uCtrlTextDataImporter1.ColumnNamest;
          sharedData.Data.Add(tempD);
          sharedData.fileName = uCtrlTextDataImporter1.FileName;
          Name = "OriginalData";
        }
        else
        {
          SOM.NET.DataSet tempD = new SOM.NET.DataSet();
          tempD.X = uCtrlTextDataImporter1.Data;
          tempD.OriginalData = uCtrlTextDataImporter1.Data;
          tempD.X_names = uCtrlTextDataImporter1.RowNames;
          tempD.ComponentNames = uCtrlTextDataImporter1.ColumnNames;
          sharedData.Data.Add(tempD);
          sharedData.fileName = uCtrlTextDataImporter1.FileName;
          Name = "OriginalData";
        }
        this.lbNoLoadedVectors.Text = uCtrlTextDataImporter1.vectors;
        this.lbNoDimension.Text = uCtrlTextDataImporter1.dimension;
        labelStep1.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
        tabControl.SelectedIndex = 0;
      }
    }


    /// <summary>
    /// Metodo para accesar al clustering mientras se guarda o abre un proyecto
    /// </summary>
    public SOMViBlioSOM.AlgoritmosClustering.ClusteringAUX LearnedClustering
    {
      get { return uCtrlClustering1.LearnedClustering; }
      set
      {
        uCtrlClustering1.LearnedClustering = value;
        clustering = uCtrlClustering1.ClusteringA();
        if (clustering != null)
        {
          showClusterMap(clustering);
        }
      }
    }

    private void addDataToClusterControl()
    {
      if (sharedData.net != null)
      {
        string[] wNames = new string[sharedData.net.height * sharedData.net.width];

        double[,][] pesosEntrenados = new double[sharedData.net.height, sharedData.net.width][];
        trainnedWeights = new double[sharedData.net.height * sharedData.net.width][];

        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            wNames[j + i * sharedData.net.width] = "" + i + "_" + j;
            pesosEntrenados[i, j] = sharedData.net.neurons[i][j].w;
            trainnedWeights[j + i * sharedData.net.width] = sharedData.net.neurons[i][j].w;
          }
        }
        uCtrlClustering1.DatosEntrada = pesosEntrenados;
        uCtrlClustering1.Componentes = sharedData.net.ComponentNames;
        uCtrlClustering1.Labels = sharedData.SelectedData.X_names;
        uCtrlClustering1.seleccDistancia(sharedData.net.somParameters.Distance.NombreDistancia);

        //Aglomera
        if (uCtrl_AglomeraClustering1.useEuclidean)
          Clustering.InterfaceAglomera.DataPoint.Distancia = SOMViBlioSOM.DistanciaMD.Euclidiana.Instancia;
        else
          Clustering.InterfaceAglomera.DataPoint.Distancia = sharedData.net.somParameters.Distance;
        uCtrl_AglomeraClustering1.setData(wNames, trainnedWeights, sharedData.net.width);
      }
    }

    private ArrayList findEmptyClusters()
    {
      ArrayList result = new ArrayList();
      if (clustering != null)
      {
        //Poner en cero los cluster
        int[] clusters = new int[uCtrlClustering1.NoClusters];
        for (int i = 0; i < clusters.Length; i++)
        {
          clusters[i] = 0;
        }
        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            if (sharedData.net.neurons[i][j].voronoiVectors.Count > 0)
            {
              int actClus = clustering[j + i * sharedData.net.width];
              clusters[actClus - 1] = actClus;
            }
          }
        }
        //El cluster que tenga cero, esta vacio
        for (int i = 0; i < clusters.Length; i++)
        {
          if (clusters[i] == 0)
          {
            result.Add(i + 1);
          }
        }
      }
      if (result.Count == 0)
        return null;
      return result;
    }

    private void showClusterMap(int[] clustering)
    {

      emptyClusters = findEmptyClusters();
      if (mapas != null)
      {
        //Agregar mapa de clustering
        SOM_opacity = opacidadClustering_DistanciasAlCentroide();
        uCtrlPanelMapasWPF_Clustering.dibujaMapaClustering(sharedData.net.height, sharedData.net.width, clustering, emptyClusters, sharedData.net, checkBoxEmptyClustersBlack.Checked, SOM_opacity);

      }
      else
      {
        mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
        //Agregar mapa de lustering
        SOM_opacity = opacidadClustering_DistanciasAlCentroide();
        //frmPupUpClustering.Mapa.dibujaMapaClustering(sharedData.net.height, sharedData.net.width, clustering, emptyClusters, sharedData.net, checkBoxEmptyClustersBlack.Checked, SOM_opacity, null);
        uCtrlPanelMapasWPF_Clustering.dibujaMapaClustering(sharedData.net.height, sharedData.net.width, clustering, emptyClusters, sharedData.net, checkBoxEmptyClustersBlack.Checked, SOM_opacity);

      }
    }

    private void uCtrlClustering1_Changed(object sender, EventArgs e)
    {
      if (uCtrlClustering1.NoClusters != (int)numericUpDownAccordNetClustering.Value)
        numericUpDownAccordNetClustering.Value = uCtrlClustering1.NoClusters;

      if (uCtrl_AglomeraClustering1 != null)
        uCtrl_AglomeraClustering1.NoClusters = uCtrlClustering1.NoClusters;

      clustering = uCtrlClustering1.ClusteringA();
      vibliosomClustering = true;
      makeClusterCollection();
      calculateClusterOrder();
      drawClustering();
      fillDataGridClusterView(clustering);
    }

    private void fillDataGridClusterView(int[] clustering)
    {
      ArrayList tempClusterNumbers = new ArrayList();
      foreach (int clusterN in clustering)
      {
        if (!tempClusterNumbers.Contains(clusterN))
          tempClusterNumbers.Add(clusterN);
      }
      tempClusterNumbers.Sort();
      clusterNumbers = tempClusterNumbers.ToArray();
      userClusterNumbers = clusterNumbers;
      dataGridViewClusterTable.Rows.Clear();
      foreach (int c in clusterNumbers)
      {
        dataGridViewClusterTable.Rows.Add(c, c);
      }
    }

    private void drawClustering()
    {
      if (clustering != null)
      {
        showClusterMap(clustering);
        if (showClusteringContours)
          showClusteringContour();
        if (tabControlClusteringMaps.SelectedTab.Text.Equals("FClustering"))
        {
          //Clustering difuso y unicolor
          addClustersMaps();
          makeClusterCollection();
        }
      }//Agregar mapa de lustering       
      else
        MessageBox.Show(this, "You probably ingresed an invalid value for number of clusters. Max value is the number of neurons: " + sharedData.net.width * sharedData.net.height, "Number of clusters", MessageBoxButtons.OK, MessageBoxIcon.Information);

    }


    private void uCtrlPanelMapasWPF_Clustering_selectedNeuronEvent(object sender, ComponentesGraficosWPF.SelectedNeuronEventArgs e)
    {
      if (clustering != null)
      {
        richTextBoxClusterInfo.Clear();
        int cluster = clustering[e.J + e.I * sharedData.net.width];
        selectedCluster = cluster;
        richTextBoxClusterInfo.AppendText("Cluster " + cluster + "\n");
        if (cc != null)
          richTextBoxClusterInfo.AppendText("Cluster mean " + cc[cluster - 1].lastClusterMeanText + "\n");
      }
    }



    //CLUSTERING DIFUZO

    private void comboBoxSelectClusterF_SelectedIndexChanged(object sender, EventArgs e)
    {
      // coloresFClustering();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>

    private void tabControlClusteringMaps_SelectedIndexChanged(object sender, EventArgs e)
    {
      //DIBUJAR EL MAPA 
      addClustersMaps();
    }

    private void radioButtonMemberShip_Click(object sender, EventArgs e)
    {
      addClustersMaps();
      //if (radioButtonMemberShip.Checked)
      //  labelBlueMeaning.Text = "Blue means neuron belong to the cluster with a higher degree";
      //else
      //  labelBlueMeaning.Text = "Blue means less distance to the cluster centroid";
    }

    private void addClustersMaps()
    {
      clustering = uCtrlClustering1.ClusteringA();

      if (clustering != null)
      {
        //uCtrPanelMapasWPF_ClusteringF.ClearMaps();
        //Agregar mapa de lustering
        double[][] opacity = opacidadClustering_DistanciasAlCentroide();
        //uCtrPanelMapasWPF_ClusteringF.dibujaMapaClustering(sharedData.net.height, sharedData.net.width, clustering, emptyClusters, sharedData.net, checkBoxEmptyClustersBlack.Checked, opacity);

        //Agregar mapas de clustering indivicuales
        //if (radioButtonDistanceToClusterMean.Checked)
        //  MapasClustering_DistanciasAlCentroide();
        //else
          mapasClustering_MemberShipFunction();

      }
    }

    private void mapasClustering_MemberShipFunction()
    {
      double memberShipParam = 2;
      try
      {
        //memberShipParam = double.Parse(textBoxMemberShipM.Text);
      }
      catch (Exception eds)
      { Console.Write(eds.Message); }

      ClusterCollection cc = makeClusterCollection();

      int noClusters = uCtrlClustering1.NoClusters;

      for (int c = 0; c < noClusters; c++)
      {
        double[] centroide = cc[c].ClusterMean;
        double maxMemberShip = double.MinValue;
        double minMemberShip = double.MaxValue;

        double[][] colors = new double[sharedData.net.height][];

        DistanciaMD distanciaClustering = uCtrlClustering1.devuelveDistancia();
        for (int i = 0; i < sharedData.net.height; i++)
        {
          colors[i] = new double[sharedData.net.width];
          for (int j = 0; j < sharedData.net.width; j++)
          {
            double suma = 0;
            double XminusC = distanciaClustering.Calcula(sharedData.net.neurons[i][j].w, centroide);

            for (int k = 0; k < noClusters; k++)//Calcular la suma de las distancias del peso a los centroides de los clusters
            {
              if (k != c)
              {
                double XminusK = distanciaClustering.Calcula(sharedData.net.neurons[i][j].w, cc[k].ClusterMean);
                suma += Math.Pow(XminusC / XminusK, 2 / (memberShipParam - 1));
              }
              else
              {
                double XminusK = XminusC;
                suma += Math.Pow(XminusC / XminusK, 2 / (memberShipParam - 1));
              }
            }
            suma = 1 / suma;
            if (suma > maxMemberShip)
              maxMemberShip = suma;
            if (suma < minMemberShip)
              minMemberShip = suma;
            colors[i][j] = suma;
          }
        }

        double[][] valoresR = new double[sharedData.net.height][];
        double[][] valoresG = new double[sharedData.net.height][];
        double[][] valoresB = new double[sharedData.net.height][];

        double dif = maxMemberShip - minMemberShip;
        for (int i = 0; i < sharedData.net.height; i++)
        {
          valoresR[i] = new double[sharedData.net.width];
          valoresG[i] = new double[sharedData.net.width];
          valoresB[i] = new double[sharedData.net.width];

          for (int j = 0; j < sharedData.net.width; j++)
          {
            //queremos azul para valores altos de membresia y blanco para valores bajos
            valoresR[i][j] = 1 - (colors[i][j] - minMemberShip) / dif;
            valoresG[i][j] = 1 - (colors[i][j] - minMemberShip) / dif;
            valoresB[i][j] = 1;
          }
        }

        //uCtrPanelMapasWPF_ClusteringF.agregaMapa("Cluster " + c, valoresR, valoresG, valoresB, sharedData.net);
      }

    }


    private void MapasClustering_DistanciasAlCentroide()
    {

      makeClusterCollection();

      int noClusters = uCtrlClustering1.NoClusters;
      for (int c = 0; c < noClusters; c++)
      {
        double[] centroide = cc[c].ClusterMean;
        double maxDis = double.MinValue;
        double minDis = double.MaxValue;

        double[][] colors = new double[sharedData.net.height][];

        DistanciaMD distanciaClustering = uCtrlClustering1.devuelveDistancia();
        for (int i = 0; i < sharedData.net.height; i++)
        {
          colors[i] = new double[sharedData.net.width];
          for (int j = 0; j < sharedData.net.width; j++)
          {
            double temp = distanciaClustering.Calcula(sharedData.net.neurons[i][j].w, centroide);
            if (temp > maxDis)
              maxDis = temp;
            if (temp < minDis)
              minDis = temp;
            colors[i][j] = temp;
          }
        }

        double[][] valoresR = new double[sharedData.net.height][];
        double[][] valoresG = new double[sharedData.net.height][];
        double[][] valoresB = new double[sharedData.net.height][];

        double dif = maxDis - minDis;
        for (int i = 0; i < sharedData.net.height; i++)
        {
          valoresR[i] = new double[sharedData.net.width];
          valoresG[i] = new double[sharedData.net.width];
          valoresB[i] = new double[sharedData.net.width];

          for (int j = 0; j < sharedData.net.width; j++)
          {
            //Queremos azul para distancias pequeñas y blanco para distancias grandes
            valoresR[i][j] = (colors[i][j] - minDis) / dif;
            valoresG[i][j] = (colors[i][j] - minDis) / dif;
            valoresB[i][j] = 1;
          }
        }

        //uCtrPanelMapasWPF_ClusteringF.agregaMapa("Cluster " + c, valoresR, valoresG, valoresB, sharedData.net);
      }

    }
    private ClusterCollection makeClusterCollection()
    {
      cc = new ClusterCollection(uCtrlClustering1.NoClusters, sharedData.net.ne);



      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          //Cluster al que pertenece este vector de referencia
          int cluster = clustering[j + i * sharedData.net.width];
          cc[cluster - 1].Add(((double[])sharedData.net.neurons[i][j].w));
        }
      }
      return cc;
    }

    private double[][] opacidadClustering_DistanciasAlCentroide()
    {
      makeClusterCollection();

      double maxDis = double.MinValue;
      double minDis = double.MaxValue;

      double[][] opacity = new double[sharedData.net.height][];

      DistanciaMD distanciaClustering = sharedData.net.somParameters.Distance;
      for (int i = 0; i < sharedData.net.height; i++)
      {
        opacity[i] = new double[sharedData.net.width];
        for (int j = 0; j < sharedData.net.width; j++)
        {
          double[] centroide = cc[clustering[j + i * sharedData.net.width] - 1].ClusterMean;
          double temp = distanciaClustering.Calcula(sharedData.net.neurons[i][j].w, centroide);

          if (temp > maxDis)
            maxDis = temp;
          if (temp < minDis)
            minDis = temp;
          opacity[i][j] = temp;
        }
      }

      double dif = maxDis - minDis;
      //minDis = minDis - 0.1 * (dif / minDis);//Mover la distancia minima 
      //dif = maxDis - minDis;

      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          opacity[i][j] = (maxDis - opacity[i][j]) / dif;
        }
      }

      return opacity;
    }

    #endregion


    #region Tab for showing the net data

    private void addNetData()
    {
      //if (mapas != null)
      //  uCtrPanelMapasWPF_DataSelector.agregaUMatrix(sharedData.net, sharedData.net.somParameters.Distance, sharedData.SelectedData.X, mapas);
      //else
      //{
      //  mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
      //  uCtrPanelMapasWPF_DataSelector.agregaUMatrix(sharedData.net, sharedData.net.somParameters.Distance, sharedData.SelectedData.X, mapas);
      //}
      showDataFromThisSelectedNeuron(0, 0);
    }

    private void showDataFromThisSelectedNeuron(int i, int j)
    {
      //dataGridViewW.Rows.Clear();
      double[] pesos = sharedData.net.neurons[i][j].w;
      //dataGridViewW.Columns[0].Name = "Neuron: " + i + ", " + j;
      for (int k = 0; k < pesos.Length; k++)
      {
        //dataGridViewW.Rows.Add(pesos[k]);
      }

      //Show Voronoi
      if (sharedData.net.neurons[i][j].w.Length < 1000)
        addLabelsAndFeatures(i, j);


      int[] clustering = uCtrlClustering1.ClusteringA();
      if (clustering != null)
      {
        int cluster = clustering[j + i * sharedData.net.width];
        //if (cc != null)
        //  lbNeuron_Info.Text = "Nueron i = " + i + " j = " + j + "\n" + "Cluster " + cluster + "\n" + "Cluster mean " + cc[cluster - 1].lastClusterMeanText;
        //else
        //  lbNeuron_Info.Text = "Nueron i = " + i + " j = " + j + "\n" + "Cluster " + cluster;
      }
      //else
      //  lbNeuron_Info.Text = "Nueron i = " + i + " j = " + j;
    }

    private void addLabelsAndFeatures(int i, int j)
    {
      if (sharedData.net.neurons[i][j].voronoiLabels != null && sharedData.net.neurons[i][j].voronoiLabels.Count > 0)
      {
        //Labels      
        ArrayList labels = new ArrayList();
        labels.AddRange(sharedData.net.neurons[i][j].voronoiLabels);
        //dataGridViewAsociatedFeatures.Rows.Clear();
        int nomComp;
        if (sharedData.net.ComponentNames != null)
        {
          nomComp = sharedData.net.ComponentNames.Length;
          //First add the columns if neccesary
          /* if (dataGridViewAsociatedFeatures.Columns.Count == 0)
          {
            //column of features name
            dataGridViewAsociatedFeatures.Columns.Add("DataGridColumnLabelName", "Label");
            for (int k = 0; k < nomComp; k++)
            {
              dataGridViewAsociatedFeatures.Columns.Add("DataGridColumn" + sharedData.net.ComponentNames[k], sharedData.net.ComponentNames[k]);
            }
          } * */
        }
        else
        {
          nomComp = sharedData.net.ne;
          //First add the columns if neccesary
          /* if (dataGridViewAsociatedFeatures.Columns.Count == 0)
          {
            //column of features name
            dataGridViewAsociatedFeatures.Columns.Add("DataGridColumnLabelName", "Label");
            for (int k = 0; k < nomComp; k++)
            {
              dataGridViewAsociatedFeatures.Columns.Add("DataGridColumn" + k, "Component_" + k);
            }
          } * */
        }

        //Add voronois
        List<double[]> aso = sharedData.net.neurons[i][j].voronoiVectors;
        if (aso.Count > 0)
        {
          /* dataGridViewAsociatedFeatures.Rows.Add(aso.Count);
          for (int k = 0; k < aso.Count; k++)
          {
            dataGridViewAsociatedFeatures.Rows[k].Cells[0].Value = labels[k];
            for (int m = 0; m < nomComp; m++)
            {
              dataGridViewAsociatedFeatures.Rows[k].Cells[m + 1].Value = ((double[])aso[k])[m];
            }
          } * */
        }
      }
      /* else if (dataGridViewAsociatedFeatures.Rows != null)
      {
        dataGridViewAsociatedFeatures.Rows.Clear();
      } * */


    }

    private void uCtrPanelMapasWPF_DataSelector_selectedNeuronEvent(object sender, ComponentesGraficosWPF.SelectedNeuronEventArgs e)
    {
      showDataFromThisSelectedNeuron(e.I, e.J);
    }

    private void btnUpdateSelecMap_Click(object sender, EventArgs e)
    {
      mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
      //uCtrPanelMapasWPF_DataSelector.agregaUMatrix(sharedData.net, sharedData.net.somParameters.Distance, sharedData.SelectedData.X, mapas);
    }

    private void btnSaveW_Click(object sender, EventArgs e)
    {
      saveFileDialog1.DefaultExt = ".txt";
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        double[][] refVector = new double[sharedData.net.height * sharedData.net.width][];
        int k = 0;
        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            refVector[k] = sharedData.net.neurons[i][j].w;
            k++;
          }
        }
          (new Util.ReadSavePoints()).savePoints(saveFileDialog1.FileName, refVector);
      }
      saveFileDialog1.DefaultExt = ".labS";
    }

    private void button2_Click(object sender, EventArgs e)
    {
      saveFileDialog1.DefaultExt = ".txt";
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        double[][] locVec = new double[sharedData.net.height * sharedData.net.width][];
        int k = 0;
        for (int i = 0; i < sharedData.net.height; i++)
        {
          for (int j = 0; j < sharedData.net.width; j++)
          {
            locVec[k] = sharedData.net.neurons[i][j].graphicalPos.toDoubleArray();
            k++;
          }
        }
          (new Util.ReadSavePoints()).savePoints(saveFileDialog1.FileName, locVec);
      }
    }

    #endregion

    private void gHRBMToolStripMenuItem_Click(object sender, EventArgs e)
    {
      uncheckNotSelectedAlgorithms(sender);
      setIter();
    }

    private void comboBoxGHRBatchMap_SelectedIndexChanged(object sender, EventArgs e)
    {
      //if (layersOfGHRBatchMap != null)
      //{
      //    net = (SOM.NET.GHRBatchMap.GHRBatchMap)layersOfGHRBatchMap[comboBoxGHRBatchMap.SelectedIndex];           
      //}
    }

    private void rbutton_All_CheckedChanged(object sender, EventArgs e)
    {
      if (rbutton_All.Checked)
        uCtrPanelComponentesWPF.drawComponents(sharedData.net, SOM_opacity);
    }

    private void rButton_Some_CheckedChanged(object sender, EventArgs e)
    {
      if (rButton_Some.Checked)
        uCtrPanelComponentesWPF.drawComponents(sharedData.net, (int)numericUpDownFrom.Value, (int)numericUpDownTo.Value, SOM_opacity);
    }

    private void numericUpDownFrom_ValueChanged(object sender, EventArgs e)
    {

    }

    private void btnSaveAllComponetsWithOutDrawing_Click(object sender, EventArgs e)
    {
      uCtrPanelComponentesWPF.saveAllWithShowing(sharedData.net);
      agregaComponentesDPF();
    }

    private void saveClusteredDataWithClustersNumbers(string fileName)
    {
      ArrayList clusteredMappedLAbels = new ArrayList();
      //Agregar los nombres de las componentes

      ArrayList mappedLabel = new ArrayList();
      mappedLabel.Add("Name");
      mappedLabel.AddRange(sharedData.net.ComponentNames);
      mappedLabel.Add("Cluster");

      clusteredMappedLAbels.Add(mappedLabel);

      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          for (int k = 0; k < sharedData.net.neurons[i][j].newMapedLabels.Count; k++)
          {
            mappedLabel = new ArrayList();
            //Add the label
            mappedLabel.Add(sharedData.net.neurons[i][j].newMapedLabels[k]);
            //Adda the Data
            mappedLabel.AddRange((double[])sharedData.net.neurons[i][j].vectorOfNewMappedLabels[k]);
            //add the cluster
            mappedLabel.Add(clustering[j + i * sharedData.net.width]);
            clusteredMappedLAbels.Add(mappedLabel);
          }
        }
      }
      (new Util.ReadFile()).saveData(fileName, clusteredMappedLAbels);
    }

    private void btnSaveClustering_Click(object sender, EventArgs e)
    {

      if (clustering != null)
      {
        saveFileDialog1.DefaultExt = ".txt";

        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          saveClusteredDataWithClustersNumbers(saveFileDialog1.FileName);
        }

        // Cambiar para el siguiente uso del componente
        saveFileDialog1.DefaultExt = ".labS";
      }
    }

    private void button3_Click(object sender, EventArgs e)
    {

      if (clustering != null)
      {
        saveFileDialog1.DefaultExt = ".txt";

        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          ArrayList clusteredWs = new ArrayList();
          for (int i = 0; i < sharedData.net.height; i++)
          {
            for (int j = 0; j < sharedData.net.width; j++)
            {
              ArrayList ws = new ArrayList();
              ws.AddRange(sharedData.net.neurons[i][j].w);
              //add the cluster
              ws.Add(clustering[j + i * sharedData.net.width]);
              clusteredWs.Add(ws);
            }

          }
            (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredWs);
        }

        saveFileDialog1.DefaultExt = ".labS";
      }
    }

    private void button4_Click(object sender, EventArgs e)
    {
      if (clustering != null)
      {
        saveFileDialog1.DefaultExt = ".txt";

        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          ArrayList clusteredMappedLAbels = getclusteredMappedLAbels(clustering);
          (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredMappedLAbels);
        }
        saveFileDialog1.DefaultExt = ".labS";
      }
    }

    private ArrayList getclusteredMappedLAbels(int[] clustering)
    {
      ArrayList clusteredMappedLAbels = new ArrayList();
      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          for (int k = 0; k < sharedData.net.neurons[i][j].voronoiVectors.Count; k++)
          {
            ArrayList mappedLabel = new ArrayList();
            //Add the label
            if (sharedData.net.neurons[i][j].voronoiLabels.Count > 0)
              mappedLabel.Add(sharedData.net.neurons[i][j].voronoiLabels[k]);
            //Adda the Data
            mappedLabel.AddRange((double[])sharedData.net.neurons[i][j].voronoiVectors[k]);
            //add the cluster
            mappedLabel.Add(clustering[j + i * sharedData.net.width]);
            clusteredMappedLAbels.Add(mappedLabel);
          }
        }
      }
      return clusteredMappedLAbels;
    }

    private void btnDrawSome_Click(object sender, EventArgs e)
    {
      if (rButton_Some.Checked)
        uCtrPanelComponentesWPF.drawComponents(sharedData.net, (int)numericUpDownFrom.Value, (int)numericUpDownTo.Value, SOM_opacity);
    }

    private void parallelForToolStripMenuItem_Click(object sender, EventArgs e)
    {
      sharedData.ParallelFor = parallelForToolStripMenuItem.Checked;
    }

    private void toolStripButton1_Click_1(object sender, EventArgs e)
    {
      //Thread oThread = new Thread(new ThreadStart(this.trainWithRabbitMQ));
      //oThread.Start();
    }

    private void trainWithRabbitMQ()
    {
      //var factory = new ConnectionFactory() { HostName = "192.168.72.183" };
      //using (var connection = factory.CreateConnection())
      //{
      //  using (var channel = connection.CreateModel())
      //  {
      //    var consumer = new RDotNet(channel);
      //    channel.BasicConsume("IFM_QUEUE", true, consumer);

      //    int counter = 0;
      //    while (true)
      //    {
      //      var ea = (BasicDeliverEventArgs)consumer.Queue.Dequeue();

      //      var body = ea.Body;
      //      var message = Encoding.UTF8.GetString(body);
      //      Console.WriteLine(" [x] Received {0}", message);
      //      //lbReceivedFromRabbitMQ.Text = message + "  " + counter;
      //      counter++;
      //    }
      //  }
      //}
    }


    private void reDrawWhileTrainingToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void uCtrlTextDataImporter1_Load(object sender, EventArgs e)
    {

    }


    #region Normalización
    /// <summary>
    /// Mínimo de cada componente
    /// </summary>
    private double[] minComp;
    /// <summary>
    /// Máximo de cada componente
    /// </summary>
    private double[] maxComp;
    private double[] sumComp;
    private double[] difMaxMin;

    public void divByMaxNormalization_Z3(string normalizerName)
    {
      double[][] normalizedTemp = SOM.util.DivByMaxScaler.Instance.Scale(sharedData.SelectedData.X);

      /////   GUARDAR LOS VALORES MÁXIMOS CON LOS QUE SE ESCALÓ
      //if (DialogResult.OK.Equals(saveFileDialog1.ShowDialog()))
      //{
      //  (new LabSOM2D.Util.ReadFile()).savePointsNoLabels(saveFileDialog1.FileName, SOM.util.DivByMaxScaler.Instance.maxComp);
      //}

      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);

      //toolStripComboBoxAvailableData.SelectedText = normalizerName;

      SOM.NET.SharedData.Instance.selectedScaler = SOM.util.DivByMaxScaler.Instance;

      sharedData.SelectedData.X = normalizedTemp;

    }

    public void divByMaxNormalization_Z3_readMaxs(string normalizerName)
    {
      if (DialogResult.OK.Equals(openFile.ShowDialog(this)))
      {
        double[] maxComp = (new LabSOM2D.Util.ReadFile()).readMaxs(openFile.FileName);
        double[][] normalizedTemp = SOM.util.DivByMaxScaler.Instance.Scale(sharedData.SelectedData.X, maxComp);

        sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
        sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);


        //toolStripComboBoxAvailableData.SelectedText = normalizerName;

        SOM.NET.SharedData.Instance.selectedScaler = SOM.util.DivByMaxScaler.Instance;

        sharedData.SelectedData.X = normalizedTemp;
      }


    }

    public void ArmonicMeanDivBySumRows_DivBySumCols()
    {
      double[][] normalizedTemp = cloneOneByOne(sharedData.SelectedData.X);
      sumComponents();
      sumOfRows();
      //Escalar en ;paralelo las componentes. 
      for (int j = 0; j < sharedData.SelectedData.ComponentNames.Length; j++)
      {
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
          {
            double invDivBySumRows = 1 / (sharedData.SelectedData.X[i][j] / sumRows[i]);
            double invDivBySumCols = 1 / (sharedData.SelectedData.X[i][j] / sumComp[j]);
            normalizedTemp[i][j] = 2.0 / (invDivBySumRows + invDivBySumCols);
          }
          else
          {
            normalizedTemp[i][j] = 0;
          }
        }
      }
      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      //sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);

      sharedData.SelectedData.X = normalizedTemp;
    }


    public void divBySumComponentsNormalization_Z6(string normalizerName)
    {
      double[][] normalizedTemp = cloneOneByOne(sharedData.SelectedData.X);
      sumComponents();
      //Escalar en paralelo las componentes. 
      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          normalizedTemp[i][j] = sharedData.SelectedData.X[i][j] / sumComp[j];
        }
      });
      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);

      sharedData.SelectedData.X = normalizedTemp;
    }

    public void divByDifMinMaxNormalization_Z4(string normalizerName)
    {
      double[][] normalizedTemp = SOM.util.DivByDifMinMax.Instance.Scale(sharedData.SelectedData.X);

      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);


      //toolStripComboBoxAvailableData.SelectedText = normalizerName;

      SOM.NET.SharedData.Instance.selectedScaler = SOM.util.DivByDifMinMax.Instance;

      sharedData.SelectedData.X = normalizedTemp;

    }

    public void minMaxNormalization(string normalizerName)
    {
      double[][] normalizedTemp = SOM.util.MinMaxScaler.Instance.Scale(sharedData.SelectedData.X);
      if (DialogResult.OK.Equals(saveFileDialog1.ShowDialog()))
      {
        (new LabSOM2D.Util.ReadFile()).savePointsNoLabels(saveFileDialog1.FileName, SOM.util.MinMaxScaler.Instance.getMinAndMaxValues());
      }
      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);


      //toolStripComboBoxAvailableData.SelectedText = normalizerName;

      SOM.NET.SharedData.Instance.selectedScaler = SOM.util.MinMaxScaler.Instance;

      sharedData.SelectedData.X = normalizedTemp;

    }

    private void findMinMax()
    {
      minComp = new double[sharedData.SelectedData.ComponentNames.Length];
      maxComp = new double[sharedData.SelectedData.ComponentNames.Length];
      difMaxMin = new double[sharedData.SelectedData.ComponentNames.Length];

      for (int j = 0; j < sharedData.SelectedData.ComponentNames.Length; j++)
      {
        minComp[j] = double.MaxValue;
        maxComp[j] = double.MinValue;
      }
      //Buscar en paralelo el mínimo y el máximo de cada componente
      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          if (sharedData.SelectedData.X[i][j] < minComp[j])
            minComp[j] = sharedData.SelectedData.X[i][j];
          if (sharedData.SelectedData.X[i][j] > maxComp[j])
            maxComp[j] = sharedData.SelectedData.X[i][j];
        }

      });

    }



    private void sumComponents()
    {
      sumComp = new double[sharedData.SelectedData.ComponentNames.Length];
      for (int j = 0; j < sharedData.SelectedData.ComponentNames.Length; j++)
      {
        sumComp[j] = 0;
      }
      //Buscar en paralelo el mínimo y el máximo de cada componente
      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          sumComp[j] += sharedData.SelectedData.X[i][j];
        }
      });
    }

    public void minMaxNormalizationUnoDiez(string normalizerName)
    {
      double[][] normalizedTemp = cloneOneByOne(sharedData.SelectedData.X);

      minComp = new double[sharedData.SelectedData.ComponentNames.Length];
      maxComp = new double[sharedData.SelectedData.ComponentNames.Length];
      difMaxMin = new double[sharedData.SelectedData.ComponentNames.Length];

      for (int j = 0; j < sharedData.SelectedData.ComponentNames.Length; j++)
      {
        minComp[j] = double.MaxValue;
        maxComp[j] = double.MinValue;
      }
      //Buscar en paralelo el mínimo y el máximo de cada componente
      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {

        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          if (sharedData.SelectedData.X[i][j] < minComp[j])
            minComp[j] = sharedData.SelectedData.X[i][j];
          if (sharedData.SelectedData.X[i][j] > maxComp[j])
            maxComp[j] = sharedData.SelectedData.X[i][j];
        }

      });

      //Escalar en paralelo las componentes. 
      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {
        if (minComp[j] != maxComp[j])
        {
          difMaxMin[j] = maxComp[j] - minComp[j];
          for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
          {
            normalizedTemp[i][j] = (sharedData.SelectedData.X[i][j] - minComp[j]) / (difMaxMin[j]);
            sharedData.SelectedData.X[i][j] = normalizedTemp[i][j] * 9 + 1;
          }
        }
      });
      int h = maxComp.Length;
      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);


      sharedData.SelectedData.X = normalizedTemp;
    }

    /// <summary>
    /// Natural Logarithm of every data
    /// </summary>
    /// <param name="normalizerName">Normalizer Name</param>
    public void naturalLogarithmScaling(string normalizerName)
    {
      double[][] normalizedTemp = cloneOneByOne(sharedData.SelectedData.X);

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] == 0)
          {
            //MessageBox.Show("Cero value", "The row: " + i + " has a cero value at " + j + ". Please remove all data with cero values", MessageBoxButtons.OK);
            //sharedData.SelectedData.X[i][j] = 0;
          }
          else
          {
            normalizedTemp[i][j] = Math.Log(sharedData.SelectedData.X[i][j]);
          }
        }
      }
      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);

      sharedData.SelectedData.X = normalizedTemp;
    }

    /// <summary>
    /// Se divide cada celda por la suma del renglon. El otro caso es div by Sum
    /// </summary>
    public void ShareNormalization()
    {

      sumOfRows();

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
            sharedData.SelectedData.X[i][j] = sharedData.SelectedData.X[i][j] / sumRows[i];
        }
      }
    }

    double[] sumRows;

    private void sumOfRows()
    {
      sumRows = new double[sharedData.SelectedData.X.Length];
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          //Suma todo el renglon en el for interno
          sumRows[i] += sharedData.SelectedData.X[i][j];
        }
      }
    }

    /// <summary>
    /// Se divide cada celda por el maximo del renglon
    /// </summary>
    public void DivByMAxRowNormalization()
    {
      double[] maxRows = new double[sharedData.SelectedData.X.Length];


      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] > maxRows[i])
            maxRows[i] = sharedData.SelectedData.X[i][j];
        }
      }

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (maxRows[i] != 0)
            sharedData.SelectedData.X[i][j] = sharedData.SelectedData.X[i][j] / maxRows[i];
          else
            sharedData.SelectedData.X[i][j] = sharedData.SelectedData.X[i][j];
        }
      }
    }

    /// <summary>
    /// Uses competitive revelead advantage or activity index
    /// </summary>
    public void RCANormalization()
    {
      double[] sumRows = new double[sharedData.SelectedData.X.Length];
      double[] sumCols = new double[sharedData.SelectedData.X[0].Length];

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          //Suma todo el renglon en el for interno
          sumRows[i] += sharedData.SelectedData.X[i][j];

          sumCols[j] += sharedData.SelectedData.X[i][j];
        }
      }
      double Total = 0;
      //Obtener el total
      for (int i = 0; i < sumCols.Length; i++)
      {
        Total += sumCols[i];
      }
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
            sharedData.SelectedData.X[i][j] = (sharedData.SelectedData.X[i][j] / sumRows[i]) / (sumCols[j] / Total);
        }
      }

    }

    public void ACRNormalization()
    {
      double[] sumRows = new double[sharedData.SelectedData.X.Length];
      double[] sumCols = new double[sharedData.SelectedData.X[0].Length];

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          //Suma todo el renglon en el for interno          
          sumRows[i] += sharedData.SelectedData.X[i][j];
          sumCols[j] += sharedData.SelectedData.X[i][j];
        }
      }
      double Total = 0;
      //Obtener el total
      for (int i = 0; i < sumCols.Length; i++)
      {
        Total += sumCols[i];
      }

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
            sharedData.SelectedData.X[i][j] = (sharedData.SelectedData.X[i][j] / sumCols[j]) / (sumRows[i] / Total);
        }
      }

    }

    public void divBySumRowNormalized()
    {
      double[] sumRows = new double[sharedData.SelectedData.X.Length];
      double[] sumCols = new double[sharedData.SelectedData.X[0].Length];

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          //Suma todo el renglon en el for interno
          sumRows[i] += sharedData.SelectedData.X[i][j];

          sumCols[j] += sharedData.SelectedData.X[i][j];
        }
      }
      double Total = 0;
      //Obtener el total
      for (int i = 0; i < sumCols.Length; i++)
      {
        Total += sumCols[i];
      }

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
            sharedData.SelectedData.X[i][j] = (sharedData.SelectedData.X[i][j] / sumRows[i]) / (sumRows[i] / Total);
        }
      }

    }

    public void RSI_Like(double valor)
    {
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
            // RSI = (AI-1)/AI+1

            sharedData.SelectedData.X[i][j] = 1 + (sharedData.SelectedData.X[i][j] - valor) / (sharedData.SelectedData.X[i][j] + valor);
        }
      }

    }

    public void divBySumColNormalized()
    {
      double[] sumRows = new double[sharedData.SelectedData.X.Length];
      double[] sumCols = new double[sharedData.SelectedData.X[0].Length];

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          //Suma todo el renglon en el for interno
          sumRows[i] += sharedData.SelectedData.X[i][j];

          sumCols[j] += sharedData.SelectedData.X[i][j];
        }
      }
      double Total = 0;
      //Obtener el total
      for (int i = 0; i < sumCols.Length; i++)
      {
        Total += sumCols[i];
      }

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
            sharedData.SelectedData.X[i][j] = (sharedData.SelectedData.X[i][j] / sumCols[j]) / (sumCols[j] / Total);
        }
      }

    }

    /// <summary>
    /// Calculates Relative specialziation as (AI-1)/(AI+1) AI=Activity index
    /// </summary>
    public void RSINormalization()
    {
      double[] sumRows = new double[sharedData.SelectedData.X.Length];
      double[] sumCols = new double[sharedData.SelectedData.X[0].Length];

      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          //Suma todo el renglon en el for interno
          sumRows[i] += sharedData.SelectedData.X[i][j];

          sumCols[j] += sharedData.SelectedData.X[i][j];
        }
      }
      double Total = 0;
      //Obtener el total
      for (int i = 0; i < sumCols.Length; i++)
      {
        Total += sumCols[i];
      }
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (sharedData.SelectedData.X[i][j] != 0)
          {
            //AI - activity index
            sharedData.SelectedData.X[i][j] = (sharedData.SelectedData.X[i][j] / sumRows[i]) / (sumCols[j] / Total);
            // RSI = (AI-1)/AI+1
            double AI = sharedData.SelectedData.X[i][j];
            sharedData.SelectedData.X[i][j] = (AI - 1) / (AI + 1);
          }
        }
      }

    }

    #region Coocurrence Normalization

    public void cosineNormalizationOnCoocurrenceData()
    {
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = i; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (i == j)
            sharedData.SelectedData.X[i][i] = 1;
          else
          {
            double temp = sharedData.SelectedData.X[i][j] / Math.Sqrt(sharedData.SelectedData.X[i][i] * sharedData.SelectedData.X[j][j]);
            sharedData.SelectedData.X[i][j] = temp;
            sharedData.SelectedData.X[j][i] = temp;
          }
        }
      }
    }

    public void associationStrengthNormalizationOnCoocurrenceData()
    {
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = i; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (i == j)
            sharedData.SelectedData.X[i][i] = 1;
          else
          {
            double temp = sharedData.SelectedData.X[i][j] / (sharedData.SelectedData.X[i][i] * sharedData.SelectedData.X[j][j]);
            sharedData.SelectedData.X[i][j] = temp;
            sharedData.SelectedData.X[j][i] = temp;
          }
        }
      }
    }
    /// <summary>
    /// Normalización Jaccard para matrices de coocurrencia
    /// </summary>
    public void jaccardIndexNormalizationOnCoocurrenceData()
    {
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = i; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (i == j)
            sharedData.SelectedData.X[i][i] = 1;
          else
          {
            double temp = sharedData.SelectedData.X[i][j] / (sharedData.SelectedData.X[i][i] + sharedData.SelectedData.X[j][j] - sharedData.SelectedData.X[i][j]);
            sharedData.SelectedData.X[i][j] = temp;
            sharedData.SelectedData.X[j][i] = temp;
          }
        }
      }
    }

    public void inclusionIndexNormalizationOnCoocurrenceData()
    {
      for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
      {
        for (int j = i; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (i == j)
            sharedData.SelectedData.X[i][i] = 1;
          else
          {
            double temp = sharedData.SelectedData.X[i][j] / min(sharedData.SelectedData.X[i][i], sharedData.SelectedData.X[j][j]);
            sharedData.SelectedData.X[i][j] = temp;
            sharedData.SelectedData.X[j][i] = temp;
          }
        }
      }
    }

    #endregion

    #region Temporal Data normalization

    public void Temporal_div_by_Max(string normalizerName)
    {

      double[] maxs = getMaxsTemporalData(sharedData.SelectedData.X);

      Parallel.For(0, sharedData.SelectedData.X.Length, i =>
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          if (maxs[i] != 0)
            sharedData.SelectedData.X[i][j] = sharedData.SelectedData.X[i][j] / maxs[i];
          else
            sharedData.SelectedData.X[i][j] = sharedData.SelectedData.X[i][j];
        }
      });

    }

    public void Temporal_Min_Max(string normalizerName)
    {
      double[] maxs = getMaxsTemporalData(sharedData.SelectedData.X);

      Parallel.For(0, sharedData.SelectedData.X.Length, i =>
      {
        for (int j = 0; j < sharedData.SelectedData.X[i].Length; j++)
        {
          sharedData.SelectedData.X[i][j] = (sharedData.SelectedData.X[i][j] - mins[i]) / (maxs[i] - mins[i]);
        }
      });
    }

    double[] mins;
    /// <summary>
    /// Devuelve los maximos de cada renglón
    /// </summary>
    /// <param name="normalizedTemp"></param>
    /// <returns></returns>
    private double[] getMaxsTemporalData(double[][] normalizedTemp)
    {
      double[] mins = new double[normalizedTemp.Length];
      double[] result = new double[normalizedTemp.Length];
      for (int i = 0; i < normalizedTemp.Length; i++)
      {
        result[i] = double.MinValue;
        mins[i] = double.MaxValue;
      }

      Parallel.For(0, normalizedTemp.Length, i =>
      {
        for (int j = 0; j < normalizedTemp[i].Length; j++)
        {
          if (normalizedTemp[i][j] > result[i])
            result[i] = normalizedTemp[i][j];

          if (normalizedTemp[i][j] < result[i])
            mins[i] = normalizedTemp[i][j];
        }
      });

      return result;
    }


    #endregion

    private double min(double a, double b)
    {
      if (a < b)
        return a;
      if (b < a)
        return b;
      Random r = new Random();
      double rand = r.NextDouble();
      if (rand < 0.5)
        return a;
      else
        return b;
    }




    public void estandarization(bool bessel, string normalizerName)
    {
      double[][] normalizedTemp = SOM.util.StandardizeScaler.Instance.Scale(sharedData.SelectedData.X);

      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);


      //toolStripComboBoxAvailableData.SelectedText = normalizerName;

      SOM.NET.SharedData.Instance.selectedScaler = SOM.util.StandardizeScaler.Instance;

      sharedData.SelectedData.X = normalizedTemp;
    }

    public void divBySD_Z2(string normalizerName)
    {
      double[][] normalizedTemp = cloneOneByOne(sharedData.SelectedData.X);

      media = new double[sharedData.SelectedData.ComponentNames.Length];
      desviacionEstandar = new double[sharedData.SelectedData.ComponentNames.Length];

      calculateMediaStandarDe(false);

      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          normalizedTemp
          [i][j] = sharedData.SelectedData.X[i][j] / desviacionEstandar[j];
        }
      });

      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);

    }

    private double[] desviacionEstandar;
    private double[] media;
    private void calculateMediaStandarDe(bool bessel)
    {
      Parallel.For(0, sharedData.SelectedData.ComponentNames.Length, j =>
      {
        media[j] = 0;
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          media[j] += sharedData.SelectedData.X[i][j];
        }
        media[j] /= sharedData.SelectedData.X.Length;

        desviacionEstandar[j] = 0;
        for (int i = 0; i < sharedData.SelectedData.X.Length; i++)
        {
          desviacionEstandar[j] += Math.Pow(sharedData.SelectedData.X[i][j] - media[j], 2);
        }
        if (bessel)
          desviacionEstandar[j] = Math.Sqrt(desviacionEstandar[j] / (sharedData.SelectedData.X.Length - 1));
        else
          desviacionEstandar[j] = Math.Sqrt(desviacionEstandar[j] / sharedData.SelectedData.X.Length);

      });

      double medila = media[0];
    }

    private double[] norms;

    public void normalize(string normalizerName)
    {
      double[][] normalizedTemp = cloneOneByOne(sharedData.SelectedData.X);

      norms = new double[sharedData.SelectedData.X.Length];
      Parallel.For(0, sharedData.SelectedData.X.Length, i =>
      {
        for (int j = 0; j < sharedData.SelectedData.ComponentNames.Length; j++)
        {
          norms[i] += Math.Pow(sharedData.SelectedData.X[i][j], 2);
        }
        norms[i] = Math.Sqrt(norms[i]);
        for (int j = 0; j < sharedData.SelectedData.ComponentNames.Length; j++)
        {
          normalizedTemp[i][j] = sharedData.SelectedData.X[i][j] / norms[i];
        }
      });

      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);


    }

    private double[][] cloneOneByOne(double[][] temp)
    {
      double[][] result = new double[temp.Length][];
      for (int i = 0; i < result.Length; i++)
      {
        result[i] = new double[temp[i].Length];
        for (int j = 0; j < result[i].Length; j++)
        {
          result[i][j] = temp[i][j];
        }
      }
      return result;
    }

    #endregion


    #region Temporal Data

    public void temporalDataPreprocessing()
    {
      if (sharedData.Data.SelectedDataSet != null)
      {
        Forms.FormTemnporalPrep frmTemp = new FormTemnporalPrep(sharedData.Data.SelectedDataSet.X, sharedData.Data.SelectedDataSet.X_names);
        DialogResult dr = frmTemp.ShowDialog();
        if (dr.Equals(DialogResult.OK) && frmTemp.DataSimilarity != null)
        {
          SOM.NET.DataSet tempD = new SOM.NET.DataSet();

          if (frmTemp.UseP)
            tempD.X = frmTemp.DataP;
          else if (frmTemp.similarityDone)
            tempD.X = frmTemp.DataSimilarity;

          tempD.X_names = sharedData.Data.SelectedDataSet.X_names;
          tempD.ComponentNames = tempD.X_names;
          sharedData.Data.Add(tempD);
          //En el procesamiento de los datos temporales se calcula la matriz de seimilaridad de los renglones. Por eso abajo se mandan los nombres de los rengles
          uCtrlTextDataImporter1.previewData(tempD.X, sharedData.SelectedData.ComponentNames);
        }
        else
        {
          sharedData.Data.SelectedDataSet.X = frmTemp.Data;
          uCtrlTextDataImporter1.previewData(sharedData.Data.SelectedDataSet.X, sharedData.SelectedData.ComponentNames);
        }
      }
      else
        MessageBox.Show("Load temporal data first");
    }

    public void temporalInCitesTrendsEctraction()
    {
      Forms.frmMultiTemporalExtraction frmTemp = new frmMultiTemporalExtraction();
      DialogResult dr = frmTemp.ShowDialog();
      if (dr.Equals(DialogResult.OK))
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD.X = frmTemp.Data;
        tempD.X_names = frmTemp.DataLabels;
        tempD.ComponentNames = frmTemp.ComponentNames;
        sharedData.Data.Add(tempD);
        //En el procesamiento de los datos temporales se calcula la matriz de seimilaridad de los renglones. Por eso abajo se mandan los nombres de los rengles
        uCtrlTextDataImporter1.previewData(tempD.X, sharedData.SelectedData.ComponentNames);
      }
    }

    public void previewData()
    {

      if (uCtrlTextDataImporter1 != null && sharedData.SelectedData.X != null)
        uCtrlTextDataImporter1.previewData(sharedData.SelectedData.X, sharedData.SelectedData.ComponentNames);
    }

    #endregion

    private void crtlSOMG_Load(object sender, EventArgs e)
    {
      //
      richTextBox1.LoadFile("Methodology.rtf");
    }

    private void drawErrorChartToolStripMenuItem_Click(object sender, EventArgs e)
    {
      drawErrorChart = drawErrorChartToolStripMenuItem.Checked;
    }

    private void checkBoxEmptyClustersBlack_CheckedChanged(object sender, EventArgs e)
    {
      clustering = uCtrlClustering1.ClusteringA();
      drawClustering();
    }

    private void lbReceivedFromRabbitMQ_Click(object sender, EventArgs e)
    {
      sharedData.net.somParameters.Distance = Ranking.Instancia;
      //Calcular a cada neurona el ranking y establecerlo como indicador
      sharedData.net.indicator = true;
      if (mapas != null)
      {
        mapas.ValoresIndicador = new double[sharedData.net.neurons.Length][];
        for (int i = 0; i < sharedData.net.neurons.Length; i++)
        {
          mapas.ValoresIndicador[i] = new double[sharedData.net.neurons[i].Length];
          for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
          {
            mapas.ValoresIndicador[i][j] = Ranking.Instancia.norm(sharedData.net.neurons[i][j].w);
          }
        }
      }
    }

    private void buttonAccordRun_Click(object sender, EventArgs e)
    {
      if (comboBoxAccordClusteringMethod.SelectedIndex == 0)
        accordKMeans();
      else
        accordBinarySplit();
    }

    private void accordKMeans()
    {
      KMeans kMeans = new KMeans((int)numericUpDownAccordNetClustering.Value);

      // Compute the algorithm, retrieving an integer array
      //  containing the labels for each of the observations
      KMeansClusterCollection clusters = kMeans.Learn(trainnedWeights);

      // As a result, the first two observations should belong to the
      //  same cluster (thus having the same label). The same should
      //  happen to the next four observations and to the last three.
      clustering = clusters.Decide(trainnedWeights);
      for (int i = 0; i < clustering.Length; i++)
        clustering[i] = clustering[i] + 1;
      drawClustering();
    }

    private void accordBinarySplit()
    {
      BinarySplit binarySplit = new BinarySplit((int)numericUpDownAccordNetClustering.Value);
      // Compute the algorithm, retrieving an integer array
      //  containing the labels for each of the observations
      KMeansClusterCollection clusters = binarySplit.Learn(trainnedWeights);

      // As a result, the first two observations should belong to the
      //  same cluster (thus having the same label). The same should
      //  happen to the next four observations and to the last three.
      clustering = clusters.Decide(trainnedWeights);
      for (int i = 0; i < clustering.Length; i++)
        clustering[i] = clustering[i] + 1;
      drawClustering();
    }


    private void numericUpDownAccordNetClustering_ValueChanged(object sender, EventArgs e)
    {
      uCtrlClustering1.NoClusters = (int)numericUpDownAccordNetClustering.Value;
    }

    private void buttonClassification_Click(object sender, EventArgs e)
    {
      int[] clustering = uCtrlClustering1.ClusteringA();
      if (clustering != null)
      {
        ArrayList clusteredMappedLAbels = getclusteredMappedLAbels(clustering);
        clusteredMappedLAbels = mapUserClusterNumbers(clusteredMappedLAbels);
        frmClassificationEvaluation frmC = new frmClassificationEvaluation(clusteredMappedLAbels);
        frmC.Show();
      }
    }

    private ArrayList mapUserClusterNumbers(ArrayList clusteredMappedLAbels)
    {
      ArrayList result = new ArrayList();
      foreach (ArrayList row in clusteredMappedLAbels)
      {
        int c = int.Parse("" + row[row.Count - 1]);
        object o = dataGridViewClusterTable.Rows[c - 1].Cells[1].Value;
        int userC = int.Parse("" + o);
        row[row.Count - 1] = userC;
        result.Add(row);
      }
      return result;
    }

    private void buttonChangeClusterClor_Click(object sender, EventArgs e)
    {
      if (selectedCluster != -1)
      {
        uCtrlPanelMapasWPF_Clustering.selectClusterColor(selectedCluster);
      }
    }

    private void buttonSelectFromDefaulColors_Click(object sender, EventArgs e)
    {
      if (selectedCluster != -1)
      {
        uCtrlPanelMapasWPF_Clustering.selectClusterDefaulColor(selectedCluster);
      }
    }

    /// <summary>
    /// squared matrix of distances
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void toolStripButton2_Click_1(object sender, EventArgs e)
    {
      if (sharedData.SelectedData != null)
      {
        double[][] distancias = new double[sharedData.SelectedData.X.Length][];
        for (int i = 0; i < distancias.Length; i++)
        {
          distancias[i] = new double[sharedData.SelectedData.X.Length];
          for (int j = 0; j < sharedData.SelectedData.X.Length; j++)
          {
            distancias[i][j] = sharedData.net.somParameters.Distance.Calcula(sharedData.SelectedData.X[i], sharedData.SelectedData.X[j]);
          }
        }
        if (DialogResult.OK.Equals(saveFileDialog1.ShowDialog()))
        {
          (new LabSOM2D.Util.ReadSavePoints()).savePoints(saveFileDialog1.FileName, distancias);
        }
      }
    }

    private void toolStripButton3_Click(object sender, EventArgs e)
    {

      //Calcular a cada neurona el ranking y establecerlo como indicador
      mapas = new SOM.NET.Mapas.Mapas(sharedData.net);
      if (mapas != null)
      {
        mapas.ValoresIndicador = new double[sharedData.net.neurons.Length][];
        for (int i = 0; i < sharedData.net.neurons.Length; i++)
        {
          mapas.ValoresIndicador[i] = new double[sharedData.net.neurons[i].Length];
          for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
          {
            mapas.ValoresIndicador[i][j] = Ranking.Instancia.norm(sharedData.net.neurons[i][j].w);
          }
        }
      }
    }

    private void groupBoxClusterInfo_Enter(object sender, EventArgs e)
    {

    }

    private void toolStripComboBoxAvailableData_SelectedIndexChanged(object sender, EventArgs e)
    {

    }

    private void MixDataToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void Button1_Click_1(object sender, EventArgs e)
    {
      List<double> vqE = getVQE();
      double[] vqeD = new double[vqE.Count];
      vqE.CopyTo(vqeD);
      if (vqE != null)
      {
        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          (new LabSOM2D.Util.ReadSavePoints()).SaveError(saveFileDialog1.FileName, vqeD);
        }
      }
    }

    public void ProcessOutputDataHandler(object sendingProcess, DataReceivedEventArgs outLine)
    {
      Console.WriteLine(outLine.Data);
    }
    public void ProcessErrorDataHandler(object sendingProcess, DataReceivedEventArgs outLine)
    {
      Console.WriteLine(outLine.Data);
    }

    private void RunVoilaNotebook(string scriptName)
    {
      using (Process process = new Process())
      {
        process.StartInfo.UseShellExecute = false;
        process.StartInfo.RedirectStandardOutput = true;
        process.StartInfo.RedirectStandardError = true;

        process.StartInfo.FileName = "powershell.exe";
        //process.StartInfo.FileName = Path.Combine(Environment.SystemDirectory, "cmd.exe");

        // Redirects the standard input so that commands can be sent to the shell.
        process.StartInfo.RedirectStandardInput = true;
        // Runs the specified command and exits the shell immediately.
        //process.StartInfo.Arguments = @"/c ""dir""";

        process.OutputDataReceived += ProcessOutputDataHandler;
        process.ErrorDataReceived += ProcessErrorDataHandler;

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();


        Thread.Sleep(2000);

        // Send a directory command and an exit command to the shell
        process.StandardInput.WriteLine("conda activate");

        process.StandardInput.WriteLine("voila --debug " + scriptName);

        process.WaitForExit();
      }
    }


    public double maxRadarScale = 1;
    private void saveParameters(string fName, string[] param)
    {
      LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
      f.saveData(fName, param);
    }


    /// <summary>
    /// Ejecuta el script de paython que genera un radar por cada clustyer
    /// </summary>
    public void runGeometricProfilesPyScript()
    {
      if (clustering != null && mapedLabels.Count > 0)
      {
        try
        {
          string WDirectory = Path.Combine(Environment.CurrentDirectory, "Scripts");
          string fName = Path.Combine(WDirectory, "Datos_Clusters.txt");

          saveClusteredDataWithClustersNumbers(fName);
          saveParameters(Path.Combine(WDirectory, "paramsGP.txt"), new string[] { "Max Radar Range:" + maxRadarScale });

          Thread.Sleep(1000);
          string scriptName = Path.Combine(WDirectory, "geometricProfile.ipynb");
          RunVoilaNotebook(scriptName);
        }
        catch (Exception ex)
        {
          MessageBox.Show("Error while trying to Run Voila/Notebook" + ex.Message + " \n " + ex.StackTrace, "Error while trying to Run Voila/Notebook", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
      }
    }
    private void ButtonPlotAllProfiles_Click(object sender, EventArgs e)
    {
      runGeometricProfilesPyScript();
    }

    /// <summary>
    /// Ejecuta el script que genera una serie de graficas para explorar los datos
    /// </summary>
    public void runPyScriptExploringData()
    {
      try
      {
        //Guardar la tabla de datos en el directorio de trabajo (en realidad es el directorio en el que esta corriendo labsom)
        string WDirectory = Path.Combine(Environment.CurrentDirectory, "Scripts");
        string fName = Path.Combine(WDirectory, "datos.txt");
        LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
        f.labels = sharedData.Data.SelectedDataSet.ComponentNames;
        f.dataLabels = sharedData.Data.SelectedDataSet.X_names;
        f.saveMatriz(fName, sharedData.Data.SelectedDataSet.X);

        Thread.Sleep(1000);

        string scriptName = Path.Combine(WDirectory, "ExploringData.ipynb");
        RunVoilaNotebook(scriptName);

      }
      catch (Exception ex) { MessageBox.Show("Error: \n " + ex.Message, "Python Script", MessageBoxButtons.OK, MessageBoxIcon.Error); }

    }

    public void runPyScript_ClusteringsEvaluation_Ref_Vectors()
    {

      try
      {
        string WDirectory = Path.Combine(Environment.CurrentDirectory, "Scripts");
        string fName = Path.Combine(WDirectory, "referenceVectors.txt");

        saveReferenceVectors(fName);

        Thread.Sleep(1000);
        string scriptName = Path.Combine(WDirectory, "Clustering_Scores.ipynb");
        RunVoilaNotebook(scriptName);
      }
      catch (Exception ex)
      {
        MessageBox.Show("Error while trying to Run Voila/Notebook" + ex.Message + " \n " + ex.StackTrace, "Error while trying to Run Voila/Notebook", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }

    }

    private void saveReferenceVectors(string fName)
    {
      double[,][] Vectores = new double[SharedData.net.height, SharedData.net.width][];
      for (int i = 0; i < SharedData.net.height; i++)
      {
        for (int j = 0; j < SharedData.net.width; j++)
        {
          Vectores[i, j] = SharedData.net.neurons[i][j].w;
        }
      }
        (new LabSOM2D.Util.ReadSavePoints()).saveVectors(fName, Vectores, SharedData.net.height, SharedData.net.width, SharedData.net.ComponentNames);
    }

    private void uCtrl_AglomeraClustering1_Changed(object sender, EventArgs e)
    {
      clustering = uCtrl_AglomeraClustering1.clusteringList;
      vibliosomClustering = false;
      if (uCtrlClustering1 != null)
        uCtrlClustering1.NoClusters = uCtrl_AglomeraClustering1.NoClusters;
      numericUpDownAccordNetClustering.Value = uCtrl_AglomeraClustering1.NoClusters;
      makeClusterCollection();
      calculateClusterOrder();
      drawClustering();
      fillDataGridClusterView(clustering);
      showClusteringContour();
      labelStep6.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
    }

    private void calculateClusterOrder()
    {
      if (cc != null)
      {
        if (clusterOrderFromAreferenceCluster == null)
        {
          clusterOrderFromAreferenceCluster = new int[uCtrl_AglomeraClustering1.NoClusters];
          clusterOrderFromAreferenceCluster[0] = 0;
        }
        if(uCtrl_AglomeraClustering1.NoClusters != clusterOrderFromAreferenceCluster.Length)
        {
          int refC = clusterOrderFromAreferenceCluster[0];
          clusterOrderFromAreferenceCluster = new int[uCtrl_AglomeraClustering1.NoClusters];
          clusterOrderFromAreferenceCluster[0] = refC;
        }
        // Calcular el órden de los clusters
        double[] referenceCentroide = cc[clusterOrderFromAreferenceCluster[0]].ClusterMean;
        ArrayList remainingClusters = new ArrayList();

        for (int i = 0; i < uCtrl_AglomeraClustering1.NoClusters; i++)
          if (i != clusterOrderFromAreferenceCluster[0])
            remainingClusters.Add(i);

        DistanciaMD distance = sharedData.net.somParameters.Distance;
        
        int intClusterAddedCounter = 1;
        while (remainingClusters.Count > 0)
        {
          double minD = double.MaxValue;
          int minCluster = -1;
          //Find the remaining nearest cluster to the reference
          foreach (int c in remainingClusters)
          {
            double distTemp = distance.Calcula(referenceCentroide, cc[c].ClusterMean);
            if (distTemp < minD)
            {
              minD = distTemp;
              minCluster = c;
            }
          }
          clusterOrderFromAreferenceCluster[intClusterAddedCounter] = minCluster;
          intClusterAddedCounter++;
          remainingClusters.Remove(minCluster);
        }
        uCtrlPanelMapasWPF_Clustering.clusterOrderFromAreferenceCluster = clusterOrderFromAreferenceCluster;
      }        
    }


    private void btnSetAsReferenceCluster_Click(object sender, EventArgs e)
    {
      if (clustering != null)
      {
        if (cc != null && selectedCluster != -1)
        {
          if (clusterOrderFromAreferenceCluster == null)
            clusterOrderFromAreferenceCluster = new int[uCtrl_AglomeraClustering1.NoClusters];
          clusterOrderFromAreferenceCluster[0] = selectedCluster - 1;

          calculateClusterOrder();
          drawClustering();
          
        }
      }
    }


    private void mixDataEveryEpocToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void button1_Click_2(object sender, EventArgs e)
    {

      if (clustering != null)
      {      
        if (cc != null && selectedCluster != -1)
        {
          
          ArrayList dataLabel = new ArrayList();
          dataLabel.Add("C " + selectedCluster + "' profile");

          ArrayList dataValues = new ArrayList();
          dataValues.Add(cc[selectedCluster - 1].lastClusterMean);
         
          frmRadarChart radar = new frmRadarChart("Cluster " + selectedCluster);
          radar.addSeries(dataLabel, dataValues, sharedData.net.ComponentNames, coloresRadar(dataLabel.Count));
          radar.Show(this);

        }
          
      }


     
    }

        private void button2_Click_1(object sender, EventArgs e)
        {
            tabControl.SelectedIndex = 1;
        }

    private void divByMaxToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (sharedData.Data.SelectedDataSet.X != null)
      {
        divByMaxNormalization_Z3(SOM.util.DivByMaxScaler.Instance.name);
        MessageBox.Show("Data normalized", "Work done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        
        tabControl.SelectedTab.Tag = SOM.util.DivByMaxScaler.Instance.name;
        this.Name = SOM.util.DivByMaxScaler.Instance.name;
        previewData();
        labelStep2.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
      }
    }

    private void divByMAxRowToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (sharedData.Data.SelectedDataSet.X != null)
      {
        DivByMAxRowNormalization();
        MessageBox.Show("Data normalized", "Work done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        tabControl.SelectedIndex = 1;
        previewData();
        labelStep2.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
      }
    }

    private void pATHButton_Click(object sender, EventArgs e)
    {
      if (radioButton1.Checked)
        mapDataAsLabelsaNDpath();
      else

      {
        DialogResult re = openFile.ShowDialog(this);
        if (re == DialogResult.OK)
        {
          try
          {
            loadLabels(openFile.FileName);
          }
          catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }
      }

    }

        private void buttonHideClusteringContour_Click(object sender, EventArgs e)
        {
            hideClusterContours();
        }

        private void buttonShowClusteringContour_Click(object sender, EventArgs e)
        {
            showClusteringContour();
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            tabControl.SelectedIndex = 5;
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            tabControl.SelectedIndex = 0;
        }

    private void label3_Click(object sender, EventArgs e)
    {

    }

    private void toolStripTextBoxHeight_ModifiedChanged(object sender, EventArgs e)
    {
      label3Step3.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
    }

    private void toolStripTextBoxWidth_ModifiedChanged(object sender, EventArgs e)
    {
      label3Step3.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
    }

    private void uCtrl_AglomeraClustering1_Load(object sender, EventArgs e)
    {

    }

    private void radioButton1_CheckedChanged(object sender, EventArgs e)
    {
     
    }

    private void radioButton2_CheckedChanged(object sender, EventArgs e)
    {
      
    }

    private void pATHButtonMultiple_Click(object sender, EventArgs e)
    {

    }

    private void button5_Click(object sender, EventArgs e)
    {
      splitDataBySimilarity();
    }


    private void smooth()
    {
      //Normally, the data is ordered by date. It is spected that the data's label come with the year or date as: 1990_Name
      bool newEntity = true;
      ArrayList vectors = new ArrayList();

      for (int i = 0; i < (sharedData.Data.SelectedDataSet.X_names.Length - 1); i++)
      {
        //starting index
        int startSetIndex = i;
        //Add the first vector
        vectors.Add(sharedData.Data.SelectedDataSet.X[i]);        

        //Test the next label
        string[] temp;// = sharedData.Data.SelectedDataSet.X_names[i].Split('_');
        string[] temp2 = sharedData.Data.SelectedDataSet.X_names[i + 1].Split('_');
        if (temp2.Length==1)
        {
          MessageBox.Show("Use one entity button", "Time series were not smoothed", MessageBoxButtons.OK, MessageBoxIcon.Information);
          return;
        }
        string entity = temp2[1];
        int score = 100;// FuzzierSharp.Fuzz.PartialRatio(temp[1], temp2[1]);

        while (score == 100 && (i + 1) < sharedData.Data.SelectedDataSet.X_names.Length)
        {
          //Test the next label
          temp = sharedData.Data.SelectedDataSet.X_names[i].Split('_');
          temp2 = sharedData.Data.SelectedDataSet.X_names[i + 1].Split('_');
          score = FuzzierSharp.Fuzz.PartialRatio(temp[1], temp2[1]);

          if (score == 100) // It's the same, add it
          {
            vectors.Add(sharedData.Data.SelectedDataSet.X[i + 1]);            
            i++;
          }
        }
        //The set index ends in the last i
        
        double[][] entitySet = (double[][])vectors.ToArray(typeof(double[]));

        for (int j = 0; j < entitySet[0].Length; j++)
        {
          //Get a time series on the indicator j
          double[] dat = new double[entitySet.Length];
          for (int k = 0; k < entitySet.Length; k++)
          {
            dat[k] = entitySet[k][j];
          }
          //Smooth the time series
          double[] datSmoothed = Utilidades.Convolution.Smooth(dat, (int)numericUpDownWindowSize.Value);
          //Copy 
          for (int k = 0; k < datSmoothed.Length; k++)
          {
            try
            {
              sharedData.Data.SelectedDataSet.X[startSetIndex + k][j] = datSmoothed[k];
            }
            catch (Exception e)
            {
              Console.WriteLine("Shape processing failed." + e.Message);
              throw;
            }
          }
        }
        vectors = new ArrayList();
      }

      string WDirectory = Path.Combine(uCtrlTextDataImporter1.currentDirectory.Split('.')[0], "");
      Directory.CreateDirectory(WDirectory);
      // Save data
      string fName = Path.Combine(WDirectory, "dataSmoothed.txt");

      LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
      f.labels = sharedData.Data.SelectedDataSet.ComponentNames;
      f.dataLabels = sharedData.Data.SelectedDataSet.X_names;

      f.saveMatriz(fName, sharedData.Data.SelectedDataSet.X);
      label6.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);

      MessageBox.Show("Smoothing ended", "Time series were smoothed", MessageBoxButtons.OK, MessageBoxIcon.Information);

    }

    private void button6_Click(object sender, EventArgs e)
    {
      smooth();
    }

    private void button7_Click(object sender, EventArgs e)
    {
      smoothOneEntity();
    }

    private void smoothOneEntity()    
    {
      for (int j = 0; j < sharedData.Data.SelectedDataSet.X[0].Length; j++)
      {
        //Get a time series on the indicator j. The series has the sice of the data because is the column
        double[] dat = new double[sharedData.Data.SelectedDataSet.X.Length];

        for (int k = 0; k < sharedData.Data.SelectedDataSet.X.Length; k++)
        {
          dat[k] = sharedData.Data.SelectedDataSet.X[k][j];
        }
        //Smooth the time series
        double[] datSmoothed = Utilidades.Convolution.Smooth(dat, (int)numericUpDownWindowSize.Value);
        //Copy back
        for (int k = 0; k < sharedData.Data.SelectedDataSet.X.Length; k++)
        {
          sharedData.Data.SelectedDataSet.X[k][j] = datSmoothed[k];
        }

      }

      string WDirectory = Path.Combine(uCtrlTextDataImporter1.currentDirectory.Split('.')[0], "");
      Directory.CreateDirectory(WDirectory);
      // Save data
      string fName = Path.Combine(WDirectory, "dataSmoothed.txt");

      LabSOM2D.Util.ReadFile f = new LabSOM2D.Util.ReadFile();
      f.labels = sharedData.Data.SelectedDataSet.ComponentNames;
      f.dataLabels = sharedData.Data.SelectedDataSet.X_names;

      f.saveMatriz(fName, sharedData.Data.SelectedDataSet.X);
      label6.BackColor = System.Drawing.Color.FromKnownColor(KnownColor.Green);
      MessageBox.Show("Smoothing ended", "Time series were smoothed", MessageBoxButtons.OK, MessageBoxIcon.Information);

    }

    private void richTextBox1_TextChanged(object sender, EventArgs e)
    {

    }
  }

}