using System;
using System.Collections;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento
{
  /// <summary>
  /// Summary description for NeuronaSOM.
  /// </summary>
  public class NeuronaSOM
  {
    #region variables

    /// <summary>
    /// Diferencia entre el vector de referencia y el dato de entrada.
    /// </summary>
    private double[] diferencia = null;
    /// <summary>
    /// Vector de referencia de la neurona.
    /// </summary>
    private double[] vectorReferencia = null;
    /// <summary>
    /// Centroide del conjunto voronoi de la neurona.
    /// </summary>
    private double[] centroideVoronoi = null;
    /// <summary>
    /// Vector de localización de la neurona.
    /// </summary>
    private int[] vectorLocalizacion = null;
    /// <summary>
    /// Índices de los datos asociados a la neurona.
    /// </summary>
    private ArrayList conjuntoVoronoi = new ArrayList();
    /// <summary>
    /// Errores entre el vector de referencia y cada conjunto voronoi asociado a la neurona.
    /// </summary>
    private ArrayList erroresCuantizacion = new ArrayList();
    /// <summary>
    /// Identifica la neurona.
    /// </summary>
    private string nombre = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_vectorLocalizacion_">Valor de vector de localización para la neurona.</param>
    /// <param name="_vectorReferencia_">Valor de vector de referencia para la neurona.</param>
    public NeuronaSOM(int[] _vectorLocalizacion_, double[] _vectorReferencia_)
    {
      this.vectorReferencia = _vectorReferencia_;
      this.diferencia = new double[this.vectorReferencia.Length];
      this.centroideVoronoi = new double[this.vectorReferencia.Length];
      this.vectorLocalizacion = _vectorLocalizacion_;
      this.conjuntoVoronoi = new ArrayList();
      this.erroresCuantizacion = new ArrayList();
      this.nombre = "";
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_vectorLocalizacion_">Valor de vector de localización para la neurona.</param>
    /// <param name="_vectorReferencia_">Valor de vector de referencia para la neurona.</param>
    /// <param name="_nombre_">Valor de nombre para la neurona</param>
    public NeuronaSOM(int[] _vectorLocalizacion_, double[] _vectorReferencia_, string _nombre_)
    {
      this.vectorReferencia = _vectorReferencia_;
      this.diferencia = new double[this.vectorReferencia.Length];
      this.centroideVoronoi = new double[this.vectorReferencia.Length];
      this.vectorLocalizacion = _vectorLocalizacion_;
      this.conjuntoVoronoi = new ArrayList();
      this.erroresCuantizacion = new ArrayList();
      this.nombre = _nombre_;
    }

    #endregion

    #region propiedades

    /// <value>CentroideVoronoi acceso público de obtención para <c>this.centroideVoronoi</c>.</value>
    /// <summary>
    /// <see cref="centroideVoronoi"/>.
    /// </summary>
    public double[] CentroideVoronoi
    {
      get
      {
        return this.centroideVoronoi;
      }
      set
      {
        this.centroideVoronoi = value;
      }
    }

    /// <value>ConjuntoVoronoi acceso público de obtención para <c>this.conjuntoVoronoi</c>.</value>
    /// <summary>
    /// <see cref="conjuntoVoronoi"/>.
    /// </summary>
    public ArrayList ConjuntoVoronoi
    {
      get
      {
        return this.conjuntoVoronoi;
      }
      set
      {
        this.conjuntoVoronoi = value;
      }
    }

    /// <value>Diferencia acceso público de obtención para <c>this.diferencia</c>.</value>
    /// <summary>
    /// <see cref="diferencia"/>.
    /// </summary>
    public double[] Diferencia
    {
      get
      {
        return this.diferencia;
      }
      set
      {
        this.diferencia = value;
      }
    }

    /// <value>ErroresCuantizacion acceso público de obtención para <c>this.erroresCuantizacion</c>.</value>
    /// <summary>
    /// <see cref="erroresCuantizacion"/>.
    /// </summary>
    public ArrayList ErroresCuantizacion
    {
      get
      {
        return this.erroresCuantizacion;
      }
      set
      {
        this.erroresCuantizacion = value;
      }
    }

    /// <value>Nombre acceso público de obtención para <c>this.nombre</c>.</value>
    /// <summary>
    /// <see cref="nombre"/>.
    /// </summary>
    public string Nombre
    {
      get
      {
        return this.nombre;
      }
      set
      {
        this.nombre = value;
      }
    }

    /// <value>VectorLocalizacion acceso público de obtención para <c>this.vectorLocalizacion</c>.</value>
    /// <summary>
    /// <see cref="vectorLocalizacion"/>.
    /// </summary>
    public int[] VectorLocalizacion
    {
      get
      {
        return this.vectorLocalizacion;
      }
      set
      {
        this.vectorLocalizacion = value;
      }
    }

    /// <value>VectorReferencia acceso público de obtención para <c>this.vectorReferencia</c>.</value>
    /// <summary>
    /// <see cref="vectorReferencia"/>.
    /// </summary>
    public double[] VectorReferencia
    {
      get
      {
        return this.vectorReferencia;
      }
      set
      {
        this.vectorReferencia = value;
      }
    }

    #endregion

    #region métodos (privados)
    private double[] PromedioVectores(double[] _X_, double[] _Y_)
    {
      double[] Z;
      int longitud;

      longitud = _X_.Length;
      Z = new double[longitud];

      if (longitud == _Y_.Length)
        for (int i = 0; i < longitud; i++)
          Z[i] = (_X_[i] + _Y_[i]) / 2;
      else
        return null;

      return Z;
    }
    #endregion

    #region métodos (públicos)

    /// <summary>
    /// JL-Calcula el centroide del voronio
    /// </summary>
    public void CalculaCentroideVoronoi(double[][] _datos_)
    {

      for (int i = 0; i < centroideVoronoi.Length; i++)
      {
        //Poner la componente en cero
        centroideVoronoi[i] = 0;
        for (int j = 0; j < conjuntoVoronoi.Count; j++)
        {
          //Sumar la componente i del dato j del conjunto de voronoi
          centroideVoronoi[i] += _datos_[((int)conjuntoVoronoi[j])][i];
        }
        //Dividir la suma de las componentes entre el total de datos en el conjunto
        //Voronoi para obtener el promedio
        centroideVoronoi[i] = centroideVoronoi[i] / conjuntoVoronoi.Count;
      }
    }

    /// <summary>
    /// Contempla un elemento al centroide de Voronoi.
    /// </summary>
    /// <param name="_dato_">Dato que se integra al conjunto de Voronoi.</param>
    public void ActualizaCentroideVoronoi(double[] _dato_)
    {
      this.centroideVoronoi = this.PromedioVectores(this.centroideVoronoi, _dato_);
    }

    /// <summary>
    /// Agrega un elemento al conjunto de Voronoi.
    /// </summary>
    /// <param name="_id_">Identificador, del dato, que se integra al conjunto de Voronoi.</param>
    public void AgregaConjuntoVoronoi(int _id_)
    {
      this.conjuntoVoronoi.Add(_id_);
    }

    /// <summary>
    /// Agrega un elemento al conjunto de errores de cuantización.
    /// </summary>
    /// <param name="_error_">Error de cuantización, obtenido en una determinada iteración.</param>
    public void AgregaErrorCuantizacion(double _error_)
    {
      this.erroresCuantizacion.Add(_error_);
    }

    /// <summary>
    /// Obtiene el número de elementos que contiene la neurona en su conjunto Voronoi.
    /// <summary>
    /// <returns>Número entero con la cardinalidad.</returns>
    public int CardinalidadConjuntoVoronoi()
    {
      return this.conjuntoVoronoi.Count;
    }

    /// <summary>
    /// Recupera un elemento del conjunto de errores de cuantización.
    /// </summary>
    /// <param name="">Índice del elemento por recuperar.</param>
    /// <returns>Número flotante con el error de cuantización.</returns>
    public double ErrorCuantizacion(int _indice_)
    {
      return (double)this.erroresCuantizacion[_indice_];
    }

    /// <summary>
    /// Elimina todos los elementos contenidos en el conjunto de Voronoi actual.
    /// </summary>
    public void ReiniciaConjuntoVoronoi()
    {
      this.conjuntoVoronoi.Clear();
      this.centroideVoronoi = new double[this.vectorReferencia.Length];
    }

    #endregion
  }
}

