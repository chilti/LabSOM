using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using SOM.NET;

namespace LabSOM2D.Forms
{
  /// <summary>
  /// Form to generate label sets od temporal data
  /// </summary>
  public partial class frmYearLabelGenerator : Form
  {
    private string[] labels;
    private double[][] data;
    private static frmYearLabelGenerator instanceForm = null;
    private SharedData sharedData = null;
    private ComponentesGraficosWPF.Labels.MapedLabels mapedLabels;
    /// <summary>
    /// Constructor
    /// </summary>
    public frmYearLabelGenerator()
    {
      InitializeComponent();
    }
    /// <summary>
    /// Construcor
    /// </summary>
    /// <param name="sd">Datos sobre la red compartidos a lo largo de labsom</param>
    /// <param name="mapedLabels_">Instancia que almacena las etiquetas mapeadas hasta el momento</param>
    public frmYearLabelGenerator(SharedData sd, ComponentesGraficosWPF.Labels.MapedLabels mapedLabels_)
    {
      InitializeComponent();
      labels = sd.Data.SelectedDataSet.X_names;
      data = sd.Data.SelectedDataSet.Data;
      sharedData = sd;
      mapedLabels = mapedLabels_;
      if (!(comboBoxYearsSelector.Items.Count > 0))
        findYearsAndUnits();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sd">Datos sobre la red compartidos a lo largo de labsom</param>
    /// <param name="mapedLabels_">Instancia que almacena las etiquetas mapeadas hasta el momento</param>
    /// <returns></returns>
    public static frmYearLabelGenerator Instance(SharedData sd, ComponentesGraficosWPF.Labels.MapedLabels mapedLabels_)
    {
      if (instanceForm == null)
      {
        instanceForm = new frmYearLabelGenerator(sd, mapedLabels_);
      }

      return instanceForm;
    }



    /// <summary>
    /// It is assumed that years label are separated with "_"
    /// </summary>
    private void findYearsAndUnits()
    {
      ArrayList tempYears = new ArrayList();
      foreach (string label in labels)
      {
        string[] tempLabel = label.Split('_');
        //Add Years to the box selector
        if (tempLabel.Length > 0 && !comboBoxYearsSelector.Items.Contains(tempLabel[0]) && tempLabel[0] != null)
        {
          comboBoxYearsSelector.Items.Add(tempLabel[0]);
        }
        //Add units to the box selector
        if (tempLabel.Length > 1 && !comboBoxUnitSelector.Items.Contains(tempLabel[1]) && tempLabel[1] != null)
        {
          comboBoxUnitSelector.Items.Add(tempLabel[1]);
        }
      }
      if (comboBoxYearsSelector.Items.Count >= 1)
        comboBoxYearsSelector.SelectedIndex = 0;
      if (comboBoxUnitSelector.Items.Count >= 1)
        comboBoxUnitSelector.SelectedIndex = 0;
    }

    private void buttonAddYearSet_Click(object sender, EventArgs e)
    {
      string selectedYear = (string)comboBoxYearsSelector.SelectedItem;
      mapSelectedItem(selectedYear);
    }

    private void buttonAddUnitSet_Click(object sender, EventArgs e)
    {
      string selectedUnit = (string)comboBoxUnitSelector.SelectedItem;
      mapSelectedItem(selectedUnit);
    }

    /// <summary>
    /// Returns the just mapped data labels
    /// </summary>
    /// <returns>The mappend labels in the SOM</returns>
    private List<string>[][] getLabelSets()
    {
      List<string>[][] etiquetas = new List<string>[sharedData.net.neurons.Length][];
      for (int i = 0; i < sharedData.net.neurons.Length; i++)
      {
        etiquetas[i] = new List<string>[sharedData.net.neurons[i].Length];
        for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
        {
          etiquetas[i][j] = sharedData.net.neurons[i][j].newMapedLabels;
        }
      }

      return etiquetas;
    }

    /// <summary>
    /// Map in the neural network the rows that contains the given item
    /// </summary>
    /// <param name="selectedItem">Selected item to map</param>
    private void mapSelectedItem(string selectedItem)
    {
      if (selectedItem != null)
      {
        if (!mapedLabels.Contains(selectedItem))
        {
          ArrayList tempLabels = new ArrayList();
          ArrayList tempData = new ArrayList();
          //Find all datarows of the selected item
          for (int i = 0; i < labels.Length; i++)
          {
            if (labels[i].Contains(selectedItem))
            {
              tempLabels.Add(labels[i]);
              //Console.WriteLine(labels[i]);
              tempData.Add(data[i]);
            }
          }
          //Copy to arrays
          string[] labelToMap = new string[tempLabels.Count];

          tempLabels.CopyTo(labelToMap);
          double[][] dataToMap = new double[tempData.Count][];
          for (int i = 0; i < dataToMap.Length; i++)
            dataToMap[i] = (double[])tempData[i];

          sharedData.net.mapLabels(dataToMap, labelToMap);
          Color[] colors = degradedColors(labelToMap.Length);
          mapedLabels.Add(new ComponentesGraficosWPF.Labels.LabelSet(getLabelSets(), selectedItem, colors, labelToMap));
          MessageBox.Show("Label set added", "Label set added", MessageBoxButtons.OK, MessageBoxIcon.Information);
          //ComponentesGraficosWPF.Labels.FrmFontSelection frmFontS = new ComponentesGraficosWPF.Labels.FrmFontSelection(ComponentesGraficosWPF.Labels.MapedLabels.Instancia[ComponentesGraficosWPF.Labels.MapedLabels.Instancia.Count - 1]);
          //frmFontS.ShowDialog(this);
        }
      }
    }

    private Color[] degradedColors(int numCols)
    {
      Color[] result = new Color[numCols];
      for (int i = 0; i < numCols; i++)
      {
        result[i] = Color.FromName(comboBoxColors.SelectedItem.ToString());
      }


      /*
         if (radioButtonGray.Checked)
            result = getGrayColors(numCols);
         if(radioButtonBlue.Checked)
            result = getBlueColors(numCols);
         if (radioButtonRedYellow.Checked)
            result = getRedYellowColors(numCols);
            */
      return result;
    }



    private Color[] getGrayColors(int numColors)
    {

      Color[] result = new Color[numColors];
      int increment = 155 / (numColors - 1);
      int color = 0;
      for (int i = numColors - 1; i >= 0; i--)
      {
        result[i] = Color.FromArgb(color, color, color);
        color += increment;
        //Console.WriteLine(color);
      }
      return result;
    }

    private Color[] getBlueColors(int numColors)
    {
      Color[] result = new Color[numColors];
      int increment = 155 / (numColors - 1);
      int color = 0;
      for (int i = numColors - 1; i >= 0; i--)
      {
        result[i] = Color.FromArgb(0, color, 254);
        color += increment;
        //Console.WriteLine(color);
      }
      return result;
    }


    private Color[] getRedYellowColors(int numColors)
    {
      Color[] result = new Color[numColors];
      int increment = 155 / (numColors - 1);
      int color = 0;
      for (int i = 0; i < numColors; i++)
      {
        result[i] = Color.FromArgb(254, 254 - color, 0);
        color += increment;
        //Console.WriteLine(color);
      }
      return result;
    }

    private void buttonAcceptar_Click(object sender, EventArgs e)
    {
      this.Close();
    }

    private void FrmYearLabelGenerator_Load(object sender, EventArgs e)
    {
      string[] colors = Enum.GetNames(typeof(System.Drawing.KnownColor));
      comboBoxColors.Items.Clear();
      comboBoxColors.Items.AddRange(colors);
      comboBoxColors.SelectedItem = "Black";
    }
  }
}
