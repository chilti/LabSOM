using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.NET;
//using ComponentesGraficosWPF;
using Utilidades;
using System.Threading;
using System.Threading.Tasks;

namespace LabSOM2D.Controls
{
  public partial class UCtrPanelComponentesWPF : UserControl
  {
    public string Name = "";
    private bool ctrlActive = false;
    public Control originalParent;

    // This delegate enables asynchronous calls for removing 
    // the controls from de flowlayout.
    delegate void RemoveControlsCallback();
    private double[][] SOM_opacity;

    SOM.NET.Net net = null;

    private bool maximaComponet = false;

    private int lastFrom = 1;
    private int lastTo = 2;

    private bool denormalize = false;

    private ComponentesGraficosWPF.Labels.MapedLabels mapedLabels = null;

    private double[][] minMeanMaxOriginalData = null;
    private double[][] minMeanMaxNetWeights = null;
    private double[][] minMeanMaxNetWeightsDenormalized = null;


    public UCtrPanelComponentesWPF()
    {
      InitializeComponent();

      originalParent = this.Parent;
    }

    public Control OriginalParent
    {
      get { return originalParent; }
    }
    /// <summary>
    /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="net_">The net_.</param>
    public UCtrPanelComponentesWPF(SOM.NET.Net net_, double[][] SOM_opac)
    {
      InitializeComponent();
      SOM_opacity = SOM_opac;
      net = net_;

      drawComponents(net_, SOM_opac);
    }

    private void calculateMinAvgMax()
    {
      MinMeanMaxNetWeigths();
      SOM.NET.SharedData sh = SOM.NET.SharedData.Instance;
      if (sh.SelectedData != null)
        minMeanMaxOriginalData = sh.SelectedData.MinMeanMaxOriginalData();
    }
    public void MinMeanMaxNetWeigths()
    {
      if (minMeanMaxNetWeights == null && net != null)
      {
        minMeanMaxNetWeights = new double[net.ne][];

        for (int j = 0; j < net.ne; j++)
        {
          minMeanMaxNetWeights[j] = new double[3];
          minMeanMaxNetWeights[j][0] = double.MaxValue; // Se guardará el mínimo
          minMeanMaxNetWeights[j][1] = 0; // Se guardará el promedio
          minMeanMaxNetWeights[j][2] = double.MinValue;// Se guardará el máximo
        }

        for (int i = 0; i < net.neurons.Length; i++)
        {
          for (int j = 0; j < net.neurons[i].Length; j++)
          {
            for (int c = 0; c < net.neurons[i][j].w.Length; c++)
            {
              // Se guardará el mínimo
              if (net.neurons[i][j].w[c] < minMeanMaxNetWeights[c][0])
                minMeanMaxNetWeights[c][0] = net.neurons[i][j].w[c];
              // Se guardará el promedio
              minMeanMaxNetWeights[c][1] += net.neurons[i][j].w[c];
              // Se guardará el máximo
              if (net.neurons[i][j].w[c] > minMeanMaxNetWeights[c][2])
                minMeanMaxNetWeights[c][2] = net.neurons[i][j].w[c];
            }
          }
        }

        for (int c = 0; c < net.ne; c++)
        {//Dividir por el total para calcular el promedio
          minMeanMaxNetWeights[c][1] = minMeanMaxNetWeights[c][1] / (net.width * net.height);
        }
      }
    }

    /// <summary>
    /// Draws the components.
    /// </summary>
    /// <param name="Snet">The snet.</param>
    public void drawComponents(Net Snet, double[][] SOM_opac)
    {

      net = Snet;
      SOM_opacity = SOM_opac;
      flowLayoutPanel.Controls.Clear();
      calculateMinAvgMax();
      for (int i = 0; i < net.ne; i++)
      {
        AddComponentWPFMap(i, net.ComponentNames[i], net.height, net.width, getComponentValuesM(i), SOM_opac);
      }
    }

