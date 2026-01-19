namespace LabSOM2D.Controls
{
  partial class UCtrlMeSHSelector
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

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.btnSaveRows = new System.Windows.Forms.Button();
      this.btnSaveCols = new System.Windows.Forms.Button();
      this.btnDelRow = new System.Windows.Forms.Button();
      this.btnDelCol = new System.Windows.Forms.Button();
      this.ltBoxColums = new System.Windows.Forms.ListBox();
      this.ltBoxRows = new System.Windows.Forms.ListBox();
      this.lbRows = new System.Windows.Forms.Label();
      this.lbColumns = new System.Windows.Forms.Label();
      this.grBoxSelectingOptions = new System.Windows.Forms.GroupBox();
      this.chBoxExplodeAllLevels = new System.Windows.Forms.CheckBox();
      this.btnDeleteAll = new System.Windows.Forms.Button();
      this.rdbtnRows = new System.Windows.Forms.RadioButton();
      this.rdbtnColumns = new System.Windows.Forms.RadioButton();
      this.chboxExplode = new System.Windows.Forms.CheckBox();
      this.grBoxLoadMesh = new System.Windows.Forms.GroupBox();
      this.btLoadCate = new System.Windows.Forms.Button();
      this.btnLoadTree = new System.Windows.Forms.Button();
      this.treeView = new System.Windows.Forms.TreeView();
      this.openFile = new System.Windows.Forms.OpenFileDialog();
      this.lbNoColumns = new System.Windows.Forms.Label();
      this.lbNoRows = new System.Windows.Forms.Label();
      this.grBoxSelectingOptions.SuspendLayout();
      this.grBoxLoadMesh.SuspendLayout();
      this.SuspendLayout();
      // 
      // btnSaveRows
      // 
      this.btnSaveRows.Location = new System.Drawing.Point(655, 231);
      this.btnSaveRows.Name = "btnSaveRows";
      this.btnSaveRows.Size = new System.Drawing.Size(40, 24);
      this.btnSaveRows.TabIndex = 39;
      this.btnSaveRows.Text = "Save";
      // 
      // btnSaveCols
      // 
      this.btnSaveCols.Location = new System.Drawing.Point(655, 7);
      this.btnSaveCols.Name = "btnSaveCols";
      this.btnSaveCols.Size = new System.Drawing.Size(40, 24);
      this.btnSaveCols.TabIndex = 38;
      this.btnSaveCols.Text = "Save";
      // 
      // btnDelRow
      // 
      this.btnDelRow.Location = new System.Drawing.Point(703, 231);
      this.btnDelRow.Name = "btnDelRow";
      this.btnDelRow.Size = new System.Drawing.Size(40, 24);
      this.btnDelRow.TabIndex = 37;
      this.btnDelRow.Text = "Del";
      this.btnDelRow.Click += new System.EventHandler(this.btnDelRow_Click);
      // 
      // btnDelCol
      // 
      this.btnDelCol.Location = new System.Drawing.Point(703, 7);
      this.btnDelCol.Name = "btnDelCol";
      this.btnDelCol.Size = new System.Drawing.Size(40, 24);
      this.btnDelCol.TabIndex = 36;
      this.btnDelCol.Text = "Del";
      this.btnDelCol.Click += new System.EventHandler(this.btnDelCol_Click);
      // 
      // ltBoxColums
      // 
      this.ltBoxColums.Location = new System.Drawing.Point(543, 39);
      this.ltBoxColums.Name = "ltBoxColums";
      this.ltBoxColums.Size = new System.Drawing.Size(200, 186);
      this.ltBoxColums.TabIndex = 34;
      // 
      // ltBoxRows
      // 
      this.ltBoxRows.Location = new System.Drawing.Point(543, 261);
      this.ltBoxRows.Name = "ltBoxRows";
      this.ltBoxRows.Size = new System.Drawing.Size(200, 186);
      this.ltBoxRows.TabIndex = 33;
      // 
      // lbRows
      // 
      this.lbRows.AutoSize = true;
      this.lbRows.Location = new System.Drawing.Point(543, 233);
      this.lbRows.Name = "lbRows";
      this.lbRows.Size = new System.Drawing.Size(34, 13);
      this.lbRows.TabIndex = 32;
      this.lbRows.Text = "Rows";
      // 
      // lbColumns
      // 
      this.lbColumns.AutoSize = true;
      this.lbColumns.Location = new System.Drawing.Point(543, 15);
      this.lbColumns.Name = "lbColumns";
      this.lbColumns.Size = new System.Drawing.Size(47, 13);
      this.lbColumns.TabIndex = 31;
      this.lbColumns.Text = "Columns";
      // 
      // grBoxSelectingOptions
      // 
      this.grBoxSelectingOptions.Controls.Add(this.chBoxExplodeAllLevels);
      this.grBoxSelectingOptions.Controls.Add(this.btnDeleteAll);
      this.grBoxSelectingOptions.Controls.Add(this.rdbtnRows);
      this.grBoxSelectingOptions.Controls.Add(this.rdbtnColumns);
      this.grBoxSelectingOptions.Controls.Add(this.chboxExplode);
      this.grBoxSelectingOptions.Location = new System.Drawing.Point(7, 111);
      this.grBoxSelectingOptions.Name = "grBoxSelectingOptions";
      this.grBoxSelectingOptions.Size = new System.Drawing.Size(128, 144);
      this.grBoxSelectingOptions.TabIndex = 30;
      this.grBoxSelectingOptions.TabStop = false;
      this.grBoxSelectingOptions.Text = "Selecting Options";
      // 
      // chBoxExplodeAllLevels
      // 
      this.chBoxExplodeAllLevels.Checked = true;
      this.chBoxExplodeAllLevels.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chBoxExplodeAllLevels.Location = new System.Drawing.Point(80, 24);
      this.chBoxExplodeAllLevels.Name = "chBoxExplodeAllLevels";
      this.chBoxExplodeAllLevels.Size = new System.Drawing.Size(40, 24);
      this.chBoxExplodeAllLevels.TabIndex = 9;
      this.chBoxExplodeAllLevels.Text = "All";
      // 
      // btnDeleteAll
      // 
      this.btnDeleteAll.Location = new System.Drawing.Point(16, 102);
      this.btnDeleteAll.Name = "btnDeleteAll";
      this.btnDeleteAll.Size = new System.Drawing.Size(104, 24);
      this.btnDeleteAll.TabIndex = 8;
      this.btnDeleteAll.Text = "Delete All";
      this.btnDeleteAll.Click += new System.EventHandler(this.btnDeleteAll_Click);
      // 
      // rdbtnRows
      // 
      this.rdbtnRows.Location = new System.Drawing.Point(16, 72);
      this.rdbtnRows.Name = "rdbtnRows";
      this.rdbtnRows.Size = new System.Drawing.Size(72, 24);
      this.rdbtnRows.TabIndex = 5;
      this.rdbtnRows.Text = "Rows";
      // 
      // rdbtnColumns
      // 
      this.rdbtnColumns.Checked = true;
      this.rdbtnColumns.Location = new System.Drawing.Point(16, 48);
      this.rdbtnColumns.Name = "rdbtnColumns";
      this.rdbtnColumns.Size = new System.Drawing.Size(72, 24);
      this.rdbtnColumns.TabIndex = 4;
      this.rdbtnColumns.TabStop = true;
      this.rdbtnColumns.Text = "Columns";
      // 
      // chboxExplode
      // 
      this.chboxExplode.Checked = true;
      this.chboxExplode.CheckState = System.Windows.Forms.CheckState.Checked;
      this.chboxExplode.Location = new System.Drawing.Point(16, 24);
      this.chboxExplode.Name = "chboxExplode";
      this.chboxExplode.Size = new System.Drawing.Size(64, 24);
      this.chboxExplode.TabIndex = 3;
      this.chboxExplode.Text = "Explode";
      // 
      // grBoxLoadMesh
      // 
      this.grBoxLoadMesh.Controls.Add(this.btLoadCate);
      this.grBoxLoadMesh.Controls.Add(this.btnLoadTree);
      this.grBoxLoadMesh.Location = new System.Drawing.Point(7, 7);
      this.grBoxLoadMesh.Name = "grBoxLoadMesh";
      this.grBoxLoadMesh.Size = new System.Drawing.Size(128, 88);
      this.grBoxLoadMesh.TabIndex = 29;
      this.grBoxLoadMesh.TabStop = false;
      this.grBoxLoadMesh.Text = "MeSH tree";
      // 
      // btLoadCate
      // 
      this.btLoadCate.Location = new System.Drawing.Point(16, 24);
      this.btLoadCate.Name = "btLoadCate";
      this.btLoadCate.Size = new System.Drawing.Size(96, 23);
      this.btLoadCate.TabIndex = 1;
      this.btLoadCate.Text = "Load Categories";
      this.btLoadCate.Click += new System.EventHandler(this.btLoadCate_Click);
      // 
      // btnLoadTree
      // 
      this.btnLoadTree.Location = new System.Drawing.Point(16, 56);
      this.btnLoadTree.Name = "btnLoadTree";
      this.btnLoadTree.Size = new System.Drawing.Size(96, 23);
      this.btnLoadTree.TabIndex = 2;
      this.btnLoadTree.Text = "Load Tree";
      this.btnLoadTree.Click += new System.EventHandler(this.btnLoadTree_Click);
      // 
      // treeView
      // 
      this.treeView.CheckBoxes = true;
      this.treeView.Location = new System.Drawing.Point(143, 15);
      this.treeView.Name = "treeView";
      this.treeView.Size = new System.Drawing.Size(384, 432);
      this.treeView.TabIndex = 28;
      this.treeView.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeView_AfterCheck);
      this.treeView.BeforeCheck += new System.Windows.Forms.TreeViewCancelEventHandler(this.treeView_BeforeCheck);
      // 
      // openFile
      // 
      this.openFile.FileName = "openFileDialog1";
      // 
      // lbNoColumns
      // 
      this.lbNoColumns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.lbNoColumns.AutoSize = true;
      this.lbNoColumns.Location = new System.Drawing.Point(594, 14);
      this.lbNoColumns.Name = "lbNoColumns";
      this.lbNoColumns.Size = new System.Drawing.Size(0, 13);
      this.lbNoColumns.TabIndex = 40;
      // 
      // lbNoRows
      // 
      this.lbNoRows.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
      this.lbNoRows.AutoSize = true;
      this.lbNoRows.Location = new System.Drawing.Point(579, 231);
      this.lbNoRows.Name = "lbNoRows";
      this.lbNoRows.Size = new System.Drawing.Size(0, 13);
      this.lbNoRows.TabIndex = 41;
      // 
      // UCtrlMeSHSelector
      // 
      this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
      this.Controls.Add(this.lbNoRows);
      this.Controls.Add(this.lbNoColumns);
      this.Controls.Add(this.btnSaveRows);
      this.Controls.Add(this.btnSaveCols);
      this.Controls.Add(this.btnDelRow);
      this.Controls.Add(this.btnDelCol);
      this.Controls.Add(this.ltBoxColums);
      this.Controls.Add(this.ltBoxRows);
      this.Controls.Add(this.lbRows);
      this.Controls.Add(this.lbColumns);
      this.Controls.Add(this.grBoxSelectingOptions);
      this.Controls.Add(this.grBoxLoadMesh);
      this.Controls.Add(this.treeView);
      this.Name = "UCtrlMeSHSelector";
      this.Size = new System.Drawing.Size(756, 461);
      this.grBoxSelectingOptions.ResumeLayout(false);
      this.grBoxLoadMesh.ResumeLayout(false);
      this.ResumeLayout(false);
      this.PerformLayout();

    }

    #endregion

    private System.Windows.Forms.Button btnSaveRows;
    private System.Windows.Forms.Button btnSaveCols;
    private System.Windows.Forms.Button btnDelRow;
    private System.Windows.Forms.Button btnDelCol;
    private System.Windows.Forms.ListBox ltBoxColums;
    private System.Windows.Forms.ListBox ltBoxRows;
    private System.Windows.Forms.Label lbRows;
    private System.Windows.Forms.Label lbColumns;
    private System.Windows.Forms.GroupBox grBoxSelectingOptions;
    private System.Windows.Forms.CheckBox chBoxExplodeAllLevels;
    private System.Windows.Forms.Button btnDeleteAll;
    private System.Windows.Forms.RadioButton rdbtnRows;
    private System.Windows.Forms.RadioButton rdbtnColumns;
    private System.Windows.Forms.CheckBox chboxExplode;
    private System.Windows.Forms.GroupBox grBoxLoadMesh;
    private System.Windows.Forms.Button btLoadCate;
    private System.Windows.Forms.Button btnLoadTree;
    private System.Windows.Forms.TreeView treeView;
    private System.Windows.Forms.OpenFileDialog openFile;
    private System.Windows.Forms.Label lbNoColumns;
    private System.Windows.Forms.Label lbNoRows;
  }
}
