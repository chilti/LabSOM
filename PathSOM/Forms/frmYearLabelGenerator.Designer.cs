namespace LabSOM2D.Forms
{
   partial class frmYearLabelGenerator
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
      this.labelByYearDescription = new System.Windows.Forms.Label();
      this.buttonAddYearSet = new System.Windows.Forms.Button();
      this.comboBoxYearsSelector = new System.Windows.Forms.ComboBox();
      this.groupBoxByUnit = new System.Windows.Forms.GroupBox();
      this.radioButtonRedYellow = new System.Windows.Forms.RadioButton();
      this.radioButtonBlck = new System.Windows.Forms.RadioButton();
      this.radioButtonBlue = new System.Windows.Forms.RadioButton();
      this.radioButtonGray = new System.Windows.Forms.RadioButton();
      this.labelUnitDescription = new System.Windows.Forms.Label();
      this.buttonAddUnitSet = new System.Windows.Forms.Button();
      this.comboBoxUnitSelector = new System.Windows.Forms.ComboBox();
      this.buttonAcceptar = new System.Windows.Forms.Button();
      this.comboBoxColors = new System.Windows.Forms.ComboBox();
      this.groupBox1.SuspendLayout();
      this.groupBoxByUnit.SuspendLayout();
      this.SuspendLayout();
      // 
      // groupBox1
      // 
      this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
      this.groupBox1.Controls.Add(this.labelByYearDescription);
      this.groupBox1.Controls.Add(this.buttonAddYearSet);
      this.groupBox1.Controls.Add(this.comboBoxYearsSelector);
      this.groupBox1.Location = new System.Drawing.Point(12, 12);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(324, 130);
      this.groupBox1.TabIndex = 0;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "By Year";
      // 
      // labelByYearDescription
      // 
      this.labelByYearDescription.Location = new System.Drawing.Point(19, 62);
      this.labelByYearDescription.Name = "labelByYearDescription";
      this.labelByYearDescription.Size = new System.Drawing.Size(280, 50);
      this.labelByYearDescription.TabIndex = 2;
      this.labelByYearDescription.Text = "This option will map all units of the selected year. Change font if adding severa" +
    "l years.";
      // 
      // buttonAddYearSet
      // 
      this.buttonAddYearSet.Location = new System.Drawing.Point(179, 28);
      this.buttonAddYearSet.Name = "buttonAddYearSet";
      this.buttonAddYearSet.Size = new System.Drawing.Size(120, 30);
      this.buttonAddYearSet.TabIndex = 1;
      this.buttonAddYearSet.Text = "Add Year Set";
      this.buttonAddYearSet.UseVisualStyleBackColor = true;
      this.buttonAddYearSet.Click += new System.EventHandler(this.buttonAddYearSet_Click);
      // 
      // comboBoxYearsSelector
      // 
      this.comboBoxYearsSelector.FormattingEnabled = true;
      this.comboBoxYearsSelector.Location = new System.Drawing.Point(19, 31);
      this.comboBoxYearsSelector.Name = "comboBoxYearsSelector";
      this.comboBoxYearsSelector.Size = new System.Drawing.Size(133, 24);
      this.comboBoxYearsSelector.TabIndex = 0;
      // 
      // groupBoxByUnit
      // 
      this.groupBoxByUnit.Controls.Add(this.radioButtonRedYellow);
      this.groupBoxByUnit.Controls.Add(this.radioButtonBlck);
      this.groupBoxByUnit.Controls.Add(this.radioButtonBlue);
      this.groupBoxByUnit.Controls.Add(this.radioButtonGray);
      this.groupBoxByUnit.Controls.Add(this.labelUnitDescription);
      this.groupBoxByUnit.Controls.Add(this.buttonAddUnitSet);
      this.groupBoxByUnit.Controls.Add(this.comboBoxUnitSelector);
      this.groupBoxByUnit.Location = new System.Drawing.Point(11, 148);
      this.groupBoxByUnit.Name = "groupBoxByUnit";
      this.groupBoxByUnit.Size = new System.Drawing.Size(324, 132);
      this.groupBoxByUnit.TabIndex = 1;
      this.groupBoxByUnit.TabStop = false;
      this.groupBoxByUnit.Text = "By Unit";
      // 
      // radioButtonRedYellow
      // 
      this.radioButtonRedYellow.AutoSize = true;
      this.radioButtonRedYellow.Location = new System.Drawing.Point(202, 98);
      this.radioButtonRedYellow.Name = "radioButtonRedYellow";
      this.radioButtonRedYellow.Size = new System.Drawing.Size(96, 20);
      this.radioButtonRedYellow.TabIndex = 9;
      this.radioButtonRedYellow.Text = "Red-Yellow";
      this.radioButtonRedYellow.UseVisualStyleBackColor = true;
      this.radioButtonRedYellow.Visible = false;
      // 
      // radioButtonBlck
      // 
      this.radioButtonBlck.AutoSize = true;
      this.radioButtonBlck.Checked = true;
      this.radioButtonBlck.Location = new System.Drawing.Point(34, 99);
      this.radioButtonBlck.Name = "radioButtonBlck";
      this.radioButtonBlck.Size = new System.Drawing.Size(60, 20);
      this.radioButtonBlck.TabIndex = 8;
      this.radioButtonBlck.TabStop = true;
      this.radioButtonBlck.Text = "Black";
      this.radioButtonBlck.UseVisualStyleBackColor = true;
      this.radioButtonBlck.Visible = false;
      // 
      // radioButtonBlue
      // 
      this.radioButtonBlue.AutoSize = true;
      this.radioButtonBlue.Location = new System.Drawing.Point(150, 98);
      this.radioButtonBlue.Name = "radioButtonBlue";
      this.radioButtonBlue.Size = new System.Drawing.Size(53, 20);
      this.radioButtonBlue.TabIndex = 7;
      this.radioButtonBlue.Text = "Blue";
      this.radioButtonBlue.UseVisualStyleBackColor = true;
      this.radioButtonBlue.Visible = false;
      // 
      // radioButtonGray
      // 
      this.radioButtonGray.AutoSize = true;
      this.radioButtonGray.Location = new System.Drawing.Point(97, 98);
      this.radioButtonGray.Name = "radioButtonGray";
      this.radioButtonGray.Size = new System.Drawing.Size(55, 20);
      this.radioButtonGray.TabIndex = 6;
      this.radioButtonGray.Text = "Gray";
      this.radioButtonGray.UseVisualStyleBackColor = true;
      this.radioButtonGray.Visible = false;
      // 
      // labelUnitDescription
      // 
      this.labelUnitDescription.Location = new System.Drawing.Point(22, 60);
      this.labelUnitDescription.Name = "labelUnitDescription";
      this.labelUnitDescription.Size = new System.Drawing.Size(280, 35);
      this.labelUnitDescription.TabIndex = 5;
      this.labelUnitDescription.Text = "This option will map the complete period of the selected unit. Change font if add" +
    "ing several units.";
      // 
      // buttonAddUnitSet
      // 
      this.buttonAddUnitSet.Location = new System.Drawing.Point(182, 26);
      this.buttonAddUnitSet.Name = "buttonAddUnitSet";
      this.buttonAddUnitSet.Size = new System.Drawing.Size(120, 30);
      this.buttonAddUnitSet.TabIndex = 4;
      this.buttonAddUnitSet.Text = "Add Unit Set";
      this.buttonAddUnitSet.UseVisualStyleBackColor = true;
      this.buttonAddUnitSet.Click += new System.EventHandler(this.buttonAddUnitSet_Click);
      // 
      // comboBoxUnitSelector
      // 
      this.comboBoxUnitSelector.FormattingEnabled = true;
      this.comboBoxUnitSelector.Location = new System.Drawing.Point(22, 29);
      this.comboBoxUnitSelector.Name = "comboBoxUnitSelector";
      this.comboBoxUnitSelector.Size = new System.Drawing.Size(133, 24);
      this.comboBoxUnitSelector.TabIndex = 3;
      // 
      // buttonAcceptar
      // 
      this.buttonAcceptar.Location = new System.Drawing.Point(260, 298);
      this.buttonAcceptar.Name = "buttonAcceptar";
      this.buttonAcceptar.Size = new System.Drawing.Size(75, 37);
      this.buttonAcceptar.TabIndex = 2;
      this.buttonAcceptar.Text = "Accept";
      this.buttonAcceptar.UseVisualStyleBackColor = true;
      this.buttonAcceptar.Click += new System.EventHandler(this.buttonAcceptar_Click);
      // 
      // comboBoxColors
      // 
      this.comboBoxColors.FormattingEnabled = true;
      this.comboBoxColors.Items.AddRange(new object[] {
            "AliceBlue",
            "AntiqueWhite",
            "Aqua",
            "Aquamarine",
            "Azure",
            "Beige",
            "Bisque",
            "Black",
            "BlanchedAlmond",
            "Blue",
            "BlueViolet",
            "Brown",
            "BurlyWood",
            "CadetBlue",
            "Chartreuse",
            "Chocolate",
            "Coral",
            "CornflowerBlue",
            "Cornsilk",
            "Crimson",
            "Cyan",
            "DarkBlue",
            "DarkCyan",
            "DarkGoldenrod",
            "Red",
            "RosyBrown",
            "Silver",
            "WhiteSmoke"});
      this.comboBoxColors.Location = new System.Drawing.Point(11, 305);
      this.comboBoxColors.Name = "comboBoxColors";
      this.comboBoxColors.Size = new System.Drawing.Size(217, 24);
      this.comboBoxColors.TabIndex = 3;
      // 
      // frmYearLabelGenerator
      // 
      this.AcceptButton = this.buttonAcceptar;
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
      this.ClientSize = new System.Drawing.Size(354, 356);
      this.Controls.Add(this.comboBoxColors);
      this.Controls.Add(this.buttonAcceptar);
      this.Controls.Add(this.groupBoxByUnit);
      this.Controls.Add(this.groupBox1);
      this.Name = "frmYearLabelGenerator";
      this.Text = "Temporal Label Mapping";
      this.Load += new System.EventHandler(this.FrmYearLabelGenerator_Load);
      this.groupBox1.ResumeLayout(false);
      this.groupBoxByUnit.ResumeLayout(false);
      this.groupBoxByUnit.PerformLayout();
      this.ResumeLayout(false);

      }

      #endregion

      private System.Windows.Forms.GroupBox groupBox1;
      private System.Windows.Forms.Button buttonAddYearSet;
      private System.Windows.Forms.ComboBox comboBoxYearsSelector;
      private System.Windows.Forms.Label labelByYearDescription;
      private System.Windows.Forms.GroupBox groupBoxByUnit;
      private System.Windows.Forms.Label labelUnitDescription;
      private System.Windows.Forms.Button buttonAddUnitSet;
      private System.Windows.Forms.ComboBox comboBoxUnitSelector;
      private System.Windows.Forms.Button buttonAcceptar;
      private System.Windows.Forms.RadioButton radioButtonBlue;
      private System.Windows.Forms.RadioButton radioButtonGray;
      private System.Windows.Forms.RadioButton radioButtonRedYellow;
    private System.Windows.Forms.RadioButton radioButtonBlck;
    private System.Windows.Forms.ComboBox comboBoxColors;
  }
}