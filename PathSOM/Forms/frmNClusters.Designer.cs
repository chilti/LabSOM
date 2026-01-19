namespace LabSOM2D.Forms
{
    partial class frmNClusters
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
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.lbNoClusters = new System.Windows.Forms.Label();
      this.lbMaxR = new System.Windows.Forms.Label();
      this.txtNoClusters = new System.Windows.Forms.TextBox();
      this.txtMaxR = new System.Windows.Forms.TextBox();
      this.lbDimensions = new System.Windows.Forms.Label();
      this.txtScale = new System.Windows.Forms.TextBox();
      this.lbScale = new System.Windows.Forms.Label();
      this.txtNoPoints = new System.Windows.Forms.TextBox();
      this.lbNoPoints = new System.Windows.Forms.Label();
      this.btnAcept = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
      this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
      this.groupBox1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.numericUpDown1);
      this.groupBox1.Controls.Add(this.lbNoClusters);
      this.groupBox1.Controls.Add(this.lbMaxR);
      this.groupBox1.Controls.Add(this.txtNoClusters);
      this.groupBox1.Controls.Add(this.txtMaxR);
      this.groupBox1.Controls.Add(this.lbDimensions);
      this.groupBox1.Controls.Add(this.txtScale);
      this.groupBox1.Controls.Add(this.lbScale);
      this.groupBox1.Controls.Add(this.txtNoPoints);
      this.groupBox1.Controls.Add(this.lbNoPoints);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(398, 123);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Parameters";
      // 
      // lbNoClusters
      // 
      this.lbNoClusters.AutoSize = true;
      this.lbNoClusters.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbNoClusters.Location = new System.Drawing.Point(267, 22);
      this.lbNoClusters.Name = "lbNoClusters";
      this.lbNoClusters.Size = new System.Drawing.Size(66, 14);
      this.lbNoClusters.TabIndex = 25;
      this.lbNoClusters.Text = "No. Clusters";
      // 
      // lbMaxR
      // 
      this.lbMaxR.AutoSize = true;
      this.lbMaxR.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMaxR.Location = new System.Drawing.Point(267, 54);
      this.lbMaxR.Name = "lbMaxR";
      this.lbMaxR.Size = new System.Drawing.Size(69, 14);
      this.lbMaxR.TabIndex = 26;
      this.lbMaxR.Text = "Max Radious";
      // 
      // txtNoClusters
      // 
      this.txtNoClusters.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtNoClusters.Location = new System.Drawing.Point(346, 20);
      this.txtNoClusters.Name = "txtNoClusters";
      this.txtNoClusters.Size = new System.Drawing.Size(32, 19);
      this.txtNoClusters.TabIndex = 23;
      this.txtNoClusters.Text = "10";
      // 
      // txtMaxR
      // 
      this.txtMaxR.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtMaxR.Location = new System.Drawing.Point(346, 52);
      this.txtMaxR.Name = "txtMaxR";
      this.txtMaxR.Size = new System.Drawing.Size(32, 19);
      this.txtMaxR.TabIndex = 24;
      this.txtMaxR.Text = "3";
      // 
      // lbDimensions
      // 
      this.lbDimensions.AutoSize = true;
      this.lbDimensions.Location = new System.Drawing.Point(6, 87);
      this.lbDimensions.Name = "lbDimensions";
      this.lbDimensions.Size = new System.Drawing.Size(61, 13);
      this.lbDimensions.TabIndex = 4;
      this.lbDimensions.Text = "Dimensions";
      // 
      // txtScale
      // 
      this.txtScale.Location = new System.Drawing.Point(80, 51);
      this.txtScale.Name = "txtScale";
      this.txtScale.Size = new System.Drawing.Size(150, 20);
      this.txtScale.TabIndex = 3;
      this.txtScale.Text = "20";
      // 
      // lbScale
      // 
      this.lbScale.AutoSize = true;
      this.lbScale.Location = new System.Drawing.Point(6, 55);
      this.lbScale.Name = "lbScale";
      this.lbScale.Size = new System.Drawing.Size(34, 13);
      this.lbScale.TabIndex = 2;
      this.lbScale.Text = "Scale";
      // 
      // txtNoPoints
      // 
      this.txtNoPoints.Location = new System.Drawing.Point(80, 19);
      this.txtNoPoints.Name = "txtNoPoints";
      this.txtNoPoints.Size = new System.Drawing.Size(150, 20);
      this.txtNoPoints.TabIndex = 1;
      this.txtNoPoints.Text = "100";
      // 
      // lbNoPoints
      // 
      this.lbNoPoints.AutoSize = true;
      this.lbNoPoints.Location = new System.Drawing.Point(6, 23);
      this.lbNoPoints.Name = "lbNoPoints";
      this.lbNoPoints.Size = new System.Drawing.Size(49, 13);
      this.lbNoPoints.TabIndex = 0;
      this.lbNoPoints.Text = "# Points:";
      // 
      // btnAcept
      // 
      this.btnAcept.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnAcept.Location = new System.Drawing.Point(145, 154);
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
      this.btnCancel.Location = new System.Drawing.Point(241, 154);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // numericUpDown1
      // 
      this.numericUpDown1.Location = new System.Drawing.Point(80, 85);
      this.numericUpDown1.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
      this.numericUpDown1.Name = "numericUpDown1";
      this.numericUpDown1.Size = new System.Drawing.Size(46, 20);
      this.numericUpDown1.TabIndex = 27;
      this.numericUpDown1.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
      // 
      // frmNClusters
      // 
      this.AcceptButton = this.btnAcept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(426, 197);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnAcept);
      this.Controls.Add(this.groupBox1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "frmNClusters";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Clusters";
      this.Load += new System.EventHandler(this.frmPointsUnifor_Load);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.TextBox txtNoPoints;
    private System.Windows.Forms.Label lbNoPoints;
    private System.Windows.Forms.TextBox txtScale;
    private System.Windows.Forms.Label lbScale;
    private System.Windows.Forms.Button btnAcept;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Label lbDimensions;
    private System.Windows.Forms.Label lbNoClusters;
    private System.Windows.Forms.Label lbMaxR;
    private System.Windows.Forms.TextBox txtNoClusters;
    private System.Windows.Forms.TextBox txtMaxR;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.NumericUpDown numericUpDown1;
  }
}