using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SOM.gsl;

namespace LabSOM2D.Frm
{
  public partial class frmVoronoiNetInducer : Form
  {

    private float[][] inducedHigh = null;
    private SOM.Templates.coloresFloat[][] coloresVI=null;
    
    SOM.NET.VoronoiNet.VoronoiNetInducer vi = null;
    public frmVoronoiNetInducer(SOM.NET.VoronoiNet.VoronoiNetInducer vi_, SOM.NET.Net net, double[][] X)
    {
      InitializeComponent();
      vi = vi_;
      addMatrixToDataGrid(dataGridViewM, vi.M);
      addMatrixToDataGrid(dataGridViewG, vi.G);
      addMatrixToDataGrid(dataGridViewPowG, vi.powerMatrixG);
      addVectorToDataGrid(dataGridViewO,vi.O);
      addVectorToDataGrid(dataGridViewL, vi.L);
     

      gslUserControlMapa1.X = X;
      gslUserControlMapa1.net = net;
      gslUserControlMapa1.setColorMatrix(mapsType.UMATRIX);
      gslUserControlMapa1.setHighMatriz(highType.UMATRIX);

      cbColor.Items.Add(mapsType.FRECUENCIA);
      cbColor.Items.Add(mapsType.QE);
      cbColor.Items.Add(mapsType.RGBCOLORS);
      cbColor.Items.Add(mapsType.UMATRIX);
      cbColor.Items.Add(mapsType.VORONOIINDUCEDNET);

      cbColor.SelectedItem = mapsType.UMATRIX;

      cbHigh.Items.Add(highType.FRECUENCIA);
      cbHigh.Items.Add(highType.QE);
      cbHigh.Items.Add(highType.UMATRIX);
      cbHigh.Items.Add(highType.VORONOIINDUCEDNET);

      cbHigh.SelectedItem = highType.UMATRIX;
      
      makeHighVoronoiMAtrix(vi.L,100);
      makeColorsVoronoiMAtrix();
      gslUserControlMapa1.setM(vi.M);
    }

    /// <summary>
    /// Copy the L's Values to a matrix that will represent the high
    /// </summary>
    /// <param name="L">L</param>
    private void makeHighVoronoiMAtrix(double[] L, int factor)
    { 
      inducedHigh = new float[gslUserControlMapa1.net.neurons.Length][];
      for (int i = 0; i < gslUserControlMapa1.net.neurons.Length; i++)
        inducedHigh[i] = new float[gslUserControlMapa1.net.neurons[i].Length];

      for (int i = 0; i < inducedHigh.Length; i++)
      {
        for (int j = 0; j < inducedHigh[i].Length; j++)
        {
          inducedHigh[i][j] = (float)(L[i * inducedHigh.Length + j]*factor);
        }
      }
    }

    private void makeColorsVoronoiMAtrix()
    {
      if (inducedHigh == null)
      {
        try
        {
          int factor = Convert.ToInt16(txtFactor.Text);
          makeHighVoronoiMAtrix(vi.L, factor);
        }
        catch (Exception ex) { }
      
      }
      float min = 0;
      float max = inducedHigh[0][0];
      coloresVI=new SOM.Templates.coloresFloat[inducedHigh.Length][];
      for (int i = 0; i < inducedHigh.Length; i++)
      {
        coloresVI[i] = new SOM.Templates.coloresFloat[inducedHigh[i].Length];
        for (int j = 0; j < inducedHigh[i].Length; j++)
        {
          if (min > inducedHigh[i][i])
            min = inducedHigh[i][i];
          else if (max < inducedHigh[i][i])
            max = inducedHigh[i][i];
        }
      }
      float dif = max - min;
      for (int i = 0; i < inducedHigh.Length; i++)
      {
        for (int j = 0; j < inducedHigh[i].Length; j++)
        {
          float value = (inducedHigh[i][j]-min)/dif;
          SOM.Templates.coloresFloat col = new SOM.Templates.coloresFloat();
          col.R = 1f;
          col.G = 0f;
          col.B = value;
          coloresVI[i][j] = col;
        }
      }
    }