    /// <summary>
    /// Draws the components.
    /// </summary>
    /// <param name="Snet">The snet.</param>
    public void drawComponents(Net Snet, int from, int to, double[][] SOM_opac)
    {
      net = Snet;
      SOM_opacity = SOM_opac;
      calculateMinAvgMax();
      if (lastFrom != from || lastTo != to)
      {
        flowLayoutPanel.Controls.Clear();
        for (int i = from; (i <= to && i < net.ne); i++)
        {
          AddComponentWPFMap(i, net.ComponentNames[i], net.height, net.width, getComponentValuesM(i), SOM_opac);
        }
        lastFrom = from;
        lastTo = to;
      }
    }

    private void SetChromaticBarToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (setChromaticBarToolStripMenuItem.Checked)
      {
        string[] input = toolStripTextBoxSetChromaticBar.Text.Split(',');
        if (input.Length == 3)
        {
          try
          {
            min = double.Parse(input[0]);
            avg = double.Parse(input[1]);
            max = double.Parse(input[2]);
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
              ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).dibujaMalla_Centrada(min, avg, max);
            }
          }
          catch (Exception exp) { MessageBox.Show("Enter Min, Avg, and Max separeted by comma"); }
        }
      }
      else
      {
        updateDrawing();
      }
    }

    /// <summary>
    /// mínimo global en los pesos de la red
    /// </summary>
    double min;
    /// <summary>
    /// Promedio global en los pesos de la red
    /// </summary>
    double avg;
    /// <summary>
    /// Maximo global en los pesos de la red
    /// </summary>
    double max;
    /// <summary>
    /// Minimo, máximo globales en la red
    /// </summary>
    private void findMinMaxComp()
    {
      min = double.MaxValue;
      max = double.MinValue;
      Parallel.For(0, net.ne, k =>
      {
        for (int i = 0; i < net.neurons.Length; i++)
        {
          for (int j = 0; j < net.neurons[i].Length; j++)
          {
            double temp = net.neurons[i][j].w[k];
            if (temp > max)
              max = temp;
            if (temp < min)
              min = temp;
          }
        }
      });
    }

    private void weightsRangeAndAverageToolStripMenuItem_Click(object sender, EventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).weigthsAndAVGReferencia(weightsRangeAndAverageToolStripMenuItem.Checked);
      }
      if (weightsRangeAndAverageToolStripMenuItem.Checked)
        dataRangeToolStripMenuItem.Checked = false;
    }


    private void dataRangeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).dataReferenceLabels(dataRangeToolStripMenuItem.Checked);
      }
      if (dataRangeToolStripMenuItem.Checked)
        weightsRangeAndAverageToolStripMenuItem.Checked = false;
    }


    private void SameChromaticBarToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (sameChromaticBarToolStripMenuItem.Checked)
      {
        findMinMaxComp();
        for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
        {
          ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).dibujaMalla_Centrada(min, max);
        }
      }
      else
      {
        updateDrawing();
      }
    }


    /// <summary>
    /// Draws the components.
    /// </summary>
    /// <param name="Snet">The snet.</param>
    public void drawMaximaComponents(Net Snet, double[][] SOM_opac)
    {
      net = Snet;
      maximaComponet = true;
      SOM_opacity = SOM_opac;
      if (flowLayoutPanel.Controls.Count < 1)
      {
        for (int i = 0; i < net.ne; i++)
        {
          AddComponentWPFMap(i, net.ComponentNames[i], net.height, net.width, getMaximaComponentValuesM(i), SOM_opac);
        }
      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="drawC"></param>
    public void drawLabels(bool drawC, ComponentesGraficosWPF.Labels.MapedLabels mapLabels)
    {
      mapedLabels = mapLabels;
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).drawLabels(drawC);
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).Labels = mapLabels;
      }
    }

    public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).showClusterContours(neighborsNotInMyClustering);
      }
    }

    public void hideClusterContours()
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).hideClusterContours();
      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="drawC"></param>
    public void updateLabelProperties()
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).updateLabelProperties();
      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="drawC"></param>
    public void drawYearsLabels(bool drawC)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).drawYearsLabels(drawC);
      }
    }

    private System.Drawing.Size createSizeOfCompMap()
    {
      System.Drawing.Size size;
      if (net.height > net.width)
      {
        float ratio = (float)net.height / (float)net.width;
        //size = new System.Drawing.Size(400, Convert.ToInt32(410 * ratio));
        size = new System.Drawing.Size(Convert.ToInt32(400 * ratio), 410);
      }
      else
      {
        float ratio = (float)net.width / (float)net.height;
        //size = new System.Drawing.Size(Convert.ToInt32(400 * ratio), 410);
        size = new System.Drawing.Size(400, Convert.ToInt32(410 * ratio));
      }
      return size;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="nombreComponente"></param>
    /// <param name="ancho"></param>
    /// <param name="alto"></param>
    /// <param name="valores"></param>
    public void AddComponentWPFMap(int NoComponente, string nombreComponente, int height, int width, double[][] valores, double[][] SOM_opac)
    {
      UCtrlMapaComponenteH compMap;
      if (denormalize)
        compMap = new UCtrlMapaComponenteH(NoComponente, minMeanMaxOriginalData, minMeanMaxNetWeightsDenormalized, showChormaticBarToolStripMenuItem.Checked);
      else
        compMap = new UCtrlMapaComponenteH(NoComponente, minMeanMaxOriginalData, minMeanMaxNetWeights, showChormaticBarToolStripMenuItem.Checked);

      compMap.NombreComponente = nombreComponente;
      compMap.Size = createSizeOfCompMap();
      compMap.Labels = mapedLabels;
      flowLayoutPanel.Controls.Add(compMap);
      compMap.Refresh();
      if (grayToolStripMenuItem.Checked)
      {
        compMap.dibujaMalla_Gray(height, width, int.Parse(minGrayToolStripTextBox.Text), int.Parse(maxGrayToolStripTextBox.Text), valores);
      }
      else if (yellowToRedToolStripMenuItem.Checked)
      {
        compMap.dibujaMallaAmarilloRojo(height, width, valores);//Esta al reves el alto y el ancho
      }
      else
        compMap.dibujaMalla(height, width, valores, SOM_opac);//Esta al reves el alto y el ancho
    }

    public void AddComponentWPFMap(FlowLayoutPanel flp, int NoComponente, string nombreComponente, int height, int width, double[][] valores, double[][] SOM_opac)
    {
      UCtrlMapaComponenteH compMap = new UCtrlMapaComponenteH(NoComponente, minMeanMaxOriginalData, minMeanMaxNetWeights, showChormaticBarToolStripMenuItem.Checked);
      compMap.NombreComponente = nombreComponente;
      compMap.Size = createSizeOfCompMap();
      compMap.Labels = mapedLabels;
      flp.Controls.Add(compMap);
      compMap.Refresh();
      compMap.dibujaMalla(height, width, valores, SOM_opac);
    }

    /// <summary>
    /// Gets the component color M.
    /// </summary>
    /// <returns></returns>
    private double[][] getComponentValuesM(int noComponente)
    {
      double[][] result = new double[net.neurons.Length][];

      for (int i = 0; i < net.neurons.Length; i++)
      {
        result[i] = new double[net.neurons[i].Length];
        for (int j = 0; j < net.neurons[i].Length; j++)
        {
          result[i][j] = net.neurons[i][j].w[noComponente];
        }
      }
      SOM.NET.SharedData sh = SOM.NET.SharedData.Instance;
      if (denormalize && sh != null)
      {
        result = getScaled(result, noComponente);
        calculateMinMeanMaxWeightsDenormalized(result, noComponente);
      }

      return result;
    }

    private void calculateMinMeanMaxWeightsDenormalized(double[][] paramW, int noComp)
    {
      if (minMeanMaxNetWeightsDenormalized == null)
      {
        minMeanMaxNetWeightsDenormalized = new double[net.ne][];
      }
      minMeanMaxNetWeightsDenormalized[noComp] = new double[3];
      minMeanMaxNetWeightsDenormalized[noComp][0] = double.MaxValue;
      minMeanMaxNetWeightsDenormalized[noComp][1] = 0;
      minMeanMaxNetWeightsDenormalized[noComp][2] = double.MinValue;
      for (int i = 0; i < net.neurons.Length; i++)
      {
        for (int j = 0; j < net.neurons[i].Length; j++)
        {
          if (paramW[i][j] < minMeanMaxNetWeightsDenormalized[noComp][0])
            minMeanMaxNetWeightsDenormalized[noComp][0] = paramW[i][j];
          if (paramW[i][j] > minMeanMaxNetWeightsDenormalized[noComp][2])
            minMeanMaxNetWeightsDenormalized[noComp][2] = paramW[i][j];
          minMeanMaxNetWeightsDenormalized[noComp][1] += paramW[i][j];
        }
      }
      minMeanMaxNetWeightsDenormalized[noComp][1] = minMeanMaxNetWeightsDenormalized[noComp][1] / (net.width * net.height);


    }

    private double[][] getScaled(double[][] result, int noComponente)
    {
      if (this.Name == SOM.util.DivByMaxScaler.Instance.name && SOM.util.DivByMaxScaler.Instance.maxComp != null)
      {
        result = SOM.util.DivByMaxScaler.Instance.Inverse_scale(result, noComponente);
      }
      else if (this.Name == SOM.util.DivByDifMinMax.Instance.name && SOM.util.DivByDifMinMax.Instance.maxComp != null)
      {
        result = SOM.util.DivByDifMinMax.Instance.Inverse_scale(result, noComponente);
      }
      else if (this.Name == SOM.util.MinMaxScaler.Instance.name && SOM.util.MinMaxScaler.Instance.maxComp != null)
      {
        result = SOM.util.MinMaxScaler.Instance.Inverse_scale(result, noComponente);
      }
      else if (this.Name == SOM.util.StandardizeScaler.Instance.name && SOM.util.StandardizeScaler.Instance.media != null)
      {
        result = SOM.util.StandardizeScaler.Instance.Inverse_scale(result, noComponente);
      }
      else
      {
        MessageBox.Show(this, "There is no inverse scaling method for this notmalization", "No inverse scaling method", MessageBoxButtons.OK, MessageBoxIcon.Information);
      }


      return result;
    }


    /// <summary>
    /// Gets the component color M.
    /// </summary>
    /// <returns></returns>
    private double[][] getComponentValuesM(Net sNet, int noComponente)
    {
      double[][] result = new double[sNet.neurons.Length][];

      for (int i = 0; i < sNet.neurons.Length; i++)
      {
        result[i] = new double[sNet.neurons[i].Length];
        for (int j = 0; j < sNet.neurons[i].Length; j++)
        {
          result[i][j] = sNet.neurons[i][j].w[noComponente];
        }
      }
      return result;
    }

    /// <summary>
    /// Gets the maximun component in the voronoi set
    /// </summary>
    /// <returns></returns>
    private double[][] getMaximaComponentValuesM(int noComponente)
    {
      double[][] result = new double[net.neurons.Length][];

      for (int i = 0; i < net.neurons.Length; i++)
      {
        result[i] = new double[net.neurons[i].Length];
        for (int j = 0; j < net.neurons[i].Length; j++)
        {
          double maxTemp = double.MinValue;
          double compG = maxTemp;
          for (int g = 0; g < net.neurons[i][j].voronoiVectors.Count; g++)
          {
            compG = ((double[])net.neurons[i][j].voronoiVectors[g])[noComponente];
            if (compG > maxTemp)
              maxTemp = compG;
          }
          result[i][j] = compG;
        }
      }
      return result;
    }

    /// <summary>
    /// Limpia el control
    /// </summary>
    public void clearComponents()
    {
      if (flowLayoutPanel.InvokeRequired)
      {
        RemoveControlsCallback d = new RemoveControlsCallback(clearCrossThreadComponents);
        this.Invoke(d);
      }
      else
      {
        for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
        {
          UserControl comp = (UserControl)flowLayoutPanel.Controls[i];
          comp.Dispose();
        }
        flowLayoutPanel.Controls.Clear();
      }
    }

    /// <summary>
    /// Clears the cross thread components.
    /// </summary>
    public void clearCrossThreadComponents()
    {
      this.clearComponents();
    }

    private void updateToolStripMenuItem_Click(object sender, EventArgs e)
    {
      updateDrawing();
    }


    public void updateDrawing()
    {
      clearCrossThreadComponents();
      if (maximaComponet)
        drawMaximaComponents(net, SOM_opacity);
      else
        drawComponents(net, SOM_opacity);
    }

    private void flowLayoutPanel_Scroll(object sender, ScrollEventArgs e)
    {
      ////PAra que se repinten los mapas
      //flowLayoutPanel.Refresh();
    }

    public void modificaTamaño(int incremento)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        flowLayoutPanel.Controls[i].Size = new System.Drawing.Size(flowLayoutPanel.Controls[i].Size.Width + incremento, flowLayoutPanel.Controls[i].Size.Height + incremento);
      }
    }

    private void flowLayoutPanel_MouseEnter(object sender, EventArgs e)
    {
      this.Focus();
    }

    private void flowLayoutPanel_MouseClick(object sender, MouseEventArgs e)
    {
      if (ctrlActive)
      {
        int dl = e.Delta;
      }
    }

    private void flowLayoutPanel_MouseWheel(object sender, MouseEventArgs e)
    {

      //if (ctrlActive)
      //{
      //  int dl = e.Delta;
      //  int numberOfTextLinesToMove = e.Delta * SystemInformation.MouseWheelScrollLines / 120;
      //}
      //flowLayoutPanel.Refresh();
    }

    private void flowLayoutPanel_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
    {
      ctrlActive = e.Control;
    }

    private void UCtrPanelComponentesWPF_KeyDown(object sender, KeyEventArgs e)
    {
      ctrlActive = e.Control;
    }

    private void UCtrPanelComponentesWPF_KeyUp(object sender, KeyEventArgs e)
    {

    }

    private void saveAllToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        string fileName = saveFileDialog1.FileName;
        for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
        {
          try
          {
            saveMap(fileName, i);
          }
          catch (Exception exc)
          {
            string error = exc.Message;
          }
        }
      }
    }

    private string removeRareText(string val)
    {
      val = val.Replace("\n", "");
      val = val.Replace("\t", "");
      val = val.Replace("\r", "");
      return val;
    }

    private void saveMap(FlowLayoutPanel flp, string fileName, int i)
    {

      string compName = "ComponentName";
      string[] temp = fileName.Split('.');
      if (fileName.Contains(compName))
      {
        temp[0].TrimEnd(compName.ToCharArray());

        UCtrlMapaComponenteH tempComp = ((UCtrlMapaComponenteH)flp.Controls[0]);
        if (temp.Length == 2)
          tempComp.ExportToPng(temp[0] + removeRareText(net.ComponentNames[i]) + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + "." + temp[1]);
        else
          tempComp.ExportToPng(temp[0] + removeRareText(net.ComponentNames[i]) + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + ".png");
      }
      else
      {
        UCtrlMapaComponenteH tempComp = ((UCtrlMapaComponenteH)flp.Controls[0]);
        if (temp.Length == 2)
        {
          tempComp.ExportToPng(temp[0] + "" + i + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + "." + temp[1]);
        }
        else
          tempComp.ExportToPng(temp[0] + "" + i + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + ".png");
      }
    }

    private void saveMap(string fileName, int i)
    {
      string compName = "ComponentName";
      string[] temp = fileName.Split('.');

      UCtrlMapaComponenteH tempComp = ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]);

      if (fileName.Contains(compName))
      {
        temp[0] = temp[0].Replace(compName, "");

        if (temp.Length == 2)
          tempComp.ExportToPng(temp[0] + removeRareText(net.ComponentNames[i]) + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + "." + temp[1]);
        else
          tempComp.ExportToPng(temp[0] + removeRareText(net.ComponentNames[i]) + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + ".png");
      }
      else
      {

        if (temp.Length == 2)
        {
          tempComp.ExportToPng(temp[0] + "" + i + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + "." + temp[1]);
        }
        else
          tempComp.ExportToPng(temp[0] + "" + i + " " + tempComp.valorMinimo + "_" + tempComp.valorMaximo + ".png");
      }
    }


    public void saveAllWithShowing(Net sNet)
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        string fileName = saveFileDialog1.FileName;
        flowLayoutPanel.Controls.Clear();

        for (int i = 0; i < sNet.ne; i++)
        {
          //Add map to panel
          AddComponentWPFMap(i, sNet.ComponentNames[i], sNet.width, sNet.height, getComponentValuesM(sNet, i), SOM_opacity);
          this.Refresh();
          System.Threading.Thread.Sleep(1);
          saveMap(flowLayoutPanel, fileName, i);
          flowLayoutPanel.Controls.Clear();
        }

      }
    }

    private void grayToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (grayToolStripMenuItem.Checked)
        yellowToRedToolStripMenuItem.Checked = false;
      updateDrawing();

    }

    private void minGrayToolStripTextBox_Validating(object sender, CancelEventArgs e)
    {
      int valueEntered;
      if (!int.TryParse(minGrayToolStripTextBox.Text, out valueEntered))
      {
        MessageBox.Show("Please enter an integer");
        minGrayToolStripTextBox.Text = "64";
      }
    }

    private void minGrayToolStripTextBox_Validated(object sender, EventArgs e)
    {
      int valueEntered = int.Parse(minGrayToolStripTextBox.Text);
      if (valueEntered < 0 || valueEntered > 254)
      {
        MessageBox.Show("Please enter a valid min gray value");
        minGrayToolStripTextBox.Text = "64";
      }
      else
        updateDrawing();
    }

    private void maxGrayToolStripTextBox_Validating(object sender, CancelEventArgs e)
    {
      int valueEntered;
      if (!int.TryParse(maxGrayToolStripTextBox.Text, out valueEntered))
      {
        MessageBox.Show("Please enter an integer");
        minGrayToolStripTextBox.Text = "192";
      }
    }

    private void maxGrayToolStripTextBox_Validated(object sender, EventArgs e)
    {
      int valueEntered = int.Parse(maxGrayToolStripTextBox.Text);
      if (valueEntered < 0 || valueEntered > 254)
      {
        MessageBox.Show("Please enter a valid min gray value");
        minGrayToolStripTextBox.Text = "192";
      }
      else
        updateDrawing();
    }

    private void yellowToRedToolStripMenuItem_Click(object sender, EventArgs e)
    {
      if (yellowToRedToolStripMenuItem.Checked)
        grayToolStripMenuItem.Checked = false;
      updateDrawing();
    }

    private void openInANewWindowToolStripMenuItem_Click(object sender, EventArgs e)
    {
      frmWithPanel frmWP = new frmWithPanel();
      frmWP.addControlToPanel(this);
      frmWP.Show();
    }

    private void denormalizeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      denormalize = denormalizeToolStripMenuItem.Checked;
      updateDrawing();
    }

    private void ShowChormaticBarToolStripMenuItem_Click(object sender, EventArgs e)
    {
      updateDrawing();
    }

    private void multiplyBy100ToolStripMenuItem_Click(object sender, EventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).MultiplyBy100 = multiplyBy100ToolStripMenuItem.Checked;
      }
    }

    private void strokeToolStripMenuItem_Click(object sender, EventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).stroke(strokeToolStripMenuItem.Checked);
      }
    }

    private void drawLabelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).drawLabels(drawLabelsToolStripMenuItem.Checked);
      }
    }

    private void newLabelsForLabelsToolStripMenuItem_Click(object sender, EventArgs e)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).labelsNewLine(newLabelsForLabelsToolStripMenuItem.Checked);
      }
    }

    private void invertColorsToolStripMenuItem_Click(object sender, EventArgs e)
    {

      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).invertColorsM(invertColorsToolStripMenuItem.Checked);
      }
    }
  }
}
