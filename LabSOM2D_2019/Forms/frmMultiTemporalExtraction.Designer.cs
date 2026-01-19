namespace LabSOM2D.Forms
{
   partial class frmMultiTemporalExtraction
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
            this.buttonOpenTextFile = new System.Windows.Forms.Button();
            this.labelInfo = new System.Windows.Forms.Label();
            this.listView1 = new System.Windows.Forms.ListView();
            this.labelDataNames = new System.Windows.Forms.Label();
            this.numericUpDownDataLabels = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownTemporalData = new System.Windows.Forms.NumericUpDown();
            this.labelTemporalData = new System.Windows.Forms.Label();
            this.labelColumnSelecInfo = new System.Windows.Forms.Label();
            this.numericUpDownTemporalLabels = new System.Windows.Forms.NumericUpDown();
            this.labelLabel = new System.Windows.Forms.Label();
            this.buttonExtract = new System.Windows.Forms.Button();
            this.listView2 = new System.Windows.Forms.ListView();
            this.buttonAccept = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.buttonSaveExtracted = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.button1 = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.groupBoxExtractAll = new System.Windows.Forms.GroupBox();
            this.checkBoxDivByMaxç = new System.Windows.Forms.CheckBox();
            this.groupBoxExtractOneTrend = new System.Windows.Forms.GroupBox();
            this.checkBoxTranspose = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDataLabels)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTemporalData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTemporalLabels)).BeginInit();
            this.groupBoxExtractAll.SuspendLayout();
            this.groupBoxExtractOneTrend.SuspendLayout();
            this.SuspendLayout();
            // 
            // buttonOpenTextFile
            // 
            this.buttonOpenTextFile.Location = new System.Drawing.Point(14, 61);
            this.buttonOpenTextFile.Name = "buttonOpenTextFile";
            this.buttonOpenTextFile.Size = new System.Drawing.Size(87, 28);
            this.buttonOpenTextFile.TabIndex = 0;
            this.buttonOpenTextFile.Text = "Open";
            this.buttonOpenTextFile.UseVisualStyleBackColor = true;
            this.buttonOpenTextFile.Click += new System.EventHandler(this.buttonOpenTextFile_Click);
            // 
            // labelInfo
            // 
            this.labelInfo.AutoSize = true;
            this.labelInfo.Location = new System.Drawing.Point(12, 23);
            this.labelInfo.Name = "labelInfo";
            this.labelInfo.Size = new System.Drawing.Size(584, 13);
            this.labelInfo.TabIndex = 1;
            this.labelInfo.Text = "For extracting temporal data of incite export of trend data, comma separated. Inf" +
    "ormation about download must be removed";
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.Location = new System.Drawing.Point(15, 118);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(1026, 135);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.List;
            // 
            // labelDataNames
            // 
            this.labelDataNames.AutoSize = true;
            this.labelDataNames.Location = new System.Drawing.Point(35, 43);
            this.labelDataNames.Name = "labelDataNames";
            this.labelDataNames.Size = new System.Drawing.Size(60, 13);
            this.labelDataNames.TabIndex = 3;
            this.labelDataNames.Text = "Data labels";
            // 
            // numericUpDownDataLabels
            // 
            this.numericUpDownDataLabels.Location = new System.Drawing.Point(133, 41);
            this.numericUpDownDataLabels.Name = "numericUpDownDataLabels";
            this.numericUpDownDataLabels.Size = new System.Drawing.Size(43, 20);
            this.numericUpDownDataLabels.TabIndex = 4;
            // 
            // numericUpDownTemporalData
            // 
            this.numericUpDownTemporalData.Location = new System.Drawing.Point(133, 105);
            this.numericUpDownTemporalData.Name = "numericUpDownTemporalData";
            this.numericUpDownTemporalData.Size = new System.Drawing.Size(43, 20);
            this.numericUpDownTemporalData.TabIndex = 6;
            this.numericUpDownTemporalData.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // labelTemporalData
            // 
            this.labelTemporalData.AutoSize = true;
            this.labelTemporalData.Location = new System.Drawing.Point(35, 107);
            this.labelTemporalData.Name = "labelTemporalData";
            this.labelTemporalData.Size = new System.Drawing.Size(95, 13);
            this.labelTemporalData.TabIndex = 5;
            this.labelTemporalData.Text = "Temporal Indicator";
            // 
            // labelColumnSelecInfo
            // 
            this.labelColumnSelecInfo.AutoSize = true;
            this.labelColumnSelecInfo.Location = new System.Drawing.Point(35, 12);
            this.labelColumnSelecInfo.Name = "labelColumnSelecInfo";
            this.labelColumnSelecInfo.Size = new System.Drawing.Size(132, 13);
            this.labelColumnSelecInfo.TabIndex = 7;
            this.labelColumnSelecInfo.Text = "Select columns to extract. ";
            // 
            // numericUpDownTemporalLabels
            // 
            this.numericUpDownTemporalLabels.Location = new System.Drawing.Point(132, 72);
            this.numericUpDownTemporalLabels.Name = "numericUpDownTemporalLabels";
            this.numericUpDownTemporalLabels.Size = new System.Drawing.Size(43, 20);
            this.numericUpDownTemporalLabels.TabIndex = 9;
            this.numericUpDownTemporalLabels.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // labelLabel
            // 
            this.labelLabel.AutoSize = true;
            this.labelLabel.Location = new System.Drawing.Point(34, 74);
            this.labelLabel.Name = "labelLabel";
            this.labelLabel.Size = new System.Drawing.Size(81, 13);
            this.labelLabel.TabIndex = 8;
            this.labelLabel.Text = "Temporal labels";
            // 
            // buttonExtract
            // 
            this.buttonExtract.Location = new System.Drawing.Point(43, 141);
            this.buttonExtract.Name = "buttonExtract";
            this.buttonExtract.Size = new System.Drawing.Size(87, 28);
            this.buttonExtract.TabIndex = 10;
            this.buttonExtract.Text = "Extract";
            this.buttonExtract.UseVisualStyleBackColor = true;
            this.buttonExtract.Click += new System.EventHandler(this.buttonExtract_Click);
            // 
            // listView2
            // 
            this.listView2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView2.Location = new System.Drawing.Point(12, 441);
            this.listView2.Name = "listView2";
            this.listView2.Size = new System.Drawing.Size(1026, 135);
            this.listView2.TabIndex = 11;
            this.listView2.UseCompatibleStateImageBehavior = false;
            this.listView2.View = System.Windows.Forms.View.List;
            // 
            // buttonAccept
            // 
            this.buttonAccept.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.buttonAccept.Location = new System.Drawing.Point(364, 602);
            this.buttonAccept.Name = "buttonAccept";
            this.buttonAccept.Size = new System.Drawing.Size(87, 28);
            this.buttonAccept.TabIndex = 12;
            this.buttonAccept.Text = "Accept";
            this.buttonAccept.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(474, 602);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(87, 28);
            this.buttonCancel.TabIndex = 13;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.DefaultExt = "txt";
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(150, 149);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(26, 20);
            this.textBox1.TabIndex = 14;
            this.textBox1.Text = ";";
            // 
            // buttonSaveExtracted
            // 
            this.buttonSaveExtracted.Location = new System.Drawing.Point(12, 602);
            this.buttonSaveExtracted.Name = "buttonSaveExtracted";
            this.buttonSaveExtracted.Size = new System.Drawing.Size(140, 28);
            this.buttonSaveExtracted.TabIndex = 15;
            this.buttonSaveExtracted.Text = "Save Extracted";
            this.buttonSaveExtracted.UseVisualStyleBackColor = true;
            this.buttonSaveExtracted.Click += new System.EventHandler(this.buttonSaveExtracted_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(29, 114);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(242, 28);
            this.button1.TabIndex = 16;
            this.button1.Text = "Concatenate - Save";
            this.toolTip1.SetToolTip(this.button1, "Normalize by max each scientific unit. Concatenates Name and year. Also eliminate" +
        "s rank.");
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(255, 13);
            this.label1.TabIndex = 17;
            this.label1.Text = "Extract all indicators and concatenate years to labels";
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(21, 50);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(108, 17);
            this.checkBox1.TabIndex = 18;
            this.checkBox1.Text = "Normalize Locally";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // groupBoxExtractAll
            // 
            this.groupBoxExtractAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxExtractAll.Controls.Add(this.checkBoxDivByMaxç);
            this.groupBoxExtractAll.Controls.Add(this.button1);
            this.groupBoxExtractAll.Controls.Add(this.label1);
            this.groupBoxExtractAll.Controls.Add(this.checkBox1);
            this.groupBoxExtractAll.Location = new System.Drawing.Point(742, 264);
            this.groupBoxExtractAll.Name = "groupBoxExtractAll";
            this.groupBoxExtractAll.Size = new System.Drawing.Size(299, 164);
            this.groupBoxExtractAll.TabIndex = 20;
            this.groupBoxExtractAll.TabStop = false;
            // 
            // checkBoxDivByMaxç
            // 
            this.checkBoxDivByMaxç.AutoSize = true;
            this.checkBoxDivByMaxç.Checked = true;
            this.checkBoxDivByMaxç.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxDivByMaxç.Location = new System.Drawing.Point(21, 73);
            this.checkBoxDivByMaxç.Name = "checkBoxDivByMaxç";
            this.checkBoxDivByMaxç.Size = new System.Drawing.Size(176, 17);
            this.checkBoxDivByMaxç.TabIndex = 19;
            this.checkBoxDivByMaxç.Text = "Div by Max (Min-Max otherwise)";
            this.checkBoxDivByMaxç.UseVisualStyleBackColor = true;
            // 
            // groupBoxExtractOneTrend
            // 
            this.groupBoxExtractOneTrend.Controls.Add(this.buttonExtract);
            this.groupBoxExtractOneTrend.Controls.Add(this.labelDataNames);
            this.groupBoxExtractOneTrend.Controls.Add(this.numericUpDownDataLabels);
            this.groupBoxExtractOneTrend.Controls.Add(this.textBox1);
            this.groupBoxExtractOneTrend.Controls.Add(this.labelTemporalData);
            this.groupBoxExtractOneTrend.Controls.Add(this.numericUpDownTemporalData);
            this.groupBoxExtractOneTrend.Controls.Add(this.labelColumnSelecInfo);
            this.groupBoxExtractOneTrend.Controls.Add(this.labelLabel);
            this.groupBoxExtractOneTrend.Controls.Add(this.numericUpDownTemporalLabels);
            this.groupBoxExtractOneTrend.Location = new System.Drawing.Point(15, 259);
            this.groupBoxExtractOneTrend.Name = "groupBoxExtractOneTrend";
            this.groupBoxExtractOneTrend.Size = new System.Drawing.Size(290, 176);
            this.groupBoxExtractOneTrend.TabIndex = 21;
            this.groupBoxExtractOneTrend.TabStop = false;
            // 
            // checkBoxTranspose
            // 
            this.checkBoxTranspose.AutoSize = true;
            this.checkBoxTranspose.Location = new System.Drawing.Point(165, 609);
            this.checkBoxTranspose.Name = "checkBoxTranspose";
            this.checkBoxTranspose.Size = new System.Drawing.Size(76, 17);
            this.checkBoxTranspose.TabIndex = 22;
            this.checkBoxTranspose.Text = "Transpose";
            this.checkBoxTranspose.UseVisualStyleBackColor = true;
            // 
            // frmMultiTemporalExtraction
            // 
            this.AcceptButton = this.buttonAccept;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1053, 653);
            this.Controls.Add(this.checkBoxTranspose);
            this.Controls.Add(this.groupBoxExtractOneTrend);
            this.Controls.Add(this.groupBoxExtractAll);
            this.Controls.Add(this.buttonSaveExtracted);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonAccept);
            this.Controls.Add(this.listView2);
            this.Controls.Add(this.listView1);
            this.Controls.Add(this.labelInfo);
            this.Controls.Add(this.buttonOpenTextFile);
            this.Name = "frmMultiTemporalExtraction";
            this.Text = "Multi Temporal Data Extraction";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDataLabels)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTemporalData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTemporalLabels)).EndInit();
            this.groupBoxExtractAll.ResumeLayout(false);
            this.groupBoxExtractAll.PerformLayout();
            this.groupBoxExtractOneTrend.ResumeLayout(false);
            this.groupBoxExtractOneTrend.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

      }

      #endregion

      private System.Windows.Forms.Button buttonOpenTextFile;
      private System.Windows.Forms.Label labelInfo;
      private System.Windows.Forms.ListView listView1;
      private System.Windows.Forms.Label labelDataNames;
      private System.Windows.Forms.NumericUpDown numericUpDownDataLabels;
      private System.Windows.Forms.NumericUpDown numericUpDownTemporalData;
      private System.Windows.Forms.Label labelTemporalData;
      private System.Windows.Forms.Label labelColumnSelecInfo;
      private System.Windows.Forms.NumericUpDown numericUpDownTemporalLabels;
      private System.Windows.Forms.Label labelLabel;
      private System.Windows.Forms.Button buttonExtract;
      private System.Windows.Forms.ListView listView2;
      private System.Windows.Forms.Button buttonAccept;
      private System.Windows.Forms.Button buttonCancel;
      private System.Windows.Forms.OpenFileDialog openFileDialog1;
      private System.Windows.Forms.TextBox textBox1;
      private System.Windows.Forms.Button buttonSaveExtracted;
      private System.Windows.Forms.SaveFileDialog saveFileDialog1;
      private System.Windows.Forms.Button button1;
      private System.Windows.Forms.ToolTip toolTip1;
      private System.Windows.Forms.Label label1;
      private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.GroupBox groupBoxExtractAll;
    private System.Windows.Forms.GroupBox groupBoxExtractOneTrend;
    private System.Windows.Forms.CheckBox checkBoxDivByMaxç;
        private System.Windows.Forms.CheckBox checkBoxTranspose;
    }
}