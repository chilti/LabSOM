using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LabSOM2D.Forms
{
  public partial class frmRadarChart : Form
  {
    private ArrayList dataLabels;
    private ArrayList dataValues;
    private double[] dataCentroid = null;
    private string[] xLabels;
    private ArrayList colores;
    private SeriesChartType typeC = SeriesChartType.Radar;
    private int opacity = 180;
    private int userBorderWidth = 1;
    private double minV;
    private bool ScaleChanged = false;
    private double yMin = 0;
    private double yMax = 1;

    public frmRadarChart()
    {
      InitializeComponent();

    }

    public frmRadarChart(string clusterName)
    {
      InitializeComponent();
      this.Text = clusterName;
      foreach (SeriesChartType type in Enum.GetValues(typeof(SeriesChartType)))
        comboBoxSelectChartType.Items.Add(type.ToString());
      // comboBoxSelectChartType.SelectedItem = SeriesChartType.Radar.ToString();


    }

    /// <summary>
    /// Los nombres deben los mismo en cada llamada
    /// </summary>
    /// <param name="name"></param>
    /// <param name="values"></param>
    /// <param name="names"></param>
    /// <param name="color">Color (RGB)</param>
    /// <param name="opacity">Opacidad (1-255)</param>
    public void addSerie(string name, double[] values, string[] names, int[] color, int opacity)
    {
      chart1.Series.Add(name);
      chart1.Series[name].Points.DataBindXY(names, values);
      chart1.Series[name].ChartType = typeC;
      chart1.Series[name].BorderColor = Color.FromArgb(0, 0, 0);
      //chart1.Series[name].BorderWidth = 2;
      chart1.Series[name].MarkerBorderColor = Color.FromArgb(64, 64, 64);
      chart1.Series[name].MarkerSize = 10;
      chart1.Series[name].Color = Color.FromArgb(opacity, color[0], color[1], color[2]);
      chart1.Series[name].BorderWidth = userBorderWidth;



    }

    /// <summary>
    /// Agrega las series
    /// </summary>
    /// <param name="dataLabelsP">Lista de strings</param>
    /// <param name="dataValuesP">lista de double[]</param>
    /// <param name="xLabelsP">Lista de strings</param>
    /// <param name="coloresP">Lista de colores RGB</param>
    public void addSeries(ArrayList dataLabelsP, ArrayList dataValuesP, string[] xLabelsP, ArrayList coloresP)
    {
      dataLabels = dataLabelsP;
      dataValues = dataValuesP;
      xLabels = xLabelsP;
      colores = coloresP;
      ArrayList tepColors = new ArrayList();
      for (int i = 0; i < dataLabels.Count; i++)
      {
        if (colores.Count == dataLabels.Count)
        {
          int[] color = (int[])colores[i];
          addSerie((string)dataLabels[i], (double[])dataValues[i], xLabels, color, opacity);
        }
        else
        {
          int[] color = colorAleatorio();
          addSerie((string)dataLabels[i], (double[])dataValues[i], xLabels, color, opacity);
          tepColors.Add(color);
        }
      }
      //Si se generaron aleatoriamente, guardarlos
      if (tepColors.Count > 0)
        colores = tepColors;

    }

    private void calculateCentroid()
    {
      if (dataCentroid == null)
      {
        dataCentroid = new double[((double[])dataValues[0]).Length];

        for (int i = 0; i < dataCentroid.Length; i++)
        {
          dataCentroid[i] = 0;
        }

        foreach (double[] data in dataValues)
        {
          for (int i = 0; i < dataCentroid.Length; i++)
          {
            dataCentroid[i] += data[i];
          }
        }
      }
    }

    private int[] colorAleatorio()
    {
      int[] result = new int[3];
      Random generador = new Random(DateTime.Now.Millisecond);
      result[0] = generador.Next(1, 255);
      result[1] = generador.Next(1, 255);
      result[2] = generador.Next(1, 255);
      return result;
    }

    private void buttonClose_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void changeOpacity(int opacity)
    {
      for (int i = 0; i < dataLabels.Count; i++)
      {
        string name = (string)dataLabels[i];
        int[] color = (int[])colores[i];
        chart1.Series[name].Color = Color.FromArgb(opacity, color[0], color[1], color[2]);
      }
    }

    private void buttonChangeOpacity_Click(object sender, EventArgs e)
    {
      try
      {
        opacity = int.Parse(textBox1.Text);
        changeOpacity(opacity);
      }
      catch (Exception exc)
      {
        Console.WriteLine(exc.Message);
        textBox1.Text = "180";
      }
      try
      {
        yMin = int.Parse(txtYMin.Text);
      }
      catch (Exception exc)
      {
        Console.WriteLine(exc.Message);
        txtYMin.Text = "0";
      }

      try
      {
        yMax = int.Parse(txtBoxYMax.Text);
      }
      catch (Exception exc)
      {
        Console.WriteLine(exc.Message);
        txtBoxYMax.Text = "1";
      }
      chart1.ChartAreas[0].AxisY.Minimum = yMin;
      chart1.ChartAreas[0].AxisY.Maximum = yMax;
    }

    private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (char)Keys.Return)
      {
        try
        {
          int opacity = int.Parse(textBox1.Text);
          changeOpacity(opacity);
        }
        catch (Exception exc)
        {
          Console.WriteLine(exc.Message);
          textBox1.Text = "180";
        }
      }
    }

    private void ComboBoxSelectChartType_SelectedIndexChanged(object sender, EventArgs e)
    {
      Array typesC = Enum.GetValues(typeof(SeriesChartType));
      foreach (SeriesChartType tc in typesC)
      {
        if (comboBoxSelectChartType.SelectedItem.ToString() == tc.ToString())
        {
          typeC = tc;
        }
      }
      chart1.Series.Clear();
      addSeries(dataLabels, dataValues, xLabels, colores);
    }

    private void NumericUpDownBorderWidth_ValueChanged(object sender, EventArgs e)
    {
      userBorderWidth = (int)numericUpDownBorderWidth.Value;
      chart1.Series.Clear();
      addSeries(dataLabels, dataValues, xLabels, colores);
    }

    private void ButtonSaveImage_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        chart1.SaveImage(saveFileDialog1.FileName, ChartImageFormat.Png);
      }
    }

    private void CheckBoxCentroid_CheckedChanged(object sender, EventArgs e)
    {

    }

  }
}
