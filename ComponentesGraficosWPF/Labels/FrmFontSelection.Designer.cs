namespace ComponentesGraficosWPF.Labels
{
  partial class FrmFontSelection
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
      this.btnOk = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.lbSample = new System.Windows.Forms.Label();
      this.panel1 = new System.Windows.Forms.Panel();
      this.numericUpDownMaxNoLabelsToDraw = new System.Windows.Forms.NumericUpDown();
      this.lbMaxNoLabelToDraw = new System.Windows.Forms.Label();
      this.chbDraw = new System.Windows.Forms.CheckBox();
      this.txtLabelSetName = new System.Windows.Forms.TextBox();
      this.lbSetName = new System.Windows.Forms.Label();
      this.btnChangeFont = new System.Windows.Forms.Button();
      this.fontDialog1 = new System.Windows.Forms.FontDialog();
      this.panel1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxNoLabelsToDraw)).BeginInit();
      this.SuspendLayout();
      // 
      // btnOk
      // 
      this.btnOk.Location = new System.Drawing.Point(106, 211);
      this.btnOk.Name = "btnOk";
      this.btnOk.Size = new System.Drawing.Size(75, 23);
      this.btnOk.TabIndex = 0;
      this.btnOk.Text = "Ok";
      this.btnOk.UseVisualStyleBackColor = true;
      this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(187, 211);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 1;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // lbSample
      // 
      this.lbSample.AutoSize = true;
      this.lbSample.Location = new System.Drawing.Point(13, 11);
      this.lbSample.Name = "lbSample";
      this.lbSample.Size = new System.Drawing.Size(42, 13);
      this.lbSample.TabIndex = 2;
      this.lbSample.Text = "Sample";
      // 
      // panel1
      // 
      this.panel1.BackColor = System.Drawing.SystemColors.ControlLight;
      this.panel1.Controls.Add(this.numericUpDownMaxNoLabelsToDraw);
      this.panel1.Controls.Add(this.lbMaxNoLabelToDraw);
      this.panel1.Controls.Add(this.chbDraw);
      this.panel1.Controls.Add(this.txtLabelSetName);
      this.panel1.Controls.Add(this.lbSetName);
      this.panel1.Controls.Add(this.btnChangeFont);
      this.panel1.Controls.Add(this.lbSample);
      this.panel1.Location = new System.Drawing.Point(17, 12);
      this.panel1.Name = "panel1";
      this.panel1.Size = new System.Drawing.Size(245, 183);
      this.panel1.TabIndex = 3;
      // 
      // numericUpDownMaxNoLabelsToDraw
      // 
      this.numericUpDownMaxNoLabelsToDraw.Location = new System.Drawing.Point(183, 136);
      this.numericUpDownMaxNoLabelsToDraw.Name = "numericUpDownMaxNoLabelsToDraw";
      this.numericUpDownMaxNoLabelsToDraw.Size = new System.Drawing.Size(45, 20);
      this.numericUpDownMaxNoLabelsToDraw.TabIndex = 4;
      this.numericUpDownMaxNoLabelsToDraw.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
      // 
      // lbMaxNoLabelToDraw
      // 
      this.lbMaxNoLabelToDraw.AutoSize = true;
      this.lbMaxNoLabelToDraw.Location = new System.Drawing.Point(10, 136);
      this.lbMaxNoLabelToDraw.Name = "lbMaxNoLabelToDraw";
      this.lbMaxNoLabelToDraw.Size = new System.Drawing.Size(167, 13);
      this.lbMaxNoLabelToDraw.TabIndex = 7;
      this.lbMaxNoLabelToDraw.Text = "Maximun number of labels to draw";
      // 
      // chbDraw
      // 
      this.chbDraw.AutoSize = true;
      this.chbDraw.Location = new System.Drawing.Point(16, 106);
      this.chbDraw.Name = "chbDraw";
      this.chbDraw.Size = new System.Drawing.Size(99, 17);
      this.chbDraw.TabIndex = 6;
      this.chbDraw.Text = "Draw the labels";
      this.chbDraw.UseVisualStyleBackColor = true;
      this.chbDraw.CheckedChanged += new System.EventHandler(this.chbDraw_CheckedChanged);
      // 
      // txtLabelSetName
      // 
      this.txtLabelSetName.Location = new System.Drawing.Point(98, 73);
      this.txtLabelSetName.Name = "txtLabelSetName";
      this.txtLabelSetName.Size = new System.Drawing.Size(132, 20);
      this.txtLabelSetName.TabIndex = 5;
      // 
      // lbSetName
      // 
      this.lbSetName.AutoSize = true;
      this.lbSetName.Location = new System.Drawing.Point(13, 77);
      this.lbSetName.Name = "lbSetName";
      this.lbSetName.Size = new System.Drawing.Size(79, 13);
      this.lbSetName.TabIndex = 4;
      this.lbSetName.Text = "Label set name";
      // 
      // btnChangeFont
      // 
      this.btnChangeFont.AutoSize = true;
      this.btnChangeFont.Location = new System.Drawing.Point(13, 37);
      this.btnChangeFont.Name = "btnChangeFont";
      this.btnChangeFont.Size = new System.Drawing.Size(101, 23);
      this.btnChangeFont.TabIndex = 3;
      this.btnChangeFont.Text = "Change Font";
      this.btnChangeFont.UseVisualStyleBackColor = true;
      this.btnChangeFont.Click += new System.EventHandler(this.btnChangeFont_Click);
      // 
      // fontDialog1
      // 
      this.fontDialog1.ShowColor = true;
      // 
      // FrmFontSelection
      // 
      this.AcceptButton = this.btnOk;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(278, 251);
      this.Controls.Add(this.panel1);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnOk);
      this.Name = "FrmFontSelection";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Setting the font";
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxNoLabelsToDraw)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.Label lbSample;
    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.Button btnChangeFont;
    private System.Windows.Forms.FontDialog fontDialog1;
    private System.Windows.Forms.TextBox txtLabelSetName;
    private System.Windows.Forms.Label lbSetName;
    private System.Windows.Forms.CheckBox chbDraw;
    private System.Windows.Forms.NumericUpDown numericUpDownMaxNoLabelsToDraw;
    private System.Windows.Forms.Label lbMaxNoLabelToDraw;
  }
}