namespace SOMViBlioSOM.AlgoritmosClustering
{
  partial class UCtrlClustering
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
      this.ComboBoxTipoClustering = new System.Windows.Forms.ComboBox();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.btnCrearMapa = new System.Windows.Forms.Button();
      this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
      this.comboBoxDistancia = new System.Windows.Forms.ComboBox();
      this.groupBox1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
      this.SuspendLayout();
      // 
      // ComboBoxTipoClustering
      // 
      this.ComboBoxTipoClustering.FormattingEnabled = true;
      this.ComboBoxTipoClustering.Items.AddRange(new object[] {
            "Clustering SOM-Ward",
            "Clustering Ward"});
      this.ComboBoxTipoClustering.Location = new System.Drawing.Point(14, 25);
      this.ComboBoxTipoClustering.Name = "ComboBoxTipoClustering";
      this.ComboBoxTipoClustering.Size = new System.Drawing.Size(180, 21);
      this.ComboBoxTipoClustering.TabIndex = 0;
      this.ComboBoxTipoClustering.SelectedIndexChanged += new System.EventHandler(this.ComboBoxTipoClustering_SelectedIndexChanged);
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.btnCrearMapa);
      this.groupBox1.Controls.Add(this.numericUpDown1);
      this.groupBox1.Controls.Add(this.comboBoxDistancia);
      this.groupBox1.Controls.Add(this.ComboBoxTipoClustering);
      this.groupBox1.Location = new System.Drawing.Point(3, 3);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(204, 140);
      this.groupBox1.TabIndex = 1;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Clustering";
      // 
      // btnCrearMapa
      // 
      this.btnCrearMapa.AutoSize = true;
      this.btnCrearMapa.Location = new System.Drawing.Point(108, 107);
      this.btnCrearMapa.Name = "btnCrearMapa";
      this.btnCrearMapa.Size = new System.Drawing.Size(86, 23);
      this.btnCrearMapa.TabIndex = 3;
      this.btnCrearMapa.Text = "Run Clustering";
      this.btnCrearMapa.UseVisualStyleBackColor = true;
      this.btnCrearMapa.Click += new System.EventHandler(this.btnCrearMapa_Click);
      // 
      // numericUpDown1
      // 
      this.numericUpDown1.Location = new System.Drawing.Point(14, 81);
      this.numericUpDown1.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
      this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
      this.numericUpDown1.Name = "numericUpDown1";
      this.numericUpDown1.Size = new System.Drawing.Size(180, 20);
      this.numericUpDown1.TabIndex = 2;
      this.numericUpDown1.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
      this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
      // 
      // comboBoxDistancia
      // 
      this.comboBoxDistancia.FormattingEnabled = true;
      this.comboBoxDistancia.Items.AddRange(new object[] {
            "Canberra",
            "Euclidiana",
            "Mahalanobis",
            "Manhattan",
            "Minkowski",
            "Pearson",
            "Separación angular",
            "Discreta",
            "Infinito",
            "Combinar",
            "NMTDI",
            "JeffreysMatusita",
            "---TEMPORALES---",
            "Fourier Distance, Discrete Fourier Transforms",
            "Dynamic Time Warping (DTW)",
            "DTW - ndtw - cost function",
            "--Ranking--",
            "Ranking"});
      this.comboBoxDistancia.Location = new System.Drawing.Point(14, 53);
      this.comboBoxDistancia.Name = "comboBoxDistancia";
      this.comboBoxDistancia.Size = new System.Drawing.Size(180, 21);
      this.comboBoxDistancia.TabIndex = 1;
      this.comboBoxDistancia.SelectedIndexChanged += new System.EventHandler(this.comboBoxDistancia_SelectedIndexChanged);
      // 
      // UCtrlClustering
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.groupBox1);
      this.Name = "UCtrlClustering";
      this.Size = new System.Drawing.Size(216, 154);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.ComboBox ComboBoxTipoClustering;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.NumericUpDown numericUpDown1;
    private System.Windows.Forms.ComboBox comboBoxDistancia;
    private System.Windows.Forms.Button btnCrearMapa;
  }
}
