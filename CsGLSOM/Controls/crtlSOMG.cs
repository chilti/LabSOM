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
using SOM.Forms;
using Clustering;
using System.Threading.Tasks;
using ComponentesGraficosWPF.graphs;



namespace SOM.Controls
{
 
  public partial class crtlSOMG : UserControl
  { 
    /// <summary>
    /// La lista de OpenGL para dibujar los puntos del componente de ViBlioSOM
    /// </summary>
    private uint listPointsViBlioSOM = 0;
    /// <summary>
    /// La clase entrenadora
    /// </summary>
    private SOM.NET.SOMTrainer somTrainer = new SOMTrainer();
    /// <summary>
    /// Los datos
    /// </summary>
    private double[][] X = null;
    public string[] X_names;
    public Net net = null;
    public string[] componentNames = null;
    public SharedData sharedData = null;
    
    private string[] dataNames = null;
    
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
    private int[] coordToGraph ={ 0, 1, 2 };

    //LAyers in the GHRBatchMap
    //ArrayList layersOfGHRBatchMap = null;

    //Clustering fields
    private bool showClusteringContours = false;
    private int[] clustering=null;
    private ComponentesGraficosWPF.NeighborsNotInMyClustering[][] neighborsNotInMyClustering = null;    
    ArrayList emptyClusters = null;
    private double[] clusteringsEvaluationAll = null;
    private double[] clusteringsEvaluationMean = null;

