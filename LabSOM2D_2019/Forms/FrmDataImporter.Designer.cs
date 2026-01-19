namespace LabSOM2D.Forms
{
  partial class FrmDataImporter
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
      this.btnAccept = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.uCtrlTextDataImporter1 = new LabSOM2D.Controls.UCtrlTextDataImporter();
      this.SuspendLayout();
      // 
      // btnAccept
      // 
      this.btnAccept.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnAccept.Location = new System.Drawing.Point(229, 563);
      this.btnAccept.Name = "btnAccept";
      this.btnAccept.Size = new System.Drawing.Size(75, 23);
      this.btnAccept.TabIndex = 1;
      this.btnAccept.Text = "Accept";
      this.btnAccept.UseVisualStyleBackColor = true;
      this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(326, 563);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // uCtrlTextDataImporter1
      // 
      this.uCtrlTextDataImporter1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.uCtrlTextDataImporter1.Location = new System.Drawing.Point(1, 12);
      this.uCtrlTextDataImporter1.Name = "uCtrlTextDataImporter1";
      this.uCtrlTextDataImporter1.Size = new System.Drawing.Size(629, 545);
      this.uCtrlTextDataImporter1.TabIndex = 0;
      // 
      // FrmDataImporter
      // 
      this.AcceptButton = this.btnAccept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.CancelButton = this.btnCancel;
      this.ClientSize = new System.Drawing.Size(630, 611);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnAccept);
      this.Controls.Add(this.uCtrlTextDataImporter1);
      this.Name = "FrmDataImporter";
      this.Text = "Text Data Importer";
      this.ResumeLayout(false);

    }

    #endregion

    private LabSOM2D.Controls.UCtrlTextDataImporter uCtrlTextDataImporter1;
    private System.Windows.Forms.Button btnAccept;
    private System.Windows.Forms.Button btnCancel;
  }
}