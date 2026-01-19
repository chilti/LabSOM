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

namespace Clustering.InterfaceAglomera
{
  public partial class frmRadarChart : Form
  {
    private Chart[] charts;

    private ArrayList dataLabels;
    private ArrayList dataValues;
    private double[] dataCentroid = null;
    private int[] xLabels;
    private ArrayList colores;
    private SeriesChartType typeC = SeriesChartType.Line;
    private int opacity = 180;
    private int userBorderWidth = 2;
    private double minV;
    private bool ScaleChanged = false;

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
      charts = new Chart[9];
      charts[0] = chart1;
      charts[1] = chart2;
      charts[2] = chart3;
      charts[3] = chart4;
      charts[4] = chart5;
      charts[5] = chart6;
      charts[6] = chart7;
      charts[7] = chart8;
      charts[8] = chart9;
    }



    /// <summary>
    /// Los nombres deben los mismo en cada llamada
    /// </summary>
    /// <param name="name"></param>
    /// <param name="values"></param>
    /// <param name="names"></param>
    /// <param name="color">Color (RGB)</param>
    /// <param name="opacity">Opacidad (1-255)</param>
    public void addSerie(Chart chartx, string name, double[] values, int[] names, Color color, int opacity)
    {
      chartx.Series.Add(name);
      chartx.Series[name].Points.DataBindXY(names, values);
      chartx.Series[name].ChartType = typeC;
      chartx.Series[name].BorderColor = Color.FromArgb(0, 0, 0);
      //chart1.Series[name].BorderWidth = 2;
      chartx.Series[name].MarkerBorderColor = Color.FromArgb(64, 64, 64);
      chartx.Series[name].MarkerSize = 10;
      chartx.Series[name].Color = color;
      chartx.Series[name].BorderWidth = userBorderWidth;

    }


    /// <summary>
    /// Agrega las series
    /// </summary>
    /// <param name="dataLabelsP">Lista de strings</param>
    /// <param name="dataValuesP">lista de double[]</param>
    /// <param name="xLabelsP">Lista de strings</param>
    /// <param name="coloresP">Lista de colores RGB</param>
    public void addSeries(ArrayList dataLabelsP, ArrayList dataValuesP, int[] xLabelsP, ArrayList coloresP)
    {
      dataLabels = dataLabelsP;
      dataValues = dataValuesP;
      xLabels = xLabelsP;
      colores = coloresP;
      ArrayList tepColors = new ArrayList();

      for (int i = 0; i < dataLabels.Count; i++)
      {
        addSerie(charts[i], (string)dataLabels[i], (double[])dataValues[i], xLabels, Color.Black, opacity);
      }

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
