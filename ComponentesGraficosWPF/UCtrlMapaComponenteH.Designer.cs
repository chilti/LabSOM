namespace ComponentesGraficosWPF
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
      this.changeReferenciaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBox_Referencia = new System.Windows.Forms.ToolStripTextBox();
      this.setReferenceLabelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripTextBox1 = new System.Windows.Forms.ToolStripTextBox();
      this.drawLabelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.labelsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.noDecimalsInBarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.toolStripMenuItemNoDecimales = new System.Windows.Forms.ToolStripTextBox();
      this.whiteCeroValueToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.lbMedio = new System.Windows.Forms.Label();
      this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
      this.elementHost1 = new System.Windows.Forms.Integration.ElementHost();
      this.uCtrlMallaHexagonal1 = new ComponentesGraficosWPF.UCtrlMallaHexagonal();
      this.elementHost2 = new System.Windows.Forms.Integration.ElementHost();
      this.uCtrlBarraComponentes1 = new ComponentesGraficosWPF.UCtrlBarraComponentes();
      this.contextMenuStrip1.SuspendLayout();
      this.SuspendLayout();
      // 
      // lbMax
      // 
      this.lbMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMax.AutoSize = true;
      this.lbMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMax.Location = new System.Drawing.Point(455, 542);
      this.lbMax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.lbMax.Name = "lbMax";
      this.lbMax.Size = new System.Drawing.Size(0, 25);
      this.lbMax.TabIndex = 3;
      // 
      // lbMin
      // 
      this.lbMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMin.AutoSize = true;
      this.lbMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMin.Location = new System.Drawing.Point(8, 542);
      this.lbMin.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.lbMin.Name = "lbMin";
      this.lbMin.Size = new System.Drawing.Size(0, 25);
      this.lbMin.TabIndex = 4;
      // 
      // lbNombreComponente
      // 
      this.lbNombreComponente.AutoSize = true;
      this.lbNombreComponente.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbNombreComponente.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
      this.lbNombreComponente.Location = new System.Drawing.Point(11, 1);
      this.lbNombreComponente.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.lbNombreComponente.Name = "lbNombreComponente";
      this.lbNombreComponente.Size = new System.Drawing.Size(162, 29);
      this.lbNombreComponente.TabIndex = 5;
      this.lbNombreComponente.Text = "Componente";
      // 
      // guardarImagenToolStripMenuItem
      // 
      this.guardarImagenToolStripMenuItem.Name = "guardarImagenToolStripMenuItem";
      this.guardarImagenToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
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
            this.changeReferenciaToolStripMenuItem,
            this.setReferenceLabelsToolStripMenuItem,
            this.drawLabelsToolStripMenuItem,
            this.labelsToolStripMenuItem,
            this.noDecimalsInBarToolStripMenuItem,
            this.whiteCeroValueToolStripMenuItem});
      this.contextMenuStrip1.Name = "contextMenuStrip1";
      this.contextMenuStrip1.Size = new System.Drawing.Size(209, 342);
      // 
      // multipleSelectionToolStripMenuItem
      // 
      this.multipleSelectionToolStripMenuItem.CheckOnClick = true;
      this.multipleSelectionToolStripMenuItem.Name = "multipleSelectionToolStripMenuItem";
      this.multipleSelectionToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.multipleSelectionToolStripMenuItem.Text = "Multiple selection";
      this.multipleSelectionToolStripMenuItem.Click += new System.EventHandler(this.multipleSelectionToolStripMenuItem_Click);
      // 
      // clearSelectionToolStripMenuItem
      // 
      this.clearSelectionToolStripMenuItem.Name = "clearSelectionToolStripMenuItem";
      this.clearSelectionToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.clearSelectionToolStripMenuItem.Text = "Clear selection";
      this.clearSelectionToolStripMenuItem.Click += new System.EventHandler(this.clearSelectionToolStripMenuItem_Click);
      // 
      // gradientDrawingToolStripMenuItem
      // 
      this.gradientDrawingToolStripMenuItem.Checked = true;
      this.gradientDrawingToolStripMenuItem.CheckOnClick = true;
      this.gradientDrawingToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
      this.gradientDrawingToolStripMenuItem.Name = "gradientDrawingToolStripMenuItem";
      this.gradientDrawingToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.gradientDrawingToolStripMenuItem.Text = "Stroke";
      this.gradientDrawingToolStripMenuItem.Click += new System.EventHandler(this.gradientDrawingToolStripMenuItem_Click);
      // 
      // logToolStripMenuItem
      // 
      this.logToolStripMenuItem.CheckOnClick = true;
      this.logToolStripMenuItem.Name = "logToolStripMenuItem";
      this.logToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.logToolStripMenuItem.Text = "Logarithm";
      this.logToolStripMenuItem.Click += new System.EventHandler(this.logToolStripMenuItem_Click);
      // 
      // invertColorsToolStripMenuItem
      // 
      this.invertColorsToolStripMenuItem.Name = "invertColorsToolStripMenuItem";
      this.invertColorsToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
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
      this.opacityToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.opacityToolStripMenuItem.Text = "Opacity";
      this.opacityToolStripMenuItem.Click += new System.EventHandler(this.opacityToolStripMenuItem_Click);
      // 
      // minOpacityToolStripMenuItem
      // 
      this.minOpacityToolStripMenuItem.Name = "minOpacityToolStripMenuItem";
      this.minOpacityToolStripMenuItem.Size = new System.Drawing.Size(202, 26);
      this.minOpacityToolStripMenuItem.Text = "Min opacity[0-1]";
      // 
      // toolStripTextBoxMinOpacity
      // 
      this.toolStripTextBoxMinOpacity.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBoxMinOpacity.Name = "toolStripTextBoxMinOpacity";
      this.toolStripTextBoxMinOpacity.Size = new System.Drawing.Size(100, 27);
      this.toolStripTextBoxMinOpacity.Text = "0";
      this.toolStripTextBoxMinOpacity.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.toolStripTextBoxMinOpacity_KeyPress);
      // 
      // changeReferenciaToolStripMenuItem
      // 
      this.changeReferenciaToolStripMenuItem.CheckOnClick = true;
      this.changeReferenciaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox_Referencia});
      this.changeReferenciaToolStripMenuItem.Name = "changeReferenciaToolStripMenuItem";
      this.changeReferenciaToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.changeReferenciaToolStripMenuItem.Text = "Change Reference";
      this.changeReferenciaToolStripMenuItem.Click += new System.EventHandler(this.changeReferenciaToolStripMenuItem_Click);
      // 
      // toolStripTextBox_Referencia
      // 
      this.toolStripTextBox_Referencia.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBox_Referencia.Name = "toolStripTextBox_Referencia";
      this.toolStripTextBox_Referencia.Size = new System.Drawing.Size(100, 27);
      this.toolStripTextBox_Referencia.Text = "0,50,100";
      // 
      // setReferenceLabelsToolStripMenuItem
      // 
      this.setReferenceLabelsToolStripMenuItem.CheckOnClick = true;
      this.setReferenceLabelsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripTextBox1});
      this.setReferenceLabelsToolStripMenuItem.Name = "setReferenceLabelsToolStripMenuItem";
      this.setReferenceLabelsToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.setReferenceLabelsToolStripMenuItem.Text = "Set reference labels";
      this.setReferenceLabelsToolStripMenuItem.Click += new System.EventHandler(this.SetReferenceLabelsToolStripMenuItem_Click);
      // 
      // toolStripTextBox1
      // 
      this.toolStripTextBox1.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripTextBox1.Name = "toolStripTextBox1";
      this.toolStripTextBox1.Size = new System.Drawing.Size(100, 27);
      // 
      // drawLabelsToolStripMenuItem
      // 
      this.drawLabelsToolStripMenuItem.CheckOnClick = true;
      this.drawLabelsToolStripMenuItem.Name = "drawLabelsToolStripMenuItem";
      this.drawLabelsToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.drawLabelsToolStripMenuItem.Text = "Draw Labels";
      this.drawLabelsToolStripMenuItem.Click += new System.EventHandler(this.drawLabelsToolStripMenuItem_Click);
      // 
      // labelsToolStripMenuItem
      // 
      this.labelsToolStripMenuItem.CheckOnClick = true;
      this.labelsToolStripMenuItem.Name = "labelsToolStripMenuItem";
      this.labelsToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.labelsToolStripMenuItem.Text = "Labels-New Line";
      this.labelsToolStripMenuItem.Click += new System.EventHandler(this.labelsToolStripMenuItem_Click);
      // 
      // noDecimalsInBarToolStripMenuItem
      // 
      this.noDecimalsInBarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItemNoDecimales});
      this.noDecimalsInBarToolStripMenuItem.Name = "noDecimalsInBarToolStripMenuItem";
      this.noDecimalsInBarToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.noDecimalsInBarToolStripMenuItem.Text = "No. Decimals in Bar";
      // 
      // toolStripMenuItemNoDecimales
      // 
      this.toolStripMenuItemNoDecimales.Font = new System.Drawing.Font("Segoe UI", 9F);
      this.toolStripMenuItemNoDecimales.Name = "toolStripMenuItemNoDecimales";
      this.toolStripMenuItemNoDecimales.Size = new System.Drawing.Size(180, 27);
      this.toolStripMenuItemNoDecimales.Text = "2";
      this.toolStripMenuItemNoDecimales.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.ToolStripMenuItem2_KeyPress);
      // 
      // whiteCeroValueToolStripMenuItem
      // 
      this.whiteCeroValueToolStripMenuItem.CheckOnClick = true;
      this.whiteCeroValueToolStripMenuItem.Name = "whiteCeroValueToolStripMenuItem";
      this.whiteCeroValueToolStripMenuItem.Size = new System.Drawing.Size(208, 26);
      this.whiteCeroValueToolStripMenuItem.Text = "Zero Value in white";
      this.whiteCeroValueToolStripMenuItem.Click += new System.EventHandler(this.WhiteCeroValueToolStripMenuItem_Click);
      // 
      // lbMedio
      // 
      this.lbMedio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbMedio.AutoSize = true;
      this.lbMedio.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMedio.Location = new System.Drawing.Point(249, 542);
      this.lbMedio.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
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
      this.elementHost1.Location = new System.Drawing.Point(0, 34);
      this.elementHost1.Margin = new System.Windows.Forms.Padding(4);
      this.elementHost1.Name = "elementHost1";
      this.elementHost1.Size = new System.Drawing.Size(559, 460);
      this.elementHost1.TabIndex = 2;
      this.elementHost1.Text = "elementHost1";
      this.elementHost1.Child = this.uCtrlMallaHexagonal1;
      // 
      // elementHost2
      // 
      this.elementHost2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.elementHost2.Location = new System.Drawing.Point(5, 500);
      this.elementHost2.Margin = new System.Windows.Forms.Padding(4);
      this.elementHost2.Name = "elementHost2";
      this.elementHost2.Size = new System.Drawing.Size(550, 29);
      this.elementHost2.TabIndex = 1;
      this.elementHost2.Text = "elementHost2";
      this.elementHost2.Child = this.uCtrlBarraComponentes1;
      // 
      // UCtrlMapaComponenteH
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.BackColor = System.Drawing.SystemColors.ButtonHighlight;
      this.ContextMenuStrip = this.contextMenuStrip1;
      this.Controls.Add(this.lbMedio);
      this.Controls.Add(this.lbNombreComponente);
      this.Controls.Add(this.lbMin);
      this.Controls.Add(this.lbMax);
      this.Controls.Add(this.elementHost1);
      this.Controls.Add(this.elementHost2);
      this.Margin = new System.Windows.Forms.Padding(4);
      this.Name = "UCtrlMapaComponenteH";
      this.Size = new System.Drawing.Size(559, 572);
      this.contextMenuStrip1.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.ColorDialog colorDialog;
    private System.Windows.Forms.Integration.ElementHost elementHost2;
    private UCtrlBarraComponentes uCtrlBarraComponentes1;
    private System.Windows.Forms.Integration.ElementHost elementHost1;
    private UCtrlMallaHexagonal uCtrlMallaHexagonal1;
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
      private System.Windows.Forms.ToolStripMenuItem changeReferenciaToolStripMenuItem;
      private System.Windows.Forms.ToolStripTextBox toolStripTextBox_Referencia;
      private System.Windows.Forms.ToolStripMenuItem labelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripMenuItem noDecimalsInBarToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripMenuItemNoDecimales;
    private System.Windows.Forms.ToolStripMenuItem setReferenceLabelsToolStripMenuItem;
    private System.Windows.Forms.ToolStripTextBox toolStripTextBox1;
    private System.Windows.Forms.ToolStripMenuItem whiteCeroValueToolStripMenuItem;
  }
}
