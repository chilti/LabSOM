using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LabSOM2D.Forms
{
  public partial class frmClassificationEvaluation : Form
  {

    private ArrayList data;
    private ArrayList clases;
    private int[][] confusion_matrix;
    private double[][] confusion_matrix_normalized;
    private int[] noSamples;
    /// <summary>
    /// Constructor
    /// </summary>
    public frmClassificationEvaluation()
    {
      InitializeComponent();
    }

    /// <summary>
    /// Constructor
    /// </summary>
    /// <param name="param">Datos con las clases reales en la primera columna y clustering en la ultima</param>
    public frmClassificationEvaluation(ArrayList param)
    {
      InitializeComponent();
      data = param;
      makePreview();
      fillClasses();
      viewMatrix();

    }
    /// <summary>
    /// Calculos
    /// </summary>
    private void fillClasses()
    {
      clases = new ArrayList();
      //Crear lista con lases clases
      foreach (ArrayList datum in data)
      {
        if (!clases.Contains(datum[0]))
          clases.Add(datum[0]);
      }

      clases.Sort();

      //Inicializar arreglos
      confusion_matrix = new int[clases.Count][];
      confusion_matrix_normalized = new double[clases.Count][];
      noSamples = new int[clases.Count];
      for (int i = 0; i < confusion_matrix.Length; i++)
      {
        confusion_matrix[i] = new int[confusion_matrix.Length];
        confusion_matrix_normalized[i] = new double[confusion_matrix.Length];
        noSamples[i] = 0;
        for (int j = 0; j < confusion_matrix[i].Length; j++)
        {
          confusion_matrix[i][j] = 0;
          confusion_matrix_normalized[i][j] = 0;
        }
      }

      //Realizar los conteos
      foreach (ArrayList datum in data)
      {
        int actualClass = int.Parse(datum[0].ToString());
        int predictedClass = int.Parse(datum[datum.Count - 1].ToString());
        //Conteo de las clases
        //Las clases empiezan en 1
        noSamples[actualClass - 1]++;
        //Predicción
        confusion_matrix[actualClass - 1][predictedClass - 1]++;
      }

      //Normalizar matriz
      for (int i = 0; i < confusion_matrix.Length; i++)
      {
        for (int j = 0; j < confusion_matrix[i].Length; j++)
        {
          confusion_matrix_normalized[i][j] = (double)confusion_matrix[i][j] / (double)noSamples[i];
        }
      }
    }

    /// <summary>
    /// Data
    /// </summary>
    private void makePreview()
    {
      //Make preview

      int columns = ((ArrayList)data[0]).Count;

      DataTable table = new DataTable();
      for (int c = 0; c < columns; c++)
      {
        table.Columns.Add("Column" + c);
      }

      for (int i = 0; i < data.Count; i++)
      {
        DataRow row = table.NewRow();
        ArrayList dataR = (ArrayList)data[i];
        for (int c = 0; c < columns; c++)
        {
          row[c] = dataR[c];
        }
        table.Rows.Add(row);
      }
      dataGridView1.DataSource = table;
    }
    /// <summary>
    /// View confusion matrix
    /// </summary>
    private void viewMatrix()
    {
      //Poner las columnas
      DataTable tb1 = new DataTable();
      DataTable tb2 = new DataTable();
      foreach (object c in clases)
      {
        tb1.Columns.Add("" + c);
        tb2.Columns.Add("" + c);
      }
      for (int i = 0; i < confusion_matrix.Length; i++)
      {
        DataRow row1 = tb1.NewRow();
        DataRow row2 = tb2.NewRow();
        for (int j = 0; j < confusion_matrix[i].Length; j++)
        {
          row1[j] = confusion_matrix[i][j];
          row2[j] = confusion_matrix_normalized[i][j];
        }

        tb1.Rows.Add(row1);
        tb2.Rows.Add(row2);
      }
      dataGridView2.DataSource = tb1;
      dataGridView3.DataSource = tb2;

    }

    private void dataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {

    }
  }
}
