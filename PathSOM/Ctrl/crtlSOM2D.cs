using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using CsGLSOM.NET;
using CsGLSOM.Util;


namespace LabSOM2D.Ctrl
{
 
  public partial class crtlSOM2D : UserControl
  {
    /// <summary>
    /// La lista de OpenGL para dibujar los puntos
    /// </summary>
    private uint listPoints = 0;
    /// <summary>
    /// La clase entrenadora
    /// </summary>
    private CsGLSOM.NET.SOMTrainer somTrainer = new SOMTrainer();
    /// <summary>
    /// Los datos
    /// </summary>
    private double[][] X = null;
    /// <summary>
    /// Numero de ejemplos(datos) que se prensentan a la red antees de volverla
    /// a dibujar
    /// </summary>
    private int samples = 0;

    private CsGLSOM.NET.MultiSOM.MultiSOM multiSOM = null;

    public crtlSOM2D()
    {
      InitializeComponent();
      somTrainer.setToolLabels(toolStripStatusLabelBatchIteration);
    }

    public void setPoints(double[][] puntos)
    {
      X = puntos;
      gslUserControl.X = puntos;
      somTrainer.X = puntos;
      drawPoints();
      sincronizeNE();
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
      return gslUserControl.net;
    }

    public Net SOMNet
    {
      get { return gslUserControl.net; }
      set { gslUserControl.net = value; }
    }

    public void setNet(Net net_)
    {
      gslUserControl.net = net_;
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
        gslUserControl.X = value;
        somTrainer.X = value;
        if (value != null)
        {
          drawPoints();
          sincronizeNE();
        }
      }
    }


    public void addMapsAfterLoadingProject()
    { 
      
    }

    public void setSOMTrainer(CsGLSOM.NET.SOMTrainer SOMTrainer_)
    {
      somTrainer = SOMTrainer_;
    }


    public CsGLSOM.NET.SOMTrainer SOMTrainer
    {
      get { return somTrainer; }
      /*set { somTrainer = value; }*/
    }

    public void linkSOMTrainerWithControls()
    {
      somTrainer.gslUserControl = gslUserControl;
      somTrainer.setToolLabels(toolStripStatusLabelBatchIteration);
    }

    private bool validateContext()
    {
      if (X != null)
      {
        if (gslUserControl.net != null)
        {
          if (gslUserControl.net.ne == X[0].Length)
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
      if (listPoints != 0)
        gslUserControl.delLista(listPoints);    

      uint list = gslUserControl.Initlista();

      for (int i = 0; i < X.Length; i++)
      {
        CVector ve = new CVector(X[i]);
        gslUserControl.drawPoint(ve);
      }
      gslUserControl.endLista(list);
      gslUserControl.Refresh();
      listPoints = list;
    }

    private void nE3DToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //Si se selecciona activar o desactivar 3D, se hace lo contrario en 2D
      nE2DToolStripMenuItem.Checked = !nE3DToolStripMenuItem.Checked;
    }

    private void nE2DToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //Si se selecciona activar o desactivar 2D, se hace lo contrario en 3D
      nE3DToolStripMenuItem.Checked = !nE2DToolStripMenuItem.Checked;
    }

    private void toolStripButtonInit_Click(object sender, EventArgs e)
    {
      init();
    }

    private void sincronizeNE()
    {
      if (X != null)
      {
        if (X[0].Length == 2)
        {
          nE2DToolStripMenuItem.Checked = true;
          nE3DToolStripMenuItem.Checked = false;         
        }
        else
        {
          nE3DToolStripMenuItem.Checked = true;
          nE2DToolStripMenuItem.Checked = false;
        }
      }
    }
    
    private void init()
    {
      double size = Convert.ToDouble(toolStripTextBoxNS.Text);
      int ne;
      if (X != null)
      {
        ne = X[0].Length;
      }
      else if (nE2DToolStripMenuItem.Checked)
        ne = 2;
      else
        ne = 3;

      int ns = Convert.ToInt32(toolStripTextBoxNS.Text);
      int somType = getSOMType();
      if (randomToolStripMenuItem.Checked)
        gslUserControl.initNet(ne, ns, randomToolStripMenuItem.Checked, somType);
      else
        gslUserControl.initNet(ne, ns, randomToolStripMenuItem.Checked, somType);
      if (somType == 0)
      {
        somTrainer = new CsGLSOM.NET.SOMTrainer();
        somTrainer.X = X;
        linkSOMTrainerWithControls();
        
      }
      else
      {
        somTrainer = new CsGLSOM.NET.Batch.BatchSOMTrainer();
        somTrainer.X = X;
        linkSOMTrainerWithControls();
      }
    }

    private int getSOMType()
    {
      if (basicSOMToolStripMenuItem.Checked)
        return 0;
      else
        return 1;
    }

