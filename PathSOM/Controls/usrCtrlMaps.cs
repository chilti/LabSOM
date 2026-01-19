using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.NET;
using SOM.gsl;
using ComponentesGraficosWPF;

namespace SOM.Controls
{
    /// <summary>
    /// This component is used to draw the maps
    /// </summary>
  public partial class usrCtrlMaps : UserControl
  {
    double[][] X = null;
    SOM.NET.Net net = null;


    // This delegate enables asynchronous calls for removing 
    // the controls from de flowlayout.
    delegate void RemoveControlsCallback();


    /// <summary>
    /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
    /// </summary>
    public usrCtrlMaps()
    {
      InitializeComponent();
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="net_">The net_.</param>
    public usrCtrlMaps(double[][] data, SOM.NET.Net net_)
    {
      InitializeComponent();
      X = data;
      net = net_;
     
      drawComponents(net_);
    }

    /// <summary>
    /// Sets the elemnts and draw.
    /// </summary>
    /// <param name="data">The data.</param>
    /// <param name="net_">The net_.</param>
    public void setElemntsAndDraw(double[][] data, SOM.NET.Net net_, int numCompToDraw)
    {
      X = data;
      net = net_;
      drawComponents(net_);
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
          usrCtrlComponent comp = (usrCtrlComponent)flowLayoutPanel.Controls[i];          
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

    /// <summary>
    /// Draws the components.
    /// </summary>
    /// <param name="Snet">The snet.</param>
    private void drawComponents(Net Snet)    {

      if (flowLayoutPanel.Controls.Count < 1)
      {
        for (int i = 0; i < net.ne; i++)
        {
          AddComponentMap(i);
        }
      }
      else {
        updateNet(Snet);
      }
    }

    /// <summary>
    /// Adds the component map.
    /// </summary>
    /// <param name="component">The component.</param>
    private void AddComponentMap(int component)
    {
      SOM.Controls.usrCtrlComponent compMap = new usrCtrlComponent(component);
      compMap.ComponentName = net.ComponentNames[component];
      compMap.Size = new System.Drawing.Size(460,552);

      SOM.gsl.GSLUserControlMapa tempMap = compMap.gslUserControlMapa;
      tempMap.FactorToNeuron = 1F;
      //tempMap.Location = new System.Drawing.Point(3, 3);
      tempMap.Name = "gslUserControlMapa"+component;
      tempMap.NoComponent = component;
      
      tempMap.Surface = false;
      tempMap.TabIndex = 0;

      tempMap.X = X;
      tempMap.net = net;
      tempMap.NoComponent = component;
      tempMap.setColorMatrix(mapsType.COMPONENTE);
      tempMap.setHighMatriz(highType.COMPONENTE);

      flowLayoutPanel.Controls.Add(compMap);
    }


    /// <summary>
    /// Updates the net.
    /// </summary>
    /// <param name="netUp">The net up.</param>
    public void updateNet(Net netUp)
    {
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        usrCtrlComponent comp = (usrCtrlComponent)flowLayoutPanel.Controls[i];
        comp.gslUserControlMapa.net = netUp;
        comp.gslUserControlMapa.Refresh();
      }
    }

    /// <summary>
    /// Gets the map images.
    /// </summary>
    /// <returns></returns>
    public Bitmap[] getMapImages()
    {
      Bitmap[] result = new Bitmap[flowLayoutPanel.Controls.Count];
      for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
      {
        usrCtrlComponent comp = (usrCtrlComponent)flowLayoutPanel.Controls[i];
        result[i] = comp.getImageMap();
      }
      return result;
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
        for (int j = 0; j < net.neurons.Length; j++)
        {
          result[i][j] = net.neurons[i][j].w[noComponente];
        }
      }
      return result;
    }
  }
}
