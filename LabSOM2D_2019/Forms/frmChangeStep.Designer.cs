namespace LabSOM2D.Forms
{
  partial class frmChangeStep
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
      this.labelLastStep = new System.Windows.Forms.Label();
      this.textBox1 = new System.Windows.Forms.TextBox();
      this.btnOk = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // labelLastStep
      // 
      this.labelLastStep.AutoSize = true;
      this.labelLastStep.Location = new System.Drawing.Point(13, 28);
      this.labelLastStep.Name = "labelLastStep";
      this.labelLastStep.Size = new System.Drawing.Size(78, 20);
      this.labelLastStep.TabIndex = 0;
      this.labelLastStep.Text = "Last Step";
      // 
      // textBox1
      // 
      this.textBox1.Location = new System.Drawing.Point(110, 28);
      this.textBox1.Name = "textBox1";
      this.textBox1.Size = new System.Drawing.Size(100, 26);
      this.textBox1.TabIndex = 1;
      this.textBox1.Validated += new System.EventHandler(this.textBox1_Validated);
      // 
      // btnOk
      // 
      this.btnOk.Location = new System.Drawing.Point(98, 72);
      this.btnOk.Name = "btnOk";
      this.btnOk.Size = new System.Drawing.Size(75, 39);
      this.btnOk.TabIndex = 2;
      this.btnOk.Text = "Ok";
      this.btnOk.UseVisualStyleBackColor = true;
      this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
      // 
      // frmChangeStep
      // 
      this.AcceptButton = this.btnOk;
      this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(282, 137);
      this.Controls.Add(this.btnOk);
      this.Controls.Add(this.textBox1);
      this.Controls.Add(this.labelLastStep);
      this.Name = "frmChangeStep";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "frmChangeStep";
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Label labelLastStep;
    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.Button btnOk;
  }
}