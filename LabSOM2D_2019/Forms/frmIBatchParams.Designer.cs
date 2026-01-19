namespace LabSOM2D.Forms
{
  partial class frmIBatchParams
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
      this.grpIParameters = new System.Windows.Forms.GroupBox();
      this.numericUpDownIterations = new System.Windows.Forms.NumericUpDown();
      this.lbIterationsG = new System.Windows.Forms.Label();
      this.chBoxVoronois = new System.Windows.Forms.CheckBox();
      this.chBoxDesplazamiento = new System.Windows.Forms.CheckBox();
      this.btnAccept = new System.Windows.Forms.Button();
      this.checkBoxupdateWithPowInD = new System.Windows.Forms.CheckBox();
      this.grpIParameters.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownIterations)).BeginInit();
      this.SuspendLayout();
      // 
      // grpIParameters
      // 
      this.grpIParameters.Controls.Add(this.checkBoxupdateWithPowInD);
      this.grpIParameters.Controls.Add(this.numericUpDownIterations);
      this.grpIParameters.Controls.Add(this.lbIterationsG);
      this.grpIParameters.Controls.Add(this.chBoxVoronois);
      this.grpIParameters.Controls.Add(this.chBoxDesplazamiento);
      this.grpIParameters.Location = new System.Drawing.Point(12, 12);
      this.grpIParameters.Name = "grpIParameters";
      this.grpIParameters.Size = new System.Drawing.Size(288, 83);
      this.grpIParameters.TabIndex = 0;
      this.grpIParameters.TabStop = false;
      // 
      // numericUpDownIterations
      // 
      this.numericUpDownIterations.Location = new System.Drawing.Point(68, 45);
      this.numericUpDownIterations.Name = "numericUpDownIterations";
      this.numericUpDownIterations.Size = new System.Drawing.Size(59, 20);
      this.numericUpDownIterations.TabIndex = 2;
      this.numericUpDownIterations.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
      // 
      // lbIterationsG
      // 
      this.lbIterationsG.AutoSize = true;
      this.lbIterationsG.Location = new System.Drawing.Point(12, 49);
      this.lbIterationsG.Name = "lbIterationsG";
      this.lbIterationsG.Size = new System.Drawing.Size(50, 13);
      this.lbIterationsG.TabIndex = 2;
      this.lbIterationsG.Text = "Iterations";
      // 
      // chBoxVoronois
      // 
      this.chBoxVoronois.AutoSize = true;
      this.chBoxVoronois.Location = new System.Drawing.Point(152, 19);
      this.chBoxVoronois.Name = "chBoxVoronois";
      this.chBoxVoronois.Size = new System.Drawing.Size(92, 17);
      this.chBoxVoronois.TabIndex = 1;
      this.chBoxVoronois.Text = "With Voronois";
      this.chBoxVoronois.UseVisualStyleBackColor = true;
      // 
      // chBoxDesplazamiento
      // 
      this.chBoxDesplazamiento.AutoSize = true;
      this.chBoxDesplazamiento.Checked = true;
      this.chBoxDesplazamiento.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chBoxDesplazamiento.Location = new System.Drawing.Point(12, 19);
      this.chBoxDesplazamiento.Name = "chBoxDesplazamiento";
      this.chBoxDesplazamiento.Size = new System.Drawing.Size(115, 17);
      this.chBoxDesplazamiento.TabIndex = 0;
      this.chBoxDesplazamiento.Text = "With Displacement";
      this.chBoxDesplazamiento.UseVisualStyleBackColor = true;
      // 
      // btnAccept
      // 
      this.btnAccept.Location = new System.Drawing.Point(112, 101);
      this.btnAccept.Name = "btnAccept";
      this.btnAccept.Size = new System.Drawing.Size(75, 23);
      this.btnAccept.TabIndex = 1;
      this.btnAccept.Text = "Accept";
      this.btnAccept.UseVisualStyleBackColor = true;
      this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
      // 
      // checkBoxupdateWithPowInD
      // 
      this.checkBoxupdateWithPowInD.AutoSize = true;
      this.checkBoxupdateWithPowInD.Checked = true;
      this.checkBoxupdateWithPowInD.CheckState = System.Windows.Forms.CheckState.Checked;
      this.checkBoxupdateWithPowInD.Location = new System.Drawing.Point(152, 45);
      this.checkBoxupdateWithPowInD.Name = "checkBoxupdateWithPowInD";
      this.checkBoxupdateWithPowInD.Size = new System.Drawing.Size(103, 17);
      this.checkBoxupdateWithPowInD.TabIndex = 3;
      this.checkBoxupdateWithPowInD.Text = "With Power in D";
      this.checkBoxupdateWithPowInD.UseVisualStyleBackColor = true;
      // 
      // frmIBatchParams
      // 
      this.AcceptButton = this.btnAccept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(312, 135);
      this.Controls.Add(this.btnAccept);
      this.Controls.Add(this.grpIParameters);
      this.Name = "frmIBatchParams";
      this.Text = "I Parameters";
      this.grpIParameters.ResumeLayout(false);
      this.grpIParameters.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownIterations)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox grpIParameters;
    private System.Windows.Forms.CheckBox chBoxDesplazamiento;
    private System.Windows.Forms.CheckBox chBoxVoronois;
    private System.Windows.Forms.Button btnAccept;
    private System.Windows.Forms.Label lbIterationsG;
    private System.Windows.Forms.NumericUpDown numericUpDownIterations;
    private System.Windows.Forms.CheckBox checkBoxupdateWithPowInD;
  }
}