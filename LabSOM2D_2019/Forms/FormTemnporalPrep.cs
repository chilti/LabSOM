using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Accord.Math.Distances;
using Accord.Statistics.Kernels;
using NDtw;
using RDotNet;
using LabSOM2D.Util;

namespace LabSOM2D.Forms
{
  /// <summary>
  /// Temporalr extraction fromn incite trend data
  /// </summary>
  public partial class FormTemnporalPrep : Form
  {
    private double[][] data;
    private String[] rowNames;

    private double[][] dataProcessed;
    private double[][] dataSimilarity;
    /// <summary>
    /// Diagonal matrix
    /// </summary>
    private double[] dataD;
    /// <summary>
    /// Random walk matrix
    /// </summary>
    private double[][] dataP;

    public bool similarityDone = false;
    private bool P_Done = false;
    private bool loadedR = false;


    private REngine R_engine = null;
    private Function dist_R_TSdist = null;

    /// <summary>
    /// Constructor
    /// </summary>
    public FormTemnporalPrep()
    {
      InitializeComponent();
      try
      {
        rdotNetInstance();
        loadedR = true;
      }
      catch (Exception excep)
      {
        MessageBox.Show("Error while creating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
        loadedR = false;
      }
    }

    private void rdotNetInstance()
    {
      try
      {
        REngine.SetEnvironmentVariables();
        // There are several options to initialize the engine, but by default the following suffice:
        R_engine = REngine.GetInstance();
        R_engine.Initialize();
        R_engine.Evaluate(".libPaths()");
        var te = R_engine.Evaluate("library(TSdist)");
      }
      catch (Exception exd) { MessageBox.Show("Error while loading R engine \n \n" + exd.Message + "\n \n" + exd.StackTrace); }

    }

    public FormTemnporalPrep(double[][] data_, string[] rowsN)
    {
      InitializeComponent();
      if (data_ == null)
        this.Close();
      data = data_;
      rowNames = rowsN;
      makePreview(data);
      try
      {
        rdotNetInstance();
        loadedR = true;
      }
      catch (Exception excep)
      {
        MessageBox.Show("Error while creating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
        loadedR = false;
      }
    }

    public bool UseP
    {
      get { return checkBoxUseP.Checked; }
    }

    public double[][] DataSimilarity
    {
      get { return dataSimilarity; }
    }

    public double[][] DataP
    {
      get { return dataP; }
    }

    public double[][] Data
    {
      get { return data; }
    }

    private void FormTemnporalPrep_Load(object sender, EventArgs e)
    {
      comboBoxSimilarity.SelectedIndex = 0;
    }

    /// <summary>
    /// Verify if R was loaded
    /// </summary>
    /// <returns></returns>
    private bool checkRLoaded()
    {
      if (loadedR)
        return true;
      else
      {
        MessageBox.Show("R not loaded, please select another distance");
        return false;
      }
    }

    /// <summary>
    /// Makes the similarity matrix with the selected distance
    /// </summary>
    private void makeSimilarityMatrix()
    {

      switch ((string)comboBoxSimilarity.SelectedItem)
      {
        case "General spectral dissimilarity measure using local-linear estimation of the log-spectra":
          load_R_TSdist_Function("SpecLLRDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dissimilarity based on the integrated squared difference between the log-spectra":
          load_R_TSdist_Function("SpecISDDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Periodogram based dissimilarity":
          load_R_TSdist_Function("PerDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Integrated periodogram based dissimilarity":
          load_R_TSdist_Function("IntPerDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dissimilarity based on wavelet feature extraction":
          load_R_TSdist_Function("WavDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dissimilarity index which combines temporal correlation and raw value behaviors":
          load_R_TSdist_Function("CortDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dissimilarities based on Pearson's correlation":
          load_R_TSdist_Function("CorDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Model-based dissimilarity proposed by Maharaj (1996, 2000)":
          load_R_TSdist_Function("ARMahDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dissimilarity based on LPC cepstral coefficients":
          load_R_TSdist_Function("ARLPCCepsDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Autocorrelation-based dissimilarity":
          load_R_TSdist_Function("ACFDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Distance based on the cross-correlation":
          load_R_TSdist_Function("CCorDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dissim distance, Index-based Most Similar Trajectory Search":
          load_R_TSdist_Function("DissimDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Fourier Distance, Discrete Fourier Transforms":
          load_R_TSdist_Function("FourierDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Short Time Series Distance, Even sampling":
          load_R_TSdist_Function("STSDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Dynamic Time Warping":
          load_R_TSdist_Function("DTWDistance");
          if (dist_R_TSdist != null)
            makeDTW_R_TSdist();
          break;
        case "Pearson Correlation similarity":
          makePearsonSimMa();
          break;
        case "Dynamic Time Warping - Accord - Kernel":
          makeDTW();
          break;
        case "Dynamic Time Warping - ndtw - cost function":
          makeDTW_CostFunction();
          break;
      }
      similarityDone = true;
    }

    private void button1_Click(object sender, EventArgs e)
    {
      Cursor.Current = Cursors.WaitCursor;
      if (comboBoxSimilarity.SelectedIndex < 16)
      {//Check for R before traing making the matrix
        if (checkRLoaded())
          makeSimilarityMatrix();
      }
      else
        makeSimilarityMatrix();

      Cursor.Current = Cursors.Default;
    }


    private void makeDTW_R_TSdist()
    {
      dataSimilarity = new double[data.Length][];

      for (int i = 0; i < data.Length; i++)
      {
        dataSimilarity[i] = new double[data.Length];
      }
      for (int i = 0; i < data.Length; i++)
      {
        for (int j = i; j < dataSimilarity[i].Length; j++)
        {
          var serie1 = R_engine.CreateNumericVector(data[i]);
          var serie2 = R_engine.CreateNumericVector(data[j]);
          var distance = dist_R_TSdist.Invoke(new SymbolicExpression[] { serie1, serie2 }).AsNumeric();
          var distr = distance.ToArray();
          dataSimilarity[i][j] = distr[0];
          dataSimilarity[j][i] = dataSimilarity[i][j];
        }

      }
      makePreview(dataSimilarity);
    }

    private void load_R_TSdist_Function(string function)
    {
      try
      {
        dist_R_TSdist = R_engine.GetSymbol(function).AsFunction();
      }
      catch (Exception exce)
      {
        MessageBox.Show("Error while loading R TSdist function: " + function);
        dist_R_TSdist = null;
      }
    }

    private void makeDTW_CostFunction()
    {
      dataSimilarity = new double[data.Length][];

      for (int i = 0; i < data.Length; i++)
      {
        dataSimilarity[i] = new double[data.Length];
      }
      for (int i = 0; i < data.Length; i++)
      {
        for (int j = i; j < dataSimilarity[i].Length; j++)
        {
          var dis = new Dtw(data[i], data[j]);
          //var temp = dis.GetDistanceMatrix();
          dataSimilarity[i][j] = dis.GetCost();
          dataSimilarity[j][i] = dataSimilarity[i][j];
        }
      }
      makePreview(dataSimilarity);
    }

    private void makeDTW()
    {
      dataSimilarity = new double[data.Length][];

      var dis = new DynamicTimeWarping(data[0].Length);

      for (int i = 0; i < data.Length; i++)
      {
        dataSimilarity[i] = new double[data.Length];
      }

      for (int i = 0; i < data.Length; i++)
      {

        for (int j = i; j < dataSimilarity[i].Length; j++)
        {
          double temp = dis.Function(data[i], data[j]);
          dataSimilarity[i][j] = temp;
          dataSimilarity[j][i] = temp;
        }
      }
      makePreview(dataSimilarity);
    }

    private void makePearsonSimMa()
    {
      dataSimilarity = new double[data.Length][];
      var dis = new PearsonCorrelation();
      for (int i = 0; i < data.Length; i++)
      {
        dataSimilarity[i] = new double[data.Length];
      }

      for (int i = 0; i < data.Length; i++)
      {

        for (int j = i; j < dataSimilarity[i].Length; j++)
        {
          double temp = dis.Similarity(data[i], data[j]);
          dataSimilarity[i][j] = temp;
          dataSimilarity[j][i] = temp;
        }
      }
      makePreview(dataSimilarity);
    }

    private void makeD_P()
    {
      dataD = new double[dataSimilarity.Length];
      dataP = new double[dataSimilarity.Length][];
      for (int i = 0; i < dataSimilarity.Length; i++)
      {
        dataD[i] = 0;
        for (int j = 0; j < dataSimilarity[i].Length; j++)
        {
          dataD[i] += dataSimilarity[i][j];
        }
        if (dataD[i] != 0)//Verificar que no sea cero 
        {
          dataP[i] = new double[dataSimilarity[i].Length];
          for (int j = 0; j < dataSimilarity[i].Length; j++)
          {
            dataP[i][j] = dataSimilarity[i][j] / dataD[i];
          }
        }
        else
        {
          MessageBox.Show("Diagonal matrix has a cero. It is not invertible");
          P_Done = false;
          break;
        }
      }
      P_Done = true;
      makePreview(dataP);
    }
    private void makePreview(double[][] matrix)
    {
      //Make preview

      int columns = 10;

      if (matrix.Length < columns)
        columns = matrix.Length;

      DataTable table = new DataTable();
      for (int c = 0; c < columns; c++)
      {
        table.Columns.Add(rowNames[c]);
      }

      for (int i = 0; i < columns; i++)
      {
        DataRow row = table.NewRow();

        for (int c = 0; c < columns; c++)
        {
          row[c] = matrix[i][c];
        }
        table.Rows.Add(row);
      }
      dataGridViewPearsonPreview.DataSource = table;
    }

    private void buttonAccept_Click(object sender, EventArgs e)
    {
      // you should always dispose of the REngine properly.
      // After disposing of the engine, you cannot reinitialize nor reuse it
      //if(R_engine != null)
      //   R_engine.Dispose();
      this.Close();
    }

    private void buttonCancel_Click(object sender, EventArgs e)
    {
      // you should always dispose of the REngine properly.
      // After disposing of the engine, you cannot reinitialize nor reuse it
      //if (R_engine != null)
      //   R_engine.Dispose();
      this.Close();
    }

    private void buttonSaveMatrix_Click(object sender, EventArgs e)
    {
      if (similarityDone && saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        (new ReadSavePoints()).saveData(saveFileDialog1.FileName, rowNames, rowNames, DataSimilarity);
      }
    }

    private void buttonMakeP_Click(object sender, EventArgs e)
    {
      if (similarityDone)
      {
        makeD_P();
      }
    }

    private void buttonSaveP_Click(object sender, EventArgs e)
    {
      if (P_Done && saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        (new ReadSavePoints()).saveData(saveFileDialog1.FileName, rowNames, rowNames, dataP);
      }
    }

    private void buttonLInfNormalization_Click(object sender, EventArgs e)
    {
      Cursor.Current = Cursors.WaitCursor;
      divByMax();
      makePreview(data);
      Cursor.Current = Cursors.Default;
    }

    private void divByMax()
    {
      Parallel.For(0, data.Length, i =>
      {
        double max = double.MinValue;
           //Encontrar máximo
           for (int j = 0; j < data[i].Length; j++)
        {
          if (data[i][j] > max)
            max = data[i][j];
        }

           //Dividir por el máximo
           for (int j = 0; j < data[i].Length; j++)
        {
          data[i][j] = data[i][j] / max;
        }
      }
      );
    }

    private void buttonDetrednDifferencing_Click(object sender, EventArgs e)
    {
      Cursor.Current = Cursors.WaitCursor;
      double[][] dataDetrended = new double[data.Length][];

      Parallel.For(0, data.Length, i =>
      {
        dataDetrended[i] = new double[data[i].Length];
        dataDetrended[i][0] = data[i][0];
        for (int j = 1; j < data[i].Length; j++)
        {
          dataDetrended[i][j] = data[i][j] - data[i][j - 1];
        }
      });

      data = dataDetrended;
      makePreview(data);
      Cursor.Current = Cursors.Default;
    }

    private void button1_Click_1(object sender, EventArgs e)
    {
      z_normalize();
    }

    private double[] desviacionEstandar;
    private double[] media;
    private void calculateMediaStandarDe()
    {
      media = new double[data.Length];
      desviacionEstandar = new double[data.Length];
      Parallel.For(0, data.Length, i =>
      {
           //Calcular la media
           media[i] = 0;
        for (int j = 0; j < data[i].Length; j++)
        {
          media[i] += data[i][j];
        }
        media[i] /= data[i].Length;
           //Calcular la desviación estandar
           desviacionEstandar[i] = 0;
        for (int j = 0; j < data[i].Length; j++)
        {
          desviacionEstandar[i] += Math.Pow(data[i][j] - media[i], 2);
        }

      });
    }

    private void z_normalize()
    {
      Cursor.Current = Cursors.WaitCursor;
      calculateMediaStandarDe();
      Parallel.For(0, data.Length, i =>
      {
           //restar la media y Dividir por la desviación estandar
           for (int j = 0; j < data[i].Length; j++)
        {
          data[i][j] = (data[i][j] - media[i]) / desviacionEstandar[i];
        }
      }
      );

      makePreview(data);
      Cursor.Current = Cursors.Default;
    }

  }
}
