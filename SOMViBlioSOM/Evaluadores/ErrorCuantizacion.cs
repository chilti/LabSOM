using System;
using System.Collections;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento.EvaluadoresSOM
{
  /// <summary>
  /// Clase que contiene la implementación para el cálculo del error de cuantización para algoritmos SOM y SOM Batch.
  /// </summary>
  public class ErrorCuantizacion
  {
    #region variables globales

    private SOMViBlioSOM.DistanciaMD.DistanciaMD distanciaMD;
    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    private static ErrorCuantizacion instancia = null;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    protected ErrorCuantizacion()
    {
    }

    #endregion

    #region modificadores de acceso (propiedades)

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static ErrorCuantizacion Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new ErrorCuantizacion();
        return instancia;
      }
    }

    /// <value>DistanciaMD acceso público de obtención para <c>this.distanciaMD</c>.</value>
    /// <summary>
    /// <see cref="distanciaMD"/>.
    /// </summary>
    public SOMViBlioSOM.DistanciaMD.DistanciaMD DistanciaMD
    {
      get
      {
        return this.distanciaMD;
      }
      set
      {
        this.distanciaMD = value;
      }
    }

    #endregion

    #region métodos

    /// <summary>
    /// Asigna nuevos valores a <c>error</c> y <c>errores</c>.
    /// </summary>
    /// <param name="_red_">Arreglo bidimensional de objetos tipo NeuronaSOM entrenados del cual se obtendrán los vectores de referencia y conjuntos de Voronoi.</param>
    /// <param name="_datos_">Conjunto de datos con los que fue entrenada la red de neuronas.</param>
    /// <parama name="_errores_">Al finalizar contendrá el error de cuantización de cada neurona contenida en la red.</param>
    /// <parama name="_error_">Al finalizar, contendrá el error de cuantización promedio de todas las neuronas en la red.</param>
    public void Calcula(NeuronaSOM[,] _red_, double[][] _datos_, out double[,] _errores_, out double _error_)
    {
      double aux;
      int alto, ancho, cardinalidad;
      NeuronaSOM neuronaSOM;

      alto = _red_.GetLength(0);
      ancho = _red_.GetLength(1);
      _error_ = 0.0;
      _errores_ = new double[alto, ancho];

      for (int i = 0; i < alto; i++)
        for (int j = 0; j < ancho; j++)
        {
          neuronaSOM = _red_[i, j];
          cardinalidad = neuronaSOM.CardinalidadConjuntoVoronoi();
          aux = 0.0;
          for (int k = 0; k < cardinalidad; k++)
            aux += distanciaMD.Calcula(neuronaSOM.VectorReferencia, _datos_[(int)neuronaSOM.ConjuntoVoronoi[k]]) / cardinalidad;
          _error_ += (aux) / (ancho * alto);
          _errores_[i, j] = aux;
        }
    }

    #endregion
  }
}

