namespace LabSOM2D.Forms
{
  partial class frmDistanceArgsLInfinito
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
      this.comboBox1 = new System.Windows.Forms.ComboBox();
      this.BtnAccept = new System.Windows.Forms.Button();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.comboBox1);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(193, 50);
      this.groupBox1.TabIndex = 1;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Selecting Args Distance";
      // 
      // comboBox1
      // 
      this.comboBox1.FormattingEnabled = true;
      this.comboBox1.Items.AddRange(new object[] {
            "UNO",
            "MEAN",
            "SINGLE",
            "RELAXED SINGLE",
            "COMPLETE"});
      this.comboBox1.Location = new System.Drawing.Point(6, 19);
      this.comboBox1.Name = "comboBox1";
      this.comboBox1.Size = new System.Drawing.Size(174, 21);
      this.comboBox1.TabIndex = 2;
      // 
      // BtnAccept
      // 
      this.BtnAccept.Location = new System.Drawing.Point(66, 79);
      this.BtnAccept.Name = "BtnAccept";
      this.BtnAccept.Size = new System.Drawing.Size(75, 23);
      this.BtnAccept.TabIndex = 2;
      this.BtnAccept.Text = "Ok";
      this.BtnAccept.UseVisualStyleBackColor = true;
      this.BtnAccept.Click += new System.EventHandler(this.BtnAccept_Click);
      // 
      // frmDistanceArgsLInfinito
      // 
      this.AcceptButton = this.BtnAccept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(221, 114);
      this.Controls.Add(this.BtnAccept);
      this.Controls.Add(this.groupBox1);
      this.Name = "frmDistanceArgsLInfinito";
      this.Text = "frmDistanceArgsLInfinito";
      this.groupBox1.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.Button BtnAccept;
  }
}