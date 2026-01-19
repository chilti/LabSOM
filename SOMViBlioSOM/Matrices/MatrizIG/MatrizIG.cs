using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Data;
using SOMViBlioSOM.Matrices;

namespace SOMViBlioSOM.Matrices
{
  /// <summary>
  /// Summary description for Matriz.
  /// </summary>
  public class MatrizIG : System.Windows.Forms.Form
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.Container components = null;
    private System.Windows.Forms.Button btnAceptar;
    private System.Windows.Forms.Button btnCancelar;
    private System.Windows.Forms.DataGrid dataGrid1;
    private System.Windows.Forms.Panel panel1;

    #region variables

    /// <summary>
    /// Datos asociados a la tabla gráfica.
    /// </summary>
    private DataTable tabla;
    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    public event ChangedEventHandler Changed;
    /// <summary>
    /// Indica el estado actual en que se encuentra el mismo.
    /// </summary>
    private int estado;
    private string[] encabezados;

    #endregion


    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public MatrizIG()
    {
      InitializeComponent();
      this.tabla = new DataTable();
      this.dataGrid1.DataSource = this.tabla.DefaultView;
      this.encabezados = new string[0];
      this.estado = -1;
    }

    #endregion

    #region propiedades

    /// <value>Estado acceso público de obtención para <c>this.estado</c>.</value>
    /// <summary>
    /// <see cref="estado"/>.
    /// </summary>
    public int Estado
    {
      get
      {
        return this.estado;
      }
      set
      {
        this.estado = value;
      }
    }

    /// <value>Tabla acceso público de obtención para <c>this.tabla</c>.</value>
    /// <summary>
    /// <see cref="tabla"/>.
    /// </summary>
    public DataTable Tabla
    {
      get
      {
        return this.tabla;
      }
    }

    #endregion

    #region métodos (eventos)

    private void btnAceptar_Click(object sender, System.EventArgs e)
    {
      this.estado = 1;
      this.Close();
      this.OnChanged(System.EventArgs.Empty);
    }

    private void btnCancelar_Click(object sender, System.EventArgs e)
    {
      this.Close();
    }

    private void dataGrid1_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
    {
      CurrencyManager cm;
      int a, b, i, t, tmp;

      i = t = tmp = 0;

      a = dataGrid1.GetCellBounds(0, 0).Height + 1;
      b = dataGrid1.GetCellBounds(0, 0).Top + 2;
      cm = (CurrencyManager)this.BindingContext[this.dataGrid1.DataSource, this.dataGrid1.DataMember];

      while (b < (dataGrid1.Height - a) && i < cm.Count && i < this.encabezados.Length)
      {
        if (t < (tmp = this.encabezados[i].Length + 50))
          t = tmp;
        e.Graphics.DrawString(this.encabezados[i], dataGrid1.Font, new SolidBrush(Color.Black), 12, b);
        //	e.Graphics.MeasureString() ;

        b += a;
        i++;
      }

      this.dataGrid1.RowHeaderWidth = t;
    }

    protected virtual void OnChanged(System.EventArgs e)
    {
      this.Changed(this, e);
    }

    #endregion

    #region métodos (privados)

    /// <summary>
    /// Elimina los renglones que contiene la tabla asociada a la tabla gráfica.
    /// </summary>
    private void EliminaRenglones()
    {
      int longitud;

      longitud = this.tabla.Rows.Count;

      for (int i = 0; i < longitud; i++)
        this.tabla.Rows.RemoveAt(0);
    }

    /// <summary>
    /// Elimina las columnas que contiene la tabla asociada a la tabla gráfica.
    /// </summary>
    private void EliminaColumnas()
    {
      int longitud;

      longitud = this.tabla.Columns.Count;

      for (int i = 0; i < longitud; i++)
        this.tabla.Columns.RemoveAt(0);

    }

    #endregion

    #region métodos (públicos)

    /// <summary>
    /// Almacena en el archivo indicado la configuración del estado actual del componente.
    /// </summary>
    /// <param name="_nombreArchivo_">Ruta absoluta donde se guardan los datos.</param>
    public void GuardaEstado(string _nombreArchivo_)
    {
      DataSet tmp;

      tmp = new DataSet();

      tmp.Tables.Add(this.tabla);
      tmp.WriteXml(_nombreArchivo_);
    }

    /// <summary>
    /// Establece los parámetros iniciales para la tabla gráfica.
    /// </summary>
    /// <param name="_renglones_">Encabezados para los renglones.</param>
    public void InicializaTabla(string[] _renglones_, string[] _columnas_, Matriz _matriz_)
    {
      int c, r;

      c = _columnas_.Length;
      r = _renglones_.Length;
      this.EliminaColumnas();
      this.EliminaRenglones();
      this.encabezados = _renglones_;

      for (int i = 0; i < c; i++)
        this.tabla.Columns.Add(new DataColumn(_columnas_[i], typeof(double)));
      for (int i = 0; i < r; i++)
      {
        this.tabla.Rows.Add(this.tabla.NewRow());
        for (int j = 0; j < c; j++)
          this.tabla.Rows[i][j] = _matriz_[i, j];
      }
      this.dataGrid1.ColumnHeadersVisible = true;
      this.dataGrid1.RowHeadersVisible = true;
      this.dataGrid1.ReadOnly = true;
    }

