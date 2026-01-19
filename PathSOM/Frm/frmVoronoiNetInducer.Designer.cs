namespace LabSOM2D.Frm
{
  partial class frmVoronoiNetInducer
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
      this.tabControl1 = new System.Windows.Forms.TabControl();
      this.tabPageM = new System.Windows.Forms.TabPage();
      this.dataGridViewM = new System.Windows.Forms.DataGridView();
      this.tabPageO = new System.Windows.Forms.TabPage();
      this.dataGridViewO = new System.Windows.Forms.DataGridView();
      this.tabPageG = new System.Windows.Forms.TabPage();
      this.dataGridViewG = new System.Windows.Forms.DataGridView();
      this.tabPagePowG = new System.Windows.Forms.TabPage();
      this.dataGridViewPowG = new System.Windows.Forms.DataGridView();
      this.tabPageL = new System.Windows.Forms.TabPage();
      this.dataGridViewL = new System.Windows.Forms.DataGridView();
      this.tabPageMap = new System.Windows.Forms.TabPage();
      this.txtFactor = new System.Windows.Forms.TextBox();
      this.lbHigh = new System.Windows.Forms.Label();
      this.cbHigh = new System.Windows.Forms.ComboBox();
      this.lbColor = new System.Windows.Forms.Label();
      this.cbColor = new System.Windows.Forms.ComboBox();
      this.gslUserControlMapa1 = new SOM.gsl.GSLUserControlMapa();
      this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
      this.highToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.nodesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
      this.tabControl1.SuspendLayout();
      this.tabPageM.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewM)).BeginInit();
      this.tabPageO.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewO)).BeginInit();
      this.tabPageG.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewG)).BeginInit();
      this.tabPagePowG.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPowG)).BeginInit();
      this.tabPageL.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewL)).BeginInit();
      this.tabPageMap.SuspendLayout();
      this.contextMenuStrip.SuspendLayout();
      this.SuspendLayout();
      // 
      // tabControl1
      // 
      this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.tabControl1.Controls.Add(this.tabPageM);
      this.tabControl1.Controls.Add(this.tabPageO);
      this.tabControl1.Controls.Add(this.tabPageG);
      this.tabControl1.Controls.Add(this.tabPagePowG);
      this.tabControl1.Controls.Add(this.tabPageL);
      this.tabControl1.Controls.Add(this.tabPageMap);
      this.tabControl1.Location = new System.Drawing.Point(0, 26);
      this.tabControl1.Name = "tabControl1";
      this.tabControl1.SelectedIndex = 0;
      this.tabControl1.Size = new System.Drawing.Size(598, 444);
      this.tabControl1.TabIndex = 0;
      // 
      // tabPageM
      // 
      this.tabPageM.Controls.Add(this.dataGridViewM);
      this.tabPageM.Location = new System.Drawing.Point(4, 22);
      this.tabPageM.Name = "tabPageM";
      this.tabPageM.Padding = new System.Windows.Forms.Padding(3);
      this.tabPageM.Size = new System.Drawing.Size(590, 418);
      this.tabPageM.TabIndex = 0;
      this.tabPageM.Text = "M";
      this.tabPageM.UseVisualStyleBackColor = true;
      // 
      // dataGridViewM
      // 
      this.dataGridViewM.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dataGridViewM.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dataGridViewM.Location = new System.Drawing.Point(0, 0);
      this.dataGridViewM.Name = "dataGridViewM";
      this.dataGridViewM.Size = new System.Drawing.Size(587, 418);
      this.dataGridViewM.TabIndex = 0;
      // 
      // tabPageO
      // 
      this.tabPageO.Controls.Add(this.dataGridViewO);
      this.tabPageO.Location = new System.Drawing.Point(4, 22);
      this.tabPageO.Name = "tabPageO";
      this.tabPageO.Padding = new System.Windows.Forms.Padding(3);
      this.tabPageO.Size = new System.Drawing.Size(590, 418);
      this.tabPageO.TabIndex = 1;
      this.tabPageO.Text = "O";
      this.tabPageO.UseVisualStyleBackColor = true;
      // 
      // dataGridViewO
      // 
      this.dataGridViewO.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dataGridViewO.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dataGridViewO.Location = new System.Drawing.Point(2, 0);
      this.dataGridViewO.Name = "dataGridViewO";
      this.dataGridViewO.Size = new System.Drawing.Size(587, 418);
      this.dataGridViewO.TabIndex = 1;
      // 
      // tabPageG
      // 
      this.tabPageG.Controls.Add(this.dataGridViewG);
      this.tabPageG.Location = new System.Drawing.Point(4, 22);
      this.tabPageG.Name = "tabPageG";
      this.tabPageG.Size = new System.Drawing.Size(590, 418);
      this.tabPageG.TabIndex = 2;
      this.tabPageG.Text = "G";
      this.tabPageG.UseVisualStyleBackColor = true;
      // 
      // dataGridViewG
      // 
      this.dataGridViewG.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dataGridViewG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dataGridViewG.Location = new System.Drawing.Point(2, 0);
      this.dataGridViewG.Name = "dataGridViewG";
      this.dataGridViewG.Size = new System.Drawing.Size(587, 418);
      this.dataGridViewG.TabIndex = 1;
      this.dataGridViewG.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewG_CellContentClick);
      // 
      // tabPagePowG
      // 
      this.tabPagePowG.Controls.Add(this.dataGridViewPowG);
      this.tabPagePowG.Location = new System.Drawing.Point(4, 22);
      this.tabPagePowG.Name = "tabPagePowG";
      this.tabPagePowG.Size = new System.Drawing.Size(590, 418);
      this.tabPagePowG.TabIndex = 3;
      this.tabPagePowG.Text = "Pow G";
      this.tabPagePowG.UseVisualStyleBackColor = true;
      // 
      // dataGridViewPowG
      // 
      this.dataGridViewPowG.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dataGridViewPowG.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dataGridViewPowG.Location = new System.Drawing.Point(2, 0);
      this.dataGridViewPowG.Name = "dataGridViewPowG";
      this.dataGridViewPowG.Size = new System.Drawing.Size(587, 418);
      this.dataGridViewPowG.TabIndex = 1;
      // 
      // tabPageL
      // 
      this.tabPageL.Controls.Add(this.dataGridViewL);
      this.tabPageL.Location = new System.Drawing.Point(4, 22);
      this.tabPageL.Name = "tabPageL";
      this.tabPageL.Size = new System.Drawing.Size(590, 418);
      this.tabPageL.TabIndex = 4;
      this.tabPageL.Text = "L";
      this.tabPageL.UseVisualStyleBackColor = true;
      // 
      // dataGridViewL
      // 
      this.dataGridViewL.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.dataGridViewL.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
      this.dataGridViewL.Location = new System.Drawing.Point(2, 0);
      this.dataGridViewL.Name = "dataGridViewL";
      this.dataGridViewL.Size = new System.Drawing.Size(587, 418);
      this.dataGridViewL.TabIndex = 1;
      // 
      // tabPageMap
      // 
      this.tabPageMap.Controls.Add(this.txtFactor);
      this.tabPageMap.Controls.Add(this.lbHigh);
      this.tabPageMap.Controls.Add(this.cbHigh);
      this.tabPageMap.Controls.Add(this.lbColor);
      this.tabPageMap.Controls.Add(this.cbColor);
      this.tabPageMap.Controls.Add(this.gslUserControlMapa1);
      this.tabPageMap.Location = new System.Drawing.Point(4, 22);
      this.tabPageMap.Name = "tabPageMap";
      this.tabPageMap.Size = new System.Drawing.Size(590, 418);
      this.tabPageMap.TabIndex = 5;
      this.tabPageMap.Text = "Map";
      this.tabPageMap.UseVisualStyleBackColor = true;
      // 
      // txtFactor
      // 
      this.txtFactor.Location = new System.Drawing.Point(397, 3);
      this.txtFactor.Name = "txtFactor";
      this.txtFactor.Size = new System.Drawing.Size(55, 20);
      this.txtFactor.TabIndex = 5;
      this.txtFactor.Text = "100";
      this.txtFactor.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFactor_KeyPress);
      // 
      // lbHigh
      // 
      this.lbHigh.AutoSize = true;
      this.lbHigh.Location = new System.Drawing.Point(177, 6);
      this.lbHigh.Name = "lbHigh";
      this.lbHigh.Size = new System.Drawing.Size(29, 13);
      this.lbHigh.TabIndex = 4;
      this.lbHigh.Text = "High";
      // 
      // cbHigh
      // 
      this.cbHigh.FormattingEnabled = true;
      this.cbHigh.Location = new System.Drawing.Point(214, 3);
      this.cbHigh.Name = "cbHigh";
      this.cbHigh.Size = new System.Drawing.Size(121, 21);
      this.cbHigh.TabIndex = 3;
      this.cbHigh.SelectedIndexChanged += new System.EventHandler(this.cbHigh_SelectedIndexChanged);
      // 
      // lbColor
      // 
      this.lbColor.AutoSize = true;
      this.lbColor.Location = new System.Drawing.Point(8, 6);
      this.lbColor.Name = "lbColor";
      this.lbColor.Size = new System.Drawing.Size(31, 13);
      this.lbColor.TabIndex = 2;
      this.lbColor.Text = "Color";
      // 
      // cbColor
      // 
      this.cbColor.FormattingEnabled = true;
      this.cbColor.Location = new System.Drawing.Point(45, 3);
      this.cbColor.Name = "cbColor";
      this.cbColor.Size = new System.Drawing.Size(121, 21);
      this.cbColor.TabIndex = 1;
      this.cbColor.SelectedIndexChanged += new System.EventHandler(this.cbColor_SelectedIndexChanged);
      // 
      // gslUserControlMapa1
      // 
      this.gslUserControlMapa1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.gslUserControlMapa1.ContextMenuStrip = this.contextMenuStrip;
      this.gslUserControlMapa1.FactorToNeuron = 1F;
      this.gslUserControlMapa1.Location = new System.Drawing.Point(-1, 30);
      this.gslUserControlMapa1.Name = "gslUserControlMapa1";
      this.gslUserControlMapa1.Size = new System.Drawing.Size(590, 385);
      this.gslUserControlMapa1.Surface = false;
      this.gslUserControlMapa1.TabIndex = 0;
      // 
      // contextMenuStrip
      // 
      this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.highToolStripMenuItem,
            this.nodesToolStripMenuItem});
      this.contextMenuStrip.Name = "contextMenuStrip";
      this.contextMenuStrip.Size = new System.Drawing.Size(106, 48);
      // 
      // highToolStripMenuItem
      // 
      this.highToolStripMenuItem.CheckOnClick = true;
      this.highToolStripMenuItem.Name = "highToolStripMenuItem";
      this.highToolStripMenuItem.Size = new System.Drawing.Size(105, 22);
      this.highToolStripMenuItem.Text = "High";
      this.highToolStripMenuItem.Click += new System.EventHandler(this.highToolStripMenuItem_Click);
      // 
      // nodesToolStripMenuItem
      // 
      this.nodesToolStripMenuItem.CheckOnClick = true;
      this.nodesToolStripMenuItem.Name = "nodesToolStripMenuItem";
      this.nodesToolStripMenuItem.Size = new System.Drawing.Size(105, 22);
      this.nodesToolStripMenuItem.Text = "Nodes";
      this.nodesToolStripMenuItem.Click += new System.EventHandler(this.nodesToolStripMenuItem_Click);
      // 
      // frmVoronoiNetInducer
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(597, 471);
      this.Controls.Add(this.tabControl1);
      this.Name = "frmVoronoiNetInducer";
      this.Text = "frmVoronoiNetInducer";
      this.tabControl1.ResumeLayout(false);
      this.tabPageM.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewM)).EndInit();
      this.tabPageO.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewO)).EndInit();
      this.tabPageG.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewG)).EndInit();
      this.tabPagePowG.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPowG)).EndInit();
      this.tabPageL.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dataGridViewL)).EndInit();
      this.tabPageMap.ResumeLayout(false);
      this.tabPageMap.PerformLayout();
      this.contextMenuStrip.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage tabPageM;
    private System.Windows.Forms.TabPage tabPageO;
    private System.Windows.Forms.TabPage tabPageG;
    private System.Windows.Forms.TabPage tabPagePowG;
    private System.Windows.Forms.TabPage tabPageL;
    private System.Windows.Forms.TabPage tabPageMap;
    private System.Windows.Forms.DataGridView dataGridViewM;
    private System.Windows.Forms.DataGridView dataGridViewO;
    private System.Windows.Forms.DataGridView dataGridViewG;
    private System.Windows.Forms.DataGridView dataGridViewPowG;
    private System.Windows.Forms.DataGridView dataGridViewL;
    private SOM.gsl.GSLUserControlMapa gslUserControlMapa1;
    private System.Windows.Forms.Label lbHigh;
    private System.Windows.Forms.ComboBox cbHigh;
    private System.Windows.Forms.Label lbColor;
    private System.Windows.Forms.ComboBox cbColor;
    private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
    private System.Windows.Forms.ToolStripMenuItem highToolStripMenuItem;
    private System.Windows.Forms.TextBox txtFactor;
    private System.Windows.Forms.ToolStripMenuItem nodesToolStripMenuItem;
  }
}