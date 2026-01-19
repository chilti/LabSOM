using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SOM.gsl;

namespace SOM.Forms
{
  public partial class frmVoronoiNetInducer : Form
  {
    private float[][] inducedHigh = null;
    private float[][] inducedSmoothHigh = null;
    private SOM.Templates.coloresFloat[][] coloresVI=null;
    private SOM.Templates.coloresFloat[][] coloresSmoothVI = null;
    
    SOM.NET.VoronoiNet.VoronoiNetInducer vi = null;
    /// <summary>
    /// 
    /// </summary>
    /// <param name="vi_"></param>
    /// <param name="net"></param>
    /// <param name="X"></param>
    public frmVoronoiNetInducer(SOM.NET.VoronoiNet.VoronoiNetInducer vi_, SOM.NET.Net net, double[][] X)
    {
      InitializeComponent();
      vi = vi_;
      //addMatrixToDataGrid(dataGridViewM, vi.M);
      //addMatrixToDataGrid(dataGridViewG, vi.G);
      //addMatrixToDataGrid(dataGridViewPowG, vi.powerMatrixG);
      //addVectorToDataGrid(dataGridViewO,vi.O);
      //addVectorToDataGrid(dataGridViewL, vi.L);

      gslUserControlMapa1.X = X;
      gslUserControlMapa1.net = net;
      gslUserControlMapa1.setColorMatrix(mapsType.UMATRIX);
      gslUserControlMapa1.setHighMatriz(highType.UMATRIX);

      cbColor.Items.Add(mapsType.FRECUENCIA);
      cbColor.Items.Add(mapsType.QE);
      cbColor.Items.Add(mapsType.RGBCOLORS);
      cbColor.Items.Add(mapsType.UMATRIX);
      cbColor.Items.Add(mapsType.VORONOIINDUCEDNET);
      cbColor.Items.Add(mapsType.SMOOTHVORONOIINDUCEDNET);
      cbColor.Items.Add(mapsType.WEIGHTEDUMATRIX);


      cbColor.SelectedItem = mapsType.UMATRIX;

      cbHigh.Items.Add(highType.FRECUENCIA);
      cbHigh.Items.Add(highType.QE);
      cbHigh.Items.Add(highType.UMATRIX);
      cbHigh.Items.Add(highType.VORONOIINDUCEDNET);
      cbHigh.Items.Add(highType.SMOOTHVORONOIINDUCEDNET);
      cbHigh.Items.Add(highType.WEIGHTEDUMATRIX);

      cbHigh.SelectedItem = highType.UMATRIX;

      
      //makeHighVoronoiMAtrix(vi.L,1);
      //makeColorsVoronoiMAtrix();
      //gslUserControlMapa1.setM(vi.M);
      //uCtrPanelMapasWPF1.drawMaps(gslUserControlMapa1.net, gslUserControlMapa1.net.somParameters.distanciaMD, gslUserControlMapa1.X, coloresVI);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="net"></param>
    /// <param name="X"></param>
    /// <param name="M"></param>
    /// <param name="G"></param>
    /// <param name="powerMatrixG"></param>
    /// <param name="O"></param>
    /// <param name="L"></param>
    /// <param name="powerG"></param>
    /// <param name="buildGWinthD"></param>
    /// <param name="iterateGParam"></param>
    public frmVoronoiNetInducer(SOM.NET.Net net, double[][] X, double[][] M, double[][] G, double[][] powerMatrixG, double[] O, double[] L, int powerG, bool buildGWinthD, bool iterateGParam)
    {
      InitializeComponent();
      SOM.NET.VoronoiNet.VoronoiNetInducer vi = new SOM.NET.VoronoiNet.VoronoiNetInducer(net,X,powerG, buildGWinthD, iterateGParam);
      vi.M = M;
      vi.G = G;
      vi.powerMatrixG = powerMatrixG;
      vi.O = O;
      vi.L = L;

      //addMatrixToDataGrid(dataGridViewM, vi.M);
      //addMatrixToDataGrid(dataGridViewG, vi.G);
      //addMatrixToDataGrid(dataGridViewPowG, vi.powerMatrixG);
      //addVectorToDataGrid(dataGridViewO, vi.O);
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
      cbColor.Items.Add(mapsType.WEIGHTEDUMATRIX);


      cbColor.SelectedItem = mapsType.UMATRIX;

      cbHigh.Items.Add(highType.FRECUENCIA);
      cbHigh.Items.Add(highType.QE);
      cbHigh.Items.Add(highType.UMATRIX);
      cbHigh.Items.Add(highType.VORONOIINDUCEDNET);
      cbHigh.Items.Add(highType.WEIGHTEDUMATRIX);

      cbHigh.SelectedItem = highType.UMATRIX;

      makeHighVoronoiMAtrix(vi.L, 1);
      makeColorsVoronoiMAtrix();
      makeColorSmoothVI();
      gslUserControlMapa1.setM(vi.M);

      uCtrPanelMapasWPF1.drawMaps(gslUserControlMapa1.net, gslUserControlMapa1.net.somParameters.distanciaMD, gslUserControlMapa1.X, coloresVI, coloresSmoothVI);

    }

    public SOM.Templates.coloresFloat[][] ColoresVI
    {
      get { return coloresVI; }
      set { coloresVI = value; }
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
          inducedHigh[i][j] = (float)(L[i * inducedHigh.Length + j] * factor);
        }
      }
    }

