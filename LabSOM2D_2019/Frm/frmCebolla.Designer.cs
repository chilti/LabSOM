namespace LabSOM2D.Frm
{
  partial class frmCebolla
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
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.txtRadio2 = new System.Windows.Forms.TextBox();
      this.lbRadio2 = new System.Windows.Forms.Label();
      this.txtRadio1 = new System.Windows.Forms.TextBox();
      this.lbRadio1 = new System.Windows.Forms.Label();
      this.numericUpDownLayers = new System.Windows.Forms.NumericUpDown();
      this.numericUpDownFactor = new System.Windows.Forms.NumericUpDown();
      this.lbFactorRadio = new System.Windows.Forms.Label();
      this.cbToMix = new System.Windows.Forms.CheckBox();
      this.cbDimensions = new System.Windows.Forms.ComboBox();
      this.lbDimensions = new System.Windows.Forms.Label();
      this.Layers = new System.Windows.Forms.Label();
      this.txtNoPoints = new System.Windows.Forms.TextBox();
      this.lbNoPoints = new System.Windows.Forms.Label();
      this.btnAcept = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.groupBox1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLayers)).BeginInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFactor)).BeginInit();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.txtRadio2);
      this.groupBox1.Controls.Add(this.lbRadio2);
      this.groupBox1.Controls.Add(this.txtRadio1);
      this.groupBox1.Controls.Add(this.lbRadio1);
      this.groupBox1.Controls.Add(this.numericUpDownLayers);
      this.groupBox1.Controls.Add(this.numericUpDownFactor);
      this.groupBox1.Controls.Add(this.lbFactorRadio);
      this.groupBox1.Controls.Add(this.cbToMix);
      this.groupBox1.Controls.Add(this.cbDimensions);
      this.groupBox1.Controls.Add(this.lbDimensions);
      this.groupBox1.Controls.Add(this.Layers);
      this.groupBox1.Controls.Add(this.txtNoPoints);
      this.groupBox1.Controls.Add(this.lbNoPoints);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(401, 195);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Parameters";
      // 
      // txtRadio2
      // 
      this.txtRadio2.Location = new System.Drawing.Point(347, 54);
      this.txtRadio2.Name = "txtRadio2";
      this.txtRadio2.Size = new System.Drawing.Size(41, 20);
      this.txtRadio2.TabIndex = 13;
      this.txtRadio2.Text = "3";
      // 
      // lbRadio2
      // 
      this.lbRadio2.AutoSize = true;
      this.lbRadio2.Location = new System.Drawing.Point(257, 57);
      this.lbRadio2.Name = "lbRadio2";
      this.lbRadio2.Size = new System.Drawing.Size(83, 13);
      this.lbRadio2.TabIndex = 12;
      this.lbRadio2.Text = "Factor (Radio 2)";
      // 
      // txtRadio1
      // 
      this.txtRadio1.Location = new System.Drawing.Point(347, 19);
      this.txtRadio1.Name = "txtRadio1";
      this.txtRadio1.Size = new System.Drawing.Size(41, 20);
      this.txtRadio1.TabIndex = 11;
      this.txtRadio1.Text = "2";
      // 
      // lbRadio1
      // 
      this.lbRadio1.AutoSize = true;
      this.lbRadio1.Location = new System.Drawing.Point(257, 22);
      this.lbRadio1.Name = "lbRadio1";
      this.lbRadio1.Size = new System.Drawing.Size(83, 13);
      this.lbRadio1.TabIndex = 10;
      this.lbRadio1.Text = "Factor (Radio 1)";
      // 
      // numericUpDownLayers
      // 
      this.numericUpDownLayers.Location = new System.Drawing.Point(93, 52);
      this.numericUpDownLayers.Name = "numericUpDownLayers";
      this.numericUpDownLayers.Size = new System.Drawing.Size(144, 20);
      this.numericUpDownLayers.TabIndex = 9;
      this.numericUpDownLayers.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
      this.numericUpDownLayers.ValueChanged += new System.EventHandler(this.numericUpDownLayers_ValueChanged);
      // 
      // numericUpDownFactor
      // 
      this.numericUpDownFactor.Enabled = false;
      this.numericUpDownFactor.Location = new System.Drawing.Point(93, 85);
      this.numericUpDownFactor.Name = "numericUpDownFactor";
      this.numericUpDownFactor.Size = new System.Drawing.Size(144, 20);
      this.numericUpDownFactor.TabIndex = 8;
      this.numericUpDownFactor.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
      // 
      // lbFactorRadio
      // 
      this.lbFactorRadio.AutoSize = true;
      this.lbFactorRadio.Location = new System.Drawing.Point(13, 85);
      this.lbFactorRadio.Name = "lbFactorRadio";
      this.lbFactorRadio.Size = new System.Drawing.Size(74, 13);
      this.lbFactorRadio.TabIndex = 7;
      this.lbFactorRadio.Text = "Factor (Radio)";
      // 
      // cbToMix
      // 
      this.cbToMix.AutoSize = true;
      this.cbToMix.Location = new System.Drawing.Point(13, 155);
      this.cbToMix.Name = "cbToMix";
      this.cbToMix.Size = new System.Drawing.Size(56, 17);
      this.cbToMix.TabIndex = 6;
      this.cbToMix.Text = "Mixing";
      this.cbToMix.UseVisualStyleBackColor = true;
      // 
      // cbDimensions
      // 
      this.cbDimensions.Enabled = false;
      this.cbDimensions.FormattingEnabled = true;
      this.cbDimensions.Items.AddRange(new object[] {
            "2",
            "3"});
      this.cbDimensions.Location = new System.Drawing.Point(93, 121);
      this.cbDimensions.Name = "cbDimensions";
      this.cbDimensions.Size = new System.Drawing.Size(144, 21);
      this.cbDimensions.TabIndex = 5;
      // 
      // lbDimensions
      // 
      this.lbDimensions.AutoSize = true;
      this.lbDimensions.Location = new System.Drawing.Point(13, 124);
      this.lbDimensions.Name = "lbDimensions";
      this.lbDimensions.Size = new System.Drawing.Size(61, 13);
      this.lbDimensions.TabIndex = 4;
      this.lbDimensions.Text = "Dimensions";
      // 
      // Layers
      // 
      this.Layers.AutoSize = true;
      this.Layers.Location = new System.Drawing.Point(13, 54);
      this.Layers.Name = "Layers";
      this.Layers.Size = new System.Drawing.Size(38, 13);
      this.Layers.TabIndex = 2;
      this.Layers.Text = "Layers";
      // 
      // txtNoPoints
      // 
      this.txtNoPoints.Location = new System.Drawing.Point(93, 19);
      this.txtNoPoints.Name = "txtNoPoints";
      this.txtNoPoints.Size = new System.Drawing.Size(144, 20);
      this.txtNoPoints.TabIndex = 1;
      this.txtNoPoints.Text = "1000";
      // 
      // lbNoPoints
      // 
      this.lbNoPoints.AutoSize = true;
      this.lbNoPoints.Location = new System.Drawing.Point(13, 22);
      this.lbNoPoints.Name = "lbNoPoints";
      this.lbNoPoints.Size = new System.Drawing.Size(49, 13);
      this.lbNoPoints.TabIndex = 0;
      this.lbNoPoints.Text = "# Points:";
      // 
      // btnAcept
      // 
      this.btnAcept.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnAcept.Location = new System.Drawing.Point(133, 220);
      this.btnAcept.Name = "btnAcept";
      this.btnAcept.Size = new System.Drawing.Size(75, 23);
      this.btnAcept.TabIndex = 1;
      this.btnAcept.Text = "Accept";
      this.btnAcept.UseVisualStyleBackColor = true;
      this.btnAcept.Click += new System.EventHandler(this.btnAcept_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(221, 220);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // frmCebolla
      // 
      this.AcceptButton = this.btnAcept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(428, 262);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnAcept);
      this.Controls.Add(this.groupBox1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "frmCebolla";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Onion";
      this.Load += new System.EventHandler(this.frmPointsUnifor_Load);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLayers)).EndInit();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFactor)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.TextBox txtNoPoints;
    private System.Windows.Forms.Label lbNoPoints;
    private System.Windows.Forms.Label Layers;
    private System.Windows.Forms.Button btnAcept;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.ComboBox cbDimensions;
    private System.Windows.Forms.Label lbDimensions;
    private System.Windows.Forms.CheckBox cbToMix;
    private System.Windows.Forms.NumericUpDown numericUpDownFactor;
    private System.Windows.Forms.Label lbFactorRadio;
    private System.Windows.Forms.NumericUpDown numericUpDownLayers;
    private System.Windows.Forms.TextBox txtRadio2;
    private System.Windows.Forms.Label lbRadio2;
    private System.Windows.Forms.TextBox txtRadio1;
    private System.Windows.Forms.Label lbRadio1;
  }
}