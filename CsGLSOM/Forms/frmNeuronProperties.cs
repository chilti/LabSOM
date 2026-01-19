using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SOM.NET;


namespace SOM.Forms
{
  /// <summary>
  /// 
  /// </summary>
  public partial class frmNeuronProperties : Form
  {
    Neuron neuron = null;


    /// <summary>
    /// Deafault Constructor
    /// </summary>
    public frmNeuronProperties()
    {
      InitializeComponent();
    }

    public frmNeuronProperties(Neuron n)
    {
      InitializeComponent();
      neuron = n;
    }
  }
}
