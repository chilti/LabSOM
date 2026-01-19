namespace Clustering.InterfaceAglomera
{
  partial class frmAglmeraClusteringResultsForm1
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
      this.richTextBoxSalida = new System.Windows.Forms.RichTextBox();
      this.buttonClose = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // richTextBoxSalida
      // 
      this.richTextBoxSalida.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.richTextBoxSalida.Location = new System.Drawing.Point(12, 38);
      this.richTextBoxSalida.Name = "richTextBoxSalida";
      this.richTextBoxSalida.Size = new System.Drawing.Size(776, 333);
      this.richTextBoxSalida.TabIndex = 0;
      this.richTextBoxSalida.Text = "";
      // 
      // buttonClose
      // 
      this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
      this.buttonClose.Location = new System.Drawing.Point(367, 390);
      this.buttonClose.Name = "buttonClose";
      this.buttonClose.Size = new System.Drawing.Size(75, 23);
      this.buttonClose.TabIndex = 1;
      this.buttonClose.Text = "Close";
      this.buttonClose.UseVisualStyleBackColor = true;
      this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
      // 
      // frmAglmeraClusteringResultsForm1
      // 
      this.AcceptButton = this.buttonClose;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(800, 450);
      this.Controls.Add(this.buttonClose);
      this.Controls.Add(this.richTextBoxSalida);
      this.Name = "frmAglmeraClusteringResultsForm1";
      this.Text = "Aglomera\'s clustering evaluation results";
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.RichTextBox richTextBoxSalida;
    private System.Windows.Forms.Button buttonClose;
  }
}