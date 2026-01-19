using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using ComponentesGraficosWPF;


namespace ComponentesGraficosWPF
{
  public partial class UCtrPanelComponentesWPF : UserControl
  {

    private bool ctrlActive = false;

    // This delegate enables asynchronous calls for removing 
    // the controls from de flowlayout.
    delegate void RemoveControlsCallback();
   
      

    public UCtrPanelComponentesWPF()
    {
      InitializeComponent();
    
    }


    public void drawComponents(int numeroDeCuadradosH, int numeroDeCuadradosV, string[] compNames, ArrayList compData, double[][] SOM_opac)
    {      
      
      if (flowLayoutPanel.Controls.Count < 1)
      {
        for (int i = 0; i < compNames.Length; i++)
        {
          AddComponentWPFMap(compNames[i], numeroDeCuadradosH, numeroDeCuadradosV, (double[][])compData[i], SOM_opac);
        }
      }
    }

    public void drawComponents(int numeroDeCuadradosH, int numeroDeCuadradosV, string[] compNames, double[,][] compData, double[][] SOM_opac)
    {
      if (flowLayoutPanel.Controls.Count < 1)
      {
        for (int i = 0; i < compNames.Length; i++)
        {
          AddComponentWPFMap(compNames[i], numeroDeCuadradosH, numeroDeCuadradosV, Valores(compData, i), SOM_opac);
        }
      }
    }

    private double[][] Valores(double[,][] datosEntrada, int comp)
    {      
      int columnas, renglones;
      
      columnas = datosEntrada.GetLength(1);
      renglones = datosEntrada.GetLength(0);     
      
      double[][] result=new double[renglones][];

      for (int i = 0; i < renglones; i++)
      {
        result[i] = new double[columnas];
        for (int j = 0; j < columnas; j++)
        {
          result[i][j] = datosEntrada[i, j][comp];          
        }
      }
      
      return result;
    }


    /// <summary>
    /// 
    /// </summary>
    /// <param name="drawC"></param>
    public void drawLabels(bool drawC, ComponentesGraficosWPF.Labels.MapedLabels mapLabels)
    {      
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).drawLabels(drawC);
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).Labels = mapLabels;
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

  /// <summary>
  /// 
  /// </summary>
  /// <param name="nombreComponente"></param>
  /// <param name="ancho"></param>
  /// <param name="alto"></param>
  /// <param name="valores"></param>
    private void AddComponentWPFMap(string nombreComponente, int ancho, int alto, double[][] valores, double[][] SOM_opac)
    {
      UCtrlMapaComponenteH compMap = new UCtrlMapaComponenteH();
      compMap.NombreComponente = nombreComponente;
      compMap.Size = new System.Drawing.Size((int)(552 * 0.866 - 59), 552);      
      flowLayoutPanel.Controls.Add(compMap);
      compMap.Refresh();
      compMap.dibujaMalla(ancho, alto, valores, SOM_opac);
    }

    //private void AddComponentWPFMap(string nombreComponente, int ancho, int alto, double[,] valores)
    //{
    //  UCtrlMapaComponenteH compMap = new UCtrlMapaComponenteH();
    //  compMap.NombreComponente = nombreComponente;
    //  compMap.Size = new System.Drawing.Size((int)(552 * 0.866 - 59), 552);
    //  flowLayoutPanel.Controls.Add(compMap);
    //  compMap.Refresh();
    //  compMap.dibujaMalla(ancho, alto, valores);
    //}


    // /// <summary>
    ///// Gets the component color M.
    ///// </summary>
    ///// <returns></returns>
    //private double[][] getComponentValuesM(int noComponente)
    //{
    //  double[][] result = new double[net.neurons.Length][];     

    //  for (int i = 0; i < net.neurons.Length; i++)
    //  {
    //    result[i] = new double[net.neurons[i].Length];        
    //    for (int j = 0; j < net.neurons.Length; j++)
    //    {
    //      result[i][j] = net.neurons[i][j].w[noComponente];          
    //    }
    //  }
    //  return result;
    //}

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
      clearCrossThreadComponents();
      //drawComponents(net);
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
          saveMap(fileName, i);
        }
      }
    }


    private void saveMap(string fileName, int i)
    {
      string[] temp = fileName.Split('.');
      if (temp.Length == 2)
      {
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).ExportToPng(temp[0] + "" + i + "." + temp[1]);
      }
      else
        ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).ExportToPng(temp[0] + "" + i + ".png");
    }

    public void saveAllWithShowing()
    {
      if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        string fileName = saveFileDialog1.FileName;
        

        for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
        {
          saveMap(fileName, i);
        }
      }
    }

    private void contextMenuStrip_Opening(object sender, CancelEventArgs e)
    {

    }

   }
}
