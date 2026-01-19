namespace LabSOM2D.Forms
{
   partial class frmRadarChart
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

      #region Windows Form Designer generated code

      /// <summary>
      /// Required method for Designer support - do not modify
      /// the contents of this method with the code editor.
      /// </summary>
      private void InitializeComponent()
      {
      this.components = new System.ComponentModel.Container();
      System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea5 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
      System.Windows.Forms.DataVisualization.Charting.Legend legend5 = new System.Windows.Forms.DataVisualization.Charting.Legend();
      this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
      this.buttonClose = new System.Windows.Forms.Button();
      this.buttonChangeOpacity = new System.Windows.Forms.Button();
      this.textBox1 = new System.Windows.Forms.TextBox();
      this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
      this.numericUpDownBorderWidth = new System.Windows.Forms.NumericUpDown();
      this.labelCharType = new System.Windows.Forms.Label();
      this.comboBoxSelectChartType = new System.Windows.Forms.ComboBox();
      this.labelBorderWidth = new System.Windows.Forms.Label();
      this.buttonSaveImage = new System.Windows.Forms.Button();
      this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.checkBoxCentroid = new System.Windows.Forms.CheckBox();
      this.lbYMin = new System.Windows.Forms.Label();
      this.lbYMax = new System.Windows.Forms.Label();
      this.txtYMin = new System.Windows.Forms.TextBox();
      this.txtBoxYMax = new System.Windows.Forms.TextBox();
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBorderWidth)).BeginInit();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // chart1
      // 
      this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      chartArea5.Name = "ChartArea1";
      this.chart1.ChartAreas.Add(chartArea5);
      legend5.Name = "Legend1";
      this.chart1.Legends.Add(legend5);
      this.chart1.Location = new System.Drawing.Point(12, 12);
      this.chart1.Name = "chart1";
      this.chart1.Size = new System.Drawing.Size(749, 575);
      this.chart1.TabIndex = 0;
      this.chart1.Text = "chart1";
      // 
      // buttonClose
      // 
      this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonClose.Location = new System.Drawing.Point(686, 642);
      this.buttonClose.Name = "buttonClose";
      this.buttonClose.Size = new System.Drawing.Size(75, 23);
      this.buttonClose.TabIndex = 1;
      this.buttonClose.Text = "Close";
      this.buttonClose.UseVisualStyleBackColor = true;
      this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
      // 
      // buttonChangeOpacity
      // 
      this.buttonChangeOpacity.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.buttonChangeOpacity.Location = new System.Drawing.Point(24, 46);
      this.buttonChangeOpacity.Name = "buttonChangeOpacity";
      this.buttonChangeOpacity.Size = new System.Drawing.Size(99, 23);
      this.buttonChangeOpacity.TabIndex = 2;
      this.buttonChangeOpacity.Text = "Apply";
      this.buttonChangeOpacity.UseVisualStyleBackColor = true;
      this.buttonChangeOpacity.Click += new System.EventHandler(this.buttonChangeOpacity_Click);
      // 
      // textBox1
      // 
      this.textBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.textBox1.Location = new System.Drawing.Point(129, 47);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new System.Drawing.Size(48, 20);
      this.textBox1.TabIndex = 3;
      this.textBox1.Text = "180";
      this.toolTip1.SetToolTip(this.textBox1, "Integer from 1 to 255");
      this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
      // 
      // numericUpDownBorderWidth
      // 
      this.numericUpDownBorderWidth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.numericUpDownBorderWidth.Location = new System.Drawing.Point(278, 23);
      this.numericUpDownBorderWidth.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
      this.numericUpDownBorderWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.numericUpDownBorderWidth.Name = "numericUpDownBorderWidth";
      this.numericUpDownBorderWidth.Size = new System.Drawing.Size(63, 20);
      this.numericUpDownBorderWidth.TabIndex = 6;
      this.toolTip1.SetToolTip(this.numericUpDownBorderWidth, "Use this to Use this to increase/decrease line/border thickness");
      this.numericUpDownBorderWidth.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.numericUpDownBorderWidth.ValueChanged += new System.EventHandler(this.NumericUpDownBorderWidth_ValueChanged);
      // 
      // labelCharType
      // 
      this.labelCharType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.labelCharType.AutoSize = true;
      this.labelCharType.Location = new System.Drawing.Point(22, 23);
      this.labelCharType.Name = "labelCharType";
      this.labelCharType.Size = new System.Drawing.Size(59, 13);
      this.labelCharType.TabIndex = 4;
      this.labelCharType.Text = "Chart Type";
      // 
      // comboBoxSelectChartType
      // 
      this.comboBoxSelectChartType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.comboBoxSelectChartType.FormattingEnabled = true;
      this.comboBoxSelectChartType.Location = new System.Drawing.Point(88, 20);
      this.comboBoxSelectChartType.Name = "comboBoxSelectChartType";
      this.comboBoxSelectChartType.Size = new System.Drawing.Size(89, 21);
      this.comboBoxSelectChartType.TabIndex = 5;
      this.comboBoxSelectChartType.SelectedIndexChanged += new System.EventHandler(this.ComboBoxSelectChartType_SelectedIndexChanged);
      // 
      // labelBorderWidth
      // 
      this.labelBorderWidth.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.labelBorderWidth.AutoSize = true;
      this.labelBorderWidth.Location = new System.Drawing.Point(204, 25);
      this.labelBorderWidth.Name = "labelBorderWidth";
      this.labelBorderWidth.Size = new System.Drawing.Size(69, 13);
      this.labelBorderWidth.TabIndex = 7;
      this.labelBorderWidth.Text = "Border Width";
      // 
      // buttonSaveImage
      // 
      this.buttonSaveImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonSaveImage.Location = new System.Drawing.Point(686, 600);
      this.buttonSaveImage.Name = "buttonSaveImage";
      this.buttonSaveImage.Size = new System.Drawing.Size(75, 23);
      this.buttonSaveImage.TabIndex = 8;
      this.buttonSaveImage.Text = "Save Image";
      this.buttonSaveImage.UseVisualStyleBackColor = true;
      this.buttonSaveImage.Click += new System.EventHandler(this.ButtonSaveImage_Click);
      // 
      // saveFileDialog1
      // 
      this.saveFileDialog1.DefaultExt = "png";
      this.saveFileDialog1.FileName = "Figure.png";
      // 
      // groupBox1
      // 
      this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBox1.Controls.Add(this.txtBoxYMax);
      this.groupBox1.Controls.Add(this.txtYMin);
      this.groupBox1.Controls.Add(this.lbYMax);
      this.groupBox1.Controls.Add(this.lbYMin);
      this.groupBox1.Controls.Add(this.checkBoxCentroid);
      this.groupBox1.Controls.Add(this.comboBoxSelectChartType);
      this.groupBox1.Controls.Add(this.labelCharType);
      this.groupBox1.Controls.Add(this.numericUpDownBorderWidth);
      this.groupBox1.Controls.Add(this.labelBorderWidth);
      this.groupBox1.Controls.Add(this.buttonChangeOpacity);
      this.groupBox1.Controls.Add(this.textBox1);
      this.groupBox1.Location = new System.Drawing.Point(12, 593);
      this.groupBox1.Margin = new System.Windows.Forms.Padding(2);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Padding = new System.Windows.Forms.Padding(2);
      this.groupBox1.Size = new System.Drawing.Size(657, 81);
      this.groupBox1.TabIndex = 9;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Properties";
      // 
      // checkBoxCentroid
      // 
      this.checkBoxCentroid.AutoSize = true;
      this.checkBoxCentroid.Location = new System.Drawing.Point(206, 50);
      this.checkBoxCentroid.Margin = new System.Windows.Forms.Padding(2);
      this.checkBoxCentroid.Name = "checkBoxCentroid";
      this.checkBoxCentroid.Size = new System.Drawing.Size(123, 17);
      this.checkBoxCentroid.TabIndex = 8;
      this.checkBoxCentroid.Text = "Draw data\'s centroid";
      this.checkBoxCentroid.UseVisualStyleBackColor = true;
      this.checkBoxCentroid.CheckedChanged += new System.EventHandler(this.CheckBoxCentroid_CheckedChanged);
      // 
      // lbYMin
      // 
      this.lbYMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbYMin.AutoSize = true;
      this.lbYMin.Location = new System.Drawing.Point(374, 25);
      this.lbYMin.Name = "lbYMin";
      this.lbYMin.Size = new System.Drawing.Size(34, 13);
      this.lbYMin.TabIndex = 10;
      this.lbYMin.Text = "Y Min";
      // 
      // lbYMax
      // 
      this.lbYMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.lbYMax.AutoSize = true;
      this.lbYMax.Location = new System.Drawing.Point(374, 51);
      this.lbYMax.Name = "lbYMax";
      this.lbYMax.Size = new System.Drawing.Size(37, 13);
      this.lbYMax.TabIndex = 11;
      this.lbYMax.Text = "Y Max";
      // 
      // txtYMin
      // 
      this.txtYMin.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.txtYMin.Location = new System.Drawing.Point(432, 25);
      this.txtYMin.Name = "txtYMin";
      this.txtYMin.Size = new System.Drawing.Size(48, 20);
      this.txtYMin.TabIndex = 12;
      this.txtYMin.Text = "0";
      // 
      // txtBoxYMax
      // 
      this.txtBoxYMax.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
      this.txtBoxYMax.Location = new System.Drawing.Point(432, 49);
      this.txtBoxYMax.Name = "txtBoxYMax";
      this.txtBoxYMax.Size = new System.Drawing.Size(48, 20);
      this.txtBoxYMax.TabIndex = 13;
      this.txtBoxYMax.Text = "1";
      // 
      // frmRadarChart
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(787, 688);
      this.Controls.Add(this.groupBox1);
      this.Controls.Add(this.buttonSaveImage);
      this.Controls.Add(this.buttonClose);
      this.Controls.Add(this.chart1);
      this.Name = "frmRadarChart";
      this.Text = "frmRadarChart";
      ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBorderWidth)).EndInit();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
      private System.Windows.Forms.Button buttonClose;
      private System.Windows.Forms.Button buttonChangeOpacity;
      private System.Windows.Forms.TextBox textBox1;
      private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.Label labelCharType;
    private System.Windows.Forms.ComboBox comboBoxSelectChartType;
    private System.Windows.Forms.NumericUpDown numericUpDownBorderWidth;
    private System.Windows.Forms.Label labelBorderWidth;
    private System.Windows.Forms.Button buttonSaveImage;
    private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.CheckBox checkBoxCentroid;
    private System.Windows.Forms.TextBox txtBoxYMax;
    private System.Windows.Forms.TextBox txtYMin;
    private System.Windows.Forms.Label lbYMax;
    private System.Windows.Forms.Label lbYMin;
  }
}