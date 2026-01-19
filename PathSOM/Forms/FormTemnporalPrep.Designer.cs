namespace LabSOM2D.Forms
{
   partial class FormTemnporalPrep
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
         this.groupBox1 = new System.Windows.Forms.GroupBox();
         this.checkBoxUseP = new System.Windows.Forms.CheckBox();
         this.buttonSaveP = new System.Windows.Forms.Button();
         this.buttonSaveMatrix = new System.Windows.Forms.Button();
         this.buttonMakeP = new System.Windows.Forms.Button();
         this.dataGridViewPearsonPreview = new System.Windows.Forms.DataGridView();
         this.buttonMakeMatrix = new System.Windows.Forms.Button();
         this.comboBoxSimilarity = new System.Windows.Forms.ComboBox();
         this.groupBox2 = new System.Windows.Forms.GroupBox();
         this.buttonDetrednDifferencing = new System.Windows.Forms.Button();
         this.buttonLInfNormalization = new System.Windows.Forms.Button();
         this.buttonAccept = new System.Windows.Forms.Button();
         this.buttonCancel = new System.Windows.Forms.Button();
         this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
         this.button1 = new System.Windows.Forms.Button();
         this.groupBox1.SuspendLayout();
         ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPearsonPreview)).BeginInit();
         this.groupBox2.SuspendLayout();
         this.SuspendLayout();
         // 
         // groupBox1
         // 
         this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
         this.groupBox1.Controls.Add(this.checkBoxUseP);
         this.groupBox1.Controls.Add(this.buttonSaveP);
         this.groupBox1.Controls.Add(this.buttonSaveMatrix);
         this.groupBox1.Controls.Add(this.buttonMakeP);
         this.groupBox1.Controls.Add(this.dataGridViewPearsonPreview);
         this.groupBox1.Controls.Add(this.buttonMakeMatrix);
         this.groupBox1.Controls.Add(this.comboBoxSimilarity);
         this.groupBox1.Location = new System.Drawing.Point(12, 338);
         this.groupBox1.Name = "groupBox1";
         this.groupBox1.Size = new System.Drawing.Size(930, 473);
         this.groupBox1.TabIndex = 0;
         this.groupBox1.TabStop = false;
         this.groupBox1.Text = "Similarity Matrix";
         // 
         // checkBoxUseP
         // 
         this.checkBoxUseP.AutoSize = true;
         this.checkBoxUseP.Location = new System.Drawing.Point(631, 66);
         this.checkBoxUseP.Name = "checkBoxUseP";
         this.checkBoxUseP.Size = new System.Drawing.Size(55, 17);
         this.checkBoxUseP.TabIndex = 6;
         this.checkBoxUseP.Text = "Use P";
         this.checkBoxUseP.UseVisualStyleBackColor = true;
         // 
         // buttonSaveP
         // 
         this.buttonSaveP.Location = new System.Drawing.Point(833, 60);
         this.buttonSaveP.Name = "buttonSaveP";
         this.buttonSaveP.Size = new System.Drawing.Size(75, 23);
         this.buttonSaveP.TabIndex = 5;
         this.buttonSaveP.Text = "Save P";
         this.buttonSaveP.UseVisualStyleBackColor = true;
         this.buttonSaveP.Click += new System.EventHandler(this.buttonSaveP_Click);
         // 
         // buttonSaveMatrix
         // 
         this.buttonSaveMatrix.Location = new System.Drawing.Point(100, 60);
         this.buttonSaveMatrix.Name = "buttonSaveMatrix";
         this.buttonSaveMatrix.Size = new System.Drawing.Size(148, 23);
         this.buttonSaveMatrix.TabIndex = 4;
         this.buttonSaveMatrix.Text = "Save Similarity Matrix";
         this.buttonSaveMatrix.UseVisualStyleBackColor = true;
         this.buttonSaveMatrix.Click += new System.EventHandler(this.buttonSaveMatrix_Click);
         // 
         // buttonMakeP
         // 
         this.buttonMakeP.Location = new System.Drawing.Point(752, 60);
         this.buttonMakeP.Name = "buttonMakeP";
         this.buttonMakeP.Size = new System.Drawing.Size(75, 23);
         this.buttonMakeP.TabIndex = 3;
         this.buttonMakeP.Text = "Make P";
         this.buttonMakeP.UseVisualStyleBackColor = true;
         this.buttonMakeP.Click += new System.EventHandler(this.buttonMakeP_Click);
         // 
         // dataGridViewPearsonPreview
         // 
         this.dataGridViewPearsonPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
         this.dataGridViewPearsonPreview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
         this.dataGridViewPearsonPreview.Location = new System.Drawing.Point(19, 113);
         this.dataGridViewPearsonPreview.Name = "dataGridViewPearsonPreview";
         this.dataGridViewPearsonPreview.Size = new System.Drawing.Size(905, 354);
         this.dataGridViewPearsonPreview.TabIndex = 2;
         // 
         // buttonMakeMatrix
         // 
         this.buttonMakeMatrix.Location = new System.Drawing.Point(19, 60);
         this.buttonMakeMatrix.Name = "buttonMakeMatrix";
         this.buttonMakeMatrix.Size = new System.Drawing.Size(75, 23);
         this.buttonMakeMatrix.TabIndex = 1;
         this.buttonMakeMatrix.Text = "Make Matrix";
         this.buttonMakeMatrix.UseVisualStyleBackColor = true;
         this.buttonMakeMatrix.Click += new System.EventHandler(this.button1_Click);
         // 
         // comboBoxSimilarity
         // 
         this.comboBoxSimilarity.FormattingEnabled = true;
         this.comboBoxSimilarity.Items.AddRange(new object[] {
            "----- R - TSdist -------",
            "Dynamic Time Warping",
            "Short Time Series Distance, Even sampling",
            "Fourier Distance, Discrete Fourier Transforms",
            "General spectral dissimilarity measure using local-linear estimation of the log-s" +
                "pectra",
            "Dissimilarity based on the integrated squared difference between the log-spectra",
            "Periodogram based dissimilarity",
            "Integrated periodogram based dissimilarity",
            "Dissimilarity based on wavelet feature extractio",
            "Dissimilarity index which combines temporal correlation and raw value behaviors",
            "Dissimilarities based on Pearson\'s correlation",
            "Model-based dissimilarity proposed by Maharaj (1996, 2000)",
            "Dissimilarity based on LPC cepstral coefficients",
            "Autocorrelation-based dissimilarity",
            "Distance based on the cross-correlation",
            "Dissim distance, Index-based Most Similar Trajectory Search",
            "-----------------------",
            "Pearson Correlation similarity",
            "Dynamic Time Warping - Accord - Kernel",
            "Dynamic Time Warping - ndtw - cost function",
            "Generalized Jaccard"});
         this.comboBoxSimilarity.Location = new System.Drawing.Point(19, 20);
         this.comboBoxSimilarity.Name = "comboBoxSimilarity";
         this.comboBoxSimilarity.Size = new System.Drawing.Size(303, 21);
         this.comboBoxSimilarity.TabIndex = 0;
         // 
         // groupBox2
         // 
         this.groupBox2.Controls.Add(this.button1);
         this.groupBox2.Controls.Add(this.buttonDetrednDifferencing);
         this.groupBox2.Controls.Add(this.buttonLInfNormalization);
         this.groupBox2.Location = new System.Drawing.Point(31, 24);
         this.groupBox2.Name = "groupBox2";
         this.groupBox2.Size = new System.Drawing.Size(911, 276);
         this.groupBox2.TabIndex = 1;
         this.groupBox2.TabStop = false;
         this.groupBox2.Text = "Processing";
         // 
         // buttonDetrednDifferencing
         // 
         this.buttonDetrednDifferencing.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
         this.buttonDetrednDifferencing.Location = new System.Drawing.Point(18, 19);
         this.buttonDetrednDifferencing.Name = "buttonDetrednDifferencing";
         this.buttonDetrednDifferencing.Size = new System.Drawing.Size(285, 23);
         this.buttonDetrednDifferencing.TabIndex = 5;
         this.buttonDetrednDifferencing.Text = "Detrend by differencing";
         this.buttonDetrednDifferencing.UseVisualStyleBackColor = true;
         this.buttonDetrednDifferencing.Click += new System.EventHandler(this.buttonDetrednDifferencing_Click);
         // 
         // buttonLInfNormalization
         // 
         this.buttonLInfNormalization.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
         this.buttonLInfNormalization.Location = new System.Drawing.Point(18, 56);
         this.buttonLInfNormalization.Name = "buttonLInfNormalization";
         this.buttonLInfNormalization.Size = new System.Drawing.Size(285, 23);
         this.buttonLInfNormalization.TabIndex = 4;
         this.buttonLInfNormalization.Text = "L-Inf Normalization/Div by max";
         this.buttonLInfNormalization.UseVisualStyleBackColor = true;
         this.buttonLInfNormalization.Click += new System.EventHandler(this.buttonLInfNormalization_Click);
         // 
         // buttonAccept
         // 
         this.buttonAccept.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
         this.buttonAccept.DialogResult = System.Windows.Forms.DialogResult.OK;
         this.buttonAccept.Location = new System.Drawing.Point(362, 837);
         this.buttonAccept.Name = "buttonAccept";
         this.buttonAccept.Size = new System.Drawing.Size(85, 23);
         this.buttonAccept.TabIndex = 2;
         this.buttonAccept.Text = "Accept";
         this.buttonAccept.UseVisualStyleBackColor = true;
         this.buttonAccept.Click += new System.EventHandler(this.buttonAccept_Click);
         // 
         // buttonCancel
         // 
         this.buttonCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
         this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
         this.buttonCancel.Location = new System.Drawing.Point(455, 837);
         this.buttonCancel.Name = "buttonCancel";
         this.buttonCancel.Size = new System.Drawing.Size(85, 23);
         this.buttonCancel.TabIndex = 3;
         this.buttonCancel.Text = "Cancel";
         this.buttonCancel.UseVisualStyleBackColor = true;
         this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
         // 
         // button1
         // 
         this.button1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
         this.button1.Location = new System.Drawing.Point(18, 97);
         this.button1.Name = "button1";
         this.button1.Size = new System.Drawing.Size(285, 23);
         this.button1.TabIndex = 6;
         this.button1.Text = "Z-Normalize Series";
         this.button1.UseVisualStyleBackColor = true;
         this.button1.Click += new System.EventHandler(this.button1_Click_1);
         // 
         // FormTemnporalPrep
         // 
         this.AcceptButton = this.buttonAccept;
         this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
         this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
         this.CancelButton = this.buttonCancel;
         this.ClientSize = new System.Drawing.Size(949, 909);
         this.Controls.Add(this.buttonCancel);
         this.Controls.Add(this.buttonAccept);
         this.Controls.Add(this.groupBox2);
         this.Controls.Add(this.groupBox1);
         this.Name = "FormTemnporalPrep";
         this.Text = "FormTemnporalPrep";
         this.Load += new System.EventHandler(this.FormTemnporalPrep_Load);
         this.groupBox1.ResumeLayout(false);
         this.groupBox1.PerformLayout();
         ((System.ComponentModel.ISupportInitialize)(this.dataGridViewPearsonPreview)).EndInit();
         this.groupBox2.ResumeLayout(false);
         this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.GroupBox groupBox1;
      private System.Windows.Forms.ComboBox comboBoxSimilarity;
      private System.Windows.Forms.Button buttonMakeMatrix;
      private System.Windows.Forms.GroupBox groupBox2;
      private System.Windows.Forms.DataGridView dataGridViewPearsonPreview;
      private System.Windows.Forms.Button buttonAccept;
      private System.Windows.Forms.Button buttonCancel;
      private System.Windows.Forms.Button buttonSaveMatrix;
      private System.Windows.Forms.SaveFileDialog saveFileDialog1;
      private System.Windows.Forms.Button buttonMakeP;
      private System.Windows.Forms.Button buttonSaveP;
      private System.Windows.Forms.CheckBox checkBoxUseP;
      private System.Windows.Forms.Button buttonLInfNormalization;
      private System.Windows.Forms.Button buttonDetrednDifferencing;
      private System.Windows.Forms.Button button1;
   }
}