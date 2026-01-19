namespace ComponentesGraficosWPF.Labels
{
  partial class FrmLabelSetPropertiesEdition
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
         this.btnOk = new System.Windows.Forms.Button();
         this.listBoxLabelSets = new System.Windows.Forms.ListBox();
         this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
         this.SuspendLayout();
         // 
         // btnOk
         // 
         this.btnOk.Location = new System.Drawing.Point(94, 160);
         this.btnOk.Name = "btnOk";
         this.btnOk.Size = new System.Drawing.Size(75, 23);
         this.btnOk.TabIndex = 0;
         this.btnOk.Text = "Ok";
         this.btnOk.UseVisualStyleBackColor = true;
         this.btnOk.Click += new System.EventHandler(this.btnOk_Click);
         // 
         // listBoxLabelSets
         // 
         this.listBoxLabelSets.FormattingEnabled = true;
         this.listBoxLabelSets.Location = new System.Drawing.Point(15, 12);
         this.listBoxLabelSets.Name = "listBoxLabelSets";
         this.listBoxLabelSets.Size = new System.Drawing.Size(233, 134);
         this.listBoxLabelSets.TabIndex = 2;
         this.toolTip1.SetToolTip(this.listBoxLabelSets, "Double clic to enter font properties");
         this.listBoxLabelSets.DoubleClick += new System.EventHandler(this.listBoxLabelSets_DoubleClick);
         this.listBoxLabelSets.KeyDown += new System.Windows.Forms.KeyEventHandler(this.listBoxLabelSets_KeyDown);
         // 
         // FrmLabelSetPropertiesEdition
         // 
         this.AcceptButton = this.btnOk;
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(262, 195);
         this.Controls.Add(this.listBoxLabelSets);
         this.Controls.Add(this.btnOk);
         this.Name = "FrmLabelSetPropertiesEdition";
         this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
         this.Text = "Properties edition";
         this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Button btnOk;
    private System.Windows.Forms.ListBox listBoxLabelSets;
      private System.Windows.Forms.ToolTip toolTip1;
   }
}