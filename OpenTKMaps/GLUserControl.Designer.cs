namespace OpenTKMaps
{
    partial class GLUserControl
    {
        /// <summary>
        /// Variable del diseñador requerida.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén utilizando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar 
        /// el contenido del método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
         this.components = new System.ComponentModel.Container();
         this.glControl = new OpenTK.GLControl();
         this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
         this.strokeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.greyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
         this.labelName = new System.Windows.Forms.Label();
         this.contextMenuStrip1.SuspendLayout();
         this.SuspendLayout();
         // 
         // glControl
         // 
         this.glControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
         this.glControl.BackColor = System.Drawing.Color.Black;
         this.glControl.Location = new System.Drawing.Point(5, 47);
         this.glControl.Name = "glControl";
         this.glControl.Size = new System.Drawing.Size(474, 410);
         this.glControl.TabIndex = 0;
         this.glControl.VSync = false;
         this.glControl.Load += new System.EventHandler(this.glControl_Load);
         this.glControl.Paint += new System.Windows.Forms.PaintEventHandler(this.glControl_Paint);
         this.glControl.KeyDown += new System.Windows.Forms.KeyEventHandler(this.glControl_KeyDown);
         this.glControl.KeyUp += new System.Windows.Forms.KeyEventHandler(this.glControl_KeyUp);
         this.glControl.MouseDown += new System.Windows.Forms.MouseEventHandler(this.glControl_MouseDown);
         this.glControl.MouseMove += new System.Windows.Forms.MouseEventHandler(this.glControl_MouseMove);
         this.glControl.MouseUp += new System.Windows.Forms.MouseEventHandler(this.glControl_MouseUp);
         this.glControl.Resize += new System.EventHandler(this.glControl_Resize);
         // 
         // contextMenuStrip1
         // 
         this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.strokeToolStripMenuItem,
            this.greyToolStripMenuItem});
         this.contextMenuStrip1.Name = "contextMenuStrip1";
         this.contextMenuStrip1.Size = new System.Drawing.Size(108, 48);
         // 
         // strokeToolStripMenuItem
         // 
         this.strokeToolStripMenuItem.Checked = true;
         this.strokeToolStripMenuItem.CheckOnClick = true;
         this.strokeToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
         this.strokeToolStripMenuItem.Name = "strokeToolStripMenuItem";
         this.strokeToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
         this.strokeToolStripMenuItem.Text = "Stroke";
         this.strokeToolStripMenuItem.Click += new System.EventHandler(this.strokeToolStripMenuItem_Click);
         // 
         // greyToolStripMenuItem
         // 
         this.greyToolStripMenuItem.CheckOnClick = true;
         this.greyToolStripMenuItem.Name = "greyToolStripMenuItem";
         this.greyToolStripMenuItem.Size = new System.Drawing.Size(107, 22);
         this.greyToolStripMenuItem.Text = "Grey";
         this.greyToolStripMenuItem.Click += new System.EventHandler(this.greyToolStripMenuItem_Click);
         // 
         // labelName
         // 
         this.labelName.AutoSize = true;
         this.labelName.Location = new System.Drawing.Point(5, 28);
         this.labelName.Name = "labelName";
         this.labelName.Size = new System.Drawing.Size(0, 13);
         this.labelName.TabIndex = 1;
         // 
         // GLUserControl
         // 
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.AutoValidate = System.Windows.Forms.AutoValidate.EnableAllowFocusChange;
         this.Controls.Add(this.labelName);
         this.Controls.Add(this.glControl);
         this.Name = "GLUserControl";
         this.Size = new System.Drawing.Size(488, 473);
         this.Load += new System.EventHandler(this.UserControl1_Load);
         this.contextMenuStrip1.ResumeLayout(false);
         this.ResumeLayout(false);
         this.PerformLayout();

        }

        #endregion

        private OpenTK.GLControl glControl;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem strokeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem greyToolStripMenuItem;
      private System.Windows.Forms.Label labelName;
   }
}
