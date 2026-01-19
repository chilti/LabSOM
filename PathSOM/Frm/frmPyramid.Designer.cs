namespace LabSOM2D.Frm
{
  partial class frmPyramid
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
      this.cbMix = new System.Windows.Forms.CheckBox();
      this.lblength = new System.Windows.Forms.Label();
      this.lbwide = new System.Windows.Forms.Label();
      this.txtLength = new System.Windows.Forms.TextBox();
      this.txtWide = new System.Windows.Forms.TextBox();
      this.cbDimensions = new System.Windows.Forms.ComboBox();
      this.lbDimensions = new System.Windows.Forms.Label();
      this.txtHeigth = new System.Windows.Forms.TextBox();
      this.lbheight = new System.Windows.Forms.Label();
      this.txtNoPoints = new System.Windows.Forms.TextBox();
      this.lbNoPoints = new System.Windows.Forms.Label();
      this.btnAcept = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.cbMix);
      this.groupBox1.Controls.Add(this.lblength);
      this.groupBox1.Controls.Add(this.lbwide);
      this.groupBox1.Controls.Add(this.txtLength);
      this.groupBox1.Controls.Add(this.txtWide);
      this.groupBox1.Controls.Add(this.cbDimensions);
      this.groupBox1.Controls.Add(this.lbDimensions);
      this.groupBox1.Controls.Add(this.txtHeigth);
      this.groupBox1.Controls.Add(this.lbheight);
      this.groupBox1.Controls.Add(this.txtNoPoints);
      this.groupBox1.Controls.Add(this.lbNoPoints);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(398, 115);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Parameters";
      // 
      // cbMix
      // 
      this.cbMix.AutoSize = true;
      this.cbMix.Location = new System.Drawing.Point(20, 87);
      this.cbMix.Name = "cbMix";
      this.cbMix.Size = new System.Drawing.Size(58, 17);
      this.cbMix.TabIndex = 27;
      this.cbMix.Text = "To Mix";
      // 
      // lblength
      // 
      this.lblength.AutoSize = true;
      this.lblength.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lblength.Location = new System.Drawing.Point(267, 22);
      this.lblength.Name = "lblength";
      this.lblength.Size = new System.Drawing.Size(40, 14);
      this.lblength.TabIndex = 25;
      this.lblength.Text = "Length";
      // 
      // lbwide
      // 
      this.lbwide.AutoSize = true;
      this.lbwide.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbwide.Location = new System.Drawing.Point(267, 54);
      this.lbwide.Name = "lbwide";
      this.lbwide.Size = new System.Drawing.Size(31, 14);
      this.lbwide.TabIndex = 26;
      this.lbwide.Text = "Wide";
      // 
      // txtLength
      // 
      this.txtLength.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtLength.Location = new System.Drawing.Point(346, 20);
      this.txtLength.Name = "txtLength";
      this.txtLength.Size = new System.Drawing.Size(32, 19);
      this.txtLength.TabIndex = 23;
      this.txtLength.Text = "4";
      // 
      // txtWide
      // 
      this.txtWide.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtWide.Location = new System.Drawing.Point(346, 52);
      this.txtWide.Name = "txtWide";
      this.txtWide.Size = new System.Drawing.Size(32, 19);
      this.txtWide.TabIndex = 24;
      this.txtWide.Text = "4";
      // 
      // cbDimensions
      // 
      this.cbDimensions.Enabled = false;
      this.cbDimensions.FormattingEnabled = true;
      this.cbDimensions.Items.AddRange(new object[] {
            "2",
            "3"});
      this.cbDimensions.Location = new System.Drawing.Point(91, 54);
      this.cbDimensions.Name = "cbDimensions";
      this.cbDimensions.Size = new System.Drawing.Size(150, 21);
      this.cbDimensions.TabIndex = 5;
      // 
      // lbDimensions
      // 
      this.lbDimensions.AutoSize = true;
      this.lbDimensions.Location = new System.Drawing.Point(17, 58);
      this.lbDimensions.Name = "lbDimensions";
      this.lbDimensions.Size = new System.Drawing.Size(61, 13);
      this.lbDimensions.TabIndex = 4;
      this.lbDimensions.Text = "Dimensions";
      // 
      // txtHeigth
      // 
      this.txtHeigth.Location = new System.Drawing.Point(346, 84);
      this.txtHeigth.Name = "txtHeigth";
      this.txtHeigth.Size = new System.Drawing.Size(32, 20);
      this.txtHeigth.TabIndex = 3;
      this.txtHeigth.Text = "10";
      // 
      // lbheight
      // 
      this.lbheight.AutoSize = true;
      this.lbheight.Location = new System.Drawing.Point(267, 87);
      this.lbheight.Name = "lbheight";
      this.lbheight.Size = new System.Drawing.Size(38, 13);
      this.lbheight.TabIndex = 2;
      this.lbheight.Text = "Height";
      // 
      // txtNoPoints
      // 
      this.txtNoPoints.Location = new System.Drawing.Point(127, 19);
      this.txtNoPoints.Name = "txtNoPoints";
      this.txtNoPoints.Size = new System.Drawing.Size(114, 20);
      this.txtNoPoints.TabIndex = 1;
      this.txtNoPoints.Text = "100";
      // 
      // lbNoPoints
      // 
      this.lbNoPoints.AutoSize = true;
      this.lbNoPoints.Location = new System.Drawing.Point(17, 23);
      this.lbNoPoints.Name = "lbNoPoints";
      this.lbNoPoints.Size = new System.Drawing.Size(98, 13);
      this.lbNoPoints.TabIndex = 0;
      this.lbNoPoints.Text = "# Points by sphere:";
      // 
      // btnAcept
      // 
      this.btnAcept.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnAcept.Location = new System.Drawing.Point(128, 142);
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
      this.btnCancel.Location = new System.Drawing.Point(224, 142);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // frmpyramid
      // 
      this.AcceptButton = this.btnAcept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(426, 181);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnAcept);
      this.Controls.Add(this.groupBox1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "frmpyramid";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Pyramid";
      this.Load += new System.EventHandler(this.frmPointsUnifor_Load);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.TextBox txtNoPoints;
    private System.Windows.Forms.Label lbNoPoints;
    private System.Windows.Forms.TextBox txtHeigth;
    private System.Windows.Forms.Label lbheight;
    private System.Windows.Forms.Button btnAcept;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.ComboBox cbDimensions;
    private System.Windows.Forms.Label lbDimensions;
    private System.Windows.Forms.CheckBox cbMix;
    private System.Windows.Forms.Label lblength;
    private System.Windows.Forms.Label lbwide;
    private System.Windows.Forms.TextBox txtLength;
    private System.Windows.Forms.TextBox txtWide;
    private System.Windows.Forms.ToolTip toolTip1;
  }
}