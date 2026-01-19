using System;
using System.Collections.Generic;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LabSOM2D.Controls
{
  public partial class UCtrlTextDataImporter : UserControl
  {

    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    /// <summary>
    /// Evento para avisar que ya termino
    /// </summary>
    public event ChangedEventHandler Changed;

    private DataTable data = null;
    private string[] columnNames;
    private string[] rowNames;
    private double[][] X;

    private string[] columnNamest;
    private string[] rowNamest;
    private double[][] Xt;

    private ArrayList indicators;
    private bool gridPreviewActive = false;
    private string fileName;

    private bool transpose = false;

    public string vectors = "";
    public string dimension = "";

    public UCtrlTextDataImporter()
    {
      InitializeComponent();
      data = new DataTable("Data");
      dataGridView_preview.DataSource = data;
    }

    public string FileName
    {
      get { return fileName; }
      set
      {
        fileName = value;
        lbFileName.Text = fileName;
      }
    }

    private string fileNameSelected = "";
    public string currentDirectory
    {
      get { return fileNameSelected; }
    }

    public bool Transpose
    {
      get { return transpose; }
    }

    public double[][] Data
    {
      get { return X; }
      set { X = value; }
    }

    public string[] RowNames
    {
      get { return rowNames; }
      set { rowNames = value; }
    }

    public string[] ColumnNames
    {
      get { return columnNames; }
      set { columnNames = value; }
    }

    public double[][] Datat
    {
      get { return Xt; }
      set { Xt = value; }
    }

    public string[] RowNamest
    {
      get { return rowNamest; }
      set { rowNamest = value; }
    }

    public string[] ColumnNamest
    {
      get { return columnNamest; }
      set { columnNamest = value; }
    }

    public ArrayList Inticators
    {
      get { return indicators; }
      set { indicators = value; }
    }

    /// <summary>
    /// Evento de clic en el boton para abrir el archivo
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btnLoadFile_Click(object sender, EventArgs e)
    {
      DialogResult result = openFileDialog1.ShowDialog(this);
      if (result.Equals(DialogResult.OK))
      {
        listView1.Items.Clear();
        data.Rows.Clear();
        data.Columns.Clear();
        gridPreviewActive = false;
        fileName = openFileDialog1.FileName;
        fileNameSelected = fileName;
        lbFileName.Text = fileName;
        readFilePreview();
      }
    }

    /// <summary>
    /// Lee las primeras 10 lineas del archivo 
    /// </summary>
    /// <param name="fileName"></param>
    public void readFilePreview()
    {
      StreamReader objReader = null;
      try
      {
        objReader = new StreamReader(fileName);
        if (objReader != null)
        {
          string line = "";
          for (int i = 0; i < 50; i++)
          {
            line = objReader.ReadLine();
            if (line != null)
            {
              listView1.Items.Add(line);
            }
          }
        }
        objReader.Close();
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }

    }

    /// <summary>
    /// Leer el archivo completo y meterlo en el grid
    /// </summary>
    /// <param name="fileName"></param>
    public void readFileToEnd(string fileName)
    {
      //try
      //{
      if (gridPreviewActive)
      {
        //Lista para guardar todos los datos
        ArrayList listaDatos = new ArrayList();
        StreamReader objReader = null;
        try
        {
          objReader = new StreamReader(fileName);
        }
        catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
        if (objReader != null)
        {
          string line = "";
          line = objReader.ReadLine();
          string[] fsplitedLine = line.Split(txtSeparator.Text.ToCharArray());

          while (line != null)
          {
            string[] splitedLine = line.Split(txtSeparator.Text.ToCharArray());
            if (splitedLine.Length == fsplitedLine.Length)
              listaDatos.Add(splitedLine);
            line = objReader.ReadLine();
          }
          extractDataAndLabels(listaDatos);
        }
        objReader.Close();
      }
      //   }
      //   catch (Exception exc) { MessageBox.Show("There was an error parsing the file"+exc.Message, "Null", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); }
    }

    protected virtual void OnChanged(System.EventArgs e)
    {
      if (Changed != null)
        this.Changed(this, e);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="listaDatos">Lista de arreglos string[]. Cada elemento es un renglon del archivo txt</param>
    private void extractDataAndLabels(ArrayList listaDatos)
    {
      int Noindicator = Convert.ToInt32(txtNoIndicators.Text);

      if (checkBox_RowNames.Checked)//Primera columna contiene las etiquetas de los datos
      {
        exctractColumnsNames(1, Noindicator, listaDatos);
      }
      else //La primera columna no contiene las etiquetas de los datos
      {
        exctractColumnsNames(0, Noindicator, listaDatos);
      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fromColumn"></param>
    /// <param name="toColumn"></param>
    /// <param name="listaDatos">Lista de arreglos string[]. Cada elemento es un renglon del archivo txt</param>
    private void exctractColumnsNames(int fromColumn, int Noindicator, ArrayList listaDatos)
    {
      if (listaDatos != null && listaDatos.Count > 0)
      {
        int originalNoCols = ((string[])listaDatos[0]).Length;
        int toColumn = originalNoCols - Noindicator;
        columnNames = new string[toColumn - fromColumn];

        if (checkBox_ColumnNames.Checked)//Primera fila contiene los nombres de las columnas
        {
          string[] temp = (string[])listaDatos[0];
          Array.Copy(temp, fromColumn, columnNames, 0, columnNames.Length);
          extractData(1, fromColumn, Noindicator, listaDatos);
        }
        else
        {
          for (int i = fromColumn; i < columnNames.Length; i++)
          {
            columnNames[i] = "Component_" + i;
          }
          extractData(0, fromColumn, Noindicator, listaDatos);
        }
      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fromColumn"></param>
    /// <param name="toColumn"></param>
    /// <param name="fromRow"></param>
    /// <param name="listaDatos">Lista de arreglos string[]. Cada elemento es un renglon del archivo txt</param>
    private void extractData(int fromRow, int fromColumn, int Noindicator, ArrayList listaDatos)
    {
      int listSize = listaDatos.Count;
      int dataSize = listSize - fromRow;

      X = new double[dataSize][];
      rowNames = new string[dataSize];
      indicators = new ArrayList();


      int originalNoCols = ((string[])listaDatos[0]).Length;
      int toColumn = originalNoCols - Noindicator;

      for (int i = fromRow; i < listSize; i++)
      {
        //Get de ith row
        string[] temp = (string[])listaDatos[i];

        //Copy label
        if (fromColumn == 1)
        {
          rowNames[i - fromRow] = temp[0];
        }
        else
          rowNames[i - fromRow] = "Row" + i;

        //Copy data
        X[i - fromRow] = new double[toColumn - fromColumn];
        int counter = 0;
        for (int j = fromColumn; j < toColumn; j++)
        {
          try
          {
            X[i - fromRow][counter] = Convert.ToDouble(temp[j]);
          }
          catch { MessageBox.Show("Dato invalido \n" + temp[j]); }
          counter++;
        }


        //Copy indicators
        if (Noindicator > 0)
        {
          double[] indicatorTemp = new double[temp.Length - toColumn];
          counter = 0;

          for (int j = toColumn; j < temp.Length; j++)
          {
            double.TryParse(temp[j], out indicatorTemp[counter]);
            counter++;
          }
          indicators.Add(indicatorTemp);
        }
      }
    }

    private void makePreview()
    {
      try
      {
        if (listView1.Items.Count > 0)
        {
          data.Rows.Clear();
          data.Columns.Clear();
          int maxNoColums = 20;
          //Agregar las columnas a la tabla
          string[] values = listView1.Items[0].Text.Split(txtSeparator.Text.ToCharArray());
          if (values.Length <= maxNoColums)
          {
            for (int i = 0; i < values.Length; i++)
            {
              data.Columns.Add();
            }

            foreach (ListViewItem listViewItem in listView1.Items)
            {

              string[] val = listViewItem.Text.Split(txtSeparator.Text.ToCharArray());
              if (val.Length == values.Length)
              {
                data.Rows.Add(val);
              }
              else
                System.Console.WriteLine("Linea xxxx");
            }

            if (checkBox_ColumnNames.Checked)
            {
              makeColumnNamesVisible();
            }

            if (checkBox_RowNames.Checked)
            {
              makeRowNamesVisible();
            }
          }
          else
          {
            for (int i = 0; i < maxNoColums; i++)
            {
              data.Columns.Add();
            }

            foreach (ListViewItem listViewItem in listView1.Items)
            {
              string[] val = listViewItem.Text.Split(txtSeparator.Text.ToCharArray());
              if (val.Length == values.Length)
              {
                String[] reducedValues = new String[maxNoColums];
                for (int i = 0; i < maxNoColums; i++)
                {
                  reducedValues[i] = val[i];
                }
                data.Rows.Add(reducedValues);
              }
            }

            if (checkBox_ColumnNames.Checked)
            {
              makeColumnNamesVisible();
            }

            if (checkBox_RowNames.Checked)
            {
              makeRowNamesVisible();
            }
          }
          gridPreviewActive = true;
        }
      }
      catch (Exception esd) { MessageBox.Show("There was an error while trying to separate data \n \n " + esd.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error); }

    }

    private void makeRowNamesVisible()
    {
      if (data.Rows.Count > 0)
      {
        string[] rowNamesTemp = new string[data.Rows.Count];
        for (int i = 0; i < rowNamesTemp.Length; i++)
        {
          rowNamesTemp[i] = (string)data.Rows[i][0];
        }
        data.Columns.RemoveAt(0);
        for (int i = 0; i < rowNamesTemp.Length; i++)
        {
          dataGridView_preview.RowHeadersVisible = true;
          dataGridView_preview.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.AutoSizeToFirstHeader;
          dataGridView_preview.Rows[i].HeaderCell.Value = rowNamesTemp[i];
        }

      }
    }

    private void makeColumnNamesVisible()
    {
      if (data.Rows.Count > 0)
      {
        Object[] temp = data.Rows[0].ItemArray;
        for (int i = 0; i < temp.Length; i++)
        {
          data.Columns[i].ColumnName = (string)temp[i];
          dataGridView_preview.ColumnHeadersVisible = true;
        }
        data.Rows.RemoveAt(0);
      }
    }

    /// <summary>
    /// Crear renglones con el separador especificado
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void btnPreview_Click(object sender, EventArgs e)
    {
      makePreview();
    }

    private void checkBoxColumnNames_CheckedChanged(object sender, EventArgs e)
    {
      makePreview();
    }


    private void checkBoxRowsNames_CheckedChanged(object sender, EventArgs e)
    {
      makePreview();
    }

    private void btnReadToEnd_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;
      readFileToEnd(fileName);
      if (X != null)
      {
        lbNoLoadedVectors.Text = "" + X.Length;
        lbNoDimension.Text = "" + columnNames.Length;
        this.vectors = lbNoLoadedVectors.Text;
        this.dimension = lbNoDimension.Text;
      }
      this.Changed(this, e);
      this.Cursor = Cursors.Default;
    }

    private void generateTransposedData()
    {
      /*
     *     private string[] columnNamest;
  private string[] rowNamest;
  private double[][] Xt;
     * 
     * 
     */

      Xt = new double[columnNames.Length][];
      columnNamest = new string[rowNames.Length];
      rowNamest = new string[columnNames.Length];
      for (int j = 0; j < rowNames.Length; j++)
      {
        columnNamest[j] = rowNames[j];
      }
      for (int i = 0; i < columnNames.Length; i++)
      {
        Xt[i] = new double[rowNames.Length];
        rowNamest[i] = columnNames[i];
        for (int j = 0; j < rowNames.Length; j++)
        {
          Xt[i][j] = X[j][i];
        }
      }
    }
    private void lbColumns_Click(object sender, EventArgs e)
    {

    }


    private void btnMinMaxNorm_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;
      minMaxNormalization(e);
      this.Cursor = Cursors.Default;
    }

    /// <summary>
    /// Mínimo de cada componente
    /// </summary>
    private double[] minComp;
    /// <summary>
    /// Máximo de cada componente
    /// </summary>
    private double[] maxComp;
    private double[] difMaxMin;

    public void minMaxNormalization(EventArgs e)
    {
      minComp = new double[columnNames.Length];
      maxComp = new double[columnNames.Length];
      difMaxMin = new double[columnNames.Length];

      Parallel.For(0, columnNames.Length, j =>
      {
        for (int i = 0; i < X.Length; i++)
        {
          if (X[i][j] < minComp[j])
            minComp[j] = X[i][j];
          if (X[i][j] > maxComp[j])
            maxComp[j] = X[i][j];
        }
      });

      Parallel.For(0, columnNames.Length, j =>
      {
        if (minComp[j] != maxComp[j])
        {
          difMaxMin[j] = maxComp[j] - minComp[j];
          for (int i = 0; i < X.Length; i++)
          {
            X[i][j] = (X[i][j] - minComp[j]) / (difMaxMin[j]);
          }
        }
      });
      this.Changed(this, e);
    }

    private void btnTranspose_Click(object sender, EventArgs e)
    {
      this.Cursor = Cursors.WaitCursor;
      transpose = true;
      generateTransposedData();
      lbNoLoadedVectors.Text = "" + Xt.Length;
      lbNoDimension.Text = "" + columnNamest.Length;
      this.vectors = lbNoLoadedVectors.Text;
      this.dimension = lbNoDimension.Text;
      this.Changed(this, e);
      this.Cursor = Cursors.Default;
    }

    private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
    {

    }

    public void previewData(double[][] dataTemp, string[] columnNames)
    {
      //Maka preview

      int columns = 20;
      int rows = 50;

      if (columnNames.Length < columns)
        columns = columnNames.Length;

      if (dataTemp.Length < rows)
        rows = dataTemp.Length;

      DataTable table = new DataTable();

      for (int c = 0; c < columns; c++)
      {
        table.Columns.Add(columnNames[c]);
      }

      for (int i = 0; i < rows; i++)
      {
        DataRow row = table.NewRow();
        for (int c = 0; c < columns; c++)
        {
          row[c] = dataTemp[i][c];
        }
        table.Rows.Add(row);
      }
      dataGridView_preview.DataSource = table;
    }
    }
}
