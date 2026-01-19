using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;

namespace LabSOM2D.Forms
{
  /// <summary>
  /// Summary description for selectCoord.
  /// </summary>
  public class frmSeleccionCoordenadas : System.Windows.Forms.Form
  {
    private int[] coordToGraph = null;
    private int dimension;
    private System.Windows.Forms.ComboBox cbX1;
    private System.Windows.Forms.GroupBox grpSelectCoor;
    private System.Windows.Forms.Button btnaceptar;
    private System.Windows.Forms.Button btnCancelar;
    private System.Windows.Forms.ComboBox cbX2;
    private System.Windows.Forms.ComboBox cbX3;
    private System.Data.DataView dvData;
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.Container components = null;

    public frmSeleccionCoordenadas()
    {
      //
      // Required for Windows Form Designer support
      //
      InitializeComponent();

      //
      // TODO: Add any constructor code after InitializeComponent call
      //
    }

    public frmSeleccionCoordenadas(int[] c, int d)
    {
      //
      // Required for Windows Form Designer support
      //
      InitializeComponent();

      coordToGraph = c;
      dimension = d;
      fillCombosAndSelected();
      //
      // TODO: Add any constructor code after InitializeComponent call
      //
    }

    private void fillCombosAndSelected()
    {
      for (int i = 0; i < dimension; i++)
      {
        cbX1.Items.Add("X" + i);
        cbX2.Items.Add("X" + i);
        cbX3.Items.Add("X" + i);
      }

      cbX1.SelectedIndex = coordToGraph[0];
      cbX2.SelectedIndex = coordToGraph[1];
      cbX3.SelectedIndex = coordToGraph[2];

    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    protected override void Dispose(bool disposing)
    {
      if (disposing)
      {
        if (components != null)
        {
          components.Dispose();
        }
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code
    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.cbX1 = new System.Windows.Forms.ComboBox();
      this.cbX2 = new System.Windows.Forms.ComboBox();
      this.cbX3 = new System.Windows.Forms.ComboBox();
      this.grpSelectCoor = new System.Windows.Forms.GroupBox();
      this.btnaceptar = new System.Windows.Forms.Button();
      this.btnCancelar = new System.Windows.Forms.Button();
      this.dvData = new System.Data.DataView();
      this.grpSelectCoor.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dvData)).BeginInit();
      this.SuspendLayout();
      // 
      // cbX1
      // 
      this.cbX1.Location = new System.Drawing.Point(24, 29);
      this.cbX1.Name = "cbX1";
      this.cbX1.Size = new System.Drawing.Size(64, 21);
      this.cbX1.TabIndex = 0;
      // 
      // cbX2
      // 
      this.cbX2.Location = new System.Drawing.Point(104, 29);
      this.cbX2.Name = "cbX2";
      this.cbX2.Size = new System.Drawing.Size(64, 21);
      this.cbX2.TabIndex = 1;
      // 
      // cbX3
      // 
      this.cbX3.Location = new System.Drawing.Point(184, 29);
      this.cbX3.Name = "cbX3";
      this.cbX3.Size = new System.Drawing.Size(64, 21);
      this.cbX3.TabIndex = 2;
      // 
      // grpSelectCoor
      // 
      this.grpSelectCoor.Controls.Add(this.cbX1);
      this.grpSelectCoor.Controls.Add(this.cbX3);
      this.grpSelectCoor.Controls.Add(this.cbX2);
      this.grpSelectCoor.Location = new System.Drawing.Point(24, 15);
      this.grpSelectCoor.Name = "grpSelectCoor";
      this.grpSelectCoor.Size = new System.Drawing.Size(264, 72);
      this.grpSelectCoor.TabIndex = 3;
      this.grpSelectCoor.TabStop = false;
      this.grpSelectCoor.Text = "Coordenadas de los puntos";
      // 
      // btnaceptar
      // 
      this.btnaceptar.DialogResult = System.Windows.Forms.DialogResult.OK;
      this.btnaceptar.Location = new System.Drawing.Point(76, 103);
      this.btnaceptar.Name = "btnaceptar";
      this.btnaceptar.Size = new System.Drawing.Size(72, 24);
      this.btnaceptar.TabIndex = 4;
      this.btnaceptar.Text = "Aceptar";
      this.btnaceptar.Click += new System.EventHandler(this.btnaceptar_Click);
      // 
      // btnCancelar
      // 
      this.btnCancelar.DialogResult = System.Windows.Forms.DialogResult.Cancel;
      this.btnCancelar.Location = new System.Drawing.Point(164, 103);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.Size = new System.Drawing.Size(72, 24);
      this.btnCancelar.TabIndex = 5;
      this.btnCancelar.Text = "Cancelar";
      this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
      // 
      // frmSeleccionCoordenadas
      // 
      this.AcceptButton = this.btnaceptar;
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.CancelButton = this.btnCancelar;
      this.ClientSize = new System.Drawing.Size(312, 142);
      this.Controls.Add(this.btnCancelar);
      this.Controls.Add(this.btnaceptar);
      this.Controls.Add(this.grpSelectCoor);
      this.Name = "frmSeleccionCoordenadas";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
      this.Text = "Seleccion de Coordenadas";
      this.grpSelectCoor.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dvData)).EndInit();
      this.ResumeLayout(false);

    }
    #endregion

    private void btnaceptar_Click(object sender, System.EventArgs e)
    {
      coordToGraph[0] = Convert.ToInt16(((string)cbX1.SelectedItem).Trim('X'));
      coordToGraph[1] = Convert.ToInt16(((string)cbX2.SelectedItem).Trim('X'));
      coordToGraph[2] = Convert.ToInt16(((string)cbX3.SelectedItem).Trim('X'));
      this.Close();
    }

    private void btnCancelar_Click(object sender, System.EventArgs e)
    {
      this.Close();
    }

    public int[] CoordSelected
    {
      get { return coordToGraph; }
    }
  }
}
