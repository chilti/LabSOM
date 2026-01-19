namespace LabSOM2D.Forms
{
  partial class frmNeuronProperties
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
      this.tabControl1 = new System.Windows.Forms.TabControl();
      this.tabPage_General = new System.Windows.Forms.TabPage();
      this.label1 = new System.Windows.Forms.Label();
      this.tabPage2 = new System.Windows.Forms.TabPage();
      this.btnClose = new System.Windows.Forms.Button();
      this.tabControl1.SuspendLayout();
      this.tabPage_General.SuspendLayout();
      this.SuspendLayout();
      // 
      // tabControl1
      // 
      this.tabControl1.Controls.Add(this.tabPage_General);
      this.tabControl1.Controls.Add(this.tabPage2);
      this.tabControl1.Location = new System.Drawing.Point(1, 15);
      this.tabControl1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.tabControl1.Name = "tabControl1";
      this.tabControl1.SelectedIndex = 0;
      this.tabControl1.Size = new System.Drawing.Size(780, 598);
      this.tabControl1.TabIndex = 0;
      // 
      // tabPage_General
      // 
      this.tabPage_General.Controls.Add(this.label1);
      this.tabPage_General.Location = new System.Drawing.Point(4, 25);
      this.tabPage_General.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.tabPage_General.Name = "tabPage_General";
      this.tabPage_General.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.tabPage_General.Size = new System.Drawing.Size(772, 569);
      this.tabPage_General.TabIndex = 0;
      this.tabPage_General.Text = "General";
      this.tabPage_General.UseVisualStyleBackColor = true;
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(9, 2);
      this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(46, 17);
      this.label1.TabIndex = 0;
      this.label1.Text = "label1";
      // 
      // tabPage2
      // 
      this.tabPage2.Location = new System.Drawing.Point(4, 25);
      this.tabPage2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.tabPage2.Name = "tabPage2";
      this.tabPage2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.tabPage2.Size = new System.Drawing.Size(772, 569);
      this.tabPage2.TabIndex = 1;
      this.tabPage2.Text = "tabPage2";
      this.tabPage2.UseVisualStyleBackColor = true;
      // 
      // btnClose
      // 
      this.btnClose.Location = new System.Drawing.Point(341, 634);
      this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.btnClose.Name = "btnClose";
      this.btnClose.Size = new System.Drawing.Size(100, 28);
      this.btnClose.TabIndex = 1;
      this.btnClose.Text = "Close";
      this.btnClose.UseVisualStyleBackColor = true;
      this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
      // 
      // frmNeuronProperties
      // 
      this.AcceptButton = this.btnClose;
      this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(781, 677);
      this.Controls.Add(this.btnClose);
      this.Controls.Add(this.tabControl1);
      this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
      this.Name = "frmNeuronProperties";
      this.Text = "frmNeuronProperties";
      this.tabControl1.ResumeLayout(false);
      this.tabPage_General.ResumeLayout(false);
      this.tabPage_General.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPage_General;
    private System.Windows.Forms.TabPage tabPage2;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.Label label1;
  }
}