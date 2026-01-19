namespace LabSOM2D.Frm
{
  partial class frmClustersOnTourusSpheres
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
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.lbTorus = new System.Windows.Forms.Label();
      this.txtTorus = new System.Windows.Forms.TextBox();
      this.lbSpheres = new System.Windows.Forms.Label();
      this.txtSpheres = new System.Windows.Forms.TextBox();
      this.chkBoxFixed = new System.Windows.Forms.CheckBox();
      this.lbNoClusters = new System.Windows.Forms.Label();
      this.txtNoClusters = new System.Windows.Forms.TextBox();
      this.cbDimensions = new System.Windows.Forms.ComboBox();
      this.lbDimensions = new System.Windows.Forms.Label();
      this.txtScale = new System.Windows.Forms.TextBox();
      this.lbScale = new System.Windows.Forms.Label();
      this.txtNoPoints = new System.Windows.Forms.TextBox();
      this.lbNoPoints = new System.Windows.Forms.Label();
      this.cb2t = new System.Windows.Forms.CheckBox();
      this.lba = new System.Windows.Forms.Label();
      this.lbb = new System.Windows.Forms.Label();
      this.txta = new System.Windows.Forms.TextBox();
      this.txtb = new System.Windows.Forms.TextBox();
      this.label3 = new System.Windows.Forms.Label();
      this.label2 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.lbEcuacion = new System.Windows.Forms.Label();
      this.btnAcept = new System.Windows.Forms.Button();
      this.btnCancel = new System.Windows.Forms.Button();
      this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
      this.lbMaxR = new System.Windows.Forms.Label();
      this.txtMaxR = new System.Windows.Forms.TextBox();
      this.lbSphere = new System.Windows.Forms.Label();
      this.groupBox2 = new System.Windows.Forms.GroupBox();
      this.groupBox1.SuspendLayout();
      this.groupBox2.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.lbTorus);
      this.groupBox1.Controls.Add(this.txtTorus);
      this.groupBox1.Controls.Add(this.lbSpheres);
      this.groupBox1.Controls.Add(this.txtSpheres);
      this.groupBox1.Controls.Add(this.chkBoxFixed);
      this.groupBox1.Controls.Add(this.lbNoClusters);
      this.groupBox1.Controls.Add(this.txtNoClusters);
      this.groupBox1.Controls.Add(this.cbDimensions);
      this.groupBox1.Controls.Add(this.lbDimensions);
      this.groupBox1.Controls.Add(this.txtScale);
      this.groupBox1.Controls.Add(this.lbScale);
      this.groupBox1.Controls.Add(this.txtNoPoints);
      this.groupBox1.Controls.Add(this.lbNoPoints);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(398, 136);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Parameters";
      // 
      // lbTorus
      // 
      this.lbTorus.AutoSize = true;
      this.lbTorus.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbTorus.Location = new System.Drawing.Point(267, 92);
      this.lbTorus.Name = "lbTorus";
      this.lbTorus.Size = new System.Drawing.Size(35, 14);
      this.lbTorus.TabIndex = 46;
      this.lbTorus.Text = "Torus";
      // 
      // txtTorus
      // 
      this.txtTorus.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtTorus.Location = new System.Drawing.Point(346, 90);
      this.txtTorus.Name = "txtTorus";
      this.txtTorus.Size = new System.Drawing.Size(32, 19);
      this.txtTorus.TabIndex = 45;
      this.txtTorus.Text = "5";
      // 
      // lbSpheres
      // 
      this.lbSpheres.AutoSize = true;
      this.lbSpheres.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbSpheres.Location = new System.Drawing.Point(267, 68);
      this.lbSpheres.Name = "lbSpheres";
      this.lbSpheres.Size = new System.Drawing.Size(48, 14);
      this.lbSpheres.TabIndex = 44;
      this.lbSpheres.Text = "Spheres";
      // 
      // txtSpheres
      // 
      this.txtSpheres.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtSpheres.Location = new System.Drawing.Point(346, 66);
      this.txtSpheres.Name = "txtSpheres";
      this.txtSpheres.Size = new System.Drawing.Size(32, 19);
      this.txtSpheres.TabIndex = 43;
      this.txtSpheres.Text = "5";
      // 
      // chkBoxFixed
      // 
      this.chkBoxFixed.AutoSize = true;
      this.chkBoxFixed.Checked = true;
      this.chkBoxFixed.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chkBoxFixed.Location = new System.Drawing.Point(270, 45);
      this.chkBoxFixed.Name = "chkBoxFixed";
      this.chkBoxFixed.Size = new System.Drawing.Size(51, 17);
      this.chkBoxFixed.TabIndex = 42;
      this.chkBoxFixed.Text = "Fixed";
      this.chkBoxFixed.UseVisualStyleBackColor = true;
      this.chkBoxFixed.CheckedChanged += new System.EventHandler(this.chkBoxFixed_CheckedChanged);
      // 
      // lbNoClusters
      // 
      this.lbNoClusters.AutoSize = true;
      this.lbNoClusters.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbNoClusters.Location = new System.Drawing.Point(267, 22);
      this.lbNoClusters.Name = "lbNoClusters";
      this.lbNoClusters.Size = new System.Drawing.Size(66, 14);
      this.lbNoClusters.TabIndex = 25;
      this.lbNoClusters.Text = "No. Clusters";
      // 
      // txtNoClusters
      // 
      this.txtNoClusters.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtNoClusters.Location = new System.Drawing.Point(346, 20);
      this.txtNoClusters.Name = "txtNoClusters";
      this.txtNoClusters.Size = new System.Drawing.Size(32, 19);
      this.txtNoClusters.TabIndex = 23;
      this.txtNoClusters.Text = "10";
      // 
      // cbDimensions
      // 
      this.cbDimensions.Enabled = false;
      this.cbDimensions.FormattingEnabled = true;
      this.cbDimensions.Items.AddRange(new object[] {
            "3"});
      this.cbDimensions.Location = new System.Drawing.Point(80, 83);
      this.cbDimensions.Name = "cbDimensions";
      this.cbDimensions.Size = new System.Drawing.Size(150, 21);
      this.cbDimensions.TabIndex = 5;
      // 
      // lbDimensions
      // 
      this.lbDimensions.AutoSize = true;
      this.lbDimensions.Location = new System.Drawing.Point(6, 87);
      this.lbDimensions.Name = "lbDimensions";
      this.lbDimensions.Size = new System.Drawing.Size(61, 13);
      this.lbDimensions.TabIndex = 4;
      this.lbDimensions.Text = "Dimensions";
      // 
      // txtScale
      // 
      this.txtScale.Location = new System.Drawing.Point(80, 51);
      this.txtScale.Name = "txtScale";
      this.txtScale.Size = new System.Drawing.Size(150, 20);
      this.txtScale.TabIndex = 3;
      this.txtScale.Text = "20";
      // 
      // lbScale
      // 
      this.lbScale.AutoSize = true;
      this.lbScale.Location = new System.Drawing.Point(6, 55);
      this.lbScale.Name = "lbScale";
      this.lbScale.Size = new System.Drawing.Size(34, 13);
      this.lbScale.TabIndex = 2;
      this.lbScale.Text = "Scale";
      // 
      // txtNoPoints
      // 
      this.txtNoPoints.Location = new System.Drawing.Point(80, 19);
      this.txtNoPoints.Name = "txtNoPoints";
      this.txtNoPoints.Size = new System.Drawing.Size(150, 20);
      this.txtNoPoints.TabIndex = 1;
      this.txtNoPoints.Text = "250";
      // 
      // lbNoPoints
      // 
      this.lbNoPoints.AutoSize = true;
      this.lbNoPoints.Location = new System.Drawing.Point(6, 23);
      this.lbNoPoints.Name = "lbNoPoints";
      this.lbNoPoints.Size = new System.Drawing.Size(49, 13);
      this.lbNoPoints.TabIndex = 0;
      this.lbNoPoints.Text = "# Points:";
      // 
      // cb2t
      // 
      this.cb2t.AutoSize = true;
      this.cb2t.Enabled = false;
      this.cb2t.Location = new System.Drawing.Point(267, 141);
      this.cb2t.Name = "cb2t";
      this.cb2t.Size = new System.Drawing.Size(104, 17);
      this.cb2t.TabIndex = 40;
      this.cb2t.Text = "Draw\'s two torus";
      // 
      // lba
      // 
      this.lba.AutoSize = true;
      this.lba.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lba.Location = new System.Drawing.Point(267, 78);
      this.lba.Name = "lba";
      this.lba.Size = new System.Drawing.Size(73, 14);
      this.lba.TabIndex = 38;
      this.lba.Text = "Parameter \"a\"";
      // 
      // lbb
      // 
      this.lbb.AutoSize = true;
      this.lbb.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbb.Location = new System.Drawing.Point(267, 110);
      this.lbb.Name = "lbb";
      this.lbb.Size = new System.Drawing.Size(73, 14);
      this.lbb.TabIndex = 39;
      this.lbb.Text = "Parameter \"b\"";
      // 
      // txta
      // 
      this.txta.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txta.Location = new System.Drawing.Point(348, 76);
      this.txta.Name = "txta";
      this.txta.Size = new System.Drawing.Size(32, 19);
      this.txta.TabIndex = 36;
      this.txta.Text = "1.5";
      // 
      // txtb
      // 
      this.txtb.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtb.Location = new System.Drawing.Point(348, 108);
      this.txtb.Name = "txtb";
      this.txtb.Size = new System.Drawing.Size(32, 19);
      this.txtb.TabIndex = 37;
      this.txtb.Text = "0.5";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label3.Location = new System.Drawing.Point(91, 118);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(80, 14);
      this.label3.TabIndex = 35;
      this.label3.Text = "z(u,v)=b*sin(v)";
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label2.Location = new System.Drawing.Point(91, 99);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(142, 14);
      this.label2.TabIndex = 34;
      this.label2.Text = "y(u,v)=(a + b*cos(v))*sin(u)";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.label1.Location = new System.Drawing.Point(91, 78);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(146, 14);
      this.label1.TabIndex = 33;
      this.label1.Text = "x(u,v)=(a + b*cos(v))*cos(u)";
      // 
      // lbEcuacion
      // 
      this.lbEcuacion.AutoSize = true;
      this.lbEcuacion.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbEcuacion.Location = new System.Drawing.Point(6, 78);
      this.lbEcuacion.Name = "lbEcuacion";
      this.lbEcuacion.Size = new System.Drawing.Size(82, 14);
      this.lbEcuacion.TabIndex = 32;
      this.lbEcuacion.Text = "Torus Equation:";
      // 
      // btnAcept
      // 
      this.btnAcept.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnAcept.Location = new System.Drawing.Point(131, 338);
      this.btnAcept.Name = "btnAcept";
      this.btnAcept.Size = new System.Drawing.Size(75, 23);
      this.btnAcept.TabIndex = 1;
      this.btnAcept.Text = "Accept";
      this.btnAcept.UseVisualStyleBackColor = true;
      this.btnAcept.Click += new System.EventHandler(this.btnAcept_Click);
      // 
      // btnCancel
      // 
      this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancel.Location = new System.Drawing.Point(227, 338);
      this.btnCancel.Name = "btnCancel";
      this.btnCancel.Size = new System.Drawing.Size(75, 23);
      this.btnCancel.TabIndex = 2;
      this.btnCancel.Text = "Cancel";
      this.btnCancel.UseVisualStyleBackColor = true;
      this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
      // 
      // lbMaxR
      // 
      this.lbMaxR.AutoSize = true;
      this.lbMaxR.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbMaxR.Location = new System.Drawing.Point(77, 29);
      this.lbMaxR.Name = "lbMaxR";
      this.lbMaxR.Size = new System.Drawing.Size(69, 14);
      this.lbMaxR.TabIndex = 28;
      this.lbMaxR.Text = "Max Radious";
      // 
      // txtMaxR
      // 
      this.txtMaxR.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.txtMaxR.Location = new System.Drawing.Point(152, 27);
      this.txtMaxR.Name = "txtMaxR";
      this.txtMaxR.Size = new System.Drawing.Size(32, 19);
      this.txtMaxR.TabIndex = 27;
      this.txtMaxR.Text = "3";
      // 
      // lbSphere
      // 
      this.lbSphere.AutoSize = true;
      this.lbSphere.Font = new System.Drawing.Font("Arial", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
      this.lbSphere.Location = new System.Drawing.Point(6, 29);
      this.lbSphere.Name = "lbSphere";
      this.lbSphere.Size = new System.Drawing.Size(48, 14);
      this.lbSphere.TabIndex = 41;
      this.lbSphere.Text = "Sphere: ";
      // 
      // groupBox2
      // 
      this.groupBox2.Controls.Add(this.lba);
      this.groupBox2.Controls.Add(this.lbEcuacion);
      this.groupBox2.Controls.Add(this.label1);
      this.groupBox2.Controls.Add(this.label2);
      this.groupBox2.Controls.Add(this.label3);
      this.groupBox2.Controls.Add(this.lbSphere);
      this.groupBox2.Controls.Add(this.txtb);
      this.groupBox2.Controls.Add(this.lbMaxR);
      this.groupBox2.Controls.Add(this.txta);
      this.groupBox2.Controls.Add(this.txtMaxR);
      this.groupBox2.Controls.Add(this.lbb);
      this.groupBox2.Controls.Add(this.cb2t);
      this.groupBox2.Location = new System.Drawing.Point(12, 154);
      this.groupBox2.Name = "groupBox2";
      this.groupBox2.Size = new System.Drawing.Size(398, 176);
      this.groupBox2.TabIndex = 3;
      this.groupBox2.TabStop = false;
      this.groupBox2.Text = "Paremeters";
      // 
      // frmClustersOnTourusSpheres
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(427, 370);
      this.Controls.Add(this.groupBox2);
      this.Controls.Add(this.btnCancel);
      this.Controls.Add(this.btnAcept);
      this.Controls.Add(this.groupBox1);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.Name = "frmClustersOnTourusSpheres";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Clusters on Tourus";
      this.Load += new System.EventHandler(this.frmPointsUnifor_Load);
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.groupBox2.ResumeLayout(false);
      this.groupBox2.PerformLayout();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.TextBox txtNoPoints;
    private System.Windows.Forms.Label lbNoPoints;
    private System.Windows.Forms.TextBox txtScale;
    private System.Windows.Forms.Label lbScale;
    private System.Windows.Forms.Button btnAcept;
    private System.Windows.Forms.Button btnCancel;
    private System.Windows.Forms.ComboBox cbDimensions;
    private System.Windows.Forms.Label lbDimensions;
    private System.Windows.Forms.Label lbNoClusters;
    private System.Windows.Forms.TextBox txtNoClusters;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label lbEcuacion;
    private System.Windows.Forms.CheckBox cb2t;
    private System.Windows.Forms.Label lba;
    private System.Windows.Forms.Label lbb;
    private System.Windows.Forms.TextBox txta;
    private System.Windows.Forms.TextBox txtb;
    private System.Windows.Forms.Label lbMaxR;
    private System.Windows.Forms.TextBox txtMaxR;
    private System.Windows.Forms.Label lbTorus;
    private System.Windows.Forms.TextBox txtTorus;
    private System.Windows.Forms.Label lbSpheres;
    private System.Windows.Forms.TextBox txtSpheres;
    private System.Windows.Forms.CheckBox chkBoxFixed;
    private System.Windows.Forms.Label lbSphere;
    private System.Windows.Forms.GroupBox groupBox2;
  }
}