using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SOMViBlioSOM.Matrices;
using SOMViBlioSOM.DistanciaMD;


//using MineriaDatos.BasesDatos;

namespace SOMViBlioSOM.AlgoritmosClustering
{
  public partial class UCtrlClustering : UserControl
  {
    #region variables globales

    public delegate void ChangedEventHandler(Object sender, System.EventArgs e);
    /// <summary>
    /// Evento para avisar que ya termino
    /// </summary>
    public event ChangedEventHandler Changed;

    /// <summary>
    /// Vínculo entre la clase algorítmica y la visual.
    /// </summary>
    private ClusteringAUX aux;
    /// <summary>
    /// Indica un cambio en el tipo de métrica realizado por el usuario.
    /// </summary>
    private bool bandera;
    /// <summary>
    /// Indica el estado actual en que se encuentra el mismo.
    /// </summary>
    private int estado;
    /// <summary>
    /// Indica el índice respecto a las opciones mostradas para el tipo de métrica elegida por el usuario.
    /// </summary>
    private int indiceCbxDistancia;
    /// <summary>
    /// Indica el número de clusters elegido por el usuario.
    /// </summary>
    private int noClusters;
    /// <summary>
    /// Indica el proceso ejecutándose actualmente.
    /// </summary>
    private string proceso;
    /// <summary>
    /// Datos de entrada numéricos para al algoritmo de clustering SOM Ward
    /// ó Ward.
    /// </summary>
    private double[,][] datosEntrada;
    /// <summary>EZB 23/Junio/2008
    /// Guarda un conjunto de datos alfabéticos que representan
    /// el titulo de los renglones de una determinada matriz de 
    /// coocurrencia, normalizada ó definida en un archivo.
    /// </summary>
    private string[] etiquetas;
    /// <summary>EZB 23/Junio/2008
    /// Guarda un conjunto de datos alfabéticos que representan
    /// el encabezado de las columnas de una matriz de coocurrencia,
    /// normalizada ó definida en un archivo.
    /// </summary>
    private string[] componentes;

    private SOMViBlioSOM.DistanciaMD.MahalanobisIG mahalanobisIG;
    /// <summary>
    /// Matriz numérica para el cálculo de la distancia mahalanobis 
    /// en el algoritmo de clustering.
    /// </summary>
    private Matriz m;
    /// <summary>EZB 23/Junio/2008
    /// Guarda el nombre del algoritmo que se desea utilizar Ward ó SOM Ward
    /// </summary>
    private string algoritmo;

    /// <summary>
    /// Nombre de las componentes. Usado por la metrica combinada
    /// </summary>
    public string[] ComponentNames = null;

    #endregion

    #region constructores
    public UCtrlClustering()
    {
      InitializeComponent();
      this.aux = null;
      this.bandera = false;
      this.datosEntrada = null;
      this.estado = -1;
      this.indiceCbxDistancia = -1;
      this.m = null;
      this.noClusters = 0;
      this.proceso = null;
      this.componentes = null;
      this.etiquetas = null;
      this.algoritmo = "";



      comboBoxDistancia.SelectedIndex = 1;
      ComboBoxTipoClustering.SelectedIndex = 0;

    }
    #endregion

    #region propiedades

    public ClusteringAUX LearnedClustering
    {
      get { return aux; }
      set { aux = value; }
    }

    /// <value>Datos acceso público de obtención para <c>this.datosEntrada</c>.</value>
    /// <summary>
    /// <see cref="datosEntrada"/>.
    /// </summary>
    public double[,][] DatosEntrada
    {
      get
      {
        return this.datosEntrada;
      }
      set
      {
        try
        {
          this.datosEntrada = value;

          //this.aux = null; PAra que cuando se carge un proyecto no se borre el clustering cargado
        }
        catch (NullReferenceException)
        {
        }
      }
    }

    public string[] Labels
    {
      get { return etiquetas; }
      set { etiquetas = value; }
    }

    public string[] Componentes
    {
      get { return componentes; }
      set { componentes = value; }

    }


