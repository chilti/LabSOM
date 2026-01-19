using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using System.Collections;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.Serialization;
using System.IO;
using ComponentesGraficosWPF.Labels;
using LabSOM2D.Util;
using LabSOM2D.Controls;
using LabSOM2D.Forms;


namespace LabSOM2D
{

  /// <summary>
  /// The main winform
  /// </summary>
  public partial class frmLabSOM2D : Form
  {

    private Controls.crtlSOM currentControl;

    private int addedControls = 1;


    /// <summary>
    /// Initializes a new instance of the <see cref="frmLabSOM2D"/> class.
    /// </summary>
    public frmLabSOM2D(string fileName)
    {
      InitializeComponent();
      currentControl = crtlSOM;
      openProjectBydoubleClicStatUp(fileName);
    }


    /// <summary>
    /// Initializes a new instance of the <see cref="frmLabSOM2D"/> class.
    /// </summary>
    public frmLabSOM2D()
    {
      InitializeComponent();
      currentControl = crtlSOM;
    }




    /// <summary>
    /// Handles the Click event of the exitToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void exitToolStripMenuItem_Click(object sender, EventArgs e)
    {
      Application.Exit();
    }




    /// <summary>
    /// Handles the Click event of the sin3DToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void sin3DToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.selectTab(0);
      Forms.frmPointsSin3D frmPoints = new Forms.frmPointsSin3D();
      if (frmPoints.ShowDialog() == DialogResult.OK)
      {
        currentControl.CtrlSOM2D.dataStruncture = "Sin 3D";
        currentControl.setPoints(frmPoints.data);
      }
    }



