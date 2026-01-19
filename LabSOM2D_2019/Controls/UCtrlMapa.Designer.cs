namespace LabSOM2D.Controls
{
  partial class UCtrlMapa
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
      this.colorDialog = new System.Windows.Forms.ColorDialog();
      this.lbNombreMapa = new System.Windows.Forms.Label();
      this.lbMin = new System.Windows.Forms.Label();
      this.lbMax = new System.Windows.Forms.Label();
      this.contextMenuStripMapa = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.selectionModeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.labelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.neuronToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.multipleSelectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.saveImageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.clearSelectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.whiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.blueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.greyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.strokeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.opacityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.minOpacityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxMinOpacity = new System.Windows.Forms.ToolStripTextBox();
      this.clusterBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.labelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.drawLabelsToolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
      this.newLineForSpacesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.newLineForDiagonalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.fontToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.lettersOnlyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.logarithmToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.meanUMatrixToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.blackBackToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.fontDialog1 = new System.Windows.Forms.FontDialog();
      this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
      this.umatrixBasedToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
      this.uCtrlBarraCromatica = new ComponentesGraficosWPF.UCtrlBarraComponentes();
      this.control = new System.Windows.Forms.Integration.ElementHost();
      this.uCtrlMallaHexagonal = new ComponentesGraficosWPF.UCtrlMallaHexagonal();
      this.contextMenuStripMapa.SuspendLayout();
      this.SuspendLayout();
      // 
      // lbNombreMapa
      // 
      this.lbNombreMapa.Anchor = System.Windows.Forms.AnchorStyles.Top;
      this.lbNombreMapa.AutoSize = true;
      this.lbNombreMapa.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbNombreMapa.ForeColor = System.Drawing.SystemColors.ActiveCaption;
      this.lbNombreMapa.Location = new System.Drawing.Point(152, 2);
      this.lbNombreMapa.Name = "lbNombreMapa";
      this.lbNombreMapa.Size = new System.Drawing.Size(47, 17);
      this.lbNombreMapa.TabIndex = 6;
      this.lbNombreMapa.Text = "Mapa";
      // 
      // lbMin
      // 
      this.lbMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMin.Location = new System.Drawing.Point(3, 381);
      this.lbMin.Name = "lbMin";
      this.lbMin.Size = new System.Drawing.Size(31, 13);
      this.lbMin.TabIndex = 7;
      this.lbMin.Text = "Min";
      // 
      // lbMax
      // 
      this.lbMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.lbMax.Location = new System.Drawing.Point(293, 380);
      this.lbMax.Name = "lbMax";
      this.lbMax.Size = new System.Drawing.Size(30, 14);
      this.lbMax.TabIndex = 8;
      this.lbMax.Text = "Max";
      // 
      // contextMenuStripMapa
      // 
      this.contextMenuStripMapa.ImageScalingSize = new System.Drawing.Size(20, 20);
      this.contextMenuStripMapa.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.selectionModeToolStripMenuItem,
            this.multipleSelectionToolStripMenuItem,
            this.saveImageToolStripMenuItem,
            this.clearSelectionToolStripMenuItem,
            this.whiteToolStripMenuItem,
            this.blueToolStripMenuItem,
            this.greyToolStripMenuItem,
            this.strokeToolStripMenuItem,
            this.opacityToolStripMenuItem,
            this.labelsToolStripMenuItem,
            this.logarithmToolStripMenuItem,
            this.meanUMatrixToolStripMenuItem,
            this.blackBackToolStripMenuItem});
      this.contextMenuStripMapa.Name = "contextMenuStripMapa";
      this.contextMenuStripMapa.Size = new System.Drawing.Size(181, 312);
      // 
      // selectionModeToolStripMenuItem
      // 
      this.selectionModeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labelToolStripMenuItem,
            this.neuronToolStripMenuItem});
      this.selectionModeToolStripMenuItem.Name = "selectionModeToolStripMenuItem";
      this.selectionModeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.selectionModeToolStripMenuItem.Text = "Selection mode";
      // 
      // labelToolStripMenuItem
      // 
      this.labelToolStripMenuItem.CheckOnClick = true;
      this.labelToolStripMenuItem.Enabled = false;
      this.labelToolStripMenuItem.Name = "labelToolStripMenuItem";
      this.labelToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
      this.labelToolStripMenuItem.Text = "Label";
      // 
      // neuronToolStripMenuItem
      // 
      this.neuronToolStripMenuItem.Checked = true;
      this.neuronToolStripMenuItem.CheckOnClick = true;
      this.neuronToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.neuronToolStripMenuItem.Enabled = false;
      this.neuronToolStripMenuItem.Name = "neuronToolStripMenuItem";
      this.neuronToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
      this.neuronToolStripMenuItem.Text = "Neuron";
      // 
      // multipleSelectionToolStripMenuItem
      // 
      this.multipleSelectionToolStripMenuItem.CheckOnClick = true;
      this.multipleSelectionToolStripMenuItem.Name = "multipleSelectionToolStripMenuItem";
      this.multipleSelectionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.multipleSelectionToolStripMenuItem.Text = "Multiple selection";
      this.multipleSelectionToolStripMenuItem.Click += new System.EventHandler(this.multipleSelectionToolStripMenuItem_Click);
      // 
      // saveImageToolStripMenuItem
      // 
      this.saveImageToolStripMenuItem.Name = "saveImageToolStripMenuItem";
      this.saveImageToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.saveImageToolStripMenuItem.Text = "Save Image";
      this.saveImageToolStripMenuItem.Click += new System.EventHandler(this.saveImageToolStripMenuItem_Click);
      // 
      // clearSelectionToolStripMenuItem
      // 
      this.clearSelectionToolStripMenuItem.Name = "clearSelectionToolStripMenuItem";
      this.clearSelectionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.clearSelectionToolStripMenuItem.Text = "Clear selection";
      this.clearSelectionToolStripMenuItem.Click += new System.EventHandler(this.clearSelectionToolStripMenuItem_Click);
      // 
      // whiteToolStripMenuItem
      // 
      this.whiteToolStripMenuItem.CheckOnClick = true;
      this.whiteToolStripMenuItem.Name = "whiteToolStripMenuItem";
      this.whiteToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.whiteToolStripMenuItem.Text = "White";
      this.whiteToolStripMenuItem.Click += new System.EventHandler(this.WhiteToolStripMenuItem_Click);
      // 
      // blueToolStripMenuItem
      // 
      this.blueToolStripMenuItem.CheckOnClick = true;
      this.blueToolStripMenuItem.Name = "blueToolStripMenuItem";
      this.blueToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.blueToolStripMenuItem.Text = "Blue";
      this.blueToolStripMenuItem.Click += new System.EventHandler(this.blueToolStripMenuItem_Click);
      // 
      // greyToolStripMenuItem
      // 
      this.greyToolStripMenuItem.CheckOnClick = true;
      this.greyToolStripMenuItem.Name = "greyToolStripMenuItem";
      this.greyToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.greyToolStripMenuItem.Text = "Grey";
      this.greyToolStripMenuItem.Click += new System.EventHandler(this.greyToolStripMenuItem_Click);
      // 
      // strokeToolStripMenuItem
      // 
      this.strokeToolStripMenuItem.CheckOnClick = true;
      this.strokeToolStripMenuItem.Name = "strokeToolStripMenuItem";
      this.strokeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.strokeToolStripMenuItem.Text = "Stroke";
      this.strokeToolStripMenuItem.Click += new System.EventHandler(this.strokeToolStripMenuItem_Click);
      // 
      // opacityToolStripMenuItem
      // 
      this.opacityToolStripMenuItem.CheckOnClick = true;
      this.opacityToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.minOpacityToolStripMenuItem,
            this.toolStripTextBoxMinOpacity,
            this.clusterBToolStripMenuItem,
            this.umatrixBasedToolStripMenuItem});
      this.opacityToolStripMenuItem.Name = "opacityToolStripMenuItem";
      this.opacityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.opacityToolStripMenuItem.Text = "Opacity";
      this.opacityToolStripMenuItem.Click += new System.EventHandler(this.opacityToolStripMenuItem_Click);
      // 
      // minOpacityToolStripMenuItem
      // 
      this.minOpacityToolStripMenuItem.Name = "minOpacityToolStripMenuItem";
      this.minOpacityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.minOpacityToolStripMenuItem.Text = "Min opacity[0-1]";
      // 
      // toolStripTextBoxMinOpacity
      // 
      this.toolStripTextBoxMinOpacity.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBoxMinOpacity.Name = "toolStripTextBoxMinOpacity";
      this.toolStripTextBoxMinOpacity.Size = new System.Drawing.Size(100, 23);
      this.toolStripTextBoxMinOpacity.Text = "0.9";
      this.toolStripTextBoxMinOpacity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.toolStripTextBoxMinOpacity_KeyPress);
      // 
      // clusterBToolStripMenuItem
      // 
      this.clusterBToolStripMenuItem.CheckOnClick = true;
      this.clusterBToolStripMenuItem.Name = "clusterBToolStripMenuItem";
      this.clusterBToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.clusterBToolStripMenuItem.Text = "Cluster Based";
      this.clusterBToolStripMenuItem.Click += new System.EventHandler(this.clusterBToolStripMenuItem_Click);
      // 
      // labelsToolStripMenuItem
      // 
      this.labelsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.drawLabelsToolStripMenuItem1,
            this.newLineForSpacesToolStripMenuItem,
            this.newLineForDiagonalToolStripMenuItem,
            this.fontToolStripMenuItem,
            this.lettersOnlyToolStripMenuItem});
      this.labelsToolStripMenuItem.Name = "labelsToolStripMenuItem";
      this.labelsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.labelsToolStripMenuItem.Text = "Labels";
      this.labelsToolStripMenuItem.Click += new System.EventHandler(this.LabelsToolStripMenuItem_Click);
      // 
      // drawLabelsToolStripMenuItem1
      // 
      this.drawLabelsToolStripMenuItem1.CheckOnClick = true;
      this.drawLabelsToolStripMenuItem1.Name = "drawLabelsToolStripMenuItem1";
      this.drawLabelsToolStripMenuItem1.Size = new System.Drawing.Size(190, 22);
      this.drawLabelsToolStripMenuItem1.Text = "Draw Labels";
      this.drawLabelsToolStripMenuItem1.Click += new System.EventHandler(this.drawLabelsToolStripMenuItem1_Click);
      // 
      // newLineForSpacesToolStripMenuItem
      // 
      this.newLineForSpacesToolStripMenuItem.CheckOnClick = true;
      this.newLineForSpacesToolStripMenuItem.Name = "newLineForSpacesToolStripMenuItem";
      this.newLineForSpacesToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
      this.newLineForSpacesToolStripMenuItem.Text = "New Line for spaces";
      this.newLineForSpacesToolStripMenuItem.Click += new System.EventHandler(this.newLineForSpacesToolStripMenuItem_Click);
      // 
      // newLineForDiagonalToolStripMenuItem
      // 
      this.newLineForDiagonalToolStripMenuItem.CheckOnClick = true;
      this.newLineForDiagonalToolStripMenuItem.Name = "newLineForDiagonalToolStripMenuItem";
      this.newLineForDiagonalToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
      this.newLineForDiagonalToolStripMenuItem.Text = "New Line for diagonal";
      this.newLineForDiagonalToolStripMenuItem.Click += new System.EventHandler(this.newLineForDiagonalToolStripMenuItem_Click);
      // 
      // fontToolStripMenuItem
      // 
      this.fontToolStripMenuItem.Name = "fontToolStripMenuItem";
      this.fontToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
      this.fontToolStripMenuItem.Text = "Font";
      this.fontToolStripMenuItem.Click += new System.EventHandler(this.fontToolStripMenuItem_Click);
      // 
      // lettersOnlyToolStripMenuItem
      // 
      this.lettersOnlyToolStripMenuItem.CheckOnClick = true;
      this.lettersOnlyToolStripMenuItem.Name = "lettersOnlyToolStripMenuItem";
      this.lettersOnlyToolStripMenuItem.Size = new System.Drawing.Size(190, 22);
      this.lettersOnlyToolStripMenuItem.Text = "3 letters only";
      this.lettersOnlyToolStripMenuItem.Click += new System.EventHandler(this.lettersOnlyToolStripMenuItem_Click);
      // 
      // logarithmToolStripMenuItem
      // 
      this.logarithmToolStripMenuItem.CheckOnClick = true;
      this.logarithmToolStripMenuItem.Name = "logarithmToolStripMenuItem";
      this.logarithmToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.logarithmToolStripMenuItem.Text = "Logarithm";
      this.logarithmToolStripMenuItem.Click += new System.EventHandler(this.LogarithmToolStripMenuItem_Click);
      // 
      // meanUMatrixToolStripMenuItem
      // 
      this.meanUMatrixToolStripMenuItem.CheckOnClick = true;
      this.meanUMatrixToolStripMenuItem.Name = "meanUMatrixToolStripMenuItem";
      this.meanUMatrixToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.meanUMatrixToolStripMenuItem.Text = "Mean UMatrix";
      this.meanUMatrixToolStripMenuItem.Click += new System.EventHandler(this.meanUMatrixToolStripMenuItem_Click);
      // 
      // blackBackToolStripMenuItem
      // 
      this.blackBackToolStripMenuItem.CheckOnClick = true;
      this.blackBackToolStripMenuItem.Name = "blackBackToolStripMenuItem";
      this.blackBackToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.blackBackToolStripMenuItem.Text = "Black Background";
      this.blackBackToolStripMenuItem.Click += new System.EventHandler(this.blackBackToolStripMenuItem_Click);
      // 
      // fontDialog1
      // 
      this.fontDialog1.Font = new System.Drawing.Font("Arial", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.fontDialog1.ShowColor = true;
      // 
      // saveFileDialog1
      // 
      this.saveFileDialog1.DefaultExt = "png";
      // 
      // umatrixBasedToolStripMenuItem
      // 
      this.umatrixBasedToolStripMenuItem.CheckOnClick = true;
      this.umatrixBasedToolStripMenuItem.Name = "umatrixBasedToolStripMenuItem";
      this.umatrixBasedToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.umatrixBasedToolStripMenuItem.Text = "Umatrix based";
      this.umatrixBasedToolStripMenuItem.Click += new System.EventHandler(this.umatrixBasedToolStripMenuItem_Click);
      // 
      // elementHost1
      // 
      this.elementHost1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.elementHost1.Location = new System.Drawing.Point(5, 347);
      this.elementHost1.Name = "elementHost1";
      this.elementHost1.Size = new System.Drawing.Size(289, 23);
      this.elementHost1.TabIndex = 9;
      this.elementHost1.Text = "elementHost1";
      this.elementHost1.Child = this.uCtrlBarraCromatica;
      // 
      // control
      // 
      this.control.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.control.BackColor = System.Drawing.Color.White;
      this.control.Location = new System.Drawing.Point(3, 22);
      this.control.Name = "control";
      this.control.Size = new System.Drawing.Size(344, 320);
      this.control.TabIndex = 2;
      this.control.Child = this.uCtrlMallaHexagonal;
      // 
      // UCtrlMapa
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
      this.ContextMenuStrip = this.contextMenuStripMapa;
      this.Controls.Add(this.elementHost1);
      this.Controls.Add(this.lbMax);
      this.Controls.Add(this.lbMin);
      this.Controls.Add(this.lbNombreMapa);
      this.Controls.Add(this.control);
      this.Name = "UCtrlMapa";
      this.Size = new System.Drawing.Size(350, 398);
      this.Load += new System.EventHandler(this.UCtrlMapa_Load);
      this.contextMenuStripMapa.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ColorDialog colorDialog;
    private System.Windows.Forms.Integration.ElementHost control;
    private ComponentesGraficosWPF.UCtrlMallaHexagonal uCtrlMallaHexagonal;
    private System.Windows.Forms.Label lbNombreMapa;
    private System.Windows.Forms.Label lbMin;
    private System.Windows.Forms.Label lbMax;
    private System.Windows.Forms.ContextMenuStrip contextMenuStripMapa;
    private System.Windows.Forms.ToolStripMenuItem selectionModeToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem labelToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem neuronToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem multipleSelectionToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem clearSelectionToolStripMenuItem;
    private System.Windows.Forms.FontDialog fontDialog1;
    private System.Windows.Forms.ToolStripMenuItem saveImageToolStripMenuItem;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.ToolStripMenuItem greyToolStripMenuItem;
    private System.Windows.Forms.Integration.ElementHost elementHost1;
    private ComponentesGraficosWPF.UCtrlBarraComponentes uCtrlBarraCromatica;
    private System.Windows.Forms.ToolStripMenuItem strokeToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem opacityToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem minOpacityToolStripMenuItem;
      private System.Windows.Forms.ToolStripTextBox toolStripTextBoxMinOpacity;
      private System.Windows.Forms.ToolStripMenuItem labelsToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem newLineForSpacesToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem drawLabelsToolStripMenuItem1;
      private System.Windows.Forms.ToolStripMenuItem fontToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem clusterBToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem whiteToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem logarithmToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem blueToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem meanUMatrixToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem newLineForDiagonalToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem blackBackToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem lettersOnlyToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem umatrixBasedToolStripMenuItem;
  }
}