    private void toolStripButtonParameters_Click(object sender, EventArgs e)
    {
      if (gslUserControl.net != null)
      {
        LabSOM2D.Frm.frmParametersSOM frmParametersSOM = new LabSOM2D.Frm.frmParametersSOM(gslUserControl.net);
        frmParametersSOM.ShowDialog(this);
      }
      else
        MessageBox.Show("The net is not initialized", "Null", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    }

    private void toolStripButtonTrain_Click(object sender, EventArgs e)
    {
      if (threadToolStripMenuItem.Checked)
        trainAtDiferentThred();
      else
        train();
    }

    private void train()
    {
      if (validateContext())
      {        
        preparTrain(true);
        somTrainer.train();
        gslUserControl.Refresh();
      }
    }

    private void trainAtDiferentThred()
    {
      if (validateContext())
      {
        preparTrain(true);
        //
        Thread traininThread = new Thread(somTrainer.trainWithOutDraw);
        traininThread.Start();
        // Loop until worker thread activates.
        while (!traininThread.IsAlive) ;
        // Put the main thread to sleep for 1 millisecond to
        // allow the worker thread to do some work:
        Thread.Sleep(1);

       
      }
    }

    private void stepOneSample()
    {
      samples = Convert.ToInt16(toolStripTextBoxSamplesToRepaint.Text);
      if (samples == 0)
      {
        MessageBox.Show("You must enter the number of samples to repaint");
      }
      else
      {
        preparTrain(false);
        somTrainer.stepOneSample();
      }
    }

    private void stepAllSamples()
    {      
      preparTrain(true);
      somTrainer.stepAllSamples();
    }

    private void preparTrain(bool allSam)
    {
      int iter = Convert.ToInt32(toolStripTextBoxIter.Text);
      samples = Convert.ToInt16(toolStripTextBoxSamplesToRepaint.Text);
      if (samples != 0)
        allSam = false;
      somTrainer.preparTraning(iter, allSam, samples);
      if (batchSOMToolStripMenuItem.Checked)
      {
        //Check if is seelected de kmeans an stablish the iterations
        if (kMeansToolStripMenuItem.Checked)
        {
          int doKMeansIter = Convert.ToInt16(toolStripTextBoxIterOfKMeans.Text);
          ((CsGLSOM.NET.Batch.BatchSOMTrainer)somTrainer).doKameasIter = doKMeansIter;
          ((CsGLSOM.NET.Batch.BatchSOMTrainer)somTrainer).doKmeans = true;
        }
        else
          ((CsGLSOM.NET.Batch.BatchSOMTrainer)somTrainer).doKmeans = false;
      }
    }

    private void toolStripButtonStepAll_Click(object sender, EventArgs e)
    {
      if (validateContext())
      {
        stepAllSamples();
      }
    }

    private void toolStripButtonStepSome_Click(object sender, EventArgs e)
    {
      if (validateContext())
      {
        stepOneSample();
      }
    }

   
    private void toolStripButtonMix_Click(object sender, EventArgs e)
    {
      if (X != null)
      {
        X = (new CsGLSOM.Util.dataGenerator()).revuelve(X);
      }
      else
      { 
        MessageBox.Show("There is not data loaded", "Null", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); 
      }
    }

    private void blackWhiteToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControl.B_W = blackWhiteToolStripMenuItem.Checked;
    }

    

    private void rGBModeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControl.RGBMode = rGBModeToolStripMenuItem.Checked;
      setPoints(X);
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
      gslUserControl.RotateDuringTraining = rotateDuringTrainingToolStripMenuItem1.Checked;
    }



    private void toolStripButton1_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        this.Cursor = Cursors.WaitCursor;
       
        gslUserControl.saveImageGL(saveFileDialog1.FileName);
        this.Cursor = Cursors.Default;      
      }
    }

    private void basicSOMToolStripMenuItem_Click(object sender, EventArgs e)
    {
      batchSOMToolStripMenuItem.Checked = !basicSOMToolStripMenuItem.Checked;
      setIter();
    }

    private void batchSOMToolStripMenuItem_Click(object sender, EventArgs e)
    {
      basicSOMToolStripMenuItem.Checked = !batchSOMToolStripMenuItem.Checked;
      setIter();
    }

    /// <summary>
    /// This method sincronize the iterations
    /// </summary>
    private void setIter()
    {
      if(basicSOMToolStripMenuItem.Checked)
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

    private void toolStripButton2_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;
      int levels = Convert.ToInt16(toolStripTextBoxLevels.Text);
      multiSOM = new CsGLSOM.NET.MultiSOM.MultiSOM(levels, SOMNet);
      toolStripComboBoxMultiSOMLevelSelector.Items.Clear();
      for (int i = 0; i < levels; i++)
        toolStripComboBoxMultiSOMLevelSelector.Items.Add(i);
      this.Cursor = Cursors.Default;
    }

    private void toolStripComboBoxMultiSOMLevelSelector_SelectedIndexChanged(object sender, EventArgs e)
    {
      SOMNet = (Net)multiSOM.maps[(int)toolStripComboBoxMultiSOMLevelSelector.SelectedItem];
      gslUserControl.Refresh();
    }

    private void toolStripButton3_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;
      CsGLSOM.Forms.frmVInducerParams frmParams = new CsGLSOM.Forms.frmVInducerParams();
      frmParams.ShowDialog();
      CsGLSOM.NET.VoronoiNet.VoronoiNetInducer vi = new CsGLSOM.NET.VoronoiNet.VoronoiNetInducer(gslUserControl.net, gslUserControl.X, frmParams.iteratiosG, frmParams.BuildGWinthD,frmParams.IterateG);
      vi.induceVoronioNet();
      Frm.frmVoronoiNetInducer frmVI = new LabSOM2D.Frm.frmVoronoiNetInducer(vi, gslUserControl.net, gslUserControl.X);
      frmVI.Show(this);
      this.Cursor = Cursors.Default;
    }

  }
}