    /// <value>M acceso público de obtención para <c>this.m</c>.</value>
    /// <summary>
    /// <see cref="m"/>.
    /// </summary>
    public Matriz M
    {
      get
      {
        return this.m;
      }
      set
      {
        this.m = value;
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

    /// <value>NoClusters acceso público de obtención para <c>this.noClusters</c>.</value>
    /// <summary>
    /// <see cref="noClusters"/>.
    /// </summary>
    public int NoClusters
    {
      get
      {
        return (int)numericUpDown1.Value;
      }
      set
      {
        numericUpDown1.Value = value;
        noClusters = value;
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

    public void seleccDistancia(string dist)
    {
      switch (dist)
      {
        case "Canberra": // canberra
          comboBoxDistancia.SelectedIndex = 0;
          break;
        case "Euclidiana": // euclidiana
          comboBoxDistancia.SelectedIndex = 1;
          break;
        case "Mahalanobis": // mahalanobis
          //distanciaMD = new Mahalanobis(_m_);
          break;
        case "Manhattan": // manhattan
          comboBoxDistancia.SelectedIndex = 3;
          break;
        case "Minkowski": // minkowski
          comboBoxDistancia.SelectedIndex = 4;
          break;
        case "Pearson": // pearson
          comboBoxDistancia.SelectedIndex = 5;
          break;
        case "SeparacionAngular": // separación angular
          comboBoxDistancia.SelectedIndex = 6;
          break;
        case "Discreta"://discreta
          comboBoxDistancia.SelectedIndex = 7;
          break;
        case "Infinito":
          comboBoxDistancia.SelectedIndex = 8;
          break;
        case "DistanciaCombinada"://combinada
          comboBoxDistancia.SelectedIndex = 9;
          break;
        case "LInfinito":
          comboBoxDistancia.SelectedIndex = 10;
          break;
        case "JeffreysMatusita":
          comboBoxDistancia.SelectedIndex = 11;
          break;
        case "FourierDistance":
          comboBoxDistancia.SelectedIndex = 13;
          break;
        case "DTWDistance":
          comboBoxDistancia.SelectedIndex = 14;
          break;
        case "DTW_Cost_Function_ndtw":
          comboBoxDistancia.SelectedIndex = 15;
          break;
        case "Ranking":
          comboBoxDistancia.SelectedIndex = 17;
          break;

      }

    }



    private void btnCrearMapa_Click(object sender, EventArgs e)
    {
      bool continua = true;
      this.Cursor = Cursors.WaitCursor;
      if (this.datosEntrada != null)
      {
        if (this.aux != null)
        {
          if (MessageBox.Show("There is a previous clustering, do you want to create a new one?", "Clustering", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation).Equals(DialogResult.OK))
          {
            continua = createClustering(continua);
          }
        }
        else
          continua = createClustering(continua);

        if (continua)
        {
          this.estado = 1;
        }

        this.OnChanged(System.EventArgs.Empty);

      }
      else
      {
        MessageBox.Show("El conjunto de datos de entrada es vacío.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }
      this.Cursor = Cursors.Default;
    }
    private bool createClustering(bool continua)
    {
      //if(this.bandera)
      try
      {
        if (this.algoritmo == "Clustering Ward")
        {
          if (this.comboBoxDistancia.SelectedIndex != 2)
          {
            aux = new ClusteringAUX(1, this.datosEntrada, this.comboBoxDistancia.SelectedIndex + 1);
          }
          else
          {
            continua = this.InicializaMatriz();
            if (continua)
            {
              aux = new ClusteringAUX(1, this.datosEntrada, this.comboBoxDistancia.SelectedIndex + 1, this.m, 1);// this.mahalanobisIG.cbxTipoMatriz.SelectedIndex);
            }
          }
        }
        else if (this.algoritmo == "Clustering SOM-Ward")
        {
          if (this.comboBoxDistancia.SelectedIndex != 2)
          {
            aux = new ClusteringAUX(2, this.datosEntrada, this.comboBoxDistancia.SelectedIndex + 1);
          }
          else
          {
            continua = this.InicializaMatriz();
            if (continua)
            {
              aux = new ClusteringAUX(2, this.datosEntrada, this.comboBoxDistancia.SelectedIndex + 1, this.m, 1);
            }
          }
        }
      }
      catch (NullReferenceException)
      {
        MessageBox.Show("La matriz de apoyo para la métrica Mahalanobis es vacía.", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
      }

      if (continua)
      {
        aux.Calcula();
        this.indiceCbxDistancia = this.comboBoxDistancia.SelectedIndex;
        this.proceso = "";

        this.proceso = null;
      }

      return continua;
    }

    private void ComboBoxTipoClustering_SelectedIndexChanged(object sender, EventArgs e)
    {
      switch ((string)this.ComboBoxTipoClustering.SelectedItem)
      {
        case "Clustering SOM-Ward":
          EnviaAlgoritmo("Clustering SOM-Ward");
          break;
        case "Clustering Ward":
          EnviaAlgoritmo("Clustering Ward");
          break;
      }
    }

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

    private bool InicializaMatriz()
    {
      this.mahalanobisIG = new MahalanobisIG(2, (double[][])this.RecuperarValoresEntrenados(), this.etiquetas, this.componentes);
      this.mahalanobisIG.ShowDialog();
      if (this.mahalanobisIG.Estado == 1)
      {
        m = this.mahalanobisIG.Matriz;
        return true;
      }
      return false;
    }

    /// <summary>EZB 01/Julio/2008
    /// Recupera los valores entrenados contenidos en el array jagged multidimensional
    /// [,][]datos de esta clase, en un array jagged simple.
    /// <returns>Valores entrenados dentro de un array jagged simple</returns>
    /// </summary>
    private double[][] RecuperarValoresEntrenados()
    {
      double[][] valoresEntrenados;
      // Se crea el total de arrays que contendrá valoresEntrenados en base a la
      // multiplicación de renglones y columnas del array bidimensional que
      // contiene los arrays de this.datosEntrada
      valoresEntrenados = new double[this.datosEntrada.Length][];
      int u = 0;

      for (int i = 0; i < this.datosEntrada.GetLength(0); i++)
      {
        for (int j = 0; j < this.datosEntrada.GetLength(1); j++)
        {
          valoresEntrenados[u] = new double[this.datosEntrada[i, j].Length];
          for (int k = 0; k < this.datosEntrada[i, j].Length; k++)
          {
            valoresEntrenados[u][k] = this.datosEntrada[i, j][k];
          }
          u++;
        }
      }

      return valoresEntrenados;
    }

    #endregion


    #region métodos (públicos)

    public void EnviaDatos(double[,][] _datos_)
    {
      this.datosEntrada = _datos_;
    }
    //EZB 23/Junio/2008
    public void EnviaEtiquetas(string[] _etiquetas_)
    {
      this.etiquetas = _etiquetas_;
    }

    public void EnviaComponentes(string[] _componentes_)
    {
      this.componentes = _componentes_;
    }

    /// <see cref=="ClusteringAUX.ClusteringA(int)"/>
    public int[] ClusteringA()
    {
      this.noClusters = (int)this.numericUpDown1.Value;
      //18 de abril de 2017. Agregado para evitar que se cause una excepcion cuando se pidan mas clusters del maximo posible
      if (this.aux == null || noClusters > (this.aux.Columnas() * this.aux.Renglones()))
        return null;

      return this.aux != null ? aux.ClusteringA(this.noClusters) : null;
    }

    public int[] ClusteringA(int noClustering)
    {
      return this.aux != null ? aux.ClusteringA(noClustering) : null;
    }

    /// <see cref=="ClusteringAUX.ClusteringM(int)"/>
    public int[,] ClusteringM()
    {
      this.noClusters = (int)this.numericUpDown1.Value;
      return this.aux != null ? aux.ClusteringM(this.noClusters) : null;
    }

    /// <see cref=="ClusteringAUX.Cluster(int, int)"/>
    public int[] Cluster(int _indice_)
    {
      return this.aux.Cluster(this.noClusters, _indice_);
    }

    /// <see cref=="ClusteringAUX.Columnas()"/>
    public int Columnas()
    {
      return this.aux != null ? this.aux.Columnas() : 0;
    }

    /// <see cref=="ClusteringAUX.Renglones()"/>
    public int Renglones()
    {
      return this.aux != null ? this.aux.Renglones() : 0;
    }

    public void EnviaAlgoritmo(string _algoritmo_)
    {
      this.algoritmo = _algoritmo_;
    }

    public string DevuelveAlgoritmo()
    {
      return this.algoritmo;
    }

    public SOMViBlioSOM.DistanciaMD.DistanciaMD devuelveDistancia()
    {
      return aux.devuelveDistancia();
    }

    #endregion


    #region eventos

    protected virtual void OnChanged(System.EventArgs e)
    {
      if (Changed != null)
        this.Changed(this, e);
    }

    #endregion

    private void numericUpDown1_ValueChanged(object sender, EventArgs e)
    {
      noClusters = (int)numericUpDown1.Value;
      if (ClusteringA() != null)
        this.OnChanged(e);
    }

    private void comboBoxDistancia_SelectedIndexChanged(object sender, EventArgs e)
    {
      //Metrica combinada
      if (comboBoxDistancia.SelectedIndex == 9)
      {
        if (DistanciaCombinada.instancia == null)
        {
          MessageBox.Show("This metric has to be created before trainning with on som parameters selection", "No implemented", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

      }//Metrica LInfinito
      else if (comboBoxDistancia.SelectedIndex == 10)
      {
        frmDistanceArgsLInfinito frmDis = new frmDistanceArgsLInfinito(LInfinito.Instancia);
        frmDis.ShowDialog();
      }
    }

  }
}
