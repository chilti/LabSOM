namespace LabSOM2D.Frm
{
  partial class frmData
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
      this.TabPoints = new System.Windows.Forms.TabPage();
      this.grpEcuation = new System.Windows.Forms.GroupBox();
      this.lbEcuation = new System.Windows.Forms.Label();
      this.grpPreview = new System.Windows.Forms.GroupBox();
      this.grbGenerate = new System.Windows.Forms.GroupBox();
      this.btnGen = new System.Windows.Forms.Button();
      this.cb2t = new System.Windows.Forms.CheckBox();
      this.lba = new System.Windows.Forms.Label();
      this.lbb = new System.Windows.Forms.Label();
      this.txta = new System.Windows.Forms.TextBox();
      this.txtb = new System.Windows.Forms.TextBox();
      this.cbDimensions = new System.Windows.Forms.ComboBox();
      this.lbDimensions = new System.Windows.Forms.Label();
      this.txtScale = new System.Windows.Forms.TextBox();
      this.lbScale = new System.Windows.Forms.Label();
      this.txtNoPoints = new System.Windows.Forms.TextBox();
      this.lbNoPoints = new System.Windows.Forms.Label();
      this.panelCambo = new System.Windows.Forms.Panel();
      this.cbLista = new System.Windows.Forms.ComboBox();
      this.tabLoad = new System.Windows.Forms.TabPage();
      this.btnAcept = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();

      this.tabControl1.SuspendLayout();
      this.TabPoints.SuspendLayout();
      this.grpEcuation.SuspendLayout();
      this.grpPreview.SuspendLayout();
      this.grbGenerate.SuspendLayout();
      this.panelCambo.SuspendLayout();
      this.SuspendLayout();
      // 
      // tabControl1
      // 
      this.tabControl1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.tabControl1.Controls.Add(this.TabPoints);
      this.tabControl1.Controls.Add(this.tabLoad);
      this.tabControl1.Location = new System.Drawing.Point(12, 12);
      this.tabControl1.Name = "tabControl1";
      this.tabControl1.SelectedIndex = 0;
      this.tabControl1.Size = new System.Drawing.Size(668, 549);
      this.tabControl1.TabIndex = 0;
      // 
      // TabPoints
      // 
      this.TabPoints.Controls.Add(this.grpEcuation);
      this.TabPoints.Controls.Add(this.grpPreview);
      this.TabPoints.Controls.Add(this.grbGenerate);
      this.TabPoints.Controls.Add(this.panelCambo);
      this.TabPoints.Location = new System.Drawing.Point(4, 22);
      this.TabPoints.Name = "TabPoints";
      this.TabPoints.Padding = new System.Windows.Forms.Padding(3);
      this.TabPoints.Size = new System.Drawing.Size(660, 523);
      this.TabPoints.TabIndex = 1;
      this.TabPoints.Text = "Points";
      this.TabPoints.UseVisualStyleBackColor = true;
      // 
      // grpEcuation
      // 
      this.grpEcuation.Controls.Add(this.lbEcuation);
      this.grpEcuation.Location = new System.Drawing.Point(19, 341);
      this.grpEcuation.Name = "grpEcuation";
      this.grpEcuation.Size = new System.Drawing.Size(283, 166);
      this.grpEcuation.TabIndex = 3;
      this.grpEcuation.TabStop = false;
      this.grpEcuation.Text = "Ecuation";
      // 
      // lbEcuation
      // 
      this.lbEcuation.Location = new System.Drawing.Point(6, 16);
      this.lbEcuation.Name = "lbEcuation";
      this.lbEcuation.Size = new System.Drawing.Size(271, 136);
      this.lbEcuation.TabIndex = 0;
      this.lbEcuation.Text = "E";
      // 
      // grpPreview
      // 
      this.grpPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      //this.grpPreview.Controls.Add(this.gslUserControlPreview);
      this.grpPreview.Location = new System.Drawing.Point(308, 77);
      this.grpPreview.Name = "grpPreview";
      this.grpPreview.Size = new System.Drawing.Size(328, 430);
      this.grpPreview.TabIndex = 2;
      this.grpPreview.TabStop = false;
      this.grpPreview.Text = "Preview";
      // 
      // grbGenerate
      // 
      this.grbGenerate.Controls.Add(this.btnGen);
      this.grbGenerate.Controls.Add(this.cb2t);
      this.grbGenerate.Controls.Add(this.lba);
      this.grbGenerate.Controls.Add(this.lbb);
      this.grbGenerate.Controls.Add(this.txta);
      this.grbGenerate.Controls.Add(this.txtb);
      this.grbGenerate.Controls.Add(this.cbDimensions);
      this.grbGenerate.Controls.Add(this.lbDimensions);
      this.grbGenerate.Controls.Add(this.txtScale);
      this.grbGenerate.Controls.Add(this.lbScale);
      this.grbGenerate.Controls.Add(this.txtNoPoints);
      this.grbGenerate.Controls.Add(this.lbNoPoints);
      this.grbGenerate.Location = new System.Drawing.Point(19, 77);
      this.grbGenerate.Name = "grbGenerate";
      this.grbGenerate.Size = new System.Drawing.Size(283, 258);
      this.grbGenerate.TabIndex = 1;
      this.grbGenerate.TabStop = false;
      this.grbGenerate.Text = "Generate";
      // 
      // btnGen
      // 
      this.btnGen.Location = new System.Drawing.Point(239, 229);
      this.btnGen.Name = "btnGen";
      this.btnGen.Size = new System.Drawing.Size(38, 23);
      this.btnGen.TabIndex = 33;
      this.btnGen.Text = "Gen";
      this.btnGen.UseVisualStyleBackColor = true;
      this.btnGen.Click += new System.EventHandler(this.btnGen_Click);
      // 
      // cb2t
      // 
      this.cb2t.AutoSize = true;
      this.cb2t.Location = new System.Drawing.Point(26, 182);
      this.cb2t.Name = "cb2t";
      this.cb2t.Size = new System.Drawing.Size(104, 17);
      this.cb2t.TabIndex = 32;
      this.cb2t.Text = "Draw\'s two torus";
      // 
      // lba
      // 
      this.lba.AutoSize = true;
      this.lba.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lba.Location = new System.Drawing.Point(23, 119);
      this.lba.Name = "lba";
      this.lba.Size = new System.Drawing.Size(73, 14);
      this.lba.TabIndex = 30;
      this.lba.Text = "Parameter \"a\"";
      // 
      // lbb
      // 
      this.lbb.AutoSize = true;
      this.lbb.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbb.Location = new System.Drawing.Point(23, 151);
      this.lbb.Name = "lbb";
      this.lbb.Size = new System.Drawing.Size(73, 14);
      this.lbb.TabIndex = 31;
      this.lbb.Text = "Parameter \"b\"";
      // 
      // txta
      // 
      this.txta.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txta.Location = new System.Drawing.Point(102, 117);
      this.txta.Name = "txta";
      this.txta.Size = new System.Drawing.Size(32, 19);
      this.txta.TabIndex = 28;
      this.txta.Text = "5";
      // 
      // txtb
      // 
      this.txtb.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtb.Location = new System.Drawing.Point(102, 149);
      this.txtb.Name = "txtb";
      this.txtb.Size = new System.Drawing.Size(32, 19);
      this.txtb.TabIndex = 29;
      this.txtb.Text = "2";
      // 
      // cbDimensions
      // 
      this.cbDimensions.FormattingEnabled = true;
      this.cbDimensions.Items.AddRange(new object[] {
            "2",
            "3"});
      this.cbDimensions.Location = new System.Drawing.Point(97, 80);
      this.cbDimensions.Name = "cbDimensions";
      this.cbDimensions.Size = new System.Drawing.Size(150, 21);
      this.cbDimensions.TabIndex = 11;
      // 
      // lbDimensions
      // 
      this.lbDimensions.AutoSize = true;
      this.lbDimensions.Location = new System.Drawing.Point(23, 84);
      this.lbDimensions.Name = "lbDimensions";
      this.lbDimensions.Size = new System.Drawing.Size(61, 13);
      this.lbDimensions.TabIndex = 10;
      this.lbDimensions.Text = "Dimensions";
      // 
      // txtScale
      // 
      this.txtScale.Location = new System.Drawing.Point(97, 48);
      this.txtScale.Name = "txtScale";
      this.txtScale.Size = new System.Drawing.Size(150, 20);
      this.txtScale.TabIndex = 9;
      this.txtScale.Text = "1.0";
      // 
      // lbScale
      // 
      this.lbScale.AutoSize = true;
      this.lbScale.Location = new System.Drawing.Point(23, 52);
      this.lbScale.Name = "lbScale";
      this.lbScale.Size = new System.Drawing.Size(34, 13);
      this.lbScale.TabIndex = 8;
      this.lbScale.Text = "Scale";
      // 
      // txtNoPoints
      // 
      this.txtNoPoints.Location = new System.Drawing.Point(97, 16);
      this.txtNoPoints.Name = "txtNoPoints";
      this.txtNoPoints.Size = new System.Drawing.Size(150, 20);
      this.txtNoPoints.TabIndex = 7;
      this.txtNoPoints.Text = "1000";
      // 
      // lbNoPoints
      // 
      this.lbNoPoints.AutoSize = true;
      this.lbNoPoints.Location = new System.Drawing.Point(23, 20);
      this.lbNoPoints.Name = "lbNoPoints";
      this.lbNoPoints.Size = new System.Drawing.Size(49, 13);
      this.lbNoPoints.TabIndex = 6;
      this.lbNoPoints.Text = "# Points:";
      // 
      // panelCambo
      // 
      this.panelCambo.Controls.Add(this.cbLista);
      this.panelCambo.Location = new System.Drawing.Point(19, 15);
      this.panelCambo.Name = "panelCambo";
      this.panelCambo.Size = new System.Drawing.Size(617, 44);
      this.panelCambo.TabIndex = 0;
      // 
      // cbLista
      // 
      this.cbLista.FormattingEnabled = true;
      this.cbLista.Items.AddRange(new object[] {
            "Cuadratic",
            "Torus"});
      this.cbLista.Location = new System.Drawing.Point(26, 11);
      this.cbLista.Name = "cbLista";
      this.cbLista.Size = new System.Drawing.Size(257, 21);
      this.cbLista.TabIndex = 0;
      this.cbLista.SelectedIndexChanged += new System.EventHandler(this.cbLista_SelectedIndexChanged);
      // 
      // tabLoad
      // 
      this.tabLoad.Location = new System.Drawing.Point(4, 22);
      this.tabLoad.Name = "tabLoad";
      this.tabLoad.Size = new System.Drawing.Size(660, 523);
      this.tabLoad.TabIndex = 2;
      this.tabLoad.Text = "Load";
      this.tabLoad.UseVisualStyleBackColor = true;
      // 
      // btnAcept
      // 
      this.btnAcept.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnAcept.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnAcept.Location = new System.Drawing.Point(259, 578);
      this.btnAcept.Name = "btnAcept";
      this.btnAcept.Size = new System.Drawing.Size(75, 23);
      this.btnAcept.TabIndex = 1;
      this.btnAcept.Text = "Ok";
      this.btnAcept.UseVisualStyleBackColor = true;
      this.btnAcept.Click += new System.EventHandler(this.btnAcept_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(359, 578);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      //// 
      //// gslUserControlPreview
      //// 
      //this.gslUserControlPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
      //            | System.Windows.Forms.AnchorStyles.Left)
      //            | System.Windows.Forms.AnchorStyles.Right)));
      //this.gslUserControlPreview.Location = new System.Drawing.Point(6, 12);
      //this.gslUserControlPreview.Name = "gslUserControlPreview";
      //this.gslUserControlPreview.Size = new System.Drawing.Size(316, 412);
      //this.gslUserControlPreview.TabIndex = 0;
      // 
      // frmData
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(692, 625);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnAcept);
      this.Controls.Add(this.tabControl1);
      this.Name = "frmData";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Data";
      this.Load += new System.EventHandler(this.frmData_Load);
      this.tabControl1.ResumeLayout(false);
      this.TabPoints.ResumeLayout(false);
      this.grpEcuation.ResumeLayout(false);
      this.grpPreview.ResumeLayout(false);
      this.grbGenerate.ResumeLayout(false);
      this.grbGenerate.PerformLayout();
      this.panelCambo.ResumeLayout(false);
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.TabControl tabControl1;
    private System.Windows.Forms.TabPage TabPoints;
    private System.Windows.Forms.Panel panelCambo;
    private System.Windows.Forms.ComboBox cbLista;
    private System.Windows.Forms.TabPage tabLoad;
    private System.Windows.Forms.GroupBox grpPreview;
    private System.Windows.Forms.GroupBox grbGenerate;
    private System.Windows.Forms.ComboBox cbDimensions;
    private System.Windows.Forms.Label lbDimensions;
    private System.Windows.Forms.TextBox txtScale;
    private System.Windows.Forms.Label lbScale;
    private System.Windows.Forms.TextBox txtNoPoints;
    private System.Windows.Forms.Label lbNoPoints;
    private System.Windows.Forms.CheckBox cb2t;
    private System.Windows.Forms.Label lba;
    private System.Windows.Forms.Label lbb;
    private System.Windows.Forms.TextBox txta;
    private System.Windows.Forms.TextBox txtb;
    private System.Windows.Forms.Button btnGen;
    private System.Windows.Forms.GroupBox grpEcuation;
    private System.Windows.Forms.Label lbEcuation;
    private System.Windows.Forms.Button btnAcept;
    private System.Windows.Forms.Button btnCancel;
    
  }
}