    public crtlSOMG()
    {
      InitializeComponent();
      somTrainer.setToolLabels(toolStripStatusLabelBatchIteration);
      sharedData = new SharedData();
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
    public ArrayList getVQE()
    {
        return somTrainer.VQE;
    }

    /// <summary>
    /// Returns de Net
    /// </summary>
    /// <returns></returns>
    public Net getNet()
    {
        return net;
    }

    public void selectTab(int s)
    {
        if (s < tabControl.TabCount)
            tabControl.SelectedIndex = s;
    }
    /// <summary>
    /// La red
    /// </summary>
    public Net SOMNet
    {
        get { return net; }
        set { net = value;
        sharedData.net = value;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="net_"></param>
    public void setNet(Net net_)
    {
        net = net_;
    }

    /// <summary>
    /// The X
    /// </summary>

    public double[][] Data
    {
        get { return X; }

        set
        {
            X = value;
            sharedData.X= value;
            somTrainer.X = value;
            if (value != null)
            {                
                sincronizeNE();
            }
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


    public void setPoints(double[][] puntos, bool initNet)
    {
        if (SOMNet != null)
        {
            if (validateDimension(puntos))
            {

                X = (new SOM.Util.dataGenerator()).revuelve(puntos);
                sharedData.X = X;
                
              
                componentNames = new string[X[0].Length];
                for (int i = 0; i < X[0].Length; i++)
                    componentNames[i] = "X" + i;
                somTrainer.X = X;
                dataNames = new string[X.Length];
                for (int i = 0; i < X.Length; i++)
                    dataNames[i] = "x" + i;
                X_names = dataNames;
                sharedData.X_names = X_names;
                if (initNet)
                    init();

                if (puntos[0].Length > 3)
                    fillCombosAndSelected();
                drawPointsND();
            }
        }
        else if (puntos != null)
        {
            X = (new SOM.Util.dataGenerator()).revuelve(puntos);
            sharedData.X = X;
           
            componentNames = new string[X[0].Length];
            for (int i = 0; i < X[0].Length; i++)
                componentNames[i] = "X" + i;
            //Asigne the data names
            dataNames = new string[X.Length];
            for (int i = 0; i < X.Length; i++)
                dataNames[i] = "x" + i;
            X_names = dataNames;
            somTrainer.X = X;
            sharedData.X_names = X_names;

            if (puntos[0].Length > 3)
                fillCombosAndSelected();

            drawPointsND();
        }
    }

    private bool validateDimension(double[][] puntos)
    {
        if (SOMNet != null && puntos[0].Length != SOMNet.ne)
        {
            DialogResult result = MessageBox.Show(this, "The data's dimension is diferent of the net's. If you continue I have to create another SOM with the data's dimension, ¿Do you want to continue?", "Diferente dimension", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result.Equals(DialogResult.Yes))
            {
                return true;
            }
            else
                return false;
        }

        return true;
    }

    public void linkSOMTrainerWithControls()
    {
        somTrainer.sharedData = sharedData;
        somTrainer.setToolLabels(toolStripStatusLabelBatchIteration);
    }

    private bool validateContext()
    {
        if (X != null)
        {
            if (net != null)
            {
                if (net.ne == X[0].Length)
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


    private void drawPoints()
    {
        //if (listPoints != 0)
        //    gslUserControl.delLista(listPoints);

        //uint list = gslUserControl.Initlista();

        //for (int i = 0; i < X.Length; i++)
        //{
        //    CVector ve = new CVector(X[i]);
        //    gslUserControl.drawPoint(ve);
        //}
        //gslUserControl.endLista(list);
        //gslUserControl.Refresh();
        //listPoints = list;
    }


    private void toolStripButtonInit_Click(object sender, EventArgs e)
    {
        if (X != null)
        {
            init();
            //hacerHexagonalLaMalla();
        }
        else
        {
            MessageBox.Show("You must load or Generate data first", "Data Needed", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void sincronizeNE()
    {
        //if (X != null)
        //{
        //  if (X[0].Length == 2)
        //  {
        //    nE2DToolStripMenuItem.Checked = true;
        //    nE3DToolStripMenuItem.Checked = false;
        //  }
        //  else
        //  {
        //    nE3DToolStripMenuItem.Checked = true;
        //    nE2DToolStripMenuItem.Checked = false;
        //  }
        //}
    }

    private void init()
    {
        double size = Convert.ToDouble(toolStripTextBoxWidth.Text);
        int ne = 3;

        if (X != null)
        {
            ne = X[0].Length;
        }

        //else if (nE2DToolStripMenuItem.Checked)
        //  ne = 2;
        //else
        //  ne = 3;

        int width = Convert.ToInt32(toolStripTextBoxWidth.Text);
        int height = Convert.ToInt32(toolStripTextBoxHeight.Text);

        int somType = getSOMType();

        sharedData.initNet(ne, height, width, randomToolStripMenuItem.Checked, somType);
        net = sharedData.net;
        hacerHexagonalLaMalla();

        if (somType == 0)
        {
            somTrainer = new SOM.NET.SOMTrainer();
            

        }
        else if (somType == 1)
        {
            somTrainer = new SOM.NET.Batch.BatchSOMTrainer();
            
        }
        else if (somType == 2)
        {
            somTrainer = new SOM.NET.FBatch.FBatchSOMTrainer();
        
        }
        else if (somType == 3)
        {
            frmIBatchParams frmIBatch = new frmIBatchParams();
            frmIBatch.ShowDialog();
            somTrainer = new SOM.NET.IBatch.IBatchSOMTrainer(frmIBatch.iteratiosG, frmIBatch.buildGWinthD, frmIBatch.updateWinthVoronois, frmIBatch.updateWithPowInD);
            
          
        }
        else if (somType == 4)
        {
            somTrainer = new SOM.NET.MGBatch.MGBatchSOMTrainer();            
                   }
        else if (somType == 5)
        {
            //somTrainer = new SOM.NET.GHRBatchMap.GHRBatchMapTrainer(gslUserControl);
            //somTrainer.X = X;
            //linkSOMTrainerWithControls();
        }
        somTrainer.sharedData = sharedData;
        somTrainer.X = X;
        linkSOMTrainerWithControls();
        net.dataStruncture = dataStruncture;
        net.ComponentNames = componentNames;
    }

    private int getSOMType()
    {

        if (basicSOMToolStripMenuItem.Checked)
            return 0;
        if (batchSOMToolStripMenuItem.Checked)
            return 1;
        if (fuzzyBatchSOMToolStripMenuItem.Checked)
            return 2;
        if (iBatchToolStripMenuItem.Checked)
            return 3;
        if (mGBatchToolStripMenuItem.Checked)
            return 4;
        if (gHRBMToolStripMenuItem.Checked)
            return 5;

        return 1;
    }

    private void toolStripButtonParameters_Click(object sender, EventArgs e)
    {
        if (net != null)
        {
            SOM.Forms.frmParametersSOM frmParametersSOM = new SOM.Forms.frmParametersSOM(net);
            frmParametersSOM.ShowDialog(this);
        }
        else
            MessageBox.Show("The net is not initialized", "Null", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    }


    #region Training
    private void toolStripButtonTrain_Click(object sender, EventArgs e)
    {
        if (threadToolStripMenuItem.Checked)
            trainAtDiferentThred();
        else
            train();

        if (somTrainer.algorithm.Equals("GHRBatchMap"))
        {
            //comboBoxGHRBatchMap.Enabled = true;
            //comboBoxGHRBatchMap.Items.Clear();
            //layersOfGHRBatchMap = ((SOM.NET.GHRBatchMap.GHRBatchMapTrainer)somTrainer).layers;
            //for (int i = 0; i < layersOfGHRBatchMap.Count; i++)
            //{
            //    comboBoxGHRBatchMap.Items.Add("Layer" + i);
            //}
        }
    }

    private void train()
    {
        if (validateContext())
        {
            preparTrain(true);
            DateTime inicio = DateTime.Now;

            if (progresiveToolStripMenuItem.Checked)
                somTrainer.trainShowingProgessivelyComponents();
            else
                somTrainer.train();
            DateTime fin = DateTime.Now;
            toolStripStatusLabelBatchIteration.Text = "" + (fin - inicio).Seconds;
            mapas = new SOM.NET.Mapas.Mapas(net, (net.somParameters.distanciaMD));
          

        }
    }

    private void trainAtDiferentThred()
    {
        if (validateContext())
        {
            preparTrain(true);
            Thread traininThread;
            //
            if (progresiveToolStripMenuItem.Checked)
                traininThread = new Thread(somTrainer.trainShowingProgessivelyComponents);
            else
                traininThread = new Thread(somTrainer.trainWithOutDraw);
            traininThread.Start();
            // Loop until worker thread activates.
            while (!traininThread.IsAlive) ;
            // Put the main thread to sleep for 1 millisecond to
            // allow the worker thread to do some work:
            Thread.Sleep(1);


        }
    }

    private void progresiveToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void stepOneSample()
    {
        //samples = Convert.ToInt16(toolStripTextBoxSamplesToRepaint.Text);
        //if (samples == 0)
        //{
        //    MessageBox.Show("You must enter the number of samples to repaint");
        //}
        //else
        //{
        //    preparTrain(false);
        //    somTrainer.stepOneSample();
        //}
    }

    private void stepAllSamples()
    {
        preparTrain(true);
        somTrainer.stepAllSamples();
    }

    private void preparTrain(bool allSam)
    {
        int iter = Convert.ToInt32(toolStripTextBoxIter.Text);
        //samples = Convert.ToInt16(toolStripTextBoxSamplesToRepaint.Text);
        if (samples != 0)
            allSam = false;
        somTrainer.preparTraning(iter, allSam, samples);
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
    }

    private void toolStripButtonStepAll_Click(object sender, EventArgs e)
    {
    //    if (validateContext())
    //    {
    //        rotateDuringTrainingToolStripMenuItem1.Checked = false;
    //        stepAllSamples();
    //    }
    }

    private void toolStripButtonStepSome_Click(object sender, EventArgs e)
    {
        //if (validateContext())
        //{
        //    rotateDuringTrainingToolStripMenuItem1.Checked = false;
        //    stepOneSample();
        //}
    }

    #endregion

    private void toolStripButtonMix_Click(object sender, EventArgs e)
    {
        if (X != null)
        {
            X = (new SOM.Util.dataGenerator()).revuelve(X);
            setPoints(X, false);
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
        setPoints(X, false);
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
    }

    private void batchSOMToolStripMenuItem_Click(object sender, EventArgs e)
    {
        //if (fuzzyBatchSOMToolStripMenuItem.Checked)
        //  fuzzyBatchSOMToolStripMenuItem.Checked = false;
        //else if (basicSOMToolStripMenuItem.Checked)
        //  basicSOMToolStripMenuItem.Checked = false;

        uncheckNotSelectedAlgorithms(sender);
        setIter();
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


    #region MultiSOM
    private void toolStripButton2_Click(object sender, EventArgs e)
    {
        //this.Cursor = Cursors.WaitCursor;
        //int levels = Convert.ToInt16(toolStripTextBoxLevels.Text);
        //multiSOM = new SOM.NET.MultiSOM.MultiSOM(levels, SOMNet);
        //toolStripComboBoxMultiSOMLevelSelector.Items.Clear();
        //for (int i = 0; i < levels; i++)
        //    toolStripComboBoxMultiSOMLevelSelector.Items.Add(i);
        //this.Cursor = Cursors.Default;
    }


    private void toolStripComboBoxMultiSOMLevelSelector_SelectedIndexChanged(object sender, EventArgs e)
    {
        //SOMNet = (Net)multiSOM.maps[(int)toolStripComboBoxMultiSOMLevelSelector.SelectedItem];
        
        //usrCtrlMaps.setElemntsAndDraw(Data, SOMNet, 1);
    }
    #endregion

    //#region Voronoi inducer
    //private void toolStripButton3_Click(object sender, EventArgs e)
    //{
    //    this.Cursor = Cursors.WaitCursor;
    //    frmVInducerParams frmParams = new frmVInducerParams();
    //    frmParams.ShowDialog();
    //    SOM.NET.VoronoiNet.VoronoiNetInducer vi = new SOM.NET.VoronoiNet.VoronoiNetInducer(net, X, frmParams.iteratiosG, frmParams.BuildGWinthD, frmParams.Alfa, frmParams.IterateG);
    //    vi.induceVoronioNet();
    //    Forms.frmVoronoiNetInducer frmVI = new Forms.frmVoronoiNetInducer(vi, net, X);
    //    frmVI.Show(this);
    //    this.Cursor = Cursors.Default;
    //}

    //private void toolStripButtonVISIN_Click(object sender, EventArgs e)
    //{
    //    this.Cursor = Cursors.WaitCursor;
    //    frmVInducerParams frmParams = new frmVInducerParams();
    //    frmParams.ShowDialog();
    //    SOM.NET.VoronoiNet.VoronoiNetInducer vi = new SOM.NET.VoronoiNet.VoronoiNetInducer(net, X, frmParams.iteratiosG, frmParams.BuildGWinthD, frmParams.IterateG);
    //    //vi.induceVoronioNet();
    //    Forms.frmVoronoiNetInducer frmVI = new Forms.frmVoronoiNetInducer(vi, net, X);
    //    frmVI.Show(this);
    //    this.Cursor = Cursors.Default;
    //}

    //#endregion

    #region Carga de matriz

    public void cargarMAtriz(string fileName)
    {
        try
        {
            SOM.Util.ReadFile f = new SOM.Util.ReadFile();
            X = f.readM_ReadToEnd(fileName);
            
            componentNames = f.labels;
            dataNames = f.dataLabels;
            X_names = dataNames;
            fillCombosAndSelected();
            drawPointsND();
        }
        catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        GC.Collect();
    }




    public void loadIndicatorsData(string fileName)
    {
        try
        {
            SOM.Util.ReadFile f = new SOM.Util.ReadFile();
            double[][] vectors = f.readM_ReadToEndIndicators(fileName);
            double[] indicators = f.dataIndicators;
            net.reSetMapedIndicators();
            net.mapIndicators(vectors, indicators);
            net.indicator = true;


        }
        catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        GC.Collect();
    }

    public void convertSNNSData(string fileName)
    {
        SOM.Util.ReadFile f = new SOM.Util.ReadFile();
        f.readM_SNNSData_WithOutput(fileName);
    }

    public void convertSNNSDataWithOutO(string fileName)
    {
        SOM.Util.ReadFile f = new SOM.Util.ReadFile();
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
            SOM.Util.ReadFile f = new SOM.Util.ReadFile();
            double[][] vectors = f.readM_ReadToEnd(fileName);
            string[] LabelsNames = f.dataLabels;



            net.mapLabels(vectors, LabelsNames);

            ComponentesGraficosWPF.Labels.MapedLabels.Instancia.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), "Set" + ComponentesGraficosWPF.Labels.MapedLabels.Instancia.Count));

            ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(ComponentesGraficosWPF.Labels.MapedLabels.Instancia[ComponentesGraficosWPF.Labels.MapedLabels.Instancia.Count - 1]);

            frmFontS.ShowDialog(this);

            uCtrPanelMapasWPF.drawLabels(true);
            uCtrPanelComponentesWPF.drawLabels(true);
            uCtrlClusteringMap.DrawLabels = true;
            uCtrlMapaNeuronSelector.DrawLabels = true;
        }
        catch (Exception ex) { MessageBox.Show("Error in file \n " + ex.Message, "File", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        GC.Collect();
    }

    public void loadTrainedVEctors(string fileName)
    {
        try
        {
            if (Data != null && net != null)
            {

                SOM.Util.ReadFile f = new SOM.Util.ReadFile();
                ArrayList vectors = f.readTrainedVectors(fileName);
                if (vectors != null)
                {
                    //Copy reference vectors to the network
                    for (int i = 0; i < net.height; i++)
                    {
                        for (int j = 0; j < net.width; j++)
                        {
                            net.neurons[i][j].w = ((double[])vectors[i * net.width + j]);
                        }
                    }
                    //Map the data
                    net.mapData(Data, X_names);
               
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

    private ArrayList[][] getLabelSets()
    {
        ArrayList[][] etiquetas = new ArrayList[net.neurons.Length][];
        for (int i = 0; i < net.neurons.Length; i++)
        {
            etiquetas[i] = new ArrayList[net.neurons[i].Length];
            for (int j = 0; j < net.neurons[i].Length; j++)
            {
                etiquetas[i][j] = net.neurons[i][j].newMapedLabels;
            }
        }

        return etiquetas;
    }


    public void editLabelSettings()
    {
        ComponentesGraficosWPF.Labels.FrmLabelSetPropertiesEdition frm = new ComponentesGraficosWPF.Labels.FrmLabelSetPropertiesEdition(ComponentesGraficosWPF.Labels.MapedLabels.Instancia);
        frm.ShowDialog(this);

        uCtrPanelComponentesWPF.updateLabelProperties();
        uCtrPanelMapasWPF.updateLabelProperties();
        uCtrlClusteringMap.updateLabelProperties();
        uCtrlMapaNeuronSelector.updateLabelProperties();

        //uCtrPanelComponentesWPF.updateLabelProperties();
        //uCtrPanelMapasWPF.updateLabelProperties();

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
                neighborsNotInMyClustering = new ComponentesGraficosWPF.NeighborsNotInMyClustering[net.height][];
                ComponentesGraficosWPF.Neighbors neighborHelper = new ComponentesGraficosWPF.Neighbors();
                //para cada neurona Determina que neuronas no estan en su clustering
                for (int i = 0; i < net.height; i++)
                {
                    neighborsNotInMyClustering[i] = new ComponentesGraficosWPF.NeighborsNotInMyClustering[net.width];
                    for (int j = 0; j < net.width; j++)
                    {
                        //Genera la instancia del NeighborsNotInMyClustering
                        neighborsNotInMyClustering[i][j] = new ComponentesGraficosWPF.NeighborsNotInMyClustering(i, j);

                        foreach (string neighbor in neighborHelper.NeighborList)
                        {
                            int[] neighborCoord = ComponentesGraficosWPF.Neighbors.getNeighborCoords(i, j, neighbor);
                            //Verificar que no este fuera de rango el vecino
                            if (neighborCoord != null && neighborCoord[0] < net.height && neighborCoord[1] < net.width && neighborCoord[0] >= 0 && neighborCoord[1] >= 0)
                            {
                                int ii = neighborCoord[0];
                                int jj = neighborCoord[1];
                                int neighborClusterCoord = jj + ii * net.width;
                                //Verificar si pertenecen o no al mismo cluster
                                if (neighborClusterCoord >= 0 && neighborClusterCoord < clustering.Length)
                                {
                                    if (clustering[j + i * net.width] != clustering[neighborClusterCoord])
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

            uCtrlClusteringMap.showClusterContours(neighborsNotInMyClustering);
            uCtrPanelComponentesWPF.showClusterContours(neighborsNotInMyClustering);
            uCtrPanelMapasWPF.showClusterContours(neighborsNotInMyClustering);
            uCtrPanelMaximaComponentesWPF.showClusterContours(neighborsNotInMyClustering);
            uCtrlMapaNeuronSelector.showClusterContours(neighborsNotInMyClustering);

        }
    }

    public void hideClusterContours()
    {
        uCtrlClusteringMap.hideClusterContours();
        uCtrPanelComponentesWPF.hideClusterContours();
        uCtrPanelMapasWPF.hideClusterContours();
        uCtrPanelMaximaComponentesWPF.hideClusterContours();
        uCtrlMapaNeuronSelector.hideClusterContours();
    }

    public void addMapsAfterLoadingProject()
    {
        if (net != null)
        {
            agregaMapasWPF();
            toolStrip2.Enabled = false;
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

        if (rButton_Some.Checked)
            uCtrPanelComponentesWPF.drawComponents(net, (int)numericUpDownFrom.Value, (int)numericUpDownTo.Value);
        else
            uCtrPanelComponentesWPF.drawComponents(net);

    }

    private void agregaMaximaComponentesDPF()
    {
        uCtrPanelMaximaComponentesWPF.drawMaximaComponents(net);
    }

    private void agregaMapasWPF()
    {
        if (mapas != null)
            uCtrPanelMapasWPF.drawMaps(net, net.somParameters.distanciaMD, X, mapas);
        else
        {
            mapas = new SOM.NET.Mapas.Mapas(net);
            uCtrPanelMapasWPF.drawMaps(net, net.somParameters.distanciaMD, X, mapas);
        }
    }


    #endregion


    private void toolStripButtonComponents_Click(object sender, EventArgs e)
    {
        frmSeleccionCoordenadas frmSelec = new frmSeleccionCoordenadas(coordToGraph, X[0].Length);
        if (frmSelec.ShowDialog(this).Equals(DialogResult.OK))
        {
            coordToGraph = frmSelec.CoordSelected;
            
            drawPointsND();
        }
    }

    private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
    {
        if ((tabControl.SelectedTab).Text.ToString().Equals("Errors") && SOMNet != null)
        {
            //gslUserControlGraphVC.PointsToDraw = getVQE();
            putVQErros(getVQE());

            //gslUserControlVEQ.X = Data;
            //gslUserControlVEQ.net = net;
            //gslUserControlVEQ.setMapType(gsl.mapsType.QE);
            
            toolStrip2.Enabled = false;
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Components"))
        {
            agregaComponentesDPF();
            toolStrip2.Enabled = false;

        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Maxima Components"))
        {
            agregaMaximaComponentesDPF();
            toolStrip2.Enabled = false;
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Maps"))
        {
            if (net != null)
                agregaMapasWPF();
            toolStrip2.Enabled = false;
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Net Data"))
        {
            addNetData();
        }
        else if ((tabControl.SelectedTab).Text.ToString().Equals("Clustering"))
        {
            addDataToClusterControl();
        }
        else { toolStrip2.Enabled = false; }

    }

    /// <summary>
    /// Devuelve las imagenes de la Red entrenada + EQ + UM + componentes
    /// </summary>
    /// <returns></returns>
    public Bitmap[] getImages()
    {
        //Red entrenada + EQ + UM + componentes
        Bitmap[] images = new Bitmap[3 + SOMNet.ne];
       
        ////images[1] = gslUserControlGraphVC.getImage();
        //images[2] = usrCtrlMapWithSelectionOption1.getMapImage();
        //Bitmap[] comp = usrCtrlMaps.getMapImages();
        //for (int i = 0; i < comp.Length; i++)
        //{
        //    images[3 + i] = comp[i];
        //}
        return images;
    }

    private void putVQErros(ArrayList vqE)
    {
        if (vqE != null)
        {
            listBoxVQ.Items.Clear();
            object[] temp = new object[vqE.Count];
            vqE.CopyTo(temp);
            listBoxVQ.Items.AddRange(temp);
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
        if (X != null)
        {
            double[] mean = new double[X[0].Length];
            for (int i = 0; i < X.Length; i++)
            {
                for (int j = 0; j < X[i].Length; j++)
                {
                    mean[j] += X[i][j];
                }
            }
            for (int j = 0; j < mean.Length; j++)
            {
                mean[j] = mean[j] / X.Length;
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
        for (int i = 0; i < net.neurons.Length; i++)
        {
            for (int j = 0; j < net.neurons[i].Length; j++)
            {
                net.neurons[i][j].graphicalPos.x = i * FactorAngulo;
                if (!(i % 2 == 0))
                    net.neurons[i][j].graphicalPos.y += 0.5f;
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

    private void som1_Changed(object sender, EventArgs e)
    {
        string mensaje;
        if ((mensaje = this.som1.Proceso) != null)
        {
            Application.DoEvents();
        }
        else
        {

            double[,][] Vectores = som1.VectoresReferencia();


            sharedData.initNet(X[0].Length, som1.Renglones(), som1.Columnas(), false);

            sharedData.net.ComponentNames = componentNames;
            sharedData.net.dataStruncture = dataStruncture;


            for (int i = 0; i < som1.Renglones(); i++)
            {
                for (int j = 0; j < sharedData.net.width; j++)
                {
                    sharedData.net.neurons[i][j].w = Vectores[i, j];
                }
            }
            net = sharedData.net;
            this.SOMNet = sharedData.net;

            //Save vector references
            if(MessageBox.Show("Would you like to save the reference vectors?","Vectors",MessageBoxButtons.YesNo,MessageBoxIcon.Question).Equals(DialogResult.Yes))
            {
              if (saveFileDialog1.ShowDialog(this).Equals(DialogResult.OK))
              {
                (new Util.ReadSavePoints()).saveVectors(saveFileDialog1.FileName, Vectores,som1.Renglones(),sharedData.net.ns, componentNames);
              }
            }
        }

    }

    private void comboBoxAlgoritmos_SelectedIndexChanged(object sender, EventArgs e)
    {
        this.som1.TipoSOM = comboBoxAlgoritmos.SelectedIndex + 1;
    }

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
            uCtrPanelMaximaComponentesWPF.modificaTamaño(inc);
            uCtrlClusteringMap.Size = new System.Drawing.Size(uCtrlClusteringMap.Size.Width + inc, uCtrlClusteringMap.Size.Height + inc);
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
            else if ((tabControl.SelectedTab).Text.ToString().Equals("Maxima Components"))
                uCtrPanelMaximaComponentesWPF.modificaTamaño(inc);
            else if ((tabControl.SelectedTab).Text.ToString().Equals("Components"))
                uCtrPanelComponentesWPF.modificaTamaño(inc);
            else if ((tabControl.SelectedTab).Text.ToString().Equals("Clustering"))
            {
                uCtrlClusteringMap.Size = new System.Drawing.Size(uCtrlClusteringMap.Size.Width + inc, uCtrlClusteringMap.Size.Height + inc);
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
            uCtrPanelMaximaComponentesWPF.modificaTamaño(-inc);
            uCtrlClusteringMap.Size = new System.Drawing.Size(uCtrlClusteringMap.Size.Width - inc, uCtrlClusteringMap.Size.Height - inc);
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
            else if ((tabControl.SelectedTab).Text.ToString().Equals("Maxima Components"))
                uCtrPanelMaximaComponentesWPF.modificaTamaño(-inc);
            else if ((tabControl.SelectedTab).Text.ToString().Equals("Components"))
                uCtrPanelComponentesWPF.modificaTamaño(-inc);
            else if ((tabControl.SelectedTab).Text.ToString().Equals("Clustering"))
            {
                uCtrlClusteringMap.Size = new System.Drawing.Size(uCtrlClusteringMap.Size.Width - inc, uCtrlClusteringMap.Size.Height - inc);
            }
        }
        catch { }
       
    }

    private void toolStripComboBoxMultiSOMLevelSelector_Click(object sender, EventArgs e)
    {

    }

    #region Clustering

    /// <summary>
    /// Metodo para accesar al clustering mientras se guarda o abre un proyecto
    /// </summary>
    public MineriaDatos.AlgoritmosClustering.ClusteringAUX LearnedClustering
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
        if (net != null)
        {
            double[,][] pesosEntrenados = new double[net.height, net.width][];
            for (int i = 0; i < net.height; i++)
            {
                for (int j = 0; j < net.width; j++)
                {
                    pesosEntrenados[i, j] = net.neurons[i][j].w;
                }
            }
            uCtrlClustering1.DatosEntrada = pesosEntrenados;
            uCtrlClustering1.Componentes = net.ComponentNames;
            uCtrlClustering1.Labels = X_names;
            uCtrlClustering1.seleccDistancia(net.somParameters.distanciaMD.NombreDistancia);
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
            for (int i = 0; i < net.height; i++)
            {
                for (int j = 0; j < net.width; j++)
                {
                    if (net.neurons[i][j].voronoiVectors.Count > 0)
                    {
                        int actClus = clustering[j + i * net.width];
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
        //Draw de umatrix for neuron selection
        uCtrlClusteringMap.NombreMapa = "Clustering";
        emptyClusters = findEmptyClusters();
        if (mapas != null)
        {
            uCtrlClusteringMap.dibujaMapaClustering(net.height, net.width, clustering, emptyClusters);
        }
        else
        {
            mapas = new SOM.NET.Mapas.Mapas(net);
            uCtrlClusteringMap.dibujaMapaClustering(net.height, net.width, clustering, emptyClusters);
        }
    }

    private void uCtrlClustering1_Changed(object sender, EventArgs e)
    {
        clustering = uCtrlClustering1.ClusteringA();
        if (clustering != null)
        {
            showClusterMap(clustering);
            //showClusteringContour();
        }
    }


    #endregion


    #region Tab for showing the net data

    private void addNetData()
    {
        //Draw de umatrix for neuron selection
        uCtrlMapaNeuronSelector.NombreMapa = "UMatrix";
        if (mapas != null)
            uCtrlMapaNeuronSelector.dibujaUMatrix(net.height, net.width, mapas.ValoresUMatrix, net.minUM, net.maxUM);
        else
        {
            mapas = new SOM.NET.Mapas.Mapas(net);
            uCtrlMapaNeuronSelector.dibujaUMatrix(net.height, net.width, mapas.ValoresUMatrix, net.minUM, net.maxUM);
        }
        showDataFromThisSelectedNeuron(0, 0);
    }

    private void showDataFromThisSelectedNeuron(int i, int j)
    {
        dataGridViewW.Rows.Clear();
        double[] pesos = net.neurons[i][j].w;
        dataGridViewW.Columns[0].Name = "Neuron: " + i + ", " + j;
        for (int k = 0; k < pesos.Length; k++)
        {
            dataGridViewW.Rows.Add(pesos[k]);
        }
        //Show Voronoi
        addLabelsAndFeatures(i, j);
    }

    private void addLabelsAndFeatures(int i, int j)
    {
        if (net.neurons[i][j].voronoiLabels != null && net.neurons[i][j].voronoiLabels.Count > 0)
        {
            //Labels      
            ArrayList labels = new ArrayList();

            labels.AddRange(net.neurons[i][j].voronoiLabels);

            dataGridViewAsociatedFeatures.Rows.Clear();

            int nomComp = net.ComponentNames.Length;

            //First add the columns if neccesary
            if (dataGridViewAsociatedFeatures.Columns.Count == 0)
            {
                //column of features name
                dataGridViewAsociatedFeatures.Columns.Add("DataGridColumnLabelName", "Label");
                for (int k = 0; k < nomComp; k++)
                {
                    dataGridViewAsociatedFeatures.Columns.Add("DataGridColumn" + net.ComponentNames[k], net.ComponentNames[k]);
                }
            }

            //Add voronois
            ArrayList aso = net.neurons[i][j].voronoiVectors;
            if (aso.Count > 0)
            {
                dataGridViewAsociatedFeatures.Rows.Add(aso.Count);
                for (int k = 0; k < aso.Count; k++)
                {
                    dataGridViewAsociatedFeatures.Rows[k].Cells[0].Value = labels[k];
                    for (int m = 0; m < nomComp; m++)
                    {
                        dataGridViewAsociatedFeatures.Rows[k].Cells[m + 1].Value = ((double[])aso[k])[m];
                    }
                }
            }
        }
        else if (dataGridViewAsociatedFeatures.Rows != null)
        {
            dataGridViewAsociatedFeatures.Rows.Clear();
        }


    }


    private void uCtrlMapa_selectedNeuronEvent(object sender, ComponentesGraficosWPF.SelectedNeuronEventArgs e)
    {
        showDataFromThisSelectedNeuron(e.I, e.J);
    }


    private void uCtrlMapaNeuronSelector_selectedNeuronEvent(object sender, ComponentesGraficosWPF.SelectedNeuronEventArgs e)
    {
        showDataFromThisSelectedNeuron(e.I, e.J);
    }

    private void btnUpdateSelecMap_Click(object sender, EventArgs e)
    {
        mapas = new SOM.NET.Mapas.Mapas(net);
        uCtrlMapaNeuronSelector.dibujaUMatrix(net.height, net.width, mapas.ValoresUMatrix, net.minUM, net.maxUM);
    }

    private void btnSaveW_Click(object sender, EventArgs e)
    {
        saveFileDialog1.DefaultExt = ".txt";
        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
            double[][] refVector = new double[net.height * net.width][];
            int k = 0;
            for (int i = 0; i < net.height; i++)
            {
                for (int j = 0; j < net.width; j++)
                {
                    refVector[k] = net.neurons[i][j].w;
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
            double[][] locVec = new double[net.height * net.width][];
            int k = 0;
            for (int i = 0; i < net.height; i++)
            {
                for (int j = 0; j < net.width; j++)
                {
                    locVec[k] = net.neurons[i][j].graphicalPos.toDoubleArray();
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
        uCtrPanelComponentesWPF.drawComponents(net);
    }

    private void rButton_Some_CheckedChanged(object sender, EventArgs e)
    {
        uCtrPanelComponentesWPF.drawComponents(net, (int)numericUpDownFrom.Value, (int)numericUpDownTo.Value);
    }

    private void numericUpDownFrom_ValueChanged(object sender, EventArgs e)
    {

    }

    private void btnSaveAllComponetsWithOutDrawing_Click(object sender, EventArgs e)
    {
        uCtrPanelComponentesWPF.saveAllWithShowing(net);
        agregaComponentesDPF();
    }

    private void btnSaveClustering_Click(object sender, EventArgs e)
    {
        int[] clustering = uCtrlClustering1.ClusteringA();
        if (clustering != null)
        {
            saveFileDialog1.DefaultExt = ".txt";

            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                ArrayList clusteredMappedLAbels = new ArrayList();
                for (int i = 0; i < net.height; i++)
                {
                    for (int j = 0; j < net.width; j++)
                    {
                        for (int k = 0; k < net.neurons[i][j].mapedLabels.Count; k++)
                        {
                            ArrayList mappedLabel = new ArrayList();
                            //Add the label
                            mappedLabel.Add(net.neurons[i][j].mapedLabels[k]);
                            //Adda the Data
                            mappedLabel.AddRange((double[])net.neurons[i][j].vectorOfMappedLabels[k]);
                            //add the cluster
                            mappedLabel.Add(clustering[j + i * net.width]);
                            clusteredMappedLAbels.Add(mappedLabel);
                        }
                    }

                }
                (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredMappedLAbels);
            }

            saveFileDialog1.DefaultExt = ".labS";
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        int[] clustering = uCtrlClustering1.ClusteringA();
        if (clustering != null)
        {
            saveFileDialog1.DefaultExt = ".txt";

            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                ArrayList clusteredWs = new ArrayList();
                for (int i = 0; i < net.height; i++)
                {
                    for (int j = 0; j < net.width; j++)
                    {
                        ArrayList ws = new ArrayList();
                        ws.AddRange(net.neurons[i][j].w);
                        //add the cluster
                        ws.Add(clustering[j + i * net.width]);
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
        int[] clustering = uCtrlClustering1.ClusteringA();
        if (clustering != null)
        {
            saveFileDialog1.DefaultExt = ".txt";

            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                ArrayList clusteredMappedLAbels = new ArrayList();
                for (int i = 0; i < net.height; i++)
                {
                    for (int j = 0; j < net.width; j++)
                    {
                        for (int k = 0; k < net.neurons[i][j].voronoiLabels.Count; k++)
                        {
                            ArrayList mappedLabel = new ArrayList();
                            //Add the label
                            mappedLabel.Add(net.neurons[i][j].voronoiLabels[k]);
                            //Adda the Data
                            mappedLabel.AddRange((double[])net.neurons[i][j].voronoiVectors[k]);
                            //add the cluster
                            mappedLabel.Add(clustering[j + i * net.width]);
                            clusteredMappedLAbels.Add(mappedLabel);
                        }
                    }
                }
                (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredMappedLAbels);
            }

            saveFileDialog1.DefaultExt = ".labS";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private ArrayList bringAllClustering()
    {
        ArrayList result = new ArrayList();
        for (int i = 1; i < 43; i++)
        {
            int[] res = uCtrlClustering1.ClusteringA(i);
            if (res != null)
                result.Add(res);
        }
        return result;
    }

    private void btnSaveClusteredAllClusters_Click(object sender, EventArgs e)
    {
        ArrayList allClustering = bringAllClustering();
        if (clustering != null)
        {
            saveFileDialog1.DefaultExt = ".txt";

            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                ArrayList clusteredMappedLAbels = new ArrayList();

                for (int i = 0; i < net.height; i++)
                {
                    for (int j = 0; j < net.width; j++)
                    {
                        for (int k = 0; k < net.neurons[i][j].voronoiLabels.Count; k++)
                        {
                            ArrayList mappedLabel = new ArrayList();
                            //Add the label
                            mappedLabel.Add(net.neurons[i][j].voronoiLabels[k]);
                            //Adda the Data
                            mappedLabel.AddRange((double[])net.neurons[i][j].voronoiVectors[k]);

                            //add the clusters
                            for (int c = 0; c < allClustering.Count; c++)
                            {
                                int[] clusteringl = (int[])allClustering[c];
                                mappedLabel.Add(clusteringl[j + i * net.width]);
                            }
                            clusteredMappedLAbels.Add(mappedLabel);
                        }
                    }
                }

                (new Util.ReadFile()).saveData(saveFileDialog1.FileName, clusteredMappedLAbels);
            }
            saveFileDialog1.DefaultExt = ".labS";
        }
    }


    private double[] evaluteClusterings()
    {
        ArrayList allClustering = bringAllClustering(); ;
        ArrayList clusterings = null;
        double[] clusteringEval = null;

        clusterings = new ArrayList();
        //Copiar todos los datos al objeto clustering
        for (int c = 0; c < allClustering.Count; c++)
        {
            ClusterCollection cc = new ClusterCollection(c+1, net.ne);

            int[] clusteringl = (int[])allClustering[c];

            for (int i = 0; i < net.ns; i++)
            {
                for (int j = 0; j < net.ns; j++)
                {
                    //Cluster al que pertenece este vector de referencia y por lo tanto dodos los datos que estan en su voronoi
                    int cluster = clusteringl[j + i * net.ns];

                    for (int k = 0; k < net.neurons[i][j].voronoiVectors.Count; k++)
                    {
                        //El cluster i esta en la i-1 posicion de la coleccion
                        cc[cluster - 1].Add(((double[])net.neurons[i][j].voronoiVectors[k]));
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
                clusteringEval[i] = ((ClusterCollection)clusterings[i]).clusteringEvalAllData(net.somParameters.distanciaMD);
            }
         );
        }
        else
        {
            Parallel.For(0, clusteringEval.Length, i =>
            {
                clusteringEval[i] = ((ClusterCollection)clusterings[i]).clusteringEvalBasedOnMean(net.somParameters.distanciaMD);
            }
           );
        }      
        return clusteringEval;
    }

    private void btnClusteringEval_Click(object sender, EventArgs e)
    {
        winSelector winS;
        if (cbxClusteringEval.SelectedIndex == 0)
        {
            if (clusteringsEvaluationAll == null)
                clusteringsEvaluationAll = evaluteClusterings();
             winS = new winSelector(clusteringsEvaluationAll);
        }
        else
        {
            if (clusteringsEvaluationAll == null)
                clusteringsEvaluationAll = evaluteClusterings();
             winS = new winSelector(clusteringsEvaluationMean);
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

    

   
  }
}