    private void makeSmoothHighVI(int factor)
    { 
      //It is made from inducedHigh
      inducedSmoothHigh=new float[inducedHigh.Length][];
      for (int i = 0; i < inducedHigh.Length;i++ )
      {
        inducedSmoothHigh[i] = new float[inducedHigh[i].Length];
        float con = 0;
        for (int j = 0; j < inducedHigh[i].Length; j++)
        {
          inducedSmoothHigh[i][j] = inducedHigh[i][j];
          con=1;

          if (j - 1 >= 0)
          {
            inducedSmoothHigh[i][j] += inducedHigh[i][j - 1];
            con++;


          }
          if (j + 1 < inducedHigh.Length)
          {
            inducedSmoothHigh[i][j] += inducedHigh[i][j + 1];
            con++;
          }


          if (j % 2 == 0)
          {//Par
            if (i - 1 >= 0)
            {
              inducedSmoothHigh[i][j] += inducedHigh[i - 1][j];
              con++;
              if (j + 1 < inducedHigh.Length)
              {
                inducedSmoothHigh[i][j] += inducedHigh[i - 1][j + 1];
                con++;
              }
              if (j - 1 >= 0)
              {
                inducedSmoothHigh[i][j] += inducedHigh[i - 1][j - 1];
                con++;
              }
            }

            if (i + 1 < inducedHigh.Length)
            {
              inducedSmoothHigh[i][j] += inducedHigh[i + 1][j];
              con++;
            }
          }
          else
          {//Impar

            if (i - 1 >= 0)
            {
              inducedSmoothHigh[i][j] += inducedHigh[i - 1][j];
              con++;
            }
            if (i + 1 < inducedHigh.Length)
            {
              inducedSmoothHigh[i][j] += inducedHigh[i + 1][j];
              con++;
              if (j + 1 < inducedHigh.Length)
              {
                inducedSmoothHigh[i][j] += inducedHigh[i + 1][j + 1];
                con++;
              }
              if (j - 1 >= 0)
              {
                inducedSmoothHigh[i][j] += inducedHigh[i + 1][j - 1];
                con++;
              }
            }
          }


          inducedSmoothHigh[i][j] = (inducedSmoothHigh[i][j] / con) * factor;
        }
      }
    }


    private void makeColorsVoronoiMAtrix()
    {
      float min = 0;
      float max = inducedHigh[0][0];
      coloresVI=new SOM.Templates.coloresFloat[inducedHigh.Length][];
      //Encontrar el maximo y minimo de l amatriz inducida
     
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
      float mitad = (max + min) / 2;
      float difAbajo = mitad - min;
      float difArriba = max - mitad;

      for (int i = 0; i < inducedHigh.Length; i++)
      {
        for (int j = 0; j < inducedHigh[i].Length; j++)
        {
          SOM.Templates.coloresFloat col = new SOM.Templates.coloresFloat();
          float value = (inducedHigh[i][j] - min) / dif;
          col.R = 1 - value;
          col.G = 1 - value;
          col.B = 1;

          //if (inducedHigh[i][j] < mitad)
          //{
          //  float value = (inducedHigh[i][j] - min) / difAbajo;            
          //  col.R = value;
          //  col.G = 1;
          //  col.B = 0;
          //}
          //else
          //{
          //  float value = (inducedHigh[i][j] - mitad) / difArriba;            
          //  col.R = 1;
          //  col.G = 1 - value;
          //  col.B = 0;
          //}
          coloresVI[i][j] = col;
        }
      }
    }