    /// <summary>
    /// Handles the Click event of the savePointsToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void savePointsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (saveFileDialogData.ShowDialog().Equals(DialogResult.OK))
      {
        try
        {
          ((new ReadSavePoints())).savePoints(saveFileDialogData.FileName, currentControl.getPoints());
        }
        catch (Exception err) { MessageBox.Show(this, "Error while writing the file \n" + err.Message, "Error", MessageBoxButtons.OK); }
      }
    }

    /// <summary>
    /// Handles the Click event of the data2DOr3DToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void data2DOr3DToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.selectTab(0);
      if (openFileDialogData.ShowDialog().Equals(DialogResult.OK))
      {
        try
        {
          double[][] data = (new ReadSavePoints()).readPoints(openFileDialogData.FileName);

          currentControl.setPoints(data);
        }
        catch (Exception err) { MessageBox.Show(this, "Error while loading file \n" + err.Message, "Error", MessageBoxButtons.OK); }
      }
    }

    /// <summary>
    /// Handles the Click event of the aboutToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
    {
      (new AboutBoxLB()).ShowDialog();
    }

    /// <summary>
    /// Adds a new tab.
    /// </summary>
    private void addTab(string tabName, double[][] data_, string[] rowLabels, string[] columnLabels)
    {
      //The rab to be added
      TabPage tempTabPage = new TabPage(tabName);
      tempTabPage.Tag = tempTabPage.Text;
      tempTabPage.Name = "tabPage" + (addedControls + 1);
      tempTabPage.UseVisualStyleBackColor = true;
      tempTabPage.BorderStyle = System.Windows.Forms.BorderStyle.None;
      tempTabPage.BackColor = Color.FromArgb(30, 30, 30);
      tempTabPage.ForeColor = Color.LightGray;
      tempTabPage.UseVisualStyleBackColor = true;
      //Add teh tab
      tabControl1.TabPages.Add(tempTabPage);
      //
      crtlSOM tempCtrlSOM = new crtlSOM(tabName);

      SOM.NET.DataSet tempData = new SOM.NET.DataSet(tabName);

      tempCtrlSOM.Name = "crtlSOM" + addedControls;
      tempData.OriginalData = currentControl.CtrlSOM2D.sharedData.SelectedData.OriginalData;
      tempData.X = cloneOneByOne(data_);
      data_.CopyTo(tempData.X, 0);

      tempData.X_names = (string[])rowLabels.Clone();
      tempData.ComponentNames = (string[])columnLabels.Clone();

      tempCtrlSOM.CtrlSOM2D.sharedData.Data.Add(tempData);


      int wid = currentControl.Size.Width;
      int hei = currentControl.Size.Height;
      tempCtrlSOM.Size = new System.Drawing.Size(wid, hei);

      tempCtrlSOM.Anchor = (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right);
      tempTabPage.Controls.Add(tempCtrlSOM);


      //set the tab to add as tyhe selected
      tabControl1.SelectedTab = tempTabPage;
      addedControls++;
    }

    private double[][] cloneOneByOne(double[][] temp)
    {
      double[][] result = new double[temp.Length][];
      for (int i = 0; i < result.Length; i++)
      {
        result[i] = new double[temp[i].Length];
        for (int j = 0; j < result[i].Length; j++)
        {
          result[i][j] = temp[i][j];
        }
      }
      return result;
    }

    /// <summary>
    /// Adds a new tab.
    /// </summary>
    private void addTab()
    {
      //The rab to be added
      TabPage tempTabPage = new TabPage("Exp" + (addedControls + 1));
      tempTabPage.Tag = tempTabPage.Text;
      tempTabPage.Name = "tabPage" + (addedControls + 1);
      tempTabPage.UseVisualStyleBackColor = true;
      tempTabPage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      tempTabPage.BackColor = System.Drawing.SystemColors.ControlDark;
      tempTabPage.UseVisualStyleBackColor = true;
      //Add teh tab
      tabControl1.TabPages.Add(tempTabPage);
      //
      crtlSOM tempCtrlSOM = new crtlSOM(tempTabPage.Name);
      tempCtrlSOM.Name = "crtlSOM" + addedControls;

      int wid = currentControl.Size.Width;
      int hei = currentControl.Size.Height;
      tempCtrlSOM.Size = new System.Drawing.Size(wid, hei);

      tempCtrlSOM.Anchor = (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right);
      tempTabPage.Controls.Add(tempCtrlSOM);
      //set the tab to add as tyhe selected
      tabControl1.SelectedTab = tempTabPage;
      addedControls++;
    }

    /// <summary>
    /// Adds a new tab.
    /// </summary>
    private void addTab(string tabName)
    {
      //The rab to be added
      TabPage tempTabPage = new TabPage(tabName);
      tempTabPage.Tag = tempTabPage.Text;
      tempTabPage.Name = "tabPage" + (addedControls + 1);
      tempTabPage.UseVisualStyleBackColor = true;
      tempTabPage.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
      tempTabPage.BackColor = System.Drawing.SystemColors.ControlDark;
      tempTabPage.UseVisualStyleBackColor = true;
      //Add teh tab
      tabControl1.TabPages.Add(tempTabPage);
      //
      crtlSOM tempCtrlSOM = new crtlSOM(tabName);
      tempCtrlSOM.Name = "crtlSOM" + addedControls;

      int wid = currentControl.Size.Width;
      int hei = currentControl.Size.Height;
      tempCtrlSOM.Size = new System.Drawing.Size(wid, hei);

      tempCtrlSOM.Anchor = (((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
        | System.Windows.Forms.AnchorStyles.Left)
        | System.Windows.Forms.AnchorStyles.Right);
      tempTabPage.Controls.Add(tempCtrlSOM);
      //set the tab to add as tyhe selected
      tabControl1.SelectedTab = tempTabPage;
      addedControls++;
    }

    /// <summary>
    /// Handles the Click event of the addTabToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void addTabToolStripMenuItem_Click(object sender, EventArgs e)
    {
      addTab();
    }



    private void toolStripTextBox1_Enter(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Enter)
      {
        tabControl1.SelectedTab.Text = toolStripTextBoxRenameTab.Text;
        contextMenuStripTabCtrl.Hide();
      }
    }



    private void contextMenuStripTabCtrl_Opening(object sender, CancelEventArgs e)
    {
      toolStripTextBoxRenameTab.Text = tabControl1.SelectedTab.Text;
    }

    /// <summary>
    /// Handles the Click event of the removeTabToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void removeTabToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (tabControl1.TabCount > 1)
      {
        removeTab(tabControl1.SelectedTab);
      }
      else { MessageBox.Show(this, "The current tab can not be removed", "Can't Remove", MessageBoxButtons.OK, MessageBoxIcon.Asterisk); }
    }

    private void removeTab(TabPage temp)
    {
      tabControl1.TabPages.Remove(temp);
      tabControl1.SelectedIndex = 0;
      currentControl = (crtlSOM)tabControl1.TabPages[0].Controls[0];
      temp.Dispose();
      GC.Collect();
    }

    /// <summary>
    /// Handles the SelectedIndexChanged event of the tabControl1 control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
    {
      currentControl = (crtlSOM)tabControl1.SelectedTab.Controls[0];
      int numControls = tabControl1.TabPages.Count;
    }



    /// <summary>
    /// Saves the project.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    private void saveProject(string fileName)
    {
      this.Cursor = Cursors.WaitCursor;
      int tabs = tabControl1.TabCount;
      //The project 
      projectSOM projectSOMObj = new projectSOM(fileName, tabs);

      for (int i = 0; i < tabs; i++)
      {
        projectSOMObj.tabProjects[i] = new tabProject(tabControl1.TabPages[i].Text);
        projectSOMObj.tabProjects[i].SharedData = ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.SharedData;
        projectSOMObj.tabProjects[i].SOMTrainer = ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.SOMTrainer;
        projectSOMObj.tabProjects[i].Maps = ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.Mapas;
        projectSOMObj.tabProjects[i].LearnedClustering = ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.LearnedClustering;
        projectSOMObj.tabProjects[i].MapedLabels = MapedLabels.Instancia;
      }

      currentControl.ProjectSOM = projectSOMObj;

      FileStream fs = new FileStream(fileName, FileMode.Create);
      BinaryFormatter formatter = new BinaryFormatter();
      try
      {
        formatter.Serialize(fs, projectSOMObj);
      }
      catch (SerializationException ex)
      {
        MessageBox.Show("Failed to serialize. Reason: " + ex.Message, "Error while Writing file", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      finally
      {
        fs.Close();
      }
      this.Cursor = Cursors.Default;
    }

    /// <summary>
    /// Opens the project.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    private void openProject(string fileName)
    {
      this.Cursor = Cursors.WaitCursor;
      projectSOM projectSOMObj = null;

      FileStream fs = new FileStream(fileName, FileMode.Open);

      try
      {
        BinaryFormatter formatter = new BinaryFormatter();

        // Deserialize the hashtable from the file and 
        // assign the reference to the local variable.
        projectSOMObj = (projectSOM)(formatter.Deserialize(fs));
      }
      catch (SerializationException ex)
      {
        MessageBox.Show("Failed to deserialize. Reason: " + ex.Message, "Error while reading file", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      finally
      {
        fs.Close();
      }

      for (int i = 0; i < projectSOMObj.tabProjects.Length; i++)
      {
        //If no fail the last code, then add a new tab and set the project's properties 
        addTab(projectSOMObj.tabProjects[i].tabName);
        //Put to slepp the main thread for two milisecond
        System.Threading.Thread.Sleep(2);
        currentControl.CtrlSOM2D.setSOMTrainer(projectSOMObj.tabProjects[i].SOMTrainer);
        currentControl.CtrlSOM2D.SharedData = projectSOMObj.tabProjects[i].SharedData;
        //Retrocompatibilidad
        if (currentControl.CtrlSOM2D.SharedData.SelectedData == null)//Old Format
        {
          SOM.NET.DataSet data = new SOM.NET.DataSet();
          if (currentControl.CtrlSOM2D.SharedData.X != null)
            data.X = currentControl.CtrlSOM2D.SharedData.X;
          if (currentControl.CtrlSOM2D.SharedData.X_names != null)
            data.X_names = currentControl.CtrlSOM2D.SharedData.X_names;
          if (currentControl.CtrlSOM2D.SharedData.ComponentNames != null)
            data.ComponentNames = currentControl.CtrlSOM2D.SharedData.ComponentNames;
          currentControl.CtrlSOM2D.SharedData.Data.Add(data);
        }//New Format

        currentControl.CtrlSOM2D.setParametersOnInterface();
        currentControl.CtrlSOM2D.Mapas = projectSOMObj.tabProjects[i].Maps;
        MapedLabels.Instancia = projectSOMObj.tabProjects[i].MapedLabels;
        currentControl.CtrlSOM2D.LearnedClustering = projectSOMObj.tabProjects[i].LearnedClustering;
        //currentControl.CtrlSOM2D.addMapsAfterLoadingProject();        
      }

      tabControl1.SelectedIndex = 0;
      Control temp = tabControl1.SelectedTab;
      tabControl1.TabPages.Remove(tabControl1.SelectedTab);
      temp.Dispose();
      GC.Collect();
      tabControl1.SelectedIndex = 0;
      currentControl = (crtlSOM)tabControl1.TabPages[0].Controls[0];


      currentControl.Refresh();
      this.Cursor = Cursors.Default;

    }

    /// <summary>
    /// Opens the project.
    /// </summary>
    /// <param name="fileName">Name of the file.</param>
    private void openProjectBydoubleClicStatUp(string fileName)
    {
      projectSOM projectSOMObj = null;

      FileStream fs = new FileStream(fileName, FileMode.Open);

      try
      {
        BinaryFormatter formatter = new BinaryFormatter();

        // Deserialize the hashtable from the file and 
        // assign the reference to the local variable.
        projectSOMObj = (projectSOM)(formatter.Deserialize(fs));
      }
      catch (SerializationException ex)
      {
        MessageBox.Show("Failed to deserialize. Reason: " + ex.Message, "Error while reading file", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      finally
      {
        fs.Close();
      }

      ((crtlSOM)tabControl1.TabPages[0].Controls[0]).CtrlSOM2D.setSOMTrainer(projectSOMObj.tabProjects[0].SOMTrainer);
      ((crtlSOM)tabControl1.TabPages[0].Controls[0]).CtrlSOM2D.SharedData = projectSOMObj.tabProjects[0].SharedData;

      ((crtlSOM)tabControl1.TabPages[0].Controls[0]).CtrlSOM2D.Mapas = projectSOMObj.tabProjects[0].Maps;
      ((crtlSOM)tabControl1.TabPages[0].Controls[0]).CtrlSOM2D.LearnedClustering = projectSOMObj.tabProjects[0].LearnedClustering;

      MapedLabels.Instancia = projectSOMObj.tabProjects[0].MapedLabels;

      //     MessageBox.Show("" + projectSOMObj.tabProjects.Length);
      for (int i = 1; i < projectSOMObj.tabProjects.Length; i++)
      {
        addTab(projectSOMObj.tabProjects[i].tabName);
        ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.setSOMTrainer(projectSOMObj.tabProjects[i].SOMTrainer);
        ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.SharedData = projectSOMObj.tabProjects[i].SharedData;

        ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.Mapas = projectSOMObj.tabProjects[i].Maps;
        ((crtlSOM)tabControl1.TabPages[i].Controls[0]).CtrlSOM2D.LearnedClustering = projectSOMObj.tabProjects[i].LearnedClustering;
        MapedLabels.Instancia = projectSOMObj.tabProjects[i].MapedLabels;

      }
      currentControl.Refresh();

    }

    /// <summary>
    /// Handles the Click event of the projectToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void projectToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (saveFileDialogProject.ShowDialog().Equals(DialogResult.OK))
      {
        saveProject(saveFileDialogProject.FileName);
      }
    }

    /// <summary>
    /// Handles the Click event of the projectToolStripMenuItem1 control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void projectToolStripMenuItem1_Click(object sender, EventArgs e)
    {
      if (openFileDialogProj.ShowDialog().Equals(DialogResult.OK))
      {
        openProject(openFileDialogProj.FileName);
      }
    }

    private void crtlSOM_Load(object sender, EventArgs e)
    {

    }

    /// <summary>
    /// Handles the Click event of the sOMToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void sOMToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.selectTab(0);
    }

    /// <summary>
    /// Handles the Click event of the errorsToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void errorsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.selectTab(1);
    }

    private void mapsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.selectTab(2);
    }

    private void frmLabSOM2D_Load(object sender, EventArgs e)
    {
      /*
      Icon mainIcon= new Icon("Icon.ico");
      this.Icon = mainIcon;
      this.ShowIcon = true;
      */
      // addTab();
      //Thread.Sleep(100);
      // removeTab(tabControl1.TabPages[0]);
    }





    /// <summary>
    /// Handles the Click event of the matrizToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void matrizToolStripMenuItem_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.cargarMAtriz(openFileDialogData.FileName);
        tabControl1.SelectedTab.Text = openFileDialogData.SafeFileName;
        this.Cursor = Cursors.Default;
      }
    }

    private void matrizToolStripMenuItem_Click_1(object sender, EventArgs e)
    {
      DialogResult re = saveFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.guardarMatriz(saveFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
    }

    /// <summary>
    /// Handles the Click event of the trainingReportSpanishToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void trainingReportSpanishToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //if (currentControl.ProjectSOM != null)
      //{
      //  Reports.compWdReportTrained compR = new LabSOM2D.Reports.compWdReportTrained();
      //  compR.makeReport(currentControl.ProjectSOM, crtlSOM.getImages());
      //}
      //else 
      //{
      //  DialogResult result = MessageBox.Show("In order to generate the report, you must save the project first. ¿Do you want to save it?","Save project",MessageBoxButtons.YesNo,MessageBoxIcon.Question);
      //  if (result.Equals(DialogResult.Yes))
      //  {
      //    projectToolStripMenuItem_Click(sender, e);
      //    Reports.compWdReportTrained compR = new LabSOM2D.Reports.compWdReportTrained();
      //    compR.makeReport(currentControl.ProjectSOM, crtlSOM.getImages());
      //  }
      //}
    }



    /// <summary>
    /// Handles the Click event of the onTorusSpheresToolStripMenuItem control.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void NclustersToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.selectTab(0);
      Forms.frmNClusters frmPoints = new Forms.frmNClusters();
      if (frmPoints.ShowDialog() == DialogResult.OK)
      {
        currentControl.CtrlSOM2D.dataStruncture = "Clusters";
        currentControl.setPoints(frmPoints.data);
      }
    }



    private void rVectorsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      double[,][] Vectores = new double[currentControl.CtrlSOM2D.SharedData.net.height, currentControl.CtrlSOM2D.SharedData.net.width][];
      for (int i = 0; i < currentControl.CtrlSOM2D.SharedData.net.height; i++)
      {
        for (int j = 0; j < currentControl.CtrlSOM2D.SharedData.net.width; j++)
        {
          Vectores[i, j] = currentControl.CtrlSOM2D.SharedData.net.neurons[i][j].w;
        }
      }
      if (saveFileDialogData.ShowDialog(this).Equals(DialogResult.OK))
      {
        this.Cursor = Cursors.WaitCursor;
        (new ReadSavePoints()).saveVectors(saveFileDialogData.FileName, Vectores, currentControl.CtrlSOM2D.SharedData.net.height, currentControl.CtrlSOM2D.SharedData.net.width, currentControl.CtrlSOM2D.SharedData.net.ComponentNames);
        this.Cursor = Cursors.Default;
      }

    }

    private void labelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.loadLabels(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
    }

    /// <summary>
    /// Handles the Click event of the openVectorsToolStripMenuItem1 menu tool strip.
    /// </summary>
    /// <param name="sender">The source of the event.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void openVectorsToolStripMenuItem1_Click(object sender, EventArgs e)
    {

      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.loadTrainedVectors(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }

    }

    private void indicatorToolStripMenuItem_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.loadIndicator(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
    }

    private void labelSettingsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.editLabelSettings();
    }

    private void matrizToolStripMenuItem1_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        currentControl.cargarMAtriz(openFileDialogData.FileName);
        tabControl1.SelectedTab.Text = openFileDialogData.SafeFileName;
      }
    }

    private void tabControl1_DrawItem(object sender, System.Windows.Forms.DrawItemEventArgs e)
    {
    /* TabPage CurrentTab = tabControl1.TabPages[e.Index];
    Rectangle ItemRect = tabControl1.GetTabRect(e.Index);
    SolidBrush FillBrush = new SolidBrush(Color.FromArgb(30, 30, 30));
    SolidBrush TextBrush = new SolidBrush(Color.LightGray);
    StringFormat sf = new StringFormat();
    sf.Alignment = StringAlignment.Center;
    sf.LineAlignment = StringAlignment.Center;

    //If we are currently painting the Selected TabItem we'll
    //change the brush colors and inflate the rectangle.
    if (System.Convert.ToBoolean(e.State & DrawItemState.Selected))
    {
        FillBrush.Color = Color.FromArgb(30, 30, 30);
        TextBrush.Color = Color.LightGray;
        ItemRect.Inflate(2, 2);
    }

    //Set up rotation for left and right aligned tabs
    if (tabControl1.Alignment == TabAlignment.Left || tabControl1.Alignment == TabAlignment.Right)
    {
        float RotateAngle = 90;
        if (tabControl1.Alignment == TabAlignment.Left)
            RotateAngle = 270;
        PointF cp = new PointF(ItemRect.Left + (ItemRect.Width / 2), ItemRect.Top + (ItemRect.Height / 2));
        e.Graphics.TranslateTransform(cp.X, cp.Y);
        e.Graphics.RotateTransform(RotateAngle);
        ItemRect = new Rectangle(-(ItemRect.Height / 2), -(ItemRect.Width / 2), ItemRect.Height, ItemRect.Width);
    }

    //Next we'll paint the TabItem with our Fill Brush
    e.Graphics.FillRectangle(FillBrush, ItemRect);

    //Now draw the text.
    e.Graphics.DrawString(CurrentTab.Text, e.Font, TextBrush, (RectangleF)ItemRect, sf);

    //Reset any Graphics rotation
    e.Graphics.ResetTransform();

    //Finally, we should Dispose of our brushes.
    FillBrush.Dispose();
    TextBrush.Dispose(); * */
    Font f;
    Brush backBrush;
    Brush foreBrush;

    if(e.Index == tabControl1.SelectedIndex)
    {
        f = new Font(e.Font, FontStyle.Italic | FontStyle.Bold);
        backBrush = new System.Drawing.Drawing2D.LinearGradientBrush(e.Bounds, Color.Blue, Color.Red, System.Drawing.Drawing2D.LinearGradientMode.BackwardDiagonal);
        foreBrush = Brushes.PowderBlue;
    }
    else
    {
        f = e.Font;
        backBrush = new SolidBrush(e.BackColor);
        foreBrush = new SolidBrush(e.ForeColor);
    }

    string tabName = tabControl1.TabPages[e.Index].Text;
    StringFormat sf = new StringFormat();
    sf.Alignment = StringAlignment.Center;
    e.Graphics.FillRectangle(backBrush, e.Bounds);
    Rectangle r = e.Bounds;
    r = new Rectangle(r.X, r.Y + 3, r.Width, r.Height - 3);
    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(30, 30, 30)), e.Bounds);
    Rectangle paddedBounds = e.Bounds;
    paddedBounds.Inflate(-2, -2);
    e.Graphics.DrawString(tabControl1.TabPages[e.Index].Text, this.Font, SystemBrushes.HighlightText, paddedBounds);
    //e.Graphics.DrawString(tabName, f, foreBrush, r, sf);
    Graphics g = e.Graphics;
    Pen p = new Pen(Color.FromArgb(30, 30, 30), 10);
    g.DrawRectangle(p, tabPage1.Bounds);

    sf.Dispose();
    if(e.Index == tabControl1.SelectedIndex)
    {
        f.Dispose();
        backBrush.Dispose();
    }
    else
    {
        backBrush.Dispose();
        foreBrush.Dispose();
    }
    }

    private void labelToolStripMenuItem_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.loadLabels(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
    }

    private void indicatorToolStripMenuItem1_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.loadIndicator(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
    }



    private void convertSNNSToolStripMenuItem_Click(object sender, EventArgs e)
    {
      openFileDialogData.Filter = "SNNS Data File|*.pat|All files|*.*";
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.convertSNNSData(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
      openFileDialogData.Filter = "txt files|*.txt|All files|*.*";
    }
    private void convertSNNS451ToolStripMenuItem_Click(object sender, EventArgs e)
    {
      openFileDialogData.Filter = "SNNS Data File|*.pat|All files|*.*";
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.convertSNNSData_451(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
      openFileDialogData.Filter = "txt files|*.txt|All files|*.*";
    }

    private void convertSNNSWithOutOutputToolStripMenuItem_Click(object sender, EventArgs e)
    {
      openFileDialogData.Filter = "SNNS Data File|*.pat|All files|*.*";
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.convertSNNSDataWithOutO(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
      openFileDialogData.Filter = "txt files|*.txt|All files|*.*";
    }

    private void dataToolStripMenuItem1_Click(object sender, EventArgs e)
    {
      FrmDataImporter frmDataImporter = new FrmDataImporter();
      frmDataImporter.ShowDialog(this);
    }

    private void showClusterContoursToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.showClusteringContour();
    }

    private void hideClusterContoursToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.hideClusteringContour();
    }




    private void crtlSOM_Load_1(object sender, EventArgs e)
    {

    }



    private void editIterationsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      frmChangeStep frm = new frmChangeStep(currentControl.CtrlSOM2D.sharedData);
      frm.Show(this);
    }

    private void normalizeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Normalized", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.normalize("Normalized");
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void standardizeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab(SOM.util.StandardizeScaler.Instance.name, tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.estandarization(false, "Standardized");
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void standardizeBesselToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Standardized Bessel", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.estandarization(true, "Standardized Bessel");
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void minMaxToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab(SOM.util.MinMaxScaler.Instance.name, tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.minMaxNormalization(SOM.util.MinMaxScaler.Instance.name);
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void mapDataAsLabelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.mapDataAsLabels();
    }

    private void cosineSaltonToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //Cij / Raiz(Si*Sj)
      SOM.NET.DataSet tempD = new SOM.NET.DataSet();
      tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
      addTab("Cosine", tempD.X, tempD.X_names, tempD.ComponentNames);
      currentControl.CtrlSOM2D.cosineNormalizationOnCoocurrenceData();
      currentControl.CtrlSOM2D.previewData();
    }

    private void associationStrengthToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //Cij / (Si*Sj)
      SOM.NET.DataSet tempD = new SOM.NET.DataSet();
      tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
      addTab("Association Strength", tempD.X, tempD.X_names, tempD.ComponentNames);
      currentControl.CtrlSOM2D.associationStrengthNormalizationOnCoocurrenceData();
      currentControl.CtrlSOM2D.previewData();
    }

    private void inclusionIndexToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //Cij / min(Si*Sj)
      SOM.NET.DataSet tempD = new SOM.NET.DataSet();
      tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
      addTab("Inclusion Index", tempD.X, tempD.X_names, tempD.ComponentNames);
      currentControl.CtrlSOM2D.inclusionIndexNormalizationOnCoocurrenceData();
      currentControl.CtrlSOM2D.previewData();
    }

    private void jaccardIndexToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //Cij / (Si + Sj - Cij)
      SOM.NET.DataSet tempD = new SOM.NET.DataSet();
      tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
      addTab("Jaccard Index", tempD.X, tempD.X_names, tempD.ComponentNames);
      currentControl.CtrlSOM2D.jaccardIndexNormalizationOnCoocurrenceData();
      currentControl.CtrlSOM2D.previewData();
    }

    private void processingToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.temporalDataPreprocessing();
    }

    private void extractFromInCitesTrendToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.temporalInCitesTrendsEctraction();
    }

    private void naturalLogarithmToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Natural Logarithm", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.naturalLogarithmScaling("Natural Logarithm");
        currentControl.CtrlSOM2D.previewData();
      }
    }



    private void minMax110ToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Min-Max (1-10) Norm.", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.minMaxNormalizationUnoDiez("Min-Max (1-10)");
        currentControl.CtrlSOM2D.previewData();
      }
    }
    /// <summary>
    /// Genera numeros binarios de hasta 7 cifras 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void genToolStripMenuItem_Click(object sender, EventArgs e)
    {

      dataGenerator dg = new dataGenerator();
      string[][] s = dg.binaryData(7);
      ReadFile rf = new ReadFile();
      if (saveFileDialogData.ShowDialog().Equals(DialogResult.OK))
      {
        rf.savePointsWithLabels(saveFileDialogData.FileName, s);
      }
    }

    private void mapLabelsrankingToolStripMenuItem_Click(object sender, EventArgs e)
    {
      //eSTO FUE PARA PRUEBAS DEL RANKING
      currentControl.mapDataAsLabels_ranking();
    }

    private void lToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.launchFormYearGen();
    }

    private void rCAToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("RCA Tab", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.RCANormalization();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void divByStandarDeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab(SOM.util.StandardizeScaler.Instance.name, tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divBySD_Z2(SOM.util.StandardizeScaler.Instance.name);
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void divByMaxToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        //SOM.NET.DataSet tempD = new SOM.NET.DataSet();

        SOM.NET.DataSet tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab(SOM.util.DivByMaxScaler.Instance.name, tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divByMaxNormalization_Z3(SOM.util.DivByMaxScaler.Instance.name);
        currentControl.CtrlSOM2D.previewData();

      }
    }

    private void DivByThisMaxsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new
        SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab(SOM.util.DivByMaxScaler.Instance.name, tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divByMaxNormalization_Z3_readMaxs(SOM.util.DivByMaxScaler.Instance.name);
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void divByDiferenceMinMaxToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab(SOM.util.DivByDifMinMax.Instance.name, tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divByDifMinMaxNormalization_Z4(SOM.util.DivByDifMinMax.Instance.name);
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void divBySumXToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Div by sum(X)", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divBySumComponentsNormalization_Z6("Div by sum(X)");
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void DivByMaxToolStripMenuItem1_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Div by Max Column- Temporal Data", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.Temporal_div_by_Max("Div by Max - Temporal Data");
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void MinMaxToolStripMenuItem1_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Min - Max - Temporal Data", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.Temporal_Min_Max("Min - Max - Temporal Data");
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void MapComponentsNamesToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.mapComponentsNamesAsLabels();
    }

    private void MapComponentsNamesByCanoninToolStripMenuItem_Click(object sender, EventArgs e)
    {

    }

    private void ShareToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Share Tab", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.ShareNormalization();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void MapComponentsNamesByCanonicToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.mapCanonicalComponentsNamesAsLabels();
    }

    private void RSIToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("RSI Tab", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.RSINormalization();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void DivByMAxRowToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Div by Max Row", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.DivByMAxRowNormalization();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void ACRToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("ACR", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.ACRNormalization();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void ArmonicMeanDivSumRowDivSumColumnToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("Armonic Mean DivSumRow&DivSumColumn", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.ArmonicMeanDivBySumRows_DivBySumCols();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void DivBySumRowNormalizedToolStripMenuItemToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("DivBySumRowNormalized", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divBySumRowNormalized();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void DivBySumColNormalizedToolStripMenuItem1ToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        SOM.NET.DataSet tempD = new SOM.NET.DataSet();
        tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
        addTab("DivBySumColNormalized", tempD.X, tempD.X_names, tempD.ComponentNames);
        currentControl.CtrlSOM2D.divBySumColNormalized();
        currentControl.CtrlSOM2D.previewData();
      }
    }

    private void RSILikeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {

        frmParameterOneNumber frm = new frmParameterOneNumber("Number to be substracted/Added in the quotient", currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X);
        if (frm.ShowDialog().Equals(DialogResult.OK))
        {
          SOM.NET.DataSet tempD = new SOM.NET.DataSet();
          tempD = currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet;
          addTab("RSI Like", tempD.X, tempD.X_names, tempD.ComponentNames);
          currentControl.CtrlSOM2D.RSI_Like(frm.difValue);
          currentControl.CtrlSOM2D.previewData();
        }
      }
    }

    private void ExploreDataToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.Data.SelectedDataSet.X != null)
      {
        currentControl.runPyScriptExploringData();
      }
    }

    private void GeometricProfilesClusteringToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.CtrlSOM2D.runGeometricProfilesPyScript();
    }



    private void ToolStripTextBoxMaxRadarScale_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Enter)
      {
        try
        {
          double scale = double.Parse(toolStripTextBoxMaxRadarScale.Text);
          currentControl.CtrlSOM2D.maxRadarScale = scale;
        }
        catch (Exception err)
        {
          MessageBox.Show(this, "Error while reding parameter. Please enter a number \n" + err.Message, "Error", MessageBoxButtons.OK);
          toolStripTextBoxMaxRadarScale.Text = "" + 1;
        }

      }
    }

    private void clusteringEvaluationToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (currentControl.CtrlSOM2D.sharedData.net != null)
        currentControl.CtrlSOM2D.runPyScript_ClusteringsEvaluation_Ref_Vectors();
    }

    private void plotClusterProfilesToolStripMenuItem_Click(object sender, EventArgs e)
    {
      currentControl.CtrlSOM2D.runGeometricProfilesPyScript();
    }

    private void pATHToolStripMenuItem_Click(object sender, EventArgs e)
    {
      DialogResult re = openFileDialogData.ShowDialog(this);
      if (re == DialogResult.OK)
      {
        this.Cursor = Cursors.WaitCursor;
        currentControl.loadLabelsPATH(openFileDialogData.FileName);
        this.Cursor = Cursors.Default;
      }
    }
  }


  /// <summary>
  /// The class for saving the project
  /// </summary>
  [Serializable]
  public class projectSOM
  {
    /// <summary>
    /// Initializes a new instance of the <see cref="projectSOM"/> class.
    /// </summary>
    public projectSOM(string fileN, int tabs)
    {
      projectName = fileN;
      fileProjectName = fileN;
      tabProjects = new tabProject[tabs];
    }


    public string projectName = "No Name";
    public string fileProjectName = "No name";
    public tabProject[] tabProjects = null;
  }

  /// <summary>
  /// The class for saving the project
  /// </summary>
  [Serializable]
  public class tabProject
  {
    public string tabName = "No name";
    public tabProject(string tabName_)
    {
      tabName = tabName_;
    }

    /// <summary>
    /// The Net
    /// </summary>
    private SOM.NET.SharedData sharedData = null;
    /// <summary>
    /// The Net
    /// </summary>
    /// <value>The net.</value>
    public SOM.NET.SharedData SharedData
    {
      get { return sharedData; }
      set { sharedData = value; }
    }


    /// <summary>
    /// The Trainer class
    /// </summary>
    private SOM.NET.SOMTrainer somTrainer = null;
    /// <summary>
    /// The Trainer class
    /// </summary>
    /// <value>The SOM trainer.</value>
    public SOM.NET.SOMTrainer SOMTrainer
    {
      get { return somTrainer; }
      set { somTrainer = value; }
    }

    private SOM.NET.Mapas.Mapas maps = null;
    /// <summary>
    /// 
    /// </summary>
    public SOM.NET.Mapas.Mapas Maps
    {
      get { return maps; }
      set { maps = value; }
    }

    private SOMViBlioSOM.AlgoritmosClustering.ClusteringAUX learnedClustering = null;

    public SOMViBlioSOM.AlgoritmosClustering.ClusteringAUX LearnedClustering
    {
      get { return learnedClustering; }
      set { learnedClustering = value; }
    }

    private MapedLabels mapedL = null;

    public MapedLabels MapedLabels
    {
      get { return mapedL; }
      set { mapedL = value; }
    }

  }

}