    /// <summary>
    /// Establece los parámetros iniciales para la tabla gráfica.
    /// </summary>
    /// <param name="_renglones_">Encabezados para los renglones.</param>
    /// <param name="_columnas_">Encabezados para las columnas.</param>
    /// <param name="_tipo_">Tipo de dato para los elementos de la tabla.</param>
    /// <param name="_valor_">Indica el valor por default que tendrá cada celda.</param>
    public void InicializaTabla(string[] _renglones_, string[] _columnas_, Type _tipo_, double _valor_)
    {
      int c, r;

      c = _columnas_.Length;
      r = _renglones_.Length;
      this.EliminaColumnas();
      this.EliminaRenglones();
      this.encabezados = new string[0];

      for (int i = 0; i < c; i++)
      {
        this.tabla.Columns.Add(new DataColumn(_columnas_[i], typeof(double)));
        this.tabla.Columns[i].DefaultValue = _valor_;
      }
      for (int i = 0; i < r; i++)
        this.tabla.Rows.Add(this.tabla.NewRow());
      this.dataGrid1.ColumnHeadersVisible = true;
      this.dataGrid1.RowHeadersVisible = true;
      this.dataGrid1.ReadOnly = false;
    }

    /// <summary>
    /// Establece los parámetros iniciales para la tabla gráfica.
    /// </summary>
    /// <param name="_renglones_">Número de elementos a lo largo para la tabla.</param>
    /// <param name="_columnas_">Número de elementos a lo ancho para la tabla.</param>
    /// <param name="_tipo_">Tipo de dato para los elementos de la tabla.</param>
    /// <param name="_valor_">Indica el valor por default que tendrá cada celda.</param>
    public void InicializaTabla(int _renglones_, int _columnas_, Type _tipo_, double _valor_)
    {
      this.EliminaColumnas();
      this.EliminaRenglones();
      this.encabezados = new string[0];

      for (int i = 0; i < _columnas_; i++)
      {
        this.tabla.Columns.Add(new DataColumn("", _tipo_));
        this.tabla.Columns[i].DefaultValue = _valor_;
      }
      for (int i = 0; i < _renglones_; i++)
        this.tabla.Rows.Add(this.tabla.NewRow());
      this.dataGrid1.ColumnHeadersVisible = false;
      this.dataGrid1.RowHeadersVisible = false;
      this.dataGrid1.ReadOnly = false;
    }

    /// <summary>
    /// Recupera la tabla de datos asociados en forma de matriz numérica.
    /// </summary>
    /// <returns>Matriz de números flotantes resultante, null en caso de error.</returns>
    public Matriz Matriz()
    {
      int columnas, renglones;
      Matriz aux;

      columnas = this.tabla.Columns.Count;
      renglones = this.tabla.Rows.Count;
      aux = new Matriz(renglones, columnas);

      for (int i = 0; i < renglones; i++)
        for (int j = 0; j < columnas; j++)
          try
          {
            aux[i, j] = (double)this.tabla.Rows[i][j];
          }
          catch (InvalidCastException)
          {
            return null;
          }

      return aux;
    }

    /// <summary>
    /// Lee del archivo indicado la configuración de un determinado estado del componente.
    /// </summary>
    /// <param name="_nombreArchivo_">Ruta absoluta a partir del cual se obtienen los datos.</param>
    public void RecuperaEstado(string _nombreArchivo_)
    {
      DataSet tmp;

      tmp = new DataSet();

      tmp.ReadXml(_nombreArchivo_);
      this.tabla = tmp.Tables[0];
    }

    #endregion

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
      this.panel1 = new System.Windows.Forms.Panel();
      this.btnCancelar = new System.Windows.Forms.Button();
      this.btnAceptar = new System.Windows.Forms.Button();
      this.dataGrid1 = new System.Windows.Forms.DataGrid();
      this.panel1.SuspendLayout();
      ((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).BeginInit();
      this.SuspendLayout();
      // 
      // panel1
      // 
      this.panel1.Controls.Add(this.btnCancelar);
      this.panel1.Controls.Add(this.btnAceptar);
      this.panel1.Controls.Add(this.dataGrid1);
      this.panel1.Location = new System.Drawing.Point(8, 8);
      this.panel1.Name = "panel1";
      this.panel1.Size = new System.Drawing.Size(568, 504);
      this.panel1.TabIndex = 0;
      // 
      // btnCancelar
      // 
      this.btnCancelar.Location = new System.Drawing.Point(488, 472);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.TabIndex = 2;
      this.btnCancelar.Text = "Cancelar";
      this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
      // 
      // btnAceptar
      // 
      this.btnAceptar.Location = new System.Drawing.Point(400, 472);
      this.btnAceptar.Name = "btnAceptar";
      this.btnAceptar.TabIndex = 1;
      this.btnAceptar.Text = "Aceptar";
      this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
      // 
      // dataGrid1
      // 
      this.dataGrid1.AllowSorting = false;
      this.dataGrid1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
      this.dataGrid1.DataMember = "";
      this.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
      this.dataGrid1.Location = new System.Drawing.Point(0, 0);
      this.dataGrid1.Name = "dataGrid1";
      this.dataGrid1.ReadOnly = true;
      this.dataGrid1.Size = new System.Drawing.Size(568, 464);
      this.dataGrid1.TabIndex = 0;
      this.dataGrid1.Paint += new System.Windows.Forms.PaintEventHandler(this.dataGrid1_Paint);
      // 
      // MatrizIG
      // 
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.ClientSize = new System.Drawing.Size(584, 518);
      this.Controls.Add(this.panel1);
      this.Name = "MatrizIG";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Edición de MatrizIG";
      this.panel1.ResumeLayout(false);
      ((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).EndInit();
      this.ResumeLayout(false);
    }
    #endregion
  }
}