    /// <summary>
    /// Populates a datagridview 
    /// </summary>
    /// <param name="dtView"></param>
    /// <param name="matrix"></param>
    private void addMatrixToDataGrid(DataGridView dtView, double[][] matrix)
    {
      for (int i = 0; i < matrix[0].Length; i++)
      {
        DataGridViewTextBoxColumn tempC = new DataGridViewTextBoxColumn();
        tempC.HeaderText = "N"+i;
        tempC.Name = "N" + i;
        dtView.Columns.Add(tempC);
      }
      dtView.Rows.Add(matrix.Length);
      for (int i = 0; i < matrix.Length; i++)
      {
        dtView.Rows[i].HeaderCell.Value = "N" + i;
        for (int j = 0; j < matrix[i].Length; j++)
        {
          dtView.Rows[i].Cells[j].Value = matrix[i][j];
          
        }
      }
    }
    private void addVectorToDataGrid(DataGridView dtView, double[] vector)
    {
      for (int i = 0; i < vector.Length; i++)
      {
        DataGridViewTextBoxColumn tempC = new DataGridViewTextBoxColumn();
        tempC.HeaderText = "N"+i;
        tempC.Name = "N" + i;
        dtView.Columns.Add(tempC);
      }
      DataGridViewRow dr = new DataGridViewRow();        
      dtView.Rows.Add(1);
      for(int j=0;j<vector.Length;j++)
        dtView.Rows[0].Cells[j].Value=vector[j];
       
    }

    private void dataGridViewG_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }

    private void cbColor_SelectedIndexChanged(object sender, EventArgs e)
    {
      mapsType mapTy = (mapsType)cbColor.SelectedItem;
      if (mapTy == mapsType.VORONOIINDUCEDNET)
      {
        if (coloresVI == null)
          makeColorsVoronoiMAtrix();
        gslUserControlMapa1.setColorMatrix(coloresVI);
        gslUserControlMapa1.Refresh();
      }
      else
      {
        gslUserControlMapa1.setColorMatrix(mapTy);
        gslUserControlMapa1.Refresh();
      }
    }

    private void cbHigh_SelectedIndexChanged(object sender, EventArgs e)
    {
      highType ht = (highType) cbHigh.SelectedItem;
      if (ht == highType.VORONOIINDUCEDNET)
      {
        try
        {
          int factor = Convert.ToInt16(txtFactor.Text);
          makeHighVoronoiMAtrix(vi.L, factor);
          gslUserControlMapa1.FactorToNeuron = factor;
        }
        catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        gslUserControlMapa1.setHighMatriz(inducedHigh);
      }
      else
      {
        gslUserControlMapa1.setHighMatriz((highType)cbHigh.SelectedItem);
        gslUserControlMapa1.FactorToNeuron = 1;
      }
      gslUserControlMapa1.Refresh();
    }

    private void highToolStripMenuItem_Click(object sender, EventArgs e)
    {
      SOM.gsl.GSLUserControlMapa.prof = highToolStripMenuItem.Checked;
    }

    private void txtFactor_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        try {
          int factor = Convert.ToInt16(txtFactor.Text);
          makeHighVoronoiMAtrix(vi.L, factor);
          

           highType ht = (highType) cbHigh.SelectedItem;
           if (ht == highType.VORONOIINDUCEDNET)
           {             
             gslUserControlMapa1.FactorToNeuron = factor;
             gslUserControlMapa1.setHighMatriz(inducedHigh);
             gslUserControlMapa1.Refresh();
           }

        }
        catch (Exception ex) { }
      }
    }

    private void nodesToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControlMapa1.drawGraph = nodesToolStripMenuItem.Checked;
    }
  }
}