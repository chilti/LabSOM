namespace LabSOM2D.Ctrl
{
  partial class crtlSOM2D
  {
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(crtlSOM2D));
      this.toolStrip1 = new System.Windows.Forms.ToolStrip();
      this.toolStripSplitButtonNE = new System.Windows.Forms.ToolStripSplitButton();
      this.nE2DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.nE3DToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripDropDownButtonNS = new System.Windows.Forms.ToolStripDropDownButton();
      this.randomToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxNS = new System.Windows.Forms.ToolStripTextBox();
      this.toolStripSplitButton1 = new System.Windows.Forms.ToolStripSplitButton();
      this.basicSOMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.batchSOMToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripButtonInit = new System.Windows.Forms.ToolStripButton();
      this.toolStripButtonParameters = new System.Windows.Forms.ToolStripButton();
      this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
      this.toolStripDropDownButton1 = new System.Windows.Forms.ToolStripDropDownButton();
      this.threadToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.repaintEveryToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxSamplesToRepaint = new System.Windows.Forms.ToolStripTextBox();
      this.rotateDuringTrainingToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
      this.kMeansToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxIterOfKMeans = new System.Windows.Forms.ToolStripTextBox();
      this.toolStripButtonTrain = new System.Windows.Forms.ToolStripButton();
      this.toolStripTextBoxIter = new System.Windows.Forms.ToolStripTextBox();
      this.toolStripButtonStepAll = new System.Windows.Forms.ToolStripButton();
      this.toolStripButtonStepSome = new System.Windows.Forms.ToolStripButton();
      this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
      this.toolStripButtonMix = new System.Windows.Forms.ToolStripButton();
      this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
      this.toolStripButton1 = new System.Windows.Forms.ToolStripButton();
      this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
      this.toolStripTextBoxLevels = new System.Windows.Forms.ToolStripTextBox();
      this.toolStripButton2 = new System.Windows.Forms.ToolStripButton();
      this.toolStripComboBoxMultiSOMLevelSelector = new System.Windows.Forms.ToolStripComboBox();
      this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
      this.toolStripButton3 = new System.Windows.Forms.ToolStripButton();
      this.toolStripTextBoxPower = new System.Windows.Forms.ToolStripTextBox();
      this.statusStrip1 = new System.Windows.Forms.StatusStrip();
      this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
      this.toolStripProgressBar1 = new System.Windows.Forms.ToolStripProgressBar();
      this.contextMenuStripSOM = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.blackWhiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.rGBModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.statusStrip2 = new System.Windows.Forms.StatusStrip();
      this.toolStripStatusLabelBatch = new System.Windows.Forms.ToolStripStatusLabel();
      this.toolStripStatusLabelBatchIteration = new System.Windows.Forms.ToolStripStatusLabel();
      this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
      this.gslUserControl = new CsGLSOM.gsl.GSLUserControl();
      this.toolStrip1.SuspendLayout();
      this.statusStrip1.SuspendLayout();
      this.contextMenuStripSOM.SuspendLayout();
      this.statusStrip2.SuspendLayout();
      this.SuspendLayout();
      // 
      // toolStrip1
      // 
      this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripSplitButtonNE,
            this.toolStripDropDownButtonNS,
            this.toolStripTextBoxNS,
            this.toolStripSplitButton1,
            this.toolStripButtonInit,
            this.toolStripButtonParameters,
            this.toolStripSeparator1,
            this.toolStripDropDownButton1,
            this.toolStripButtonTrain,
            this.toolStripTextBoxIter,
            this.toolStripButtonStepAll,
            this.toolStripButtonStepSome,
            this.toolStripSeparator2,
            this.toolStripButtonMix,
            this.toolStripSeparator3,
            this.toolStripButton1,
            this.toolStripSeparator4,
            this.toolStripTextBoxLevels,
            this.toolStripButton2,
            this.toolStripComboBoxMultiSOMLevelSelector,
            this.toolStripSeparator5,
            this.toolStripButton3,
            this.toolStripTextBoxPower});
      this.toolStrip1.Location = new System.Drawing.Point(0, 0);
      this.toolStrip1.Name = "toolStrip1";
      this.toolStrip1.Size = new System.Drawing.Size(698, 25);
      this.toolStrip1.TabIndex = 1;
      this.toolStrip1.Text = "toolStrip1";
      // 
      // toolStripSplitButtonNE
      // 
      this.toolStripSplitButtonNE.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripSplitButtonNE.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nE2DToolStripMenuItem,
            this.nE3DToolStripMenuItem});
      this.toolStripSplitButtonNE.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripSplitButtonNE.Name = "toolStripSplitButtonNE";
      this.toolStripSplitButtonNE.Size = new System.Drawing.Size(34, 22);
      this.toolStripSplitButtonNE.Text = "IN";
      this.toolStripSplitButtonNE.ToolTipText = "Size of NE & Random";
      // 
      // nE2DToolStripMenuItem
      // 
      this.nE2DToolStripMenuItem.Checked = true;
      this.nE2DToolStripMenuItem.CheckOnClick = true;
      this.nE2DToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.nE2DToolStripMenuItem.Name = "nE2DToolStripMenuItem";
      this.nE2DToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
      this.nE2DToolStripMenuItem.Text = "NE-2D";
      this.nE2DToolStripMenuItem.Click += new System.EventHandler(this.nE2DToolStripMenuItem_Click);
      // 
      // nE3DToolStripMenuItem
      // 
      this.nE3DToolStripMenuItem.CheckOnClick = true;
      this.nE3DToolStripMenuItem.Name = "nE3DToolStripMenuItem";
      this.nE3DToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
      this.nE3DToolStripMenuItem.Text = "NE-3D";
      this.nE3DToolStripMenuItem.Click += new System.EventHandler(this.nE3DToolStripMenuItem_Click);
      // 
      // toolStripDropDownButtonNS
      // 
      this.toolStripDropDownButtonNS.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripDropDownButtonNS.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.randomToolStripMenuItem});
      this.toolStripDropDownButtonNS.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButtonNS.Image")));
      this.toolStripDropDownButtonNS.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripDropDownButtonNS.Name = "toolStripDropDownButtonNS";
      this.toolStripDropDownButtonNS.Size = new System.Drawing.Size(35, 22);
      this.toolStripDropDownButtonNS.Text = "ON";
      // 
      // randomToolStripMenuItem
      // 
      this.randomToolStripMenuItem.CheckOnClick = true;
      this.randomToolStripMenuItem.Name = "randomToolStripMenuItem";
      this.randomToolStripMenuItem.Size = new System.Drawing.Size(113, 22);
      this.randomToolStripMenuItem.Text = "Random";
      // 
      // toolStripTextBoxNS
      // 
      this.toolStripTextBoxNS.Name = "toolStripTextBoxNS";
      this.toolStripTextBoxNS.Size = new System.Drawing.Size(35, 25);
      this.toolStripTextBoxNS.Text = "10";
      this.toolStripTextBoxNS.ToolTipText = "Size of squared map";
      // 
      // toolStripSplitButton1
      // 
      this.toolStripSplitButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripSplitButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.basicSOMToolStripMenuItem,
            this.batchSOMToolStripMenuItem});
      this.toolStripSplitButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripSplitButton1.Image")));
      this.toolStripSplitButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripSplitButton1.Name = "toolStripSplitButton1";
      this.toolStripSplitButton1.Size = new System.Drawing.Size(47, 22);
      this.toolStripSplitButton1.Text = "Type";
      // 
      // basicSOMToolStripMenuItem
      // 
      this.basicSOMToolStripMenuItem.Checked = true;
      this.basicSOMToolStripMenuItem.CheckOnClick = true;
      this.basicSOMToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.basicSOMToolStripMenuItem.Name = "basicSOMToolStripMenuItem";
      this.basicSOMToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
      this.basicSOMToolStripMenuItem.Tag = "";
      this.basicSOMToolStripMenuItem.Text = "Basic SOM";
      this.basicSOMToolStripMenuItem.Click += new System.EventHandler(this.basicSOMToolStripMenuItem_Click);
      // 
      // batchSOMToolStripMenuItem
      // 
      this.batchSOMToolStripMenuItem.CheckOnClick = true;
      this.batchSOMToolStripMenuItem.Name = "batchSOMToolStripMenuItem";
      this.batchSOMToolStripMenuItem.Size = new System.Drawing.Size(126, 22);
      this.batchSOMToolStripMenuItem.Tag = "";
      this.batchSOMToolStripMenuItem.Text = "Batch SOM";
      this.batchSOMToolStripMenuItem.Click += new System.EventHandler(this.batchSOMToolStripMenuItem_Click);
      // 
      // toolStripButtonInit
      // 
      this.toolStripButtonInit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButtonInit.Image = global::LabSOM2D.Properties.Resources.NewDocumentHS;
      this.toolStripButtonInit.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonInit.Name = "toolStripButtonInit";
      this.toolStripButtonInit.Size = new System.Drawing.Size(23, 22);
      this.toolStripButtonInit.Text = "Init the Net";
      this.toolStripButtonInit.ToolTipText = "Init Net";
      this.toolStripButtonInit.Click += new System.EventHandler(this.toolStripButtonInit_Click);
      // 
      // toolStripButtonParameters
      // 
      this.toolStripButtonParameters.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButtonParameters.Image = global::LabSOM2D.Properties.Resources.settings_16;
      this.toolStripButtonParameters.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonParameters.Name = "toolStripButtonParameters";
      this.toolStripButtonParameters.Size = new System.Drawing.Size(23, 22);
      this.toolStripButtonParameters.Text = "Configure Training Parameters";
      this.toolStripButtonParameters.ToolTipText = "SOM Parameters";
      this.toolStripButtonParameters.Click += new System.EventHandler(this.toolStripButtonParameters_Click);
      // 
      // toolStripSeparator1
      // 
      this.toolStripSeparator1.Name = "toolStripSeparator1";
      this.toolStripSeparator1.Size = new System.Drawing.Size(6, 25);
      // 
      // toolStripDropDownButton1
      // 
      this.toolStripDropDownButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripDropDownButton1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.threadToolStripMenuItem,
            this.repaintEveryToolStripMenuItem,
            this.rotateDuringTrainingToolStripMenuItem1,
            this.kMeansToolStripMenuItem});
      this.toolStripDropDownButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripDropDownButton1.Image")));
      this.toolStripDropDownButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripDropDownButton1.Name = "toolStripDropDownButton1";
      this.toolStripDropDownButton1.Size = new System.Drawing.Size(58, 22);
      this.toolStripDropDownButton1.Text = "Training";
      this.toolStripDropDownButton1.ToolTipText = "Training Options";
      // 
      // threadToolStripMenuItem
      // 
      this.threadToolStripMenuItem.CheckOnClick = true;
      this.threadToolStripMenuItem.Name = "threadToolStripMenuItem";
      this.threadToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
      this.threadToolStripMenuItem.Text = "Create new Thread";
      this.threadToolStripMenuItem.ToolTipText = "If you mant a new thread for training. This will not draw the evolution.";
      // 
      // repaintEveryToolStripMenuItem
      // 
      this.repaintEveryToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxSamplesToRepaint});
      this.repaintEveryToolStripMenuItem.Name = "repaintEveryToolStripMenuItem";
      this.repaintEveryToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
      this.repaintEveryToolStripMenuItem.Text = "Repaint every";
      // 
      // toolStripTextBoxSamplesToRepaint
      // 
      this.toolStripTextBoxSamplesToRepaint.Name = "toolStripTextBoxSamplesToRepaint";
      this.toolStripTextBoxSamplesToRepaint.Size = new System.Drawing.Size(100, 21);
      this.toolStripTextBoxSamplesToRepaint.Text = "1000";
      this.toolStripTextBoxSamplesToRepaint.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.toolStripTextBoxSamplesToRepaint_KeyPress);
      // 
      // rotateDuringTrainingToolStripMenuItem1
      // 
      this.rotateDuringTrainingToolStripMenuItem1.CheckOnClick = true;
      this.rotateDuringTrainingToolStripMenuItem1.Name = "rotateDuringTrainingToolStripMenuItem1";
      this.rotateDuringTrainingToolStripMenuItem1.Size = new System.Drawing.Size(182, 22);
      this.rotateDuringTrainingToolStripMenuItem1.Text = "Rotate During Training";
      this.rotateDuringTrainingToolStripMenuItem1.Click += new System.EventHandler(this.rotateDuringTrainingToolStripMenuItem1_Click);
      // 
      // kMeansToolStripMenuItem
      // 
      this.kMeansToolStripMenuItem.CheckOnClick = true;
      this.kMeansToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxIterOfKMeans});
      this.kMeansToolStripMenuItem.Name = "kMeansToolStripMenuItem";
      this.kMeansToolStripMenuItem.Size = new System.Drawing.Size(182, 22);
      this.kMeansToolStripMenuItem.Text = "K-Means";
      this.kMeansToolStripMenuItem.CheckStateChanged += new System.EventHandler(this.kMeansToolStripMenuItem_CheckStateChanged);
      // 
      // toolStripTextBoxIterOfKMeans
      // 
      this.toolStripTextBoxIterOfKMeans.Name = "toolStripTextBoxIterOfKMeans";
      this.toolStripTextBoxIterOfKMeans.Size = new System.Drawing.Size(100, 21);
      this.toolStripTextBoxIterOfKMeans.Text = "2";
      this.toolStripTextBoxIterOfKMeans.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.toolStripTextBoxIterOfKMeans_KeyPress);
      // 
      // toolStripButtonTrain
      // 
      this.toolStripButtonTrain.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButtonTrain.Image = global::LabSOM2D.Properties.Resources.PlayHS;
      this.toolStripButtonTrain.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonTrain.Name = "toolStripButtonTrain";
      this.toolStripButtonTrain.Size = new System.Drawing.Size(23, 22);
      this.toolStripButtonTrain.Text = "Run all iterations";
      this.toolStripButtonTrain.ToolTipText = "Train";
      this.toolStripButtonTrain.Click += new System.EventHandler(this.toolStripButtonTrain_Click);
      // 
      // toolStripTextBoxIter
      // 
      this.toolStripTextBoxIter.Name = "toolStripTextBoxIter";
      this.toolStripTextBoxIter.Size = new System.Drawing.Size(50, 25);
      this.toolStripTextBoxIter.Text = "50000";
      this.toolStripTextBoxIter.ToolTipText = "Total Iterations";
      // 
      // toolStripButtonStepAll
      // 
      this.toolStripButtonStepAll.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButtonStepAll.Image = global::LabSOM2D.Properties.Resources.Adel;
      this.toolStripButtonStepAll.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonStepAll.Name = "toolStripButtonStepAll";
      this.toolStripButtonStepAll.Size = new System.Drawing.Size(23, 22);
      this.toolStripButtonStepAll.Text = "Batch Step";
      this.toolStripButtonStepAll.Click += new System.EventHandler(this.toolStripButtonStepAll_Click);
      // 
      // toolStripButtonStepSome
      // 
      this.toolStripButtonStepSome.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButtonStepSome.Image = global::LabSOM2D.Properties.Resources.Adel2;
      this.toolStripButtonStepSome.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonStepSome.Name = "toolStripButtonStepSome";
      this.toolStripButtonStepSome.Size = new System.Drawing.Size(23, 22);
      this.toolStripButtonStepSome.Text = "Step of: ";
      this.toolStripButtonStepSome.Click += new System.EventHandler(this.toolStripButtonStepSome_Click);
      // 
      // toolStripSeparator2
      // 
      this.toolStripSeparator2.Name = "toolStripSeparator2";
      this.toolStripSeparator2.Size = new System.Drawing.Size(6, 25);
      // 
      // toolStripButtonMix
      // 
      this.toolStripButtonMix.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripButtonMix.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButtonMix.Image")));
      this.toolStripButtonMix.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButtonMix.Name = "toolStripButtonMix";
      this.toolStripButtonMix.Size = new System.Drawing.Size(27, 22);
      this.toolStripButtonMix.Text = "Mix";
      this.toolStripButtonMix.ToolTipText = "Mix Data";
      this.toolStripButtonMix.Click += new System.EventHandler(this.toolStripButtonMix_Click);
      // 
      // toolStripSeparator3
      // 
      this.toolStripSeparator3.Name = "toolStripSeparator3";
      this.toolStripSeparator3.Size = new System.Drawing.Size(6, 25);
      // 
      // toolStripButton1
      // 
      this.toolStripButton1.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
      this.toolStripButton1.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton1.Image")));
      this.toolStripButton1.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButton1.Name = "toolStripButton1";
      this.toolStripButton1.Size = new System.Drawing.Size(23, 22);
      this.toolStripButton1.ToolTipText = "Save Image";
      this.toolStripButton1.Click += new System.EventHandler(this.toolStripButton1_Click);
      // 
      // toolStripSeparator4
      // 
      this.toolStripSeparator4.Name = "toolStripSeparator4";
      this.toolStripSeparator4.Size = new System.Drawing.Size(6, 25);
      // 
      // toolStripTextBoxLevels
      // 
      this.toolStripTextBoxLevels.AutoSize = false;
      this.toolStripTextBoxLevels.Name = "toolStripTextBoxLevels";
      this.toolStripTextBoxLevels.Size = new System.Drawing.Size(25, 25);
      this.toolStripTextBoxLevels.Text = "6";
      this.toolStripTextBoxLevels.ToolTipText = "Levels of MultiSOM";
      // 
      // toolStripButton2
      // 
      this.toolStripButton2.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripButton2.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton2.Image")));
      this.toolStripButton2.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButton2.Name = "toolStripButton2";
      this.toolStripButton2.Size = new System.Drawing.Size(55, 22);
      this.toolStripButton2.Text = "MultiSOM";
      this.toolStripButton2.Click += new System.EventHandler(this.toolStripButton2_Click);
      // 
      // toolStripComboBoxMultiSOMLevelSelector
      // 
      this.toolStripComboBoxMultiSOMLevelSelector.AutoSize = false;
      this.toolStripComboBoxMultiSOMLevelSelector.Name = "toolStripComboBoxMultiSOMLevelSelector";
      this.toolStripComboBoxMultiSOMLevelSelector.Size = new System.Drawing.Size(35, 21);
      this.toolStripComboBoxMultiSOMLevelSelector.ToolTipText = "Level Selector";
      this.toolStripComboBoxMultiSOMLevelSelector.SelectedIndexChanged += new System.EventHandler(this.toolStripComboBoxMultiSOMLevelSelector_SelectedIndexChanged);
      // 
      // toolStripSeparator5
      // 
      this.toolStripSeparator5.Name = "toolStripSeparator5";
      this.toolStripSeparator5.Size = new System.Drawing.Size(6, 25);
      // 
      // toolStripButton3
      // 
      this.toolStripButton3.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
      this.toolStripButton3.Image = ((System.Drawing.Image)(resources.GetObject("toolStripButton3.Image")));
      this.toolStripButton3.ImageTransparentColor = System.Drawing.Color.Magenta;
      this.toolStripButton3.Name = "toolStripButton3";
      this.toolStripButton3.Size = new System.Drawing.Size(23, 22);
      this.toolStripButton3.Text = "IV";
      this.toolStripButton3.Click += new System.EventHandler(this.toolStripButton3_Click);
      // 
      // toolStripTextBoxPower
      // 
      this.toolStripTextBoxPower.AutoSize = false;
      this.toolStripTextBoxPower.Name = "toolStripTextBoxPower";
      this.toolStripTextBoxPower.Size = new System.Drawing.Size(25, 25);
      this.toolStripTextBoxPower.Text = "20";
      this.toolStripTextBoxPower.ToolTipText = "Levels of MultiSOM";
      // 
      // statusStrip1
      // 
      this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.toolStripProgressBar1});
      this.statusStrip1.Location = new System.Drawing.Point(0, 469);
      this.statusStrip1.Name = "statusStrip1";
      this.statusStrip1.Size = new System.Drawing.Size(698, 22);
      this.statusStrip1.TabIndex = 3;
      this.statusStrip1.Text = "statusStrip1";
      this.statusStrip1.Visible = false;
      // 
      // toolStripStatusLabel1
      // 
      this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
      this.toolStripStatusLabel1.Size = new System.Drawing.Size(38, 17);
      this.toolStripStatusLabel1.Text = "Ready";
      // 
      // toolStripProgressBar1
      // 
      this.toolStripProgressBar1.Name = "toolStripProgressBar1";
      this.toolStripProgressBar1.Size = new System.Drawing.Size(100, 16);
      // 
      // contextMenuStripSOM
      // 
      this.contextMenuStripSOM.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.blackWhiteToolStripMenuItem,
            this.rGBModeToolStripMenuItem});
      this.contextMenuStripSOM.Name = "contextMenuStripSOM";
      this.contextMenuStripSOM.Size = new System.Drawing.Size(137, 48);
      // 
      // blackWhiteToolStripMenuItem
      // 
      this.blackWhiteToolStripMenuItem.Checked = true;
      this.blackWhiteToolStripMenuItem.CheckOnClick = true;
      this.blackWhiteToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.blackWhiteToolStripMenuItem.Name = "blackWhiteToolStripMenuItem";
      this.blackWhiteToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
      this.blackWhiteToolStripMenuItem.Text = "Black | White";
      this.blackWhiteToolStripMenuItem.ToolTipText = "UnChecked = Black, Checked = White";
      this.blackWhiteToolStripMenuItem.Click += new System.EventHandler(this.blackWhiteToolStripMenuItem_Click);
      // 
      // rGBModeToolStripMenuItem
      // 
      this.rGBModeToolStripMenuItem.CheckOnClick = true;
      this.rGBModeToolStripMenuItem.Name = "rGBModeToolStripMenuItem";
      this.rGBModeToolStripMenuItem.Size = new System.Drawing.Size(136, 22);
      this.rGBModeToolStripMenuItem.Text = "RGB Mode";
      this.rGBModeToolStripMenuItem.Click += new System.EventHandler(this.rGBModeToolStripMenuItem_Click);
      // 
      // statusStrip2
      // 
      this.statusStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelBatch,
            this.toolStripStatusLabelBatchIteration});
      this.statusStrip2.Location = new System.Drawing.Point(0, 469);
      this.statusStrip2.Name = "statusStrip2";
      this.statusStrip2.Size = new System.Drawing.Size(698, 22);
      this.statusStrip2.TabIndex = 4;
      this.statusStrip2.Text = "statusStrip2";
      // 
      // toolStripStatusLabelBatch
      // 
      this.toolStripStatusLabelBatch.Name = "toolStripStatusLabelBatch";
      this.toolStripStatusLabelBatch.Size = new System.Drawing.Size(79, 17);
      this.toolStripStatusLabelBatch.Text = "Batch Iteration";
      // 
      // toolStripStatusLabelBatchIteration
      // 
      this.toolStripStatusLabelBatchIteration.AutoSize = false;
      this.toolStripStatusLabelBatchIteration.Name = "toolStripStatusLabelBatchIteration";
      this.toolStripStatusLabelBatchIteration.Size = new System.Drawing.Size(45, 17);
      this.toolStripStatusLabelBatchIteration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
      // 
      // saveFileDialog1
      // 
      this.saveFileDialog1.DefaultExt = "bmp";
      this.saveFileDialog1.FileName = "som";
      this.saveFileDialog1.Title = "Save Image";
      // 
      // gslUserControl
      // 
      this.gslUserControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.gslUserControl.B_W = true;
      this.gslUserControl.ContextMenuStrip = this.contextMenuStripSOM;
      this.gslUserControl.Location = new System.Drawing.Point(3, 28);
      this.gslUserControl.MoreThan3Components = false;
      this.gslUserControl.Name = "gslUserControl";
      this.gslUserControl.RGBMode = false;
      this.gslUserControl.RotateDuringTraining = false;
      this.gslUserControl.Size = new System.Drawing.Size(692, 438);
      this.gslUserControl.TabIndex = 2;
      // 
      // crtlSOM2D
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.statusStrip2);
      this.Controls.Add(this.gslUserControl);
      this.Controls.Add(this.statusStrip1);
      this.Controls.Add(this.toolStrip1);
      this.DoubleBuffered = true;
      this.Name = "crtlSOM2D";
      this.Size = new System.Drawing.Size(698, 491);
      this.toolStrip1.ResumeLayout(false);
      this.toolStrip1.PerformLayout();
      this.statusStrip1.ResumeLayout(false);
      this.statusStrip1.PerformLayout();
      this.contextMenuStripSOM.ResumeLayout(false);
      this.statusStrip2.ResumeLayout(false);
      this.statusStrip2.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ToolStrip toolStrip1;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxNS;
    private System.Windows.Forms.ToolStripSplitButton toolStripSplitButtonNE;
    private System.Windows.Forms.ToolStripMenuItem nE2DToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem nE3DToolStripMenuItem;
    private System.Windows.Forms.ToolStripButton toolStripButtonInit;
    private System.Windows.Forms.ToolStripButton toolStripButtonParameters;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxIter;
    private System.Windows.Forms.ToolStripButton toolStripButtonTrain;
    private System.Windows.Forms.ToolStripButton toolStripButtonStepAll;
    private System.Windows.Forms.ToolStripButton toolStripButtonStepSome;
    private CsGLSOM.gsl.GSLUserControl gslUserControl;
    private System.Windows.Forms.StatusStrip statusStrip1;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
    private System.Windows.Forms.ToolStripProgressBar toolStripProgressBar1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    private System.Windows.Forms.ToolStripButton toolStripButtonMix;
    private System.Windows.Forms.ContextMenuStrip contextMenuStripSOM;
    private System.Windows.Forms.ToolStripMenuItem blackWhiteToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem rGBModeToolStripMenuItem;
    private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButtonNS;
    private System.Windows.Forms.ToolStripMenuItem randomToolStripMenuItem;
    private System.Windows.Forms.ToolStripDropDownButton toolStripDropDownButton1;
    private System.Windows.Forms.ToolStripMenuItem threadToolStripMenuItem;
    private System.Windows.Forms.StatusStrip statusStrip2;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelBatch;
    private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelBatchIteration;
    private System.Windows.Forms.ToolStripMenuItem repaintEveryToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxSamplesToRepaint;
    private System.Windows.Forms.ToolStripMenuItem rotateDuringTrainingToolStripMenuItem1;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    private System.Windows.Forms.ToolStripButton toolStripButton1;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.ToolStripSplitButton toolStripSplitButton1;
    private System.Windows.Forms.ToolStripMenuItem basicSOMToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem batchSOMToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem kMeansToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxIterOfKMeans;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    private System.Windows.Forms.ToolStripButton toolStripButton2;
    private System.Windows.Forms.ToolStripComboBox toolStripComboBoxMultiSOMLevelSelector;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxLevels;
    private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
    private System.Windows.Forms.ToolStripButton toolStripButton3;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxPower;

  }
}
