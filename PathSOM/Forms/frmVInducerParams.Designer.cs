namespace SOM.Forms
{
  partial class frmVInducerParams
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
      this.chBoxIterateG = new System.Windows.Forms.CheckBox();
      this.numericUpDownIterations = new System.Windows.Forms.NumericUpDown();
      this.lbIterationsG = new System.Windows.Forms.Label();
      this.chBoxDesplazamiento = new System.Windows.Forms.CheckBox();
      this.btnAccept = new System.Windows.Forms.Button();
      this.lbAlfa = new System.Windows.Forms.Label();
      this.txtAlfa = new System.Windows.Forms.TextBox();
      this.grpIParameters.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownIterations)).BeginInit();
      this.SuspendLayout();
      // 
      // grpIParameters
      // 
      this.grpIParameters.Controls.Add(this.txtAlfa);
      this.grpIParameters.Controls.Add(this.lbAlfa);
      this.grpIParameters.Controls.Add(this.chBoxIterateG);
      this.grpIParameters.Controls.Add(this.numericUpDownIterations);
      this.grpIParameters.Controls.Add(this.lbIterationsG);
      this.grpIParameters.Controls.Add(this.chBoxDesplazamiento);
      this.grpIParameters.Location = new System.Drawing.Point(12, 12);
      this.grpIParameters.Name = "grpIParameters";
      this.grpIParameters.Size = new System.Drawing.Size(179, 146);
      this.grpIParameters.TabIndex = 0;
      this.grpIParameters.TabStop = false;
      // 
      // chBoxIterateG
      // 
      this.chBoxIterateG.AutoSize = true;
      this.chBoxIterateG.Checked = true;
      this.chBoxIterateG.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chBoxIterateG.Location = new System.Drawing.Point(32, 80);
      this.chBoxIterateG.Name = "chBoxIterateG";
      this.chBoxIterateG.Size = new System.Drawing.Size(67, 17);
      this.chBoxIterateG.TabIndex = 3;
      this.chBoxIterateG.Text = "Iterate G";
      this.chBoxIterateG.UseVisualStyleBackColor = true;
      // 
      // numericUpDownIterations
      // 
      this.numericUpDownIterations.Location = new System.Drawing.Point(88, 116);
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
      this.lbIterationsG.Location = new System.Drawing.Point(32, 120);
      this.lbIterationsG.Name = "lbIterationsG";
      this.lbIterationsG.Size = new System.Drawing.Size(50, 13);
      this.lbIterationsG.TabIndex = 2;
      this.lbIterationsG.Text = "Iterations";
      // 
      // chBoxDesplazamiento
      // 
      this.chBoxDesplazamiento.AutoSize = true;
      this.chBoxDesplazamiento.Checked = true;
      this.chBoxDesplazamiento.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chBoxDesplazamiento.Location = new System.Drawing.Point(32, 19);
      this.chBoxDesplazamiento.Name = "chBoxDesplazamiento";
      this.chBoxDesplazamiento.Size = new System.Drawing.Size(115, 17);
      this.chBoxDesplazamiento.TabIndex = 0;
      this.chBoxDesplazamiento.Text = "With Displacement";
      this.chBoxDesplazamiento.UseVisualStyleBackColor = true;
      this.chBoxDesplazamiento.CheckedChanged += new System.EventHandler(this.chBoxDesplazamiento_CheckedChanged);
      // 
      // btnAccept
      // 
      this.btnAccept.Location = new System.Drawing.Point(68, 164);
      this.btnAccept.Name = "btnAccept";
      this.btnAccept.Size = new System.Drawing.Size(75, 23);
      this.btnAccept.TabIndex = 1;
      this.btnAccept.Text = "Accept";
      this.btnAccept.UseVisualStyleBackColor = true;
      this.btnAccept.Click += new System.EventHandler(this.btnAccept_Click);
      // 
      // lbAlfa
      // 
      this.lbAlfa.AutoSize = true;
      this.lbAlfa.Location = new System.Drawing.Point(32, 48);
      this.lbAlfa.Name = "lbAlfa";
      this.lbAlfa.Size = new System.Drawing.Size(25, 13);
      this.lbAlfa.TabIndex = 4;
      this.lbAlfa.Text = "Alfa";
      // 
      // txtAlfa
      // 
      this.txtAlfa.Location = new System.Drawing.Point(88, 45);
      this.txtAlfa.Name = "txtAlfa";
      this.txtAlfa.Size = new System.Drawing.Size(59, 20);
      this.txtAlfa.TabIndex = 5;
      this.txtAlfa.Text = "0.85";
      // 
      // frmVInducerParams
      // 
      this.AcceptButton = this.btnAccept;
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.ClientSize = new System.Drawing.Size(220, 219);
      this.Controls.Add(this.btnAccept);
      this.Controls.Add(this.grpIParameters);
      this.Name = "frmVInducerParams";
      this.Text = "VI Parameters";
      this.grpIParameters.ResumeLayout(false);
      this.grpIParameters.PerformLayout();
      ((System.ComponentModel.ISupportInitialize)(this.numericUpDownIterations)).EndInit();
      this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.GroupBox grpIParameters;
    private System.Windows.Forms.CheckBox chBoxDesplazamiento;
    private System.Windows.Forms.Button btnAccept;
    private System.Windows.Forms.Label lbIterationsG;
    private System.Windows.Forms.NumericUpDown numericUpDownIterations;
    private System.Windows.Forms.CheckBox chBoxIterateG;
    private System.Windows.Forms.TextBox txtAlfa;
    private System.Windows.Forms.Label lbAlfa;
  }
}