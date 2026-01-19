using System;
using System.Data;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Windows.Forms;
using System.Xml;
using SOMViBlioSOM.Matrices;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Summary description for Mahalanobis.
  /// </summary>
  public class MahalanobisIG : System.Windows.Forms.Form
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.Container components = null;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.Label label1;
    public System.Windows.Forms.ComboBox cbxTipoMatriz;
    private System.Windows.Forms.Button btnAceptar;
    private System.Windows.Forms.Button btnCancelar;

    #region variables

    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    /// <summary>
    /// Datos de entrada numéricos entre los que se quiere aplicar la métrica Mahalanobis.
    /// </summary>
    private double[][] datos;
    public event ChangedEventHandler Changed;
    /// <summary>
    /// Indica el estado actual en que se encuentra el mismo.
    /// </summary>
    private int estado;
    /// <summary>
    /// Matriz de apoyo para el cálculo de la métrica Mahalanobis.
    /// </summary>
    private Matriz matriz;
    /// <summary>
    /// Interfaz gráfica para la edición de matrices.
    /// </summary>
    private MatrizIG matrizIG;
    /// <summary>
    /// Indica el proceso ejecutándose actualmente.
    /// </summary>
    private string proceso;
    private string[] renglones;
    private string[] columnas;


    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_datos_">Conjunto de datos entre los que se quiere calcular la métrica Mahalanobis.</param>
    public MahalanobisIG(int otroOpcion, double[][] _datos_, string[] _renglones_, string[] _columnas_)
    {
      InitializeComponent();
      this.cbxTipoMatriz.SelectedIndex = 0;
      this.columnas = _columnas_;
      this.datos = _datos_;
      this.estado = -1;
      this.matriz = null;
      if (otroOpcion == 3)
      {
        this.cbxTipoMatriz.Items.AddRange(new object[] {
              "Desde archivo"});
      }
      this.matrizIG = new MatrizIG();
      this.matrizIG.Changed += new MatrizIG.ChangedEventHandler(this.matrizIG_Changed);
      this.proceso = null;
      this.renglones = _renglones_;
    }

    #endregion

    #region propiedades

    /// <value>Datos acceso público de obtención para <c>this.datos</c>.</value>
    /// <summary>
    /// <see cref="datos"/>.
    /// </summary>
    public double[][] Datos
    {
      get
      {
        return this.datos;
      }
      set
      {
        this.datos = value;
      }
    }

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

    /// <value>Matriz acceso público de obtención para <c>this.matriz</c>.</value>
    /// <summary>
    /// <see cref="matriz"/>.
    /// </summary>
    public Matriz Matriz
    {
      get
      {
        return this.matriz;
      }
    }

    /// <value>Proceso acceso público de obtención para <c>this.proceso</c>.</value>
    /// <summary>
    /// <see cref="proceso"/>.
    /// </summary>
    public string Proceso
    {
      get
      {
        return this.proceso;
      }
    }

    #endregion

    #region métodos (eventos)

    private void btnAceptar_Click(object sender, System.EventArgs e)
    {
      Covarianza c;

      switch ((string)this.cbxTipoMatriz.SelectedItem)
      {
        case "Covarianza":
          c = Covarianza.Instancia;
          this.matriz = c.Calcula(this.datos, this.CentroideDatos());
          this.matrizIG.InicializaTabla(this.renglones, this.columnas, matriz);
          this.matrizIG.ShowDialog();
          this.estado = 1;
          this.Close();
          break;
        case "Editar":
          this.matrizIG.InicializaTabla(this.datos[0].Length, this.datos[0].Length, typeof(System.Double), -0.0);
          this.matrizIG.ShowDialog();
          break;
        case "Desde archivo":
          if (this.LeeMatriz())
          {
            this.estado = 1;
            this.Close();
          }
          break;
      }
    }

    private void btnCancelar_Click(object sender, System.EventArgs e)
    {
      this.Close();
    }

    private void cbxTipoMatriz_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      this.btnAceptar.Enabled = this.cbxTipoMatriz.SelectedIndex >= 0 ? true : false;
    }

    private void MahalanobisIG_Closed(object sender, System.EventArgs e)
    {
      this.OnChanged(System.EventArgs.Empty);
    }

    private void matrizIG_Changed(object sender, EventArgs e)
    {
      this.matriz = this.matrizIG.Matriz();
      this.estado = 1;
      this.Close();
    }

    protected virtual void OnChanged(System.EventArgs e)
    {
      this.Changed(this, e);
    }

    #endregion

    #region métodos (privados)

    /// <summary>
    /// Divide una cadena compuesta de números flotantes separados por un determinado caracter.
    /// </summary>
    /// <param name="_cadena_">Cadena que se va a dividir.</param>
    /// <param name="_separador_">Delimitador entre los elementos en la cadena.</param>
    /// <returns>Arreglo de números flotantes.</returns>
    private double[] CadenaAFlotantesLargos(string _cadena_, char _separador_)
    {
      double[] aux;
      int longitud;
      string[] tmp;

      tmp = _cadena_.Split(new char[] { _separador_ });
      longitud = tmp.Length;
      aux = new double[longitud];

      for (int i = 0; i < longitud; i++)
        try
        {
          aux[i] = Double.Parse(tmp[i]);
        }
        catch (FormatException)
        {
          return null;
        }

      return aux;
    }

    /// <summary>
    /// Construye una cadena compuesta de números flotantes separados por un determinado caracter.
    /// </summary>
    /// <param name="_arreglo_">Números flotantes que se van a concatenar.</param>
    /// <param name="_separador_">Delimitador entre los elementos en la cadena.</param>
    /// <returns>Cadena de números flotantes.</returns>
    private string FlotantesLargosACadena(double[] _arreglo_, char _separador_)
    {
      int longitud;
      string aux;

      aux = "";
      longitud = _arreglo_.Length;

      for (int i = 0; i < longitud - 1; i++)
        aux += _arreglo_[i].ToString() + _separador_;
      aux += _arreglo_[longitud - 1].ToString();

      return aux;
    }

    /// <summary>
    /// Recupera desde un archivo una matriz numérica.
    /// </summary>
    private bool LeeMatriz()
    {
      ArrayList aux;
      bool bandera;
      double[] tmp;
      int D, N;
      string[] valores;
      TextReader textReader;

      aux = new ArrayList();
      bandera = false;
      D = this.datos[0].Length;
      N = this.datos.Length;
      this.openFileDialog1.Title = "Archivo TXT";
      this.openFileDialog1.Filter = "Documento de texto (*.txt) | *.txt";
      valores = null;

      if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
      {
        textReader = new StreamReader(this.openFileDialog1.FileName);
        do
        {
          try
          {
            valores = textReader.ReadLine().Split(',');
            if (valores.Length == D)
            {
              tmp = new double[D];
              try
              {
                for (int i = 0; i < valores.Length; i++)
                  tmp[i] = Double.Parse(valores[i]);
              }
              catch (FormatException)
              {
                MessageBox.Show("Elemento no válido (renglón " + (aux.Count + 1) + ").", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textReader.Close();
                return false;
              }
              aux.Add(tmp);
            }
            else
            {
              MessageBox.Show("Se esperaba una matriz de " + N + "x" + D + ".", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
              textReader.Close();
              return false;
            }
          }
          catch (Exception)
          {
            bandera = true;
          }
        } while (!bandera);
        textReader.Close();
        this.matriz = new Matriz((double[][])aux.ToArray(typeof(double[])));
      }

      return true;
    }

    /// <summary>
    /// Calcula el centroide del conjunto de datos de entrada.
    /// </summary>
    /// <returns>Arreglo numérico con el resultado.</returns>
    private double[] CentroideDatos()
    {
      double[] aux;
      int D, N;

      D = this.datos[0].Length;
      N = this.datos.Length;
      aux = new double[D];

      for (int i = 0; i < N; i++)
        for (int j = 0; j < D; j++)
          aux[j] += this.datos[i][j];
      for (int i = 0; i < D; i++)
        aux[i] /= N;

      return aux;
    }

    #endregion

    #region métodos (públicos)

    /// <summary>
    /// Almacena en el archivo indicado la configuración del estado actual del componente.
    /// </summary>
    /// <param name="_nombreArchivo_">Ruta absoluta donde se guardan los datos.</param>
    public void GuardaEstado(string _nombreArchivo_)
    {
      int longitud;
      XmlTextWriter archivo;

      new System.IO.FileInfo(_nombreArchivo_).Delete();
      archivo = new XmlTextWriter(_nombreArchivo_, null);
      archivo.Formatting = Formatting.Indented;
      longitud = this.datos.Length;

      archivo.WriteStartDocument();
      archivo.WriteStartElement("DistanciaMultidimensional");
      archivo.WriteStartElement("Mahalanobis");
      archivo.WriteStartElement("Datos");
      for (int i = 0; i < longitud; i++)
        archivo.WriteElementString("Dato", this.FlotantesLargosACadena(this.datos[i], ','));
      archivo.WriteEndElement();
      archivo.WriteStartElement("Matriz");
      for (int i = 0; i < this.matriz.Renglones; i++)
      {
        archivo.WriteStartElement("Renglon");
        for (int j = 0; j < this.matriz.Columnas; j++)
          archivo.WriteElementString("Celda", this.matriz[i, j].ToString());
        archivo.WriteEndElement();
      }
      archivo.WriteEndElement();
      archivo.WriteEndElement();
      archivo.WriteEndElement();
      archivo.WriteEndDocument();
      archivo.Flush();
      archivo.Close();
    }

    /// <summary>
    /// Lee del archivo indicado la configuración de un determinado estado del componente.
    /// </summary>
    /// <param name="_nombreArchivo1_">Ruta absoluta a partir del cual se obtienen los datos.</param>
    /// <param name="_nombreArchivo2_">Ruta absoluta a partir del cual se obtienen las tablas.</param>
    public void RecuperaEstado(string _nombreArchivo1_, string _nombreArchivo2_)
    {
      ArrayList tmp1, tmp2;
      Stack pila;
      string etiqueta, valor;
      XmlTextReader archivo;

      pila = new Stack();
      tmp1 = new ArrayList();
      tmp2 = new ArrayList();
      valor = "";

      try
      {
        archivo = new XmlTextReader(_nombreArchivo1_);
        archivo.XmlResolver = null;
        while (archivo.Read())
        {
          switch (archivo.NodeType)
          {
            case XmlNodeType.Element:
              pila.Push(archivo.Name);
              break;
            case XmlNodeType.EndElement:
              if (pila.Count == 0)
                return;
              etiqueta = (string)pila.Pop();
              if (etiqueta.Equals("Datos"))
              {
                this.datos = (double[][])tmp1.ToArray(typeof(double[]));
                tmp1.Clear();
              }
              else if (etiqueta.Equals("Dato"))
                tmp1.Add(this.CadenaAFlotantesLargos(valor, ','));
              else if (etiqueta.Equals("Matriz"))
              {
                this.matriz = new Matriz((double[][])tmp2.ToArray(typeof(double[])));
                tmp2.Clear();
              }
              else if (etiqueta.Equals("Renglon"))
              {
                tmp2.Add(tmp1.Clone());
                tmp1.Clear();
              }
              else if (etiqueta.Equals("Celda"))
                tmp1.Add(valor);
              break;
            case XmlNodeType.Text:
              valor = archivo.Value;
              break;
          }
        }
        archivo.Close();
      }
      catch (XmlException e)
      {
        System.Windows.Forms.MessageBox.Show("Error parseando archivo XML.\nMensaje: " + e.Message, "", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
      }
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
      this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
      this.label1 = new System.Windows.Forms.Label();
      this.cbxTipoMatriz = new System.Windows.Forms.ComboBox();
      this.btnAceptar = new System.Windows.Forms.Button();
      this.btnCancelar = new System.Windows.Forms.Button();
      this.SuspendLayout();
      // 
      // label1
      // 
      this.label1.Location = new System.Drawing.Point(16, 24);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(48, 16);
      this.label1.TabIndex = 0;
      this.label1.Text = "Matriz:";
      // 
      // cbxTipoMatriz
      // 
      this.cbxTipoMatriz.Items.AddRange(new object[] {
            "Covarianza",
            "Editar",
            "Desde archivo"});
      this.cbxTipoMatriz.Location = new System.Drawing.Point(16, 40);
      this.cbxTipoMatriz.Name = "cbxTipoMatriz";
      this.cbxTipoMatriz.Size = new System.Drawing.Size(216, 21);
      this.cbxTipoMatriz.TabIndex = 1;
      this.cbxTipoMatriz.SelectedIndexChanged += new System.EventHandler(this.cbxTipoMatriz_SelectedIndexChanged);
      // 
      // btnAceptar
      // 
      this.btnAceptar.Location = new System.Drawing.Point(80, 80);
      this.btnAceptar.Name = "btnAceptar";
      this.btnAceptar.TabIndex = 2;
      this.btnAceptar.Text = "Aceptar";
      this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
      // 
      // btnCancelar
      // 
      this.btnCancelar.Location = new System.Drawing.Point(160, 80);
      this.btnCancelar.Name = "btnCancelar";
      this.btnCancelar.TabIndex = 3;
      this.btnCancelar.Text = "Cancelar";
      this.btnCancelar.Click += new System.EventHandler(this.btnCancelar_Click);
      // 
      // MahalanobisIG
      // 
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.ClientSize = new System.Drawing.Size(248, 118);
      this.Controls.Add(this.btnCancelar);
      this.Controls.Add(this.btnAceptar);
      this.Controls.Add(this.cbxTipoMatriz);
      this.Controls.Add(this.label1);
      this.Name = "MahalanobisIG";
      this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
      this.Text = "Métrica Mahalanobis";
      this.Closed += new System.EventHandler(this.MahalanobisIG_Closed);
      this.ResumeLayout(false);
    }
    #endregion
  }
}

