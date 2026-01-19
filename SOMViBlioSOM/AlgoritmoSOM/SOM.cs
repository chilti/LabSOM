using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using SOMViBlioSOM.Matrices;
using SOMViBlioSOM.DistanciaMD;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento
{
  /// <summary>
  /// Summary description for SOM.
  /// </summary>
  public class SOM : System.Windows.Forms.UserControl
  {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.Container components = null;
    private System.Windows.Forms.Button btnAceptar;
    private System.Windows.Forms.Button btnEntrenar;
    private System.Windows.Forms.Button btnLimpiar;
    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.ComboBox comboBox2;
    private System.Windows.Forms.ComboBox comboBox3;
    private System.Windows.Forms.ComboBox comboBox4;
    private System.Windows.Forms.ComboBox comboBox5;
    private System.Windows.Forms.GroupBox groupBox1;
    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Label label5;
    private System.Windows.Forms.Label label6;
    private System.Windows.Forms.Label label7;
    private System.Windows.Forms.Label label8;
    private System.Windows.Forms.Label label9;
    private System.Windows.Forms.Label label10;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
    private System.Windows.Forms.Panel panel1;
    private System.Windows.Forms.RadioButton radioButton1;
    private System.Windows.Forms.RadioButton radioButton2;
    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.TextBox textBox2;
    private System.Windows.Forms.TextBox textBox3;
    private System.Windows.Forms.TextBox textBox4;
    private System.Windows.Forms.TextBox textBox5;

    #region variables

    /// <summary>
    /// Conjuntos de datos de entrada asociadas a las opciones mostradas en el combo correspondiente.
    /// </summary>
    private ArrayList valores;
    /// <summary>
    /// Conjuntos de variables de entrada asociadas a las opciones mostradas en el combo correspondiente.
    /// </summary>
    private ArrayList variables;
    /// <summary>
    /// Conjuntos de componentes de entrada asociadas a las opciones mostradas en el combo correspondiente.
    /// </summary>
    private ArrayList componentes;
    /// <summary>
    /// Vínculo entre la clase algorítmica y la visual.
    /// </summary>
    private ASOM aSOM;
    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    public event ChangedEventHandler Changed;
    /// <summary>
    /// Indica el número de conjuntos de datos que se le mostrarán a la red neuronal.
    /// </summary>
    private int contador;
    /// <summary>
    /// Indica el estado actual en que se encuentra el mismo.
    /// </summary>
    private int estado;
    /// <summary>
    /// Indica la variante de algoritmo de entrenamiento SOM elegida por el usuario.
    /// </summary>
    private int tipoSOM;
    private MahalanobisIG mahalanobisIG;
    /// <summary>
    /// Indica el proceso ejecutándose actualmente.
    /// </summary>
    private string proceso;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public SOM()
    {
      InitializeComponent();
      this.aSOM = null;
      this.componentes = new ArrayList();
      this.contador = 0;
      this.estado = -1;
      this.proceso = null;
      this.tipoSOM = 0;
      this.valores = new ArrayList();
      this.variables = new ArrayList();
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

    /// <value>TipoSOM acceso público de obtención para <c>this.tipoSOM</c>.</value>
    /// <summary>
    /// <see cref="tipoSOM"/>.
    /// </summary>
    public int TipoSOM
    {
      get
      {
        return this.tipoSOM;
      }
      set
      {
        if ((this.tipoSOM = value) == 3)
        {
          this.radioButton2.Checked = true;
          this.radioButton1.Enabled = false;
          this.textBox3.Text = "49";
          this.textBox3.Enabled = this.textBox4.Enabled = false;
          this.textBox4.Text = "48";
        }
        else
        {
          /* EZB 23/Mayo/2008
					 * Descomentar cuando se habilite la opción SOM Growing
					 * this.radioButton2.Checked = false;
					 * this.radioButton1.Enabled = true;
					 * this.textBox3.Text = this.textBox4.Text = "";
					*/
          this.textBox3.Enabled = this.textBox4.Enabled = this.radioButton2.Checked ? true : false;
        }
      }
    }

    #endregion

    #region métodos (eventos)

    private void aSOM_Changed(object sender, System.EventArgs e)
    {
      this.proceso = this.aSOM.Proceso;
      this.OnChanged(System.EventArgs.Empty);
      this.proceso = null;
    }

    private void btnAceptar_Click(object sender, System.EventArgs e)
    {
      this.textBox1.Text += (string)this.comboBox1.SelectedItem + "\r\n";
      this.contador++;
      this.btnLimpiar.Enabled = true;
      this.comboBox3.Enabled = this.contador > 1 ? true : false;
      this.ActualizaBtnEntrenarEnabled();
    }

    private void btnEntrenar_Click(object sender, System.EventArgs e)
    {

      this.Cursor = Cursors.WaitCursor;
      bool bandera;
      double[,][] vectores;
      int alto, ancho, indice, distancia, iteraciones, vecindad;
      Matriz m;

      vectores = null;

      if (this.ValidaParametros(out alto, out ancho, out distancia, out m, out vecindad, out iteraciones))
      {
        indice = this.comboBox1.Items.IndexOf(this.textBox1.Lines[0]);
        this.InicializaSOM();
        if (distancia == 3)
          this.aSOM.AsignaParametros(alto, ancho, 2, distancia, this.mahalanobisIG.Matriz, vecindad, iteraciones); // 2 -> hexagonal
        else
          this.aSOM.AsignaParametros(alto, ancho, 2, distancia, vecindad, iteraciones); // 2 -> hexagonal
        this.aSOM.Changed += new ASOM.ChangedEventHandler(this.aSOM_Changed);
        this.proceso = "Entrenando conjunto no. 1 ...";
        this.OnChanged(System.EventArgs.Empty);
        this.proceso = null;
        switch (((string)this.comboBox2.SelectedItem).ToLower()) // primera iteración
        {
          case "aleatorio":
            this.aSOM.Entrena(1, (double[][])this.valores[indice], (string[])this.variables[indice]);
            break;
          case "ceros":
            this.aSOM.Entrena(2, (double[][])this.valores[indice], (string[])this.variables[indice]);
            break;
          case "desde archivo":
            this.LeeVectores(out vectores, out bandera);
            if (bandera)
              this.aSOM.Entrena(vectores, (double[][])this.valores[indice], (string[])this.variables[indice]);
            break;
        }
        if (this.contador > 1)
        {
          switch (((string)this.comboBox3.SelectedItem).ToLower()) // de la segunda iteración en adelante
          {
            case "desde archivo":
              for (int i = 1; i < this.contador; i++)
              {
                this.LeeVectores(out vectores, out bandera);
                if (bandera)
                {
                  indice = this.comboBox1.Items.IndexOf(this.textBox1.Lines[i]);
                  this.proceso = "Entrenando conjunto no. " + i + " ...";
                  this.OnChanged(System.EventArgs.Empty);
                  this.proceso = null;
                  this.aSOM.Entrena(vectores, (double[][])this.valores[indice], (string[])this.variables[indice]);
                }
              }
              break;
            case "último entrenamiento":
              for (int i = 1; i < this.contador; i++)
              {
                indice = this.comboBox1.Items.IndexOf(this.textBox1.Lines[i]);
                this.proceso = "Entrenando conjunto no. " + i + " ...";
                this.OnChanged(System.EventArgs.Empty);
                this.proceso = null;
                this.aSOM.Entrena((double[][])this.valores[indice], (string[])this.variables[indice]);
              }
              break;
          }
        }
        this.proceso = "";
        this.OnChanged(System.EventArgs.Empty);
        this.proceso = null;
        this.estado = 1;
        this.OnChanged(System.EventArgs.Empty);
        this.Cursor = Cursors.Default;
      }
    }

    private void btnLimpiar_Click(object sender, System.EventArgs e)
    {
      this.textBox1.Text = "";
      this.contador = 0;
      this.btnLimpiar.Enabled = this.comboBox3.Enabled = false;
      this.comboBox3.SelectedIndex = -1;
      this.ActualizaBtnEntrenarEnabled();
    }

    private void comboBox1_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      this.btnAceptar.Enabled = this.comboBox1.SelectedIndex >= 0 ? true : false;
    }

    private void comboBox2_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    private void comboBox3_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    private void comboBox4_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      if (comboBox4.SelectedIndex == 8)
      {
        //Metrica combinada
        frmMetricaCombinada frmMetricaComb = new frmMetricaCombinada((object[])componentes[0]);
        if (DialogResult.OK.Equals(frmMetricaComb.ShowDialog(this)))
        {
          (SOMViBlioSOM.DistanciaMD.DistanciaCombinada.Instancia).MetricasSeleccionadas = frmMetricaComb.MetricasSeleccionadas;
          (SOMViBlioSOM.DistanciaMD.DistanciaCombinada.Instancia).DistanciasDiscretasSelecc = frmMetricaComb.MetricasDiscretasSelecc;
        }
        else
          comboBox4.SelectedItem = null;
      }
      this.ActualizaBtnEntrenarEnabled();
    }

    private void comboBox5_SelectedIndexChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    private void mahalanobisIG_Changed(object sender, EventArgs e)
    {
    }

    private void radioButton1_CheckedChanged(object sender, System.EventArgs e)
    {
      if (this.radioButton1.Checked)
        this.textBox2.Enabled = true;
      else
      {
        this.textBox2.Enabled = false;
        this.textBox2.Text = "";
      }
      this.ActualizaBtnEntrenarEnabled();
    }

    private void radioButton2_CheckedChanged(object sender, System.EventArgs e)
    {
      if (this.radioButton2.Checked)
        this.textBox3.Enabled = this.textBox4.Enabled = true;
      else
      {
        this.textBox3.Enabled = this.textBox4.Enabled = false;
        this.textBox3.Text = this.textBox4.Text = "";
      }
      this.ActualizaBtnEntrenarEnabled();
    }

    private void textBox2_TextChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    private void textBox3_TextChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    private void textBox4_TextChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    private void textBox5_TextChanged(object sender, System.EventArgs e)
    {
      this.ActualizaBtnEntrenarEnabled();
    }

    protected virtual void OnChanged(System.EventArgs e)
    {
      this.Changed(this, e);
    }

    #endregion

    #region métodos (privados)

    private void ActualizaBtnEntrenarEnabled()
    {
      if (this.radioButton1.Checked)
      {
        if (this.textBox1.Text.Length > 0 && this.textBox2.Text.Length > 0 && this.textBox5.Text.Length > 0 && this.comboBox2.SelectedIndex >= 0 && this.comboBox4.SelectedIndex >= 0 && this.comboBox5.SelectedIndex >= 0)
          if ((this.tipoSOM == 3 && Int32.Parse(this.textBox5.Text) >= 4) || this.tipoSOM != 3)
            if (this.comboBox3.Enabled)
              if (this.comboBox3.SelectedIndex >= 0)
                this.btnEntrenar.Enabled = true;
              else
                this.btnEntrenar.Enabled = false;
            else
              this.btnEntrenar.Enabled = true;
          else
          {
            MessageBox.Show("Indica al menos una iteración para cada nivel, 4 en total.", "", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            this.btnEntrenar.Enabled = false;
          }
        else
          this.btnEntrenar.Enabled = false;
      }
      else if (this.radioButton2.Checked)
      {
        if (this.textBox1.Text.Length > 0 && this.textBox3.Text.Length > 0 && this.textBox4.Text.Length > 0 && this.textBox5.Text.Length > 0 && this.comboBox2.SelectedIndex >= 0 && this.comboBox4.SelectedIndex >= 0 && this.comboBox5.SelectedIndex >= 0)
          if (this.comboBox3.Enabled)
            if (this.comboBox3.SelectedIndex >= 0)
              this.btnEntrenar.Enabled = true;
            else
              this.btnEntrenar.Enabled = false;
          else
            this.btnEntrenar.Enabled = true;
        else
          this.btnEntrenar.Enabled = false;
      }
      else
        this.btnEntrenar.Enabled = false;
    }

    private void AgregaComboBox1Item(string _elemento_)
    {
      this.comboBox1.Items.Add(_elemento_);
      this.comboBox1.Enabled = true;
    }

    /// <summary>
    /// Construye una cadena compuesta de objetos separados por un determinado caracter.
    /// </summary>
    /// <param name="_arrayList_">Elementos que se van a concatenar.</param>
    /// <param name="_separador_">Delimitador entre los elementos en la cadena.</param>
    /// <returns>Cadena de objetos.</returns>
    private string ArrayListACadena(ArrayList _arrayList_, char _separador_)
    {
      int longitud;
      string aux;

      aux = "";
      longitud = _arrayList_.Count;

      if (longitud > 0)
      {
        for (int i = 0; i < longitud - 1; i++)
          aux += _arrayList_[i].ToString() + _separador_;
        aux += _arrayList_[longitud - 1];
      }

      return aux.Length == 0 ? " " : aux;
    }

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
    /// Construye una cadena compuesta de cadenas separados por un determinado caracter.
    /// </summary>
    /// <param name="_arreglo_">Etiquetas que se van a concatenar.</param>
    /// <param name="_separador_">Delimitador entre los elementos en la cadena.</param>
    /// <returns>Cadena de cadenas.</returns>
    private string CadenasACadena(string[] _arreglo_, char _separador_)
    {
      int longitud;
      string aux;

      aux = "";
      longitud = _arreglo_.Length;

      for (int i = 0; i < longitud - 1; i++)
        aux += _arreglo_[i] + _separador_;
      aux += _arreglo_[longitud - 1];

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
    /// Instancia el tipo de algoritmo SOM indicado.
    /// </summary>
    private void InicializaSOM()
    {
      switch (this.tipoSOM)
      {
        case 1:
          this.aSOM = new ASOMBasico();
          break;
        case 2:
          this.aSOM = new ASOMBatch();
          break;
        case 3:
          this.aSOM = new ASOMGrowing();
          break;
      }
    }

    /// <summary>
    /// Recupera desde un archivo una arreglo bidimensional de vectores numéricos.
    /// </summary>
    /// <param name="_vectores_">Donde se almacenan los vectores numéricos.</param>
    /// <param name="_bandera_">Verdadero si se operó correctamente, falso en otro caso.</param>
    private void LeeVectores(out double[,][] _vectores_, out bool _bandera_)
    {
      double[] vector;
      int x, y;
      string[] valores;
      TextReader textReader;

      if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
      {
        textReader = new StreamReader(this.openFileDialog1.FileName);
        y = Int32.Parse(textReader.ReadLine());
        x = Int32.Parse(textReader.ReadLine());
        _vectores_ = new double[1, x][];
        for (int i = 0; i < x; i++)
        {
          for (int j = 0; j < y; j++)
          {
            valores = textReader.ReadLine().Split(new char[] { ',' });
            vector = new double[valores.Length];
            for (int k = 0; k < valores.Length; k++)
            {
              vector[k] = double.Parse(valores[k]);
              _vectores_[i, j] = vector;
            }
          }
        }
        textReader.Close();
        _bandera_ = true;
      }
      else
      {
        _vectores_ = null;
        _bandera_ = false;
      }
    }

    /// <summary>
    /// Verifica que todos los parámetros introducidos por el usuario sean semánticamente correctos y los recupera.
    /// </summary>
    /// <param name="_alto_">Número de neuronas a lo alto de la malla.</param>
    /// <param name="_ancho_">Número de neuronas a lo ancho de la malla.</param>
    /// <param name="_distancia_">Tipo de distancia métrica multidimensional.</param>
    /// <param name="_m_">Matriz de apoyo para el cálculo de algunas distancias.</param>
    /// <param name="_vecindad_">Tipo de función de vecindad.</param>
    /// <param name="_iteraciones_">Número de iteraciones sobre los datos.</param>
    private bool ValidaParametros(out int _alto_, out int _ancho_, out int _distancia_, out Matriz _m_, out int _vecindad_, out int _iteraciones_)
    {
      int indice;

      _alto_ = _ancho_ = _distancia_ = _vecindad_ = _iteraciones_ = -1;
      _m_ = null;

      if (this.radioButton1.Checked)
      {
        if (Regex.IsMatch(textBox2.Text, @"[0-9]") && Regex.IsMatch(textBox5.Text, @"[0-9]"))
          _alto_ = _ancho_ = (int)Math.Sqrt(Int32.Parse(this.textBox2.Text));
      }
      else if (this.radioButton2.Checked)
      {
        if (Regex.IsMatch(textBox3.Text, @"[0-9]") && Regex.IsMatch(textBox4.Text, @"[0-9]") && Regex.IsMatch(textBox5.Text, @"[0-9]"))
        {
          _ancho_ = Int32.Parse(this.textBox3.Text);
          _alto_ = Int32.Parse(this.textBox4.Text);
        }
      }
      else
      {
        MessageBox.Show("Datos ingresados de forma incorrecta.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
        return false;
      }
      _distancia_ = this.comboBox4.SelectedIndex + 1;
      if (_distancia_ == 3)
      {
        indice = this.comboBox1.Items.IndexOf(this.textBox1.Lines[0]);
        this.mahalanobisIG = new MahalanobisIG(3, (double[][])this.valores[indice], (string[])this.variables[indice], (string[])this.componentes[indice]);
        this.mahalanobisIG.Changed += new MahalanobisIG.ChangedEventHandler(this.mahalanobisIG_Changed);
        this.mahalanobisIG.ShowDialog();
        if (this.mahalanobisIG.Estado == 1)
          _m_ = this.mahalanobisIG.Matriz;
        else
        {
          MessageBox.Show("La métrica Mahalanobis requiere el ingreso de una matriz.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
          return false;
        }
      }

      _vecindad_ = this.comboBox5.SelectedIndex + 1;
      _iteraciones_ = Int32.Parse(this.textBox5.Text);

      return true;
    }

    #endregion

    #region métodos (públicos)

    /// <summary>
    /// Agrega un elemento al conjunto de opciones como dato(s) de entrada para el algoritmo.
    /// </summary>
    /// <param name="_elemento_">Etiqueta para identificar al conjunto de datos.</param>
    /// <param name="_valores_">Datos numéricos.</param>
    /// <param name="_variables_">Datos alfanuméricos asociados a los datos numéricos.</param>
    public void AgregaComboBox1Item(string _elemento_, double[][] _valores_, string[] _variables_, string[] _componentes_)
    {
      this.comboBox1.Items.Add(_elemento_);
      this.comboBox1.Enabled = true;
      this.valores.Add(_valores_);
      this.variables.Add(_variables_);
      this.componentes.Add(_componentes_);
      this.estado = 1;
    }

    /// <see cref="ASOM.CardinalidadesConjuntoVoronoi()"/>.
    public int[,] CardinalidadesVoronoi()
    {
      return this.aSOM.CardinalidadesConjuntoVoronio();
    }

    /// <see cref=="ASOM.RedSOM.Columnas"/>
    public int Columnas()
    {
      return this.aSOM.RedSOM.Columnas;
    }

    /// <see cref="ASOM.ConjuntosVoronoi(int[])"/>.
    public int[] ConjuntosVoronoi(int[] _indices_)
    {
      return this.aSOM.ConjuntosVoronoi(_indices_);
    }

    /// <see cref="ASOM.CoordenadasNeuronas(int[])"/>.
    public Hashtable CoordenadasNeuronas(int[] _indices_)
    {
      return this.aSOM.CoordenadasNeuronas(_indices_);
    }

    /// <see cref="ASOM.ErrorCuantizacion()"/>.
    public double[,] ErrorCuantizacion()
    {
      return this.aSOM.ErrorCuantizacion();
    }

    /// <see cref="ASOM.ErroresCuantizacion"/>.
    public double[] ErroresCuantizacion()
    {
      return this.aSOM.ErroresCuantizacion;
    }

    /// <see cref="ASOM.Estadisticas()"/>.
    public ArrayList Estadisticas()
    {
      return this.aSOM.Estadisticas();
    }

    /// <see cref="ASOM.RedEtiquetas"/>.
    public ArrayList[,] EtiquetasVariables()
    {
      return this.aSOM.RedEtiquetas;
    }

    /// <summary>
    /// Almacena en el archivo indicado la configuración del estado actual del componente.
    /// </summary>
    /// <param name="_nombreArchivo_">Ruta absoluta donde se guardan los datos.</param>
    public void GuardaEstado(string _nombreArchivo_)
    {
      ArrayList[,] tmp2;
      double[,][] tmp1;
      int longitud, c, r;
      XmlTextWriter archivo;

      new System.IO.FileInfo(_nombreArchivo_).Delete();
      archivo = new XmlTextWriter(_nombreArchivo_, null);
      archivo.Formatting = Formatting.Indented;

      archivo.WriteStartDocument();
      archivo.WriteStartElement("AlgoritmosEntrenamiento");
      switch (this.tipoSOM)
      {
        case 1:
          archivo.WriteStartElement("SOMBasico");
          break;
        case 2:
          archivo.WriteStartElement("SOMBatch");
          break;
        case 3:
          archivo.WriteStartElement("SOMGrowing");
          break;
      }
      for (int i = 0; i < this.comboBox1.Items.Count; i++)
        archivo.WriteElementString("DatoEntrada", (string)this.comboBox1.Items[i]);
      archivo.WriteElementString("DatosDeEntrada", this.textBox1.Text);
      archivo.WriteElementString("Contador", this.contador.ToString());
      archivo.WriteElementString("ReferenciaIniciales", (string)this.comboBox2.SelectedItem);
      if (this.comboBox3.Enabled)
        archivo.WriteElementString("ReferenciaConsecutivos", (string)this.comboBox3.SelectedItem);
      if (this.radioButton1.Checked)
        archivo.WriteElementString("Neuronas", this.textBox2.Text);
      else if (this.radioButton2.Checked)
      {
        archivo.WriteElementString("NeuronasAncho", this.textBox3.Text);
        archivo.WriteElementString("NeuronasAlto", this.textBox4.Text);
      }
      archivo.WriteElementString("MetricaDistancia", (string)this.comboBox4.SelectedItem);
      archivo.WriteElementString("FuncionVecindad", (string)this.comboBox5.SelectedItem);
      archivo.WriteElementString("Iteraciones", this.textBox5.Text);
      archivo.WriteStartElement("ConjuntoValores");
      for (int i = 0; i < this.valores.Count; i++)
      {
        archivo.WriteStartElement("Valores");
        longitud = ((double[][])this.valores[i]).Length;
        for (int j = 0; j < longitud; j++)
          archivo.WriteElementString("Valor", this.FlotantesLargosACadena(((double[][])this.valores[i])[j], ','));
        archivo.WriteEndElement();
      }
      archivo.WriteEndElement();
      archivo.WriteStartElement("ConjuntoVariables");
      for (int i = 0; i < this.variables.Count; i++)
        archivo.WriteElementString("Variables", this.CadenasACadena(((string[])this.variables[i]), ','));
      archivo.WriteEndElement();
      if (this.aSOM != null)
      {
        tmp1 = this.aSOM.RedSOM.VectoresReferencia();
        tmp2 = this.aSOM.RedEtiquetas;
        c = tmp1.GetLength(1);
        r = tmp1.GetLength(0);
        archivo.WriteElementString("Columnas", c.ToString());
        archivo.WriteElementString("Renglones", r.ToString());
        archivo.WriteStartElement("RedVectoresReferencia");
        for (int i = 0; i < r; i++)
          for (int j = 0; j < c; j++)
            archivo.WriteElementString("Vector", this.FlotantesLargosACadena(tmp1[i, j], ','));
        archivo.WriteEndElement();
        archivo.WriteStartElement("RedEtiquetas");
        for (int i = 0; i < r; i++)
          for (int j = 0; j < c; j++)
            archivo.WriteElementString("Etiquetas", this.ArrayListACadena(tmp2[i, j], ','));
        archivo.WriteEndElement();
      }
      archivo.WriteEndElement();
      archivo.WriteEndElement();
      archivo.WriteEndDocument();
      archivo.Flush();
      archivo.Close();
    }

    /// <summary>
    /// Elimina todos los elementos del conjunto de opciones como datos de entrada para el algoritmo.
    /// </summary>
    public void ReiniciaComboBox1Items()
    {
      this.comboBox1.Items.Clear();
      this.valores.Clear();
      this.variables.Clear();
      this.componentes.Clear();
    }

    /// <summary>
    /// Lee del archivo indicado la configuración de un determinado estado del componente.
    /// </summary>
    /// <param name="_nombreArchivo_">Ruta absoluta a partir del cual se obtienen los datos.</param>
    public void RecuperaEstado(string _nombreArchivo_)
    {
      ArrayList tmp;
      ArrayList[,] etiquetas;
      double[,][] vectores;
      int c, r;
      Stack pila;
      string etiqueta, llave, valor;
      XmlTextReader archivo;

      archivo = null;
      c = r = 0;
      pila = new Stack();
      llave = valor = "";
      tmp = new ArrayList();
      this.contador = 0;
      this.valores = new ArrayList();
      this.variables = new ArrayList();
      this.componentes = new ArrayList();
      etiquetas = null;
      vectores = null;

      try
      {
        archivo = new XmlTextReader(_nombreArchivo_);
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
              if (etiqueta.Equals(""))
                this.tipoSOM = 1;
              else if (etiqueta.Equals(""))
                this.tipoSOM = 2;
              else if (etiqueta.Equals(""))
                this.tipoSOM = 3;
              else if (etiqueta.Equals("DatoEntrada"))
                this.AgregaComboBox1Item(valor);
              else if (etiqueta.Equals("DatosDeEntrada"))
                this.textBox1.Text = valor;
              else if (etiqueta.Equals("Contador"))
                this.contador = Int32.Parse(valor);
              else if (etiqueta.Equals("ReferenciaIniciales"))
                this.comboBox2.SelectedItem = valor;
              else if (etiqueta.Equals("ReferenciaConsecutivos"))
              {
                this.comboBox3.SelectedItem = valor;
                this.comboBox3.Enabled = true;
              }
              else if (etiqueta.Equals("Neuronas"))
              {
                this.textBox2.Text = valor;
                this.radioButton1.Checked = true;
                this.radioButton1_CheckedChanged(this, System.EventArgs.Empty);
              }
              else if (etiqueta.Equals("NeuronasAncho"))
                this.textBox3.Text = valor;
              else if (etiqueta.Equals("NeuronasAlto"))
              {
                this.textBox4.Text = valor;
                this.radioButton2.Checked = true;
                this.radioButton2_CheckedChanged(this, System.EventArgs.Empty);
              }
              else if (etiqueta.Equals("MetricaDistancia"))
                this.comboBox4.SelectedItem = valor;
              else if (etiqueta.Equals("FuncionVecindad"))
                this.comboBox5.SelectedItem = valor;
              else if (etiqueta.Equals("Iteraciones"))
                this.textBox5.Text = valor;
              else if (etiqueta.Equals("Valor"))
                tmp.Add(this.CadenaAFlotantesLargos(valor, ','));
              else if (etiqueta.Equals("Valores"))
              {
                this.valores.Add(tmp.ToArray(typeof(double[])));
                tmp.Clear();
              }
              else if (etiqueta.Equals("Variables"))
              {
                this.variables.Add(valor.Split(new char[] { ',' }));
                tmp.Clear();
              }
              else if (etiqueta.Equals("Columnas"))
                c = Int32.Parse(valor);
              else if (etiqueta.Equals("Renglones"))
              {
                r = Int32.Parse(valor);
                vectores = new double[r, c][];
                etiquetas = new ArrayList[r, c];
              }
              else if (etiqueta.Equals("RedVectoresReferencia"))
              {
                this.InicializaSOM();
                for (int i = 0, k = 0; i < r; i++)
                  for (int j = 0; j < c; j++)
                    vectores[i, j] = (double[])tmp[k++];
                this.aSOM.RedSOM.ActualizaVectoresReferencia(vectores);
                tmp.Clear();
              }
              else if (etiqueta.Equals("Vector"))
                tmp.Add(this.CadenaAFlotantesLargos(valor, ','));
              else if (etiqueta.Equals("RedEtiquetas"))
              {
                for (int i = 0, k = 0; i < r; i++)
                  for (int j = 0; j < c; j++)
                    etiquetas[i, j] = (ArrayList)tmp[k++];
                this.aSOM.RedEtiquetas = etiquetas;
                tmp.Clear();
              }
              else if (etiqueta.Equals("Etiquetas"))
                tmp.Add(new ArrayList(valor.Split(new char[] { ',' })));
              valor = "";
              break;
            case XmlNodeType.Text:
              valor = archivo.Value;
              break;
          }
        }
        this.ActualizaBtnEntrenarEnabled();
      }
      catch (XmlException e)
      {
        System.Windows.Forms.MessageBox.Show("Error parseando archivo XML.\nMensaje: " + e.Message, "", System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
      }
      finally
      {
        archivo.Close();
      }
    }


    public int Renglones()
    {
      return this.aSOM.RedSOM.Renglones;
    }

    /// <summary>
    /// Obtiene el nombre de la última matriz de datos presentada a la red neuronal.
    /// </summary>
    /// <returns>Nombre del último conjunto de datos.</returns>
    public string UltimoCojuntoDeDatos()
    {
      return this.textBox1.Lines[this.contador - 1];
    }

    /// <see cref="ASOM.VectoresReferencia"/>.
    public double[,][] VectoresReferencia()
    {
      return this.aSOM.VectoresReferencia();
    }

    /// <see cref="ASOM.VectoresReferencia(int[])"/>.
    public double[][] VectoresReferencia(int[] _indices_)
    {
      return this.aSOM.VectoresReferencia(_indices_);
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
          components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Component Designer generated code
    /// <summary>
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
      this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
      this.panel1 = new System.Windows.Forms.Panel();
      this.btnEntrenar = new System.Windows.Forms.Button();
      this.comboBox3 = new System.Windows.Forms.ComboBox();
      this.btnAceptar = new System.Windows.Forms.Button();
      this.groupBox1 = new System.Windows.Forms.GroupBox();
      this.textBox5 = new System.Windows.Forms.TextBox();
      this.comboBox5 = new System.Windows.Forms.ComboBox();
      this.comboBox4 = new System.Windows.Forms.ComboBox();
      this.label10 = new System.Windows.Forms.Label();
      this.label9 = new System.Windows.Forms.Label();
      this.label8 = new System.Windows.Forms.Label();
      this.textBox4 = new System.Windows.Forms.TextBox();
      this.textBox3 = new System.Windows.Forms.TextBox();
      this.textBox2 = new System.Windows.Forms.TextBox();
      this.label7 = new System.Windows.Forms.Label();
      this.label6 = new System.Windows.Forms.Label();
      this.label5 = new System.Windows.Forms.Label();
      this.radioButton2 = new System.Windows.Forms.RadioButton();
      this.radioButton1 = new System.Windows.Forms.RadioButton();
      this.comboBox1 = new System.Windows.Forms.ComboBox();
      this.comboBox2 = new System.Windows.Forms.ComboBox();
      this.label4 = new System.Windows.Forms.Label();
      this.label3 = new System.Windows.Forms.Label();
      this.btnLimpiar = new System.Windows.Forms.Button();
      this.textBox1 = new System.Windows.Forms.TextBox();
      this.label2 = new System.Windows.Forms.Label();
      this.label1 = new System.Windows.Forms.Label();
      this.panel1.SuspendLayout();
      this.groupBox1.SuspendLayout();
      this.SuspendLayout();
      // 
      // openFileDialog1
      // 
      this.openFileDialog1.Filter = "Documento de texto (*.txt) | *.txt";
      this.openFileDialog1.Title = "Vectores de referencia";
      // 
      // panel1
      // 
      this.panel1.Controls.Add(this.btnEntrenar);
      this.panel1.Controls.Add(this.comboBox3);
      this.panel1.Controls.Add(this.btnAceptar);
      this.panel1.Controls.Add(this.groupBox1);
      this.panel1.Controls.Add(this.comboBox1);
      this.panel1.Controls.Add(this.comboBox2);
      this.panel1.Controls.Add(this.label4);
      this.panel1.Controls.Add(this.label3);
      this.panel1.Controls.Add(this.btnLimpiar);
      this.panel1.Controls.Add(this.textBox1);
      this.panel1.Controls.Add(this.label2);
      this.panel1.Controls.Add(this.label1);
      this.panel1.Location = new System.Drawing.Point(0, 0);
      this.panel1.Name = "panel1";
      this.panel1.Size = new System.Drawing.Size(240, 664);
      this.panel1.TabIndex = 1;
      // 
      // btnEntrenar
      // 
      this.btnEntrenar.Enabled = false;
      this.btnEntrenar.Location = new System.Drawing.Point(156, 632);
      this.btnEntrenar.Name = "btnEntrenar";
      this.btnEntrenar.Size = new System.Drawing.Size(75, 23);
      this.btnEntrenar.TabIndex = 22;
      this.btnEntrenar.Text = "Entrenar";
      this.btnEntrenar.Click += new System.EventHandler(this.btnEntrenar_Click);
      // 
      // comboBox3
      // 
      this.comboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboBox3.Enabled = false;
      this.comboBox3.Items.AddRange(new object[] {
            "Desde archivo",
            "Último entrenamiento"});
      this.comboBox3.Location = new System.Drawing.Point(8, 304);
      this.comboBox3.Name = "comboBox3";
      this.comboBox3.Size = new System.Drawing.Size(224, 21);
      this.comboBox3.TabIndex = 20;
      this.comboBox3.SelectedIndexChanged += new System.EventHandler(this.comboBox3_SelectedIndexChanged);
      // 
      // btnAceptar
      // 
      this.btnAceptar.Enabled = false;
      this.btnAceptar.Location = new System.Drawing.Point(156, 56);
      this.btnAceptar.Name = "btnAceptar";
      this.btnAceptar.Size = new System.Drawing.Size(75, 23);
      this.btnAceptar.TabIndex = 13;
      this.btnAceptar.Text = "Aceptar";
      this.btnAceptar.Click += new System.EventHandler(this.btnAceptar_Click);
      // 
      // groupBox1
      // 
      this.groupBox1.Controls.Add(this.textBox5);
      this.groupBox1.Controls.Add(this.comboBox5);
      this.groupBox1.Controls.Add(this.comboBox4);
      this.groupBox1.Controls.Add(this.label10);
      this.groupBox1.Controls.Add(this.label9);
      this.groupBox1.Controls.Add(this.label8);
      this.groupBox1.Controls.Add(this.textBox4);
      this.groupBox1.Controls.Add(this.textBox3);
      this.groupBox1.Controls.Add(this.textBox2);
      this.groupBox1.Controls.Add(this.label7);
      this.groupBox1.Controls.Add(this.label6);
      this.groupBox1.Controls.Add(this.label5);
      this.groupBox1.Controls.Add(this.radioButton2);
      this.groupBox1.Controls.Add(this.radioButton1);
      this.groupBox1.Location = new System.Drawing.Point(8, 344);
      this.groupBox1.Name = "groupBox1";
      this.groupBox1.Size = new System.Drawing.Size(224, 266);
      this.groupBox1.TabIndex = 21;
      this.groupBox1.TabStop = false;
      this.groupBox1.Text = "Parámetros";
      // 
      // textBox5
      // 
      this.textBox5.Location = new System.Drawing.Point(128, 240);
      this.textBox5.Name = "textBox5";
      this.textBox5.Size = new System.Drawing.Size(88, 20);
      this.textBox5.TabIndex = 14;
      this.textBox5.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
      // 
      // comboBox5
      // 
      this.comboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboBox5.Items.AddRange(new object[] {
            "Lineal",
            "Sigmoidal"});
      this.comboBox5.Location = new System.Drawing.Point(8, 200);
      this.comboBox5.Name = "comboBox5";
      this.comboBox5.Size = new System.Drawing.Size(208, 21);
      this.comboBox5.TabIndex = 13;
      this.comboBox5.SelectedIndexChanged += new System.EventHandler(this.comboBox5_SelectedIndexChanged);
      // 
      // comboBox4
      // 
      this.comboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboBox4.Items.AddRange(new object[] {
            "Canberra",
            "Euclideana",
            "Mahalanobis",
            "Manhattan",
            "Minkowski",
            "Pearson",
            "Separación angular",
            "Discreta",
            "Combinar"});
      this.comboBox4.Location = new System.Drawing.Point(8, 152);
      this.comboBox4.Name = "comboBox4";
      this.comboBox4.Size = new System.Drawing.Size(208, 21);
      this.comboBox4.TabIndex = 12;
      this.comboBox4.SelectedIndexChanged += new System.EventHandler(this.comboBox4_SelectedIndexChanged);
      // 
      // label10
      // 
      this.label10.Location = new System.Drawing.Point(8, 232);
      this.label10.Name = "label10";
      this.label10.Size = new System.Drawing.Size(96, 24);
      this.label10.TabIndex = 10;
      this.label10.Text = "Iteraciones (para cada dato):";
      // 
      // label9
      // 
      this.label9.AutoSize = true;
      this.label9.Location = new System.Drawing.Point(8, 184);
      this.label9.Name = "label9";
      this.label9.Size = new System.Drawing.Size(110, 13);
      this.label9.TabIndex = 9;
      this.label9.Text = "Función de vecindad:";
      // 
      // label8
      // 
      this.label8.AutoSize = true;
      this.label8.Location = new System.Drawing.Point(8, 136);
      this.label8.Name = "label8";
      this.label8.Size = new System.Drawing.Size(105, 13);
      this.label8.TabIndex = 8;
      this.label8.Text = "Métrica de distancia:";
      // 
      // textBox4
      // 
      this.textBox4.Enabled = false;
      this.textBox4.Location = new System.Drawing.Point(128, 102);
      this.textBox4.Name = "textBox4";
      this.textBox4.Size = new System.Drawing.Size(88, 20);
      this.textBox4.TabIndex = 7;
      this.textBox4.TextChanged += new System.EventHandler(this.textBox4_TextChanged);
      // 
      // textBox3
      // 
      this.textBox3.Enabled = false;
      this.textBox3.Location = new System.Drawing.Point(128, 80);
      this.textBox3.Name = "textBox3";
      this.textBox3.Size = new System.Drawing.Size(88, 20);
      this.textBox3.TabIndex = 6;
      this.textBox3.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
      // 
      // textBox2
      // 
      this.textBox2.Enabled = false;
      this.textBox2.Location = new System.Drawing.Point(128, 40);
      this.textBox2.Name = "textBox2";
      this.textBox2.Size = new System.Drawing.Size(88, 20);
      this.textBox2.TabIndex = 5;
      this.textBox2.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
      // 
      // label7
      // 
      this.label7.AutoSize = true;
      this.label7.Location = new System.Drawing.Point(8, 110);
      this.label7.Name = "label7";
      this.label7.Size = new System.Drawing.Size(96, 13);
      this.label7.TabIndex = 4;
      this.label7.Text = "Neuronas a lo alto:";
      // 
      // label6
      // 
      this.label6.AutoSize = true;
      this.label6.Location = new System.Drawing.Point(8, 88);
      this.label6.Name = "label6";
      this.label6.Size = new System.Drawing.Size(109, 13);
      this.label6.TabIndex = 3;
      this.label6.Text = "Neuronas a lo ancho:";
      // 
      // label5
      // 
      this.label5.AutoSize = true;
      this.label5.Location = new System.Drawing.Point(8, 40);
      this.label5.Name = "label5";
      this.label5.Size = new System.Drawing.Size(109, 13);
      this.label5.TabIndex = 2;
      this.label5.Text = "Número de neuronas:";
      // 
      // radioButton2
      // 
      this.radioButton2.Location = new System.Drawing.Point(8, 64);
      this.radioButton2.Name = "radioButton2";
      this.radioButton2.Size = new System.Drawing.Size(128, 24);
      this.radioButton2.TabIndex = 1;
      this.radioButton2.Text = "Retícula rectangular";
      this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
      // 
      // radioButton1
      // 
      this.radioButton1.Location = new System.Drawing.Point(8, 16);
      this.radioButton1.Name = "radioButton1";
      this.radioButton1.Size = new System.Drawing.Size(128, 24);
      this.radioButton1.TabIndex = 0;
      this.radioButton1.Text = "Retícula cuadrada";
      this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
      // 
      // comboBox1
      // 
      this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboBox1.Enabled = false;
      this.comboBox1.Location = new System.Drawing.Point(8, 32);
      this.comboBox1.Name = "comboBox1";
      this.comboBox1.Size = new System.Drawing.Size(224, 21);
      this.comboBox1.TabIndex = 12;
      this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
      // 
      // comboBox2
      // 
      this.comboBox2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
      this.comboBox2.Items.AddRange(new object[] {
            "Aleatorio",
            "Ceros",
            "Desde archivo"});
      this.comboBox2.Location = new System.Drawing.Point(8, 264);
      this.comboBox2.Name = "comboBox2";
      this.comboBox2.Size = new System.Drawing.Size(224, 21);
      this.comboBox2.TabIndex = 19;
      this.comboBox2.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
      // 
      // label4
      // 
      this.label4.AutoSize = true;
      this.label4.Location = new System.Drawing.Point(8, 288);
      this.label4.Name = "label4";
      this.label4.Size = new System.Drawing.Size(183, 13);
      this.label4.TabIndex = 18;
      this.label4.Text = "Vectores de referencia consecutivos:";
      // 
      // label3
      // 
      this.label3.AutoSize = true;
      this.label3.Location = new System.Drawing.Point(8, 248);
      this.label3.Name = "label3";
      this.label3.Size = new System.Drawing.Size(157, 13);
      this.label3.TabIndex = 17;
      this.label3.Text = "Vectores de referencia iniciales:";
      // 
      // btnLimpiar
      // 
      this.btnLimpiar.Enabled = false;
      this.btnLimpiar.Location = new System.Drawing.Point(156, 202);
      this.btnLimpiar.Name = "btnLimpiar";
      this.btnLimpiar.Size = new System.Drawing.Size(75, 23);
      this.btnLimpiar.TabIndex = 16;
      this.btnLimpiar.Text = "Limpiar";
      this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
      // 
      // textBox1
      // 
      this.textBox1.Location = new System.Drawing.Point(8, 96);
      this.textBox1.Multiline = true;
      this.textBox1.Name = "textBox1";
      this.textBox1.ReadOnly = true;
      this.textBox1.Size = new System.Drawing.Size(224, 104);
      this.textBox1.TabIndex = 15;
      // 
      // label2
      // 
      this.label2.AutoSize = true;
      this.label2.Location = new System.Drawing.Point(8, 80);
      this.label2.Name = "label2";
      this.label2.Size = new System.Drawing.Size(92, 13);
      this.label2.TabIndex = 14;
      this.label2.Text = "Datos de entrada:";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(8, 16);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(87, 13);
      this.label1.TabIndex = 11;
      this.label1.Text = "Dato de entrada:";
      // 
      // SOM
      // 
      this.Controls.Add(this.panel1);
      this.Name = "SOM";
      this.Size = new System.Drawing.Size(240, 664);
      this.panel1.ResumeLayout(false);
      this.panel1.PerformLayout();
      this.groupBox1.ResumeLayout(false);
      this.groupBox1.PerformLayout();
      this.ResumeLayout(false);

    }
    #endregion
  }
}
