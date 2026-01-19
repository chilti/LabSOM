namespace LabSOM2D.Forms
{
   partial class frmMapPopUp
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
         this.uCtrPanelMapasWPF1 = new LabSOM2D.Controls.UCtrPanelMapasWPF();
         this.SuspendLayout();
         // 
         // uCtrPanelMapasWPF1
         // 
         this.uCtrPanelMapasWPF1.AutoScroll = true;
         this.uCtrPanelMapasWPF1.BackColor = System.Drawing.SystemColors.ButtonShadow;
         this.uCtrPanelMapasWPF1.Location = new System.Drawing.Point(16, 15);
         this.uCtrPanelMapasWPF1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
         this.uCtrPanelMapasWPF1.Name = "uCtrPanelMapasWPF1";
         this.uCtrPanelMapasWPF1.Size = new System.Drawing.Size(1028, 799);
         this.uCtrPanelMapasWPF1.TabIndex = 0;
         // 
         // frmMapPopUp
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.ClientSize = new System.Drawing.Size(1060, 828);
         this.Controls.Add(this.uCtrPanelMapasWPF1);
         this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
         this.Name = "frmMapPopUp";
         this.Text = "Maps";
         this.ResumeLayout(false);

      }


      #endregion

      private Controls.UCtrPanelMapasWPF uCtrPanelMapasWPF1;
   }
}