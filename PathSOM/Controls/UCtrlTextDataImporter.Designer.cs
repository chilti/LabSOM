namespace LabSOM2D.Controls
{
  partial class UCtrlTextDataImporter
  {
    /// <summary> 
    /// Variable del diseñador requerida.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Limpiar los recursos que se estén utilizando.
    /// </summary>
    /// <param name="disposing">true si los recursos administrados se deben eliminar; false en caso contrario, false.</param>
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
            this.btnLoadFile = new System.Windows.Forms.Button();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.txtSeparator = new System.Windows.Forms.TextBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.listView1 = new System.Windows.Forms.ListView();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbNoDimension = new System.Windows.Forms.Label();
            this.lbNoLoadedVectors = new System.Windows.Forms.Label();
            this.lbColumns = new System.Windows.Forms.Label();
            this.txtNoIndicators = new System.Windows.Forms.TextBox();
            this.lbIndicator = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPreview = new System.Windows.Forms.Button();
            this.btnTranspose = new System.Windows.Forms.Button();
            this.checkBox_ColumnNames = new System.Windows.Forms.CheckBox();
            this.lbLoadedVectors = new System.Windows.Forms.Label();
            this.checkBox_RowNames = new System.Windows.Forms.CheckBox();
            this.lbDimanesion = new System.Windows.Forms.Label();
            this.dataGridView_preview = new System.Windows.Forms.DataGridView();
            this.btnReadToEnd = new System.Windows.Forms.Button();
            this.lbFileName = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_preview)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLoadFile
            // 
            this.btnLoadFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(78)))));
            this.btnLoadFile.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLoadFile.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLoadFile.Location = new System.Drawing.Point(12, 17);
            this.btnLoadFile.Name = "btnLoadFile";
            this.btnLoadFile.Size = new System.Drawing.Size(155, 23);
            this.btnLoadFile.TabIndex = 0;
            this.btnLoadFile.Text = "Preview text file";
            this.btnLoadFile.UseVisualStyleBackColor = false;
            this.btnLoadFile.Click += new System.EventHandler(this.btnLoadFile_Click);
            // 
            // txtSeparator
            // 
            this.txtSeparator.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtSeparator.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSeparator.ForeColor = System.Drawing.Color.LightGray;
            this.txtSeparator.Location = new System.Drawing.Point(74, 193);
            this.txtSeparator.Name = "txtSeparator";
            this.txtSeparator.Size = new System.Drawing.Size(34, 23);
            this.txtSeparator.TabIndex = 2;
            this.txtSeparator.Text = ";";
            this.toolTip1.SetToolTip(this.txtSeparator, "For tab use \\n");
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "txt files|*.txt|All files|*.*";
            // 
            // listView1
            // 
            this.listView1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.listView1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(62)))), ((int)(((byte)(66)))));
            this.listView1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listView1.ForeColor = System.Drawing.Color.LightGray;
            this.listView1.HideSelection = false;
            this.listView1.Location = new System.Drawing.Point(6, 19);
            this.listView1.Name = "listView1";
            this.listView1.Size = new System.Drawing.Size(692, 160);
            this.listView1.TabIndex = 2;
            this.listView1.UseCompatibleStateImageBehavior = false;
            this.listView1.View = System.Windows.Forms.View.List;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.lbNoDimension);
            this.groupBox2.Controls.Add(this.lbNoLoadedVectors);
            this.groupBox2.Controls.Add(this.lbColumns);
            this.groupBox2.Controls.Add(this.txtSeparator);
            this.groupBox2.Controls.Add(this.txtNoIndicators);
            this.groupBox2.Controls.Add(this.lbIndicator);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btnPreview);
            this.groupBox2.Controls.Add(this.btnTranspose);
            this.groupBox2.Controls.Add(this.checkBox_ColumnNames);
            this.groupBox2.Controls.Add(this.lbLoadedVectors);
            this.groupBox2.Controls.Add(this.checkBox_RowNames);
            this.groupBox2.Controls.Add(this.lbDimanesion);
            this.groupBox2.Controls.Add(this.dataGridView_preview);
            this.groupBox2.Controls.Add(this.btnReadToEnd);
            this.groupBox2.Controls.Add(this.listView1);
            this.groupBox2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.SystemColors.WindowText;
            this.groupBox2.Location = new System.Drawing.Point(12, 46);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(704, 488);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            // 
            // lbNoDimension
            // 
            this.lbNoDimension.AutoSize = true;
            this.lbNoDimension.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNoDimension.ForeColor = System.Drawing.Color.LightGray;
            this.lbNoDimension.Location = new System.Drawing.Point(499, 257);
            this.lbNoDimension.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbNoDimension.Name = "lbNoDimension";
            this.lbNoDimension.Size = new System.Drawing.Size(0, 13);
            this.lbNoDimension.TabIndex = 16;
            // 
            // lbNoLoadedVectors
            // 
            this.lbNoLoadedVectors.AutoSize = true;
            this.lbNoLoadedVectors.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNoLoadedVectors.ForeColor = System.Drawing.Color.LightGray;
            this.lbNoLoadedVectors.Location = new System.Drawing.Point(485, 230);
            this.lbNoLoadedVectors.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbNoLoadedVectors.Name = "lbNoLoadedVectors";
            this.lbNoLoadedVectors.Size = new System.Drawing.Size(0, 13);
            this.lbNoLoadedVectors.TabIndex = 15;
            // 
            // lbColumns
            // 
            this.lbColumns.AutoSize = true;
            this.lbColumns.ForeColor = System.Drawing.Color.LightGray;
            this.lbColumns.Location = new System.Drawing.Point(366, 224);
            this.lbColumns.Name = "lbColumns";
            this.lbColumns.Size = new System.Drawing.Size(53, 15);
            this.lbColumns.TabIndex = 10;
            this.lbColumns.Text = "columns";
            this.lbColumns.Click += new System.EventHandler(this.lbColumns_Click);
            // 
            // txtNoIndicators
            // 
            this.txtNoIndicators.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.txtNoIndicators.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNoIndicators.ForeColor = System.Drawing.Color.LightGray;
            this.txtNoIndicators.Location = new System.Drawing.Point(338, 223);
            this.txtNoIndicators.Name = "txtNoIndicators";
            this.txtNoIndicators.Size = new System.Drawing.Size(22, 23);
            this.txtNoIndicators.TabIndex = 9;
            this.txtNoIndicators.Text = "0";
            // 
            // lbIndicator
            // 
            this.lbIndicator.AutoSize = true;
            this.lbIndicator.ForeColor = System.Drawing.Color.LightGray;
            this.lbIndicator.Location = new System.Drawing.Point(216, 225);
            this.lbIndicator.Name = "lbIndicator";
            this.lbIndicator.Size = new System.Drawing.Size(116, 15);
            this.lbIndicator.TabIndex = 8;
            this.lbIndicator.Text = "Indicators in the last ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.LightGray;
            this.label1.Location = new System.Drawing.Point(6, 193);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(57, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Separator";
            // 
            // btnPreview
            // 
            this.btnPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(78)))));
            this.btnPreview.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnPreview.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPreview.ForeColor = System.Drawing.Color.LightGray;
            this.btnPreview.Location = new System.Drawing.Point(120, 193);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(67, 23);
            this.btnPreview.TabIndex = 4;
            this.btnPreview.Text = "Preview";
            this.btnPreview.UseVisualStyleBackColor = false;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // btnTranspose
            // 
            this.btnTranspose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnTranspose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(78)))));
            this.btnTranspose.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnTranspose.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTranspose.ForeColor = System.Drawing.Color.LightGray;
            this.btnTranspose.Location = new System.Drawing.Point(598, 192);
            this.btnTranspose.Margin = new System.Windows.Forms.Padding(2);
            this.btnTranspose.Name = "btnTranspose";
            this.btnTranspose.Size = new System.Drawing.Size(83, 27);
            this.btnTranspose.TabIndex = 14;
            this.btnTranspose.Text = "Transpose";
            this.btnTranspose.UseVisualStyleBackColor = false;
            this.btnTranspose.Visible = false;
            this.btnTranspose.Click += new System.EventHandler(this.btnTranspose_Click);
            // 
            // checkBox_ColumnNames
            // 
            this.checkBox_ColumnNames.AutoSize = true;
            this.checkBox_ColumnNames.ForeColor = System.Drawing.Color.LightGray;
            this.checkBox_ColumnNames.Location = new System.Drawing.Point(8, 223);
            this.checkBox_ColumnNames.Name = "checkBox_ColumnNames";
            this.checkBox_ColumnNames.Size = new System.Drawing.Size(188, 19);
            this.checkBox_ColumnNames.TabIndex = 6;
            this.checkBox_ColumnNames.Text = "First row as component names";
            this.checkBox_ColumnNames.UseVisualStyleBackColor = true;
            this.checkBox_ColumnNames.CheckedChanged += new System.EventHandler(this.checkBoxColumnNames_CheckedChanged);
            // 
            // lbLoadedVectors
            // 
            this.lbLoadedVectors.AutoSize = true;
            this.lbLoadedVectors.ForeColor = System.Drawing.Color.LightGray;
            this.lbLoadedVectors.Location = new System.Drawing.Point(434, 230);
            this.lbLoadedVectors.Name = "lbLoadedVectors";
            this.lbLoadedVectors.Size = new System.Drawing.Size(48, 15);
            this.lbLoadedVectors.TabIndex = 9;
            this.lbLoadedVectors.Text = "Vectors:";
            // 
            // checkBox_RowNames
            // 
            this.checkBox_RowNames.AutoSize = true;
            this.checkBox_RowNames.ForeColor = System.Drawing.Color.LightGray;
            this.checkBox_RowNames.Location = new System.Drawing.Point(8, 254);
            this.checkBox_RowNames.Name = "checkBox_RowNames";
            this.checkBox_RowNames.Size = new System.Drawing.Size(165, 19);
            this.checkBox_RowNames.TabIndex = 7;
            this.checkBox_RowNames.Text = "First column as data labels";
            this.checkBox_RowNames.UseVisualStyleBackColor = true;
            this.checkBox_RowNames.CheckedChanged += new System.EventHandler(this.checkBoxRowsNames_CheckedChanged);
            // 
            // lbDimanesion
            // 
            this.lbDimanesion.AutoSize = true;
            this.lbDimanesion.ForeColor = System.Drawing.Color.LightGray;
            this.lbDimanesion.Location = new System.Drawing.Point(434, 257);
            this.lbDimanesion.Name = "lbDimanesion";
            this.lbDimanesion.Size = new System.Drawing.Size(67, 15);
            this.lbDimanesion.TabIndex = 10;
            this.lbDimanesion.Text = "Dimension:";
            // 
            // dataGridView_preview
            // 
            this.dataGridView_preview.AllowUserToAddRows = false;
            this.dataGridView_preview.AllowUserToDeleteRows = false;
            this.dataGridView_preview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView_preview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView_preview.Location = new System.Drawing.Point(6, 291);
            this.dataGridView_preview.Name = "dataGridView_preview";
            this.dataGridView_preview.ReadOnly = true;
            this.dataGridView_preview.RowHeadersWidth = 51;
            this.dataGridView_preview.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView_preview.Size = new System.Drawing.Size(692, 191);
            this.dataGridView_preview.TabIndex = 3;
            // 
            // btnReadToEnd
            // 
            this.btnReadToEnd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(74)))), ((int)(((byte)(78)))));
            this.btnReadToEnd.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnReadToEnd.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReadToEnd.ForeColor = System.Drawing.Color.LightGray;
            this.btnReadToEnd.Location = new System.Drawing.Point(436, 190);
            this.btnReadToEnd.Name = "btnReadToEnd";
            this.btnReadToEnd.Size = new System.Drawing.Size(90, 29);
            this.btnReadToEnd.TabIndex = 3;
            this.btnReadToEnd.Text = "Load";
            this.btnReadToEnd.UseVisualStyleBackColor = false;
            this.btnReadToEnd.Click += new System.EventHandler(this.btnReadToEnd_Click);
            // 
            // lbFileName
            // 
            this.lbFileName.AutoSize = true;
            this.lbFileName.Location = new System.Drawing.Point(187, 22);
            this.lbFileName.Name = "lbFileName";
            this.lbFileName.Size = new System.Drawing.Size(0, 13);
            this.lbFileName.TabIndex = 3;
            // 
            // UCtrlTextDataImporter
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.Controls.Add(this.lbFileName);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnLoadFile);
            this.ForeColor = System.Drawing.Color.LightGray;
            this.Name = "UCtrlTextDataImporter";
            this.Size = new System.Drawing.Size(728, 548);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView_preview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button btnLoadFile;
    private System.Windows.Forms.ToolTip toolTip1;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.ListView listView1;
    private System.Windows.Forms.GroupBox groupBox2;
    private System.Windows.Forms.DataGridView dataGridView_preview;
    private System.Windows.Forms.CheckBox checkBox_RowNames;
    private System.Windows.Forms.CheckBox checkBox_ColumnNames;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Button btnPreview;
    private System.Windows.Forms.TextBox txtSeparator;
    private System.Windows.Forms.Label lbColumns;
    private System.Windows.Forms.TextBox txtNoIndicators;
    private System.Windows.Forms.Label lbIndicator;
    private System.Windows.Forms.Button btnReadToEnd;
    private System.Windows.Forms.Label lbLoadedVectors;
    private System.Windows.Forms.Label lbDimanesion;
    private System.Windows.Forms.Button btnTranspose;
    private System.Windows.Forms.Label lbNoLoadedVectors;
    private System.Windows.Forms.Label lbNoDimension;
    private System.Windows.Forms.Label lbFileName;
  }
}
