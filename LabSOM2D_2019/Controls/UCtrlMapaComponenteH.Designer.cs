namespace LabSOM2D.Controls
{
  partial class UCtrlMapaComponenteH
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
      this.lbMax = new System.Windows.Forms.Label();
      this.lbMin = new System.Windows.Forms.Label();
      this.lbNombreComponente = new System.Windows.Forms.Label();
      this.guardarImagenToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.multipleSelectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.clearSelectionToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.gradientDrawingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.logToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.invertColorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.opacityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.minOpacityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxMinOpacity = new System.Windows.Forms.ToolStripTextBox();
      this.drawLabelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.lettesOnlyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.labelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.whiteCeroValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.chromaticBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.noDecimalsInBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripMenuItemNoDecimales = new System.Windows.Forms.ToolStripTextBox();
      this.weigthsAndAVGReferenciaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBox_Referencia = new System.Windows.Forms.ToolStripTextBox();
      this.dataReferenceLabelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxOriginalData = new System.Windows.Forms.ToolStripTextBox();
      this.manualRangeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBoxManualRange = new System.Windows.Forms.ToolStripTextBox();
      this.multiplyBy100ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.customColorsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.lowerColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.middleColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.upperColorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.blackBackgroundToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.lbMedio = new System.Windows.Forms.Label();
      this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
      this.toolTip2 = new System.Windows.Forms.ToolTip(this.components);
      this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
      this.uCtrlMallaHexagonal1 = new ComponentesGraficosWPF.UCtrlMallaHexagonal();
      this.elementHost2 = new System.Windows.Forms.Integration.ElementHost();
      this.uCtrlBarraComponentes1 = new ComponentesGraficosWPF.UCtrlBarraComponentes();
      this.colorDialog1 = new System.Windows.Forms.ColorDialog();
      this.contextMenuStrip1.SuspendLayout();
      this.SuspendLayout();
      // 
      // lbMax
      // 
      this.lbMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMax.AutoSize = true;
      this.lbMax.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMax.Location = new System.Drawing.Point(376, 437);
      this.lbMax.Name = "lbMax";
      this.lbMax.Size = new System.Drawing.Size(0, 25);
      this.lbMax.TabIndex = 3;
      // 
      // lbMin
      // 
      this.lbMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMin.AutoSize = true;
      this.lbMin.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMin.Location = new System.Drawing.Point(5, 437);
      this.lbMin.Name = "lbMin";
      this.lbMin.Size = new System.Drawing.Size(0, 25);
      this.lbMin.TabIndex = 4;
      // 
      // lbNombreComponente
      // 
      this.lbNombreComponente.AutoSize = true;
      this.lbNombreComponente.Font = new System.Drawing.Font("Times New Roman", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbNombreComponente.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
      this.lbNombreComponente.Location = new System.Drawing.Point(8, 1);
      this.lbNombreComponente.Name = "lbNombreComponente";
      this.lbNombreComponente.Size = new System.Drawing.Size(135, 27);
      this.lbNombreComponente.TabIndex = 5;
      this.lbNombreComponente.Text = "Componente";
      // 
      // guardarImagenToolStripMenuItem
      // 
      this.guardarImagenToolStripMenuItem.Name = "guardarImagenToolStripMenuItem";
      this.guardarImagenToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.guardarImagenToolStripMenuItem.Text = "Save image";
      this.guardarImagenToolStripMenuItem.Click += new System.EventHandler(this.guardarImagenToolStripMenuItem_Click);
      // 
      // contextMenuStrip1
      // 
      this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
      this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.multipleSelectionToolStripMenuItem,
            this.clearSelectionToolStripMenuItem,
            this.guardarImagenToolStripMenuItem,
            this.gradientDrawingToolStripMenuItem,
            this.logToolStripMenuItem,
            this.invertColorsToolStripMenuItem,
            this.opacityToolStripMenuItem,
            this.drawLabelsToolStripMenuItem,
            this.labelsToolStripMenuItem,
            this.whiteCeroValueToolStripMenuItem,
            this.chromaticBarToolStripMenuItem,
            this.customColorsToolStripMenuItem,
            this.blackBackgroundToolStripMenuItem});
      this.contextMenuStrip1.Name = "contextMenuStrip1";
      this.contextMenuStrip1.Size = new System.Drawing.Size(181, 312);
      // 
      // multipleSelectionToolStripMenuItem
      // 
      this.multipleSelectionToolStripMenuItem.CheckOnClick = true;
      this.multipleSelectionToolStripMenuItem.Name = "multipleSelectionToolStripMenuItem";
      this.multipleSelectionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.multipleSelectionToolStripMenuItem.Text = "Multiple selection";
      this.multipleSelectionToolStripMenuItem.Click += new System.EventHandler(this.multipleSelectionToolStripMenuItem_Click);
      // 
      // clearSelectionToolStripMenuItem
      // 
      this.clearSelectionToolStripMenuItem.Name = "clearSelectionToolStripMenuItem";
      this.clearSelectionToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.clearSelectionToolStripMenuItem.Text = "Clear selection";
      this.clearSelectionToolStripMenuItem.Click += new System.EventHandler(this.clearSelectionToolStripMenuItem_Click);
      // 
      // gradientDrawingToolStripMenuItem
      // 
      this.gradientDrawingToolStripMenuItem.CheckOnClick = true;
      this.gradientDrawingToolStripMenuItem.Name = "gradientDrawingToolStripMenuItem";
      this.gradientDrawingToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.gradientDrawingToolStripMenuItem.Text = "Stroke";
      this.gradientDrawingToolStripMenuItem.Click += new System.EventHandler(this.gradientDrawingToolStripMenuItem_Click);
      // 
      // logToolStripMenuItem
      // 
      this.logToolStripMenuItem.CheckOnClick = true;
      this.logToolStripMenuItem.Name = "logToolStripMenuItem";
      this.logToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.logToolStripMenuItem.Text = "Logarithm";
      this.logToolStripMenuItem.Click += new System.EventHandler(this.logToolStripMenuItem_Click);
      // 
      // invertColorsToolStripMenuItem
      // 
      this.invertColorsToolStripMenuItem.Name = "invertColorsToolStripMenuItem";
      this.invertColorsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.invertColorsToolStripMenuItem.Text = "Invert colors";
      this.invertColorsToolStripMenuItem.Click += new System.EventHandler(this.invertColorsToolStripMenuItem_Click);
      // 
      // opacityToolStripMenuItem
      // 
      this.opacityToolStripMenuItem.CheckOnClick = true;
      this.opacityToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.minOpacityToolStripMenuItem,
            this.toolStripTextBoxMinOpacity});
      this.opacityToolStripMenuItem.Name = "opacityToolStripMenuItem";
      this.opacityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.opacityToolStripMenuItem.Text = "Opacity";
      this.opacityToolStripMenuItem.Click += new System.EventHandler(this.opacityToolStripMenuItem_Click);
      // 
      // minOpacityToolStripMenuItem
      // 
      this.minOpacityToolStripMenuItem.Name = "minOpacityToolStripMenuItem";
      this.minOpacityToolStripMenuItem.Size = new System.Drawing.Size(162, 22);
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
      // drawLabelsToolStripMenuItem
      // 
      this.drawLabelsToolStripMenuItem.CheckOnClick = true;
      this.drawLabelsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lettesOnlyToolStripMenuItem});
      this.drawLabelsToolStripMenuItem.Name = "drawLabelsToolStripMenuItem";
      this.drawLabelsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.drawLabelsToolStripMenuItem.Text = "Draw Labels";
      this.drawLabelsToolStripMenuItem.Click += new System.EventHandler(this.drawLabelsToolStripMenuItem_Click);
      // 
      // lettesOnlyToolStripMenuItem
      // 
      this.lettesOnlyToolStripMenuItem.CheckOnClick = true;
      this.lettesOnlyToolStripMenuItem.Name = "lettesOnlyToolStripMenuItem";
      this.lettesOnlyToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
      this.lettesOnlyToolStripMenuItem.Text = "3 lettes only";
      this.lettesOnlyToolStripMenuItem.Click += new System.EventHandler(this.lettesOnlyToolStripMenuItem_Click);
      // 
      // labelsToolStripMenuItem
      // 
      this.labelsToolStripMenuItem.CheckOnClick = true;
      this.labelsToolStripMenuItem.Name = "labelsToolStripMenuItem";
      this.labelsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.labelsToolStripMenuItem.Text = "Labels-New Line";
      this.labelsToolStripMenuItem.Click += new System.EventHandler(this.labelsToolStripMenuItem_Click);
      // 
      // whiteCeroValueToolStripMenuItem
      // 
      this.whiteCeroValueToolStripMenuItem.CheckOnClick = true;
      this.whiteCeroValueToolStripMenuItem.Name = "whiteCeroValueToolStripMenuItem";
      this.whiteCeroValueToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.whiteCeroValueToolStripMenuItem.Text = "Zero Value in white";
      this.whiteCeroValueToolStripMenuItem.Click += new System.EventHandler(this.WhiteCeroValueToolStripMenuItem_Click);
      // 
      // chromaticBarToolStripMenuItem
      // 
      this.chromaticBarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.noDecimalsInBarToolStripMenuItem,
            this.weigthsAndAVGReferenciaToolStripMenuItem,
            this.dataReferenceLabelsToolStripMenuItem,
            this.manualRangeToolStripMenuItem,
            this.multiplyBy100ToolStripMenuItem});
      this.chromaticBarToolStripMenuItem.Name = "chromaticBarToolStripMenuItem";
      this.chromaticBarToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.chromaticBarToolStripMenuItem.Text = "Chromatic Bar";
      // 
      // noDecimalsInBarToolStripMenuItem
      // 
      this.noDecimalsInBarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemNoDecimales});
      this.noDecimalsInBarToolStripMenuItem.Name = "noDecimalsInBarToolStripMenuItem";
      this.noDecimalsInBarToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
      this.noDecimalsInBarToolStripMenuItem.Text = "No. Decimals in Bar";
      // 
      // toolStripMenuItemNoDecimales
      // 
      this.toolStripMenuItemNoDecimales.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripMenuItemNoDecimales.Name = "toolStripMenuItemNoDecimales";
      this.toolStripMenuItemNoDecimales.Size = new System.Drawing.Size(180, 23);
      this.toolStripMenuItemNoDecimales.Text = "2";
      this.toolStripMenuItemNoDecimales.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ToolStripMenuItem2_KeyPress);
      // 
      // weigthsAndAVGReferenciaToolStripMenuItem
      // 
      this.weigthsAndAVGReferenciaToolStripMenuItem.CheckOnClick = true;
      this.weigthsAndAVGReferenciaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox_Referencia});
      this.weigthsAndAVGReferenciaToolStripMenuItem.Name = "weigthsAndAVGReferenciaToolStripMenuItem";
      this.weigthsAndAVGReferenciaToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
      this.weigthsAndAVGReferenciaToolStripMenuItem.Text = "Weights Range and Average";
      this.weigthsAndAVGReferenciaToolStripMenuItem.Click += new System.EventHandler(this.changeReferenciaToolStripMenuItem_Click);
      // 
      // toolStripTextBox_Referencia
      // 
      this.toolStripTextBox_Referencia.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBox_Referencia.Name = "toolStripTextBox_Referencia";
      this.toolStripTextBox_Referencia.ReadOnly = true;
      this.toolStripTextBox_Referencia.Size = new System.Drawing.Size(100, 23);
      this.toolStripTextBox_Referencia.Text = "0,50,100";
      this.toolStripTextBox_Referencia.ToolTipText = "Weight interval";
      // 
      // dataReferenceLabelsToolStripMenuItem
      // 
      this.dataReferenceLabelsToolStripMenuItem.CheckOnClick = true;
      this.dataReferenceLabelsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxOriginalData});
      this.dataReferenceLabelsToolStripMenuItem.Name = "dataReferenceLabelsToolStripMenuItem";
      this.dataReferenceLabelsToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
      this.dataReferenceLabelsToolStripMenuItem.Text = "Data Range";
      this.dataReferenceLabelsToolStripMenuItem.Click += new System.EventHandler(this.SetReferenceLabelsToolStripMenuItem_Click);
      // 
      // toolStripTextBoxOriginalData
      // 
      this.toolStripTextBoxOriginalData.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBoxOriginalData.Name = "toolStripTextBoxOriginalData";
      this.toolStripTextBoxOriginalData.ReadOnly = true;
      this.toolStripTextBoxOriginalData.Size = new System.Drawing.Size(100, 23);
      this.toolStripTextBoxOriginalData.ToolTipText = "Data interval";
      // 
      // manualRangeToolStripMenuItem
      // 
      this.manualRangeToolStripMenuItem.CheckOnClick = true;
      this.manualRangeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBoxManualRange});
      this.manualRangeToolStripMenuItem.Name = "manualRangeToolStripMenuItem";
      this.manualRangeToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
      this.manualRangeToolStripMenuItem.Text = "Manual Range";
      this.manualRangeToolStripMenuItem.Click += new System.EventHandler(this.manualRangeToolStripMenuItem_Click);
      // 
      // toolStripTextBoxManualRange
      // 
      this.toolStripTextBoxManualRange.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBoxManualRange.Name = "toolStripTextBoxManualRange";
      this.toolStripTextBoxManualRange.Size = new System.Drawing.Size(100, 23);
      this.toolStripTextBoxManualRange.Text = "0,50,100";
      this.toolStripTextBoxManualRange.Click += new System.EventHandler(this.toolStripTextBoxManualRange_Click);
      // 
      // multiplyBy100ToolStripMenuItem
      // 
      this.multiplyBy100ToolStripMenuItem.CheckOnClick = true;
      this.multiplyBy100ToolStripMenuItem.Name = "multiplyBy100ToolStripMenuItem";
      this.multiplyBy100ToolStripMenuItem.Size = new System.Drawing.Size(222, 22);
      this.multiplyBy100ToolStripMenuItem.Text = "Multiply by 100";
      this.multiplyBy100ToolStripMenuItem.Click += new System.EventHandler(this.multiplyBy100ToolStripMenuItem_Click);
      // 
      // customColorsToolStripMenuItem
      // 
      this.customColorsToolStripMenuItem.CheckOnClick = true;
      this.customColorsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lowerColorToolStripMenuItem,
            this.middleColorToolStripMenuItem,
            this.upperColorToolStripMenuItem});
      this.customColorsToolStripMenuItem.Name = "customColorsToolStripMenuItem";
      this.customColorsToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.customColorsToolStripMenuItem.Text = "Custom Colors";
      this.customColorsToolStripMenuItem.Click += new System.EventHandler(this.customColorsToolStripMenuItem_Click);
      // 
      // lowerColorToolStripMenuItem
      // 
      this.lowerColorToolStripMenuItem.Name = "lowerColorToolStripMenuItem";
      this.lowerColorToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
      this.lowerColorToolStripMenuItem.Text = "Lower Color";
      this.lowerColorToolStripMenuItem.Click += new System.EventHandler(this.lowerColorToolStripMenuItem_Click);
      // 
      // middleColorToolStripMenuItem
      // 
      this.middleColorToolStripMenuItem.Name = "middleColorToolStripMenuItem";
      this.middleColorToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
      this.middleColorToolStripMenuItem.Text = "Middle Color";
      this.middleColorToolStripMenuItem.Click += new System.EventHandler(this.middleColorToolStripMenuItem_Click);
      // 
      // upperColorToolStripMenuItem
      // 
      this.upperColorToolStripMenuItem.Name = "upperColorToolStripMenuItem";
      this.upperColorToolStripMenuItem.Size = new System.Drawing.Size(143, 22);
      this.upperColorToolStripMenuItem.Text = "Upper Color";
      this.upperColorToolStripMenuItem.Click += new System.EventHandler(this.upperColorToolStripMenuItem_Click);
      // 
      // blackBackgroundToolStripMenuItem
      // 
      this.blackBackgroundToolStripMenuItem.CheckOnClick = true;
      this.blackBackgroundToolStripMenuItem.Name = "blackBackgroundToolStripMenuItem";
      this.blackBackgroundToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
      this.blackBackgroundToolStripMenuItem.Text = "Black background";
      this.blackBackgroundToolStripMenuItem.Click += new System.EventHandler(this.blackBackgroundToolStripMenuItem_Click);
      // 
      // lbMedio
      // 
      this.lbMedio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMedio.AutoSize = true;
      this.lbMedio.Font = new System.Drawing.Font("Times New Roman", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMedio.Location = new System.Drawing.Point(187, 437);
      this.lbMedio.Name = "lbMedio";
      this.lbMedio.Size = new System.Drawing.Size(0, 25);
      this.lbMedio.TabIndex = 6;
      // 
      // elementHost1
      // 
      this.elementHost1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.elementHost1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
      this.elementHost1.Location = new System.Drawing.Point(0, 33);
      this.elementHost1.Name = "elementHost1";
      this.elementHost1.Size = new System.Drawing.Size(419, 370);
      this.elementHost1.TabIndex = 2;
      this.elementHost1.Text = "elementHost1";
      this.elementHost1.Child = this.uCtrlMallaHexagonal1;
      // 
      // elementHost2
      // 
      this.elementHost2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.elementHost2.Location = new System.Drawing.Point(23, 409);
      this.elementHost2.Name = "elementHost2";
      this.elementHost2.Size = new System.Drawing.Size(376, 24);
      this.elementHost2.TabIndex = 1;
      this.elementHost2.Text = "elementHost2";
      this.elementHost2.Child = this.uCtrlBarraComponentes1;
      // 
      // UCtrlMapaComponenteH
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
      this.ContextMenuStrip = this.contextMenuStrip1;
      this.Controls.Add(this.lbMedio);
      this.Controls.Add(this.lbNombreComponente);
      this.Controls.Add(this.lbMin);
      this.Controls.Add(this.lbMax);
      this.Controls.Add(this.elementHost1);
      this.Controls.Add(this.elementHost2);
      this.Name = "UCtrlMapaComponenteH";
      this.Size = new System.Drawing.Size(419, 465);
      this.contextMenuStrip1.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ColorDialog colorDialog;
    private System.Windows.Forms.Integration.ElementHost elementHost2;
    private ComponentesGraficosWPF.UCtrlBarraComponentes uCtrlBarraComponentes1;
    private System.Windows.Forms.Integration.ElementHost elementHost1;
    private System.Windows.Forms.Label lbMax;
    private System.Windows.Forms.Label lbMin;
    private System.Windows.Forms.Label lbNombreComponente;
    private System.Windows.Forms.ToolStripMenuItem guardarImagenToolStripMenuItem;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
    private System.Windows.Forms.ToolStripMenuItem multipleSelectionToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem drawLabelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem clearSelectionToolStripMenuItem;
    private System.Windows.Forms.Label lbMedio;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.ToolStripMenuItem gradientDrawingToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem logToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem invertColorsToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem opacityToolStripMenuItem;
      private System.Windows.Forms.ToolStripMenuItem minOpacityToolStripMenuItem;
      private System.Windows.Forms.ToolStripTextBox toolStripTextBoxMinOpacity;
      private System.Windows.Forms.ToolStripMenuItem weigthsAndAVGReferenciaToolStripMenuItem;
      private System.Windows.Forms.ToolStripTextBox toolStripTextBox_Referencia;
      private System.Windows.Forms.ToolStripMenuItem labelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem noDecimalsInBarToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripMenuItemNoDecimales;
    private System.Windows.Forms.ToolStripMenuItem dataReferenceLabelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxOriginalData;
    private System.Windows.Forms.ToolStripMenuItem whiteCeroValueToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem chromaticBarToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem manualRangeToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBoxManualRange;
    private ComponentesGraficosWPF.UCtrlMallaHexagonal uCtrlMallaHexagonal1;
    private System.Windows.Forms.ToolTip toolTip2;
    private System.Windows.Forms.ToolStripMenuItem multiplyBy100ToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem customColorsToolStripMenuItem;
    private System.Windows.Forms.ColorDialog colorDialog1;
    private System.Windows.Forms.ToolStripMenuItem lowerColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem middleColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem upperColorToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem blackBackgroundToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem lettesOnlyToolStripMenuItem;
  }
}
