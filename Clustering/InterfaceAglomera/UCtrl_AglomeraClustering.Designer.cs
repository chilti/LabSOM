namespace Clustering.InterfaceAglomera
{
  partial class UCtrl_AglomeraClustering
  {
    /// <summary> 
    /// Variable del diseñador necesaria.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Limpiar los recursos que se estén usando.
    /// </summary>
    /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
    protected override void Dispose(bool disposing)
    {
      if (disposing && (components != null))
      {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Código generado por el Diseñador de componentes

    /// <summary> 
    /// Método necesario para admitir el Diseñador. No se puede modificar
    /// el contenido de este método con el editor de código.
    /// </summary>
    private void InitializeComponent()
    {
      this.components = new System.ComponentModel.Container();
      this.groupBoxAglomera = new System.Windows.Forms.GroupBox();
      this.BtnRunClustering = new System.Windows.Forms.Button();
      this.comboBoxLinkage = new System.Windows.Forms.ComboBox();
      this.labelLinkage = new System.Windows.Forms.Label();
      this.lbNoClusterSelection_Aglomera = new System.Windows.Forms.Label();
      this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
      this.groupBoxAglo_NoClusters = new System.Windows.Forms.GroupBox();
      this.checkBoxUseEcuclidian = new System.Windows.Forms.CheckBox();
      this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
      this.groupBoxAglomera.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
      this.groupBoxAglo_NoClusters.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBoxAglomera
      // 
      this.groupBoxAglomera.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBoxAglomera.Controls.Add(this.BtnRunClustering);
      this.groupBoxAglomera.Controls.Add(this.comboBoxLinkage);
      this.groupBoxAglomera.Controls.Add(this.labelLinkage);
      this.groupBoxAglomera.Location = new System.Drawing.Point(3, 3);
      this.groupBoxAglomera.Name = "groupBoxAglomera";
      this.groupBoxAglomera.Size = new System.Drawing.Size(199, 111);
      this.groupBoxAglomera.TabIndex = 0;
      this.groupBoxAglomera.TabStop = false;
      this.groupBoxAglomera.Text = "Aglomera - Agglomerative Clustering";
      this.groupBoxAglomera.Enter += new System.EventHandler(this.groupBoxAglomera_Enter);
      // 
      // BtnRunClustering
      // 
      this.BtnRunClustering.Location = new System.Drawing.Point(20, 71);
      this.BtnRunClustering.Name = "BtnRunClustering";
      this.BtnRunClustering.Size = new System.Drawing.Size(170, 23);
      this.BtnRunClustering.TabIndex = 2;
      this.BtnRunClustering.Text = "Run clustering";
      this.BtnRunClustering.UseVisualStyleBackColor = true;
      this.BtnRunClustering.Click += new System.EventHandler(this.BtnRunClustering_Click);
      // 
      // comboBoxLinkage
      // 
      this.comboBoxLinkage.FormattingEnabled = true;
      this.comboBoxLinkage.Items.AddRange(new object[] {
            "Average",
            "Complete",
            "Single",
            "Min-Energy",
            "Centroid",
            "Ward"});
      this.comboBoxLinkage.Location = new System.Drawing.Point(69, 27);
      this.comboBoxLinkage.Name = "comboBoxLinkage";
      this.comboBoxLinkage.Size = new System.Drawing.Size(121, 21);
      this.comboBoxLinkage.TabIndex = 1;
      this.comboBoxLinkage.SelectedIndexChanged += new System.EventHandler(this.comboBoxLinkage_SelectedIndexChanged);
      // 
      // labelLinkage
      // 
      this.labelLinkage.AutoSize = true;
      this.labelLinkage.Location = new System.Drawing.Point(17, 27);
      this.labelLinkage.Name = "labelLinkage";
      this.labelLinkage.Size = new System.Drawing.Size(45, 13);
      this.labelLinkage.TabIndex = 0;
      this.labelLinkage.Text = "Linkage";
      // 
      // lbNoClusterSelection_Aglomera
      // 
      this.lbNoClusterSelection_Aglomera.AutoSize = true;
      this.lbNoClusterSelection_Aglomera.Location = new System.Drawing.Point(6, 16);
      this.lbNoClusterSelection_Aglomera.Name = "lbNoClusterSelection_Aglomera";
      this.lbNoClusterSelection_Aglomera.Size = new System.Drawing.Size(144, 13);
      this.lbNoClusterSelection_Aglomera.TabIndex = 3;
      this.lbNoClusterSelection_Aglomera.Text = "Select the number of clusters";
      // 
      // numericUpDown1
      // 
      this.numericUpDown1.Location = new System.Drawing.Point(9, 42);
      this.numericUpDown1.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
      this.numericUpDown1.Name = "numericUpDown1";
      this.numericUpDown1.Size = new System.Drawing.Size(120, 20);
      this.numericUpDown1.TabIndex = 4;
      this.numericUpDown1.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
      this.numericUpDown1.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
      // 
      // groupBoxAglo_NoClusters
      // 
      this.groupBoxAglo_NoClusters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.groupBoxAglo_NoClusters.Controls.Add(this.lbNoClusterSelection_Aglomera);
      this.groupBoxAglo_NoClusters.Controls.Add(this.numericUpDown1);
      this.groupBoxAglo_NoClusters.Location = new System.Drawing.Point(3, 120);
      this.groupBoxAglo_NoClusters.Name = "groupBoxAglo_NoClusters";
      this.groupBoxAglo_NoClusters.Size = new System.Drawing.Size(199, 76);
      this.groupBoxAglo_NoClusters.TabIndex = 5;
      this.groupBoxAglo_NoClusters.TabStop = false;
      // 
      // checkBoxUseEcuclidian
      // 
      this.checkBoxUseEcuclidian.AutoSize = true;
      this.checkBoxUseEcuclidian.Location = new System.Drawing.Point(3, 202);
      this.checkBoxUseEcuclidian.Name = "checkBoxUseEcuclidian";
      this.checkBoxUseEcuclidian.Size = new System.Drawing.Size(195, 17);
      this.checkBoxUseEcuclidian.TabIndex = 6;
      this.checkBoxUseEcuclidian.Text = "Use euclidean unweighted distance";
      this.checkBoxUseEcuclidian.UseVisualStyleBackColor = true;
      // 
      // UCtrl_AglomeraClustering
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.checkBoxUseEcuclidian);
      this.Controls.Add(this.groupBoxAglo_NoClusters);
      this.Controls.Add(this.groupBoxAglomera);
      this.Name = "UCtrl_AglomeraClustering";
      this.Size = new System.Drawing.Size(205, 227);
      this.groupBoxAglomera.ResumeLayout(false);
      this.groupBoxAglomera.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
      this.groupBoxAglo_NoClusters.ResumeLayout(false);
      this.groupBoxAglo_NoClusters.PerformLayout();
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBoxAglomera;
    private System.Windows.Forms.ComboBox comboBoxLinkage;
    private System.Windows.Forms.Label labelLinkage;
    private System.Windows.Forms.Button BtnRunClustering;
    private System.Windows.Forms.Label lbNoClusterSelection_Aglomera;
    private System.Windows.Forms.NumericUpDown numericUpDown1;
    private System.Windows.Forms.GroupBox groupBoxAglo_NoClusters;
    private System.Windows.Forms.CheckBox checkBoxUseEcuclidian;
    private System.Windows.Forms.ToolTip toolTip1;
  }
}