    private void makeColorSmoothVI()
    { 
      //promedio de los VI
      coloresSmoothVI = new SOM.Templates.coloresFloat[coloresVI.Length][];

      for (int i = 0; i < coloresVI.Length; i++)
      {
        coloresSmoothVI[i] = new SOM.Templates.coloresFloat[coloresVI[i].Length];

        for (int j = 0; j < coloresVI[i].Length; j++)
        {
          float con = 0;
          SOM.Templates.coloresFloat colorProm = new SOM.Templates.coloresFloat();
          colorProm.R += coloresVI[i][j].R;
          colorProm.G += coloresVI[i][j].G;
          colorProm.B += coloresVI[i][j].B;
          con++;

          //comun
          if (j - 1 >= 0)
          {
            colorProm.R += coloresVI[i][j - 1].R;
            colorProm.G += coloresVI[i][j - 1].G;
            colorProm.B += coloresVI[i][j - 1].B;
            con++;
          }
          if (j + 1 < coloresVI.Length)
          {
            colorProm.R += coloresVI[i][j + 1].R;
            colorProm.G += coloresVI[i][j + 1].G;
            colorProm.B += coloresVI[i][j + 1].B;
            con++;
          }

          if (j % 2 == 0)
          {//Par
            if (i - 1 >= 0)
            {
              colorProm.R += coloresVI[i - 1][j].R;
              colorProm.G += coloresVI[i - 1][j].G;
              colorProm.B += coloresVI[i - 1][j].B;
              con++;
              if (j + 1 < coloresVI.Length)
              {
                colorProm.R += coloresVI[i - 1][j + 1].R;
                colorProm.G += coloresVI[i - 1][j + 1].G;
                colorProm.B += coloresVI[i - 1][j + 1].B;
                con++;
              }
              if (j - 1 >= 0)
              {
                colorProm.R += coloresVI[i - 1][j - 1].R;
                colorProm.G += coloresVI[i - 1][j - 1].G;
                colorProm.B += coloresVI[i - 1][j - 1].B;
                con++;
              }
            }
            
            if (i + 1 < coloresVI.Length)
            {
              colorProm.R += coloresVI[i + 1][j].R;
              colorProm.G += coloresVI[i + 1][j].G;
              colorProm.B += coloresVI[i + 1][j].B;
              con++;
            }
          }
          else
          {//Impar
           
            if (i - 1 >= 0)
            {
              colorProm.R += coloresVI[i - 1][j].R;
              colorProm.G += coloresVI[i - 1][j].G;
              colorProm.B += coloresVI[i - 1][j].B;
              con++;
            }
            if (i + 1 < coloresVI.Length)
            {
              colorProm.R += coloresVI[i + 1][j].R;
              colorProm.G += coloresVI[i + 1][j].G;
              colorProm.B += coloresVI[i + 1][j].B;
              con++;
              if (j + 1 < coloresVI.Length)
              {
                colorProm.R += coloresVI[i + 1][j + 1].R;
                colorProm.G += coloresVI[i + 1][j + 1].G;
                colorProm.B += coloresVI[i + 1][j + 1].B;
                con++;
              }
              if (j - 1 >= 0)
              {
                colorProm.R += coloresVI[i + 1][j - 1].R;
                colorProm.G += coloresVI[i + 1][j - 1].G;
                colorProm.B += coloresVI[i + 1][j - 1].B;
                con++;
              }
            }
          }

          colorProm.R = colorProm.R / con;
          colorProm.G = colorProm.G / con;
          colorProm.B = colorProm.B / con;

          coloresSmoothVI[i][j] = colorProm;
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

    private void clearDataGrid(DataGridView dtView)
    {
      dtView.Rows.Clear();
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
      else if (mapTy == mapsType.SMOOTHVORONOIINDUCEDNET)
      {
        if (coloresSmoothVI == null)
        {
          makeColorsVoronoiMAtrix();
          makeColorSmoothVI();
        }
        gslUserControlMapa1.setColorMatrix(coloresSmoothVI);
        gslUserControlMapa1.Refresh();
      }
      else if (mapTy == mapsType.WEIGHTEDUMATRIX)
      {
        int factor = Convert.ToInt16(txtFactor.Text);
        makeHighVoronoiMAtrix(vi.L, factor);
        gslUserControlMapa1.setWeightMatrix(inducedHigh);
        gslUserControlMapa1.setColorMatrix(mapTy);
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
      else if (ht == highType.WEIGHTEDUMATRIX)
      {
        try
        {
          int factor = Convert.ToInt16(txtFactor.Text);
          makeHighVoronoiMAtrix(vi.L, factor);
          //gslUserControlMapa1.FactorToNeuron = factor;
          gslUserControlMapa1.setWeightMatrix(inducedHigh);
        }
        catch (Exception ex) { }
        gslUserControlMapa1.setHighMatriz((highType)cbHigh.SelectedItem);
      }
      else if (ht == highType.SMOOTHVORONOIINDUCEDNET)
      {
        int factor = Convert.ToInt16(txtFactor.Text);
        makeSmoothHighVI(factor);
        gslUserControlMapa1.setHighMatriz(inducedSmoothHigh);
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
      gsl.GSLUserControlMapa.prof = highToolStripMenuItem.Checked;
    }

    private void txtFactor_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        try {
          int factor = Convert.ToInt16(txtFactor.Text);
          makeHighVoronoiMAtrix(vi.L, factor);
          cbHigh_SelectedIndexChanged(sender, e);
          cbColor_SelectedIndexChanged(sender, e);
        }
        catch (Exception ex) { }
      }
    }

    private void nodesToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gslUserControlMapa1.drawGraph = nodesToolStripMenuItem.Checked;
    }

    private void flatNeuronsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      gsl.GSLUserControlMapa.Flatmap = flatNeuronsToolStripMenuItem.Checked;
    }

    private void btnX_Click(object sender, EventArgs e)
    {
      if (openFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        vi.powerMatrixG = (new Util.ReadFile()).readM2(openFileDialog1.FileName);
        vi.reBuildL();
        addVectorToDataGrid(dataGridViewL, vi.L);
        makeHighVoronoiMAtrix(vi.L, 1);
        makeColorsVoronoiMAtrix();
        makeColorSmoothVI();
        gslUserControlMapa1.setM(vi.M);
        uCtrPanelMapasWPF1.ClearMaps();
        uCtrPanelMapasWPF1.drawMaps(gslUserControlMapa1.net, gslUserControlMapa1.net.somParameters.distanciaMD, gslUserControlMapa1.X, coloresVI, coloresSmoothVI);
      }
    }

    private void btnSaveG_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        (new Util.ReadSavePoints()).savePoints(saveFileDialog1.FileName, vi.G);
      }
    }

    private void btnOpenL_Click(object sender, EventArgs e)
    {
      if (openFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        vi.L = (new Util.ReadFile()).readLaL(openFileDialog1.FileName);        
        //addVectorToDataGrid(dataGridViewL, vi.L);
        makeHighVoronoiMAtrix(vi.L, 1);
        makeColorsVoronoiMAtrix();
        makeColorSmoothVI();
        gslUserControlMapa1.setM(vi.M);
        uCtrPanelMapasWPF1.ClearMaps();
        uCtrPanelMapasWPF1.drawMaps(gslUserControlMapa1.net, gslUserControlMapa1.net.somParameters.distanciaMD, gslUserControlMapa1.X, coloresVI, coloresSmoothVI);
      }
    }

    private void btnShowData_Click(object sender, EventArgs e)
    {
      addMatrixToDataGrid(dataGridViewM, vi.M);
      addMatrixToDataGrid(dataGridViewG, vi.G);
      addMatrixToDataGrid(dataGridViewPowG, vi.powerMatrixG);
      addVectorToDataGrid(dataGridViewO, vi.O);
      addVectorToDataGrid(dataGridViewL, vi.L);
    }
  }
}