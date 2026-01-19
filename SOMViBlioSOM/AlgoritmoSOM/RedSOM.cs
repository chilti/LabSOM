using System;
using System.Collections;
using SOMViBlioSOM.Matrices;


namespace SOMViBlioSOM.AlgoritmosEntrenamiento
{
  /// <summary>
  /// Summary description for RedSOM.
  /// </summary>
  public class RedSOM
  {
    #region variables
    private SOMViBlioSOM.DistanciaMD.DistanciaMD distanciaMD;
    /// <summary>
    /// Número de elementos a lo ancho de la red.
    /// </summary>
    private int columnas;
    /// <summary>
    /// Número de elementos a lo alto de la red.
    /// </summary>
    private int renglones;
    /// <summary>
    /// Número de veces que se le presenta cada dato a las neuronas.
    /// </summary>
    private int iteraciones;
    private Mallas.Malla malla;
    /// <summary>
    /// Arreglo bidimensional de objetos tipo NeuronaSOM que representa la red neuronal.
    /// </summary>
    private NeuronaSOM[,] red;
    /// <summary>
    /// Arreglo bidimensional de objetos tipo NeuronaSOM auxiliar para redimensionar.
    /// </summary>
    private NeuronaSOM[,] redAuxiliar;
    private Vecindades.Vecindad vecindad;

    #endregion

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_renglones_">Número de neuronas a lo alto de la malla.</param>
    /// <param name="_columnas_">Número de neuronas a lo ancho de la malla.</param>
    /// <param name="_tipoMalla_">Tipo de red de neuronas por crear (Rectangular o Hexagonal).</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el entrenamiento (Canberra, Euclidiana, Mahalanobis, Manhattan, Minkowski, Pearson o Separación Angular).</param>
    /// <param name="_funcionVecindad_">Función de vecindad por aplicar durante el entrenamiento (Lineal o Sigmoidal).</param>
    /// <param name="_iteraciones_">Número de veces que se presenta cada dato durante el entrenamiento.</param>
    public RedSOM(int _renglones_, int _columnas_, int _tipoMalla_, int _metricaDistancia_, int _funcionVecindad_, int _iteraciones_)
    {
      this.columnas = _columnas_;
      this.renglones = _renglones_;
      this.red = new NeuronaSOM[_renglones_, _columnas_];
      this.redAuxiliar = null;
      this.InicializaDistanciasMalla(_tipoMalla_);
      this.iteraciones = _iteraciones_;
      this.InicializaFuncionVecindad(_funcionVecindad_, _iteraciones_);
      this.InicializaMetricaDistancia(_metricaDistancia_, null);
    }

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    /// <param name="_renglones_">Número de neuronas a lo alto de la malla.</param>
    /// <param name="_columnas_">Número de neuronas a lo ancho de la malla.</param>
    /// <param name="_tipoMalla_">Tipo de red de neuronas por crear (Rectangular o Hexagonal).</param>
    /// <param name="_m_">Matriz de apoyo para la métrica de distancia (Mahalanobis).</param>
    /// <param name="_metricaDistancia_">Métrica de distancia por aplicar durante el entrenamiento (Canberra, Euclidiana, Mahalanobis, Manhattan, Minkowski, Pearson o Separación Angular).</param>
    /// <param name="_funcionVecindad_">Función de vecindad por aplicar durante el entrenamiento (Lineal o Sigmoidal).</param>
    /// <param name="_iteraciones_">Número de veces que se presenta cada dato durante el entrenamiento.</param>
    public RedSOM(int _renglones_, int _columnas_, int _tipoMalla_, int _metricaDistancia_, Matriz _m_, int _funcionVecindad_, int _iteraciones_)
    {
      this.columnas = _columnas_;
      this.renglones = _renglones_;
      this.red = new NeuronaSOM[_renglones_, _columnas_];
      this.redAuxiliar = null;
      this.InicializaDistanciasMalla(_tipoMalla_);
      this.iteraciones = _iteraciones_;
      this.InicializaFuncionVecindad(_funcionVecindad_, _iteraciones_);
      this.InicializaMetricaDistancia(_metricaDistancia_, _m_);
    }

    #endregion

    #region propiedades

    /// <value>Columnas acceso público de obtención para <c>this.columnas</c>.</value>
    /// <summary>
    /// <see cref="columnas"/>.
    /// </summary>
    public int Columnas
    {
      get
      {
        return this.columnas;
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
    }

    /// <value>Iteraciones acceso público de obtención para <c>this.iteraciones</c>.</value>
    /// <summary>
    /// <see cref="iteraciones"/>.
    /// </summary>
    public int Iteraciones
    {
      get
      {
        return this.iteraciones;
      }
    }

    /// <value>Red acceso público de obtención para <c>this.red</c>.</value>
    /// <summary>
    /// <see cref="red"/>.
    /// </summary>
    public NeuronaSOM[,] Red
    {
      get
      {
        return this.red;
      }
      set
      {
        this.red = value;
      }
    }

    /// <value>[,] acceso público de obtención para el valor [i, j] en <c>this.red</c>.</value>
    public NeuronaSOM this[int i, int j]
    {
      get
      {
        return this.red[i, j];
      }
      set
      {
        this.red[i, j] = value;
      }
    }

    /// <value>Renglones acceso público de obtención para <c>this.renglones</c>.</value>
    /// <summary>
    /// <see cref="renglones"/>.
    /// </summary>
    public int Renglones
    {
      get
      {
        return this.renglones;
      }
    }

    #endregion

    #region métodos (privados)

    /// <summary>
    /// Instancia el tipo de malla indicado.
    /// </summary>
    /// <param name="_opcion_">Indica el tipo de vecindad, (1 -> rectangular, 2 -> hexagonal).</param>
    private void InicializaDistanciasMalla(int _opcion_)
    {
      switch (_opcion_)
      {
        case 1: // rectangular
          break;
        case 2: // hexagonal
          this.malla = new Mallas.MallaHexagonal();
          this.malla.InicializaDistancias(this.renglones, this.columnas);
          break;
      }
    }

    /// <summary>
    /// Instancia el tipo de vecindad indicado y calcula todos los valores para las posibles vecindades respecto a distancias en la malla e iteraciones.
    /// </summary>
    /// <param name="_opcion_">Indica el tipo de vecindad, (1 -> lineal, 2 -> sigmoidal).</param>
    /// <param name="_iteraciones_">Valor entero correspondiente al número de veces que se le presenta el conjunto de datos a la malla de neuronas.</param>
    private void InicializaFuncionVecindad(int _opcion_, int _iteraciones_)
    {
      switch (_opcion_)
      {
        case 1: // lineal
          this.vecindad = new Vecindades.VecindadLineal();
          break;
        case 2: // sigmoidal
          this.vecindad = new Vecindades.VecindadSigmoidal();
          break;
      }
      this.vecindad.InicializaVecindades(this.malla.DistanciaMax(), _iteraciones_);
    }

    /// <summary>
    /// Instancia el tipo de vecindad indicado y calcula todos los valores para las posibles vecindades respecto a distancias en la malla e iteraciones.
    /// </summary>
    /// <param name="_opcion_">Indica el tipo de vecindad, (1 -> lineal, 2 -> sigmoidal).</param>
    /// <param name="_iteraciones_">Valor entero correspondiente al número de veces que se le presenta el conjunto de datos a la malla de neuronas.</param>
    private void InicializaFuncionVecindad(int _opcion_, int _iteracionInicial_, int _iteracionFinal_)
    {
      switch (_opcion_)
      {
        case 1: // lineal
          this.vecindad = new Vecindades.VecindadLineal();
          break;
        case 2: // sigmoidal
          this.vecindad = new Vecindades.VecindadSigmoidal();
          break;
      }
      this.vecindad.InicializaVecindades(this.malla.DistanciaMax(), _iteracionInicial_, _iteracionFinal_);
    }

    /// <summary>
    /// Instancia el tipo de métrica de distancia indicado.
    /// </summary>
    /// <param name="_opcion_">Indica el tipo de métrica de distancia multidimensional, (1 -> canberra, 2 -> euclidiana, 3 -> mahalanobis, 4 -> manhattan, 5 -> minkowski, 6 -> pearson, 7 -> separación angular).</param>
    private void InicializaMetricaDistancia(int _opcion_, Matriz _m_)
    {
      switch (_opcion_)
      {
        case 1: // canberra
          distanciaMD = SOMViBlioSOM.DistanciaMD.Canberra.Instancia;
          break;
        case 2: // euclidiana
          distanciaMD = SOMViBlioSOM.DistanciaMD.Euclidiana.Instancia;
          break;
        case 3: // mahalanobis
          distanciaMD = new SOMViBlioSOM.DistanciaMD.Mahalanobis(_m_);
          break;
        case 4: // manhattan
          distanciaMD = SOMViBlioSOM.DistanciaMD.Manhattan.Instancia;
          break;
        case 5: // minkowski
          distanciaMD = SOMViBlioSOM.DistanciaMD.Minkowski.Instancia;
          break;
        case 6: // pearson
          distanciaMD = SOMViBlioSOM.DistanciaMD.Pearson.Instancia;
          break;
        case 7: // separación angular
          distanciaMD = SOMViBlioSOM.DistanciaMD.SeparacionAngular.Instancia;
          break;
        case 8:
          distanciaMD = SOMViBlioSOM.DistanciaMD.Discreta.Instancia;
          break;
        case 9:
          distanciaMD = SOMViBlioSOM.DistanciaMD.DistanciaCombinada.Instancia;
          break;

      }
    }

    /// <summary>
    /// Inicializa todos los vectores de referencia contenidos en la malla con valores aleatorios.
    /// </summary>
    /// <param name="_dimension_">Dimensión, en común, para los vectores de referencia.</param>
    private void InicializaRedAleatorio(int _dimension_)
    {
      double[] dato;
      Random r;

      dato = new double[_dimension_];
      r = new Random();

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          for (int k = 0; k < _dimension_; k++)
            dato[k] = r.NextDouble() * 10;
          this.red[i, j] = new NeuronaSOM(new int[] { i, j }, (double[])dato.Clone());
        }
    }

    /// <summary>
    /// Inicializa todos los vectores de referencia contenidos en la malla con ceros.
    /// </summary>
    /// <param name="_dimension_">Dimensión, en común, para los vectores de referencia.</param>
    private void InicializaRedCeros(int _dimension_)
    {
      double[] dato;

      dato = new double[_dimension_];
      for (int i = 0; i < _dimension_; i++)
        dato[i] = 0.0;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.red[i, j] = new NeuronaSOM(new int[] { i, j }, (double[])dato.Clone());
    }

    /// <summary>
    /// Multiplica un vector de números flotantes por un escalar.
    /// </summary>
    /// <param name="_escalar_">Valor flotante para el escalar.</param>
    /// <param name="_X_">Vector de números flotantes.</param>
    /// <returns>Vector con el resultado de la multiplicación.</returns>
    private double[] PorEscalar(double _escalar_, double[] _X_)
    {
      double[] Z;
      int longitud;

      longitud = _X_.Length;
      Z = new double[longitud];

      for (int i = 0; i < longitud; i++)
        Z[i] = _X_[i] * _escalar_;

      return Z;
    }

    /// <summary>
    /// Calcula la resta entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Vector con el resultado de la resta, null en caso de que los vectores no sean del mismo tamaño.</returns>
    private double[] RestaVectores(double[] _X_, double[] _Y_)
    {
      double[] Z;
      int longitud;

      longitud = _X_.Length;
      Z = new double[longitud];

      if (longitud == _Y_.Length)
        for (int i = 0; i < longitud; i++)
          Z[i] = _X_[i] - _Y_[i];
      else
        return null;

      return Z;
    }

    /// <summary>
    /// Calcula la suma entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Vector con el resultado de la suma, null en caso de que los vectores no sean del mismo tamaño.</returns>
    private double[] SumaVectores(double[] _X_, double[] _Y_)
    {
      double[] Z;
      int longitud;

      longitud = _X_.Length;
      Z = new double[longitud];

      if (longitud == _Y_.Length)
        for (int i = 0; i < longitud; i++)
          Z[i] = _X_[i] + _Y_[i];
      else
        return null;

      return Z;
    }

    #endregion

    #region métodos (públicos)

    public int[,] CardinalidadesConjuntosVoronoi()
    {
      int[,] aux;

      aux = new int[this.renglones, this.columnas];

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          aux[i, j] = this.red[i, j].CardinalidadConjuntoVoronoi();

      return aux;
    }

    public Hashtable CoordenadasNeuronas(int[] _indices_)
    {
      Hashtable aux;
      int longitud, i, j;

      aux = new Hashtable();
      longitud = _indices_.Length;

      for (int k = 0; k < longitud; k++)
      {
        i = _indices_[k] / this.columnas;
        j = _indices_[k] % this.columnas;
        aux.Add(this.red[i, j].VectorLocalizacion, this.red[i, j].VectorReferencia);
      }

      return aux;
    }

    public double[,] ErrorCuantizacion()
    {
      double[,] aux;

      aux = new double[this.renglones, this.columnas];

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          aux[i, j] = this.red[i, j].ErrorCuantizacion(this.iteraciones - 1);

      return aux;
    }

    public double[] EstadisticaCardinalidadesConjuntosVoronoi()
    {
      double dif, max, media, min, suma, valor;
      double[] aux;

      aux = new double[5];
      min = max = this.red[0, 0].CardinalidadConjuntoVoronoi();
      suma = 0.0;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          valor = this.red[i, j].CardinalidadConjuntoVoronoi();
          suma += valor;
          min = valor < min ? valor : min;
          max = valor > max ? valor : max;
        }
      aux[0] = min;
      media = suma / (this.renglones * this.columnas);
      aux[1] = media;
      aux[2] = max;
      suma = 0.0;
      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          dif = this.red[i, j].CardinalidadConjuntoVoronoi() - media;
          suma += dif * dif;
        }
      aux[3] = Math.Sqrt(suma / (renglones * columnas));
      aux[4] = suma;

      return aux;
    }

    public ArrayList EstadisticaComponentes()
    {
      ArrayList aux;
      double dif, max, media, min, suma, valor;
      double[] tmp;
      int dimension;

      aux = new ArrayList();
      dimension = this.red[0, 0].VectorReferencia.Length;
      tmp = new double[5];

      for (int k = 0; k < dimension; k++)
      {
        min = max = this.red[0, 0].VectorReferencia[k];
        suma = 0.0;
        for (int i = 0; i < this.renglones; i++)
          for (int j = 0; j < this.columnas; j++)
          {
            valor = this.red[i, j].VectorReferencia[k];
            suma += valor;
            min = valor < min ? valor : min;
            max = valor > max ? valor : max;
          }
        tmp[0] = min;
        media = suma / (this.renglones * this.columnas);
        tmp[1] = media;
        tmp[2] = max;
        suma = 0.0;
        for (int i = 0; i < this.renglones; i++)
          for (int j = 0; j < this.columnas; j++)
          {
            dif = this.red[i, j].VectorReferencia[k] - media;
            suma += dif * dif;
          }
        tmp[3] = Math.Sqrt(suma / (this.renglones * this.columnas));
        tmp[4] = suma;
        aux.Add(tmp.Clone());
      }

      return aux;
    }

    public double[] EstadisticaErrorCuantizacion()
    {
      double dif, max, media, min, suma, valor;
      double[] aux;

      aux = new double[5];
      min = max = this.red[0, 0].ErrorCuantizacion(this.iteraciones - 1);
      suma = 0.0;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          valor = this.red[i, j].ErrorCuantizacion(this.iteraciones - 1);
          suma += valor;
          min = valor < min ? valor : min;
          max = valor > max ? valor : max;
        }
      aux[0] = min;
      media = suma / (this.renglones * this.columnas);
      aux[1] = media;
      aux[2] = max;
      suma = 0.0;
      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          dif = this.red[i, j].ErrorCuantizacion(this.iteraciones - 1) - media;
          suma += dif * dif;
        }
      aux[3] = Math.Sqrt(suma / (renglones * columnas));
      aux[4] = suma;

      return aux;
    }

    public int[] ConjuntosVoronoi(int[] _indices_)
    {
      ArrayList aux;
      int longitud, i, j;

      longitud = _indices_.Length;
      aux = new ArrayList();

      for (int k = 0; k < longitud; k++)
      {
        i = _indices_[k] / this.columnas;
        j = _indices_[k] % this.columnas;
        aux.AddRange(this.red[i, j].ConjuntoVoronoi);
      }

      return (int[])aux.ToArray(typeof(System.Int32));
    }

    /// <summary>
    /// Actualiza todos los vectores de referencia de las neuronas en la malla.
    /// Para ello toma en cuenta la vecindad adecuada entre el número de iteración indicado, la distancia en la malla entre cada neurona y el resto y la cardinalidad de su conjunto de Voronoi.
    /// </summary>
    /// <param name="_iteracion_">Número de iteración actual.</param>
    /// <param name="_datos_">JL - Datos para calcular el centroide del voronoi antes de actualizar - 26 de junio del 08</param>
    public void ActualizaVectoresReferencia(int _iteracion_)
    {
      int aux, cardinalidad;
      double[] suma;
      double s1, s2, vecindad;


      if (this.vecindad[0, _iteracion_] > 0)
      {
        for (int i = 0, m = 0; i < this.renglones; i++)
          for (int j = 0; j < this.columnas; j++, m++)
          {
            s1 = s2 = 0;
            suma = new double[this.red[0, 0].CentroideVoronoi.Length];
            for (int k = 0, n = 0; k < this.renglones; k++)
              for (int l = 0; l < this.columnas; l++, n++)
              {
                cardinalidad = this.red[k, l].CardinalidadConjuntoVoronoi();
                if (cardinalidad > 0)
                {
                  aux = this.malla.Distancias[m, n];
                  vecindad = this.vecindad[aux, _iteracion_];
                  s1 = cardinalidad * vecindad;
                  s2 += cardinalidad * vecindad;
                  suma = this.SumaVectores(suma, this.PorEscalar(s1, this.red[k, l].CentroideVoronoi));
                }
              }
            this.red[i, j].VectorReferencia = this.PorEscalar(1.0 / s2, suma);
          }
      }
    }

    /// <summary>
    /// Actualiza todos los vectores de referencia de las neuronas en la malla.
    /// Para ello toma en cuenta la vecindad adecuada entre el número de iteración indicado y la distancia en la malla entre ambas neuronas.
    /// </summary>
    /// <param name="_ganadora_">Identificador de la neurona ganadora.</param>
    /// <param name="_iteracion_">Número de iteración actual.</param>
    public void ActualizaVectoresReferencia(int _ganadora_, int _iteracion_)
    {
      double vecindad;
      int columna, renglon, aux;

      columna = 0;
      renglon = _ganadora_;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          aux = this.malla.Distancias[renglon, columna++];
          vecindad = this.vecindad[aux, _iteracion_];
          this.red[i, j].VectorReferencia = this.SumaVectores(this.red[i, j].VectorReferencia, this.PorEscalar(vecindad, this.red[i, j].Diferencia));
        }
    }

    /// <summary>
    /// Le asigna nuevos valores a los vectores de referencia de la neuronas en la malla.
    /// </summary>
    /// <param name="_vectoresReferencia_">Arreglo bidimensionalmente equivalente a la malla con los vectores de referencia.</param>
    public void ActualizaVectoresReferencia(double[,][] _vectoresReferencia_)
    {

      this.InicializaRed(2, _vectoresReferencia_[0, 0].Length);

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.red[i, j].VectorReferencia = _vectoresReferencia_[i, j];
    }

    /// <summary>
    /// Agrega un identificador de dato al conjunto de Voronoi de la neurona indicada a través de su identificador.
    /// </summary>
    /// <param name="_idNeurona_">Identificador de la neurona (inicia en cero y se asigna de izquierda a derecha de arriba pa abajo).</param>
    /// <param name="_idDato_">Identificador del dato.</param>
    public void AgregaConjuntoVoronoi(int _idNeurona_, int _idDato_, double[] _dato_)
    {
      this.red[_idNeurona_ / this.columnas, _idNeurona_ % this.columnas].AgregaConjuntoVoronoi(_idDato_);
      //No actualizar el centroide - JL - 26-06-2008
      //this.red[_idNeurona_ / this.columnas, _idNeurona_ % this.columnas].ActualizaCentroideVoronoi(_dato_);
    }

    /// <summary>
    /// Calcula los centroides de los conjuntos voronoi - JL - 26 jun 08
    /// </summary>
    public void CalculaCentroidesDeConjuntosVoronoi(double[][] _datos_)
    {
      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.red[i, j].CalculaCentroideVoronoi(_datos_);
    }

    /// <summary>
    /// Agrega un error de cuantización a la neurona indicada a través de su localización en la malla.
    /// </summary>
    /// <param name="_renglon_">Renglón en la que se ubica la neurona.</param>
    /// <param name="_columna_">Columna en la que se ubica la neurona.</param>
    /// <param name="_error_">Valor del error.</param>
    public void AgregaErrorCuantizacion(int _renglon_, int _columna_, int _error_)
    {
      this.red[_renglon_, _columna_].AgregaErrorCuantizacion(_error_);
    }

    /// <summary>
    /// Agrega el error de cuantización correspondiente a cada neurona de la malla.
    /// </summary>
    /// <param name="_errores_">Arreglo bidimensionalmente equivalente a la malla con los errores.</param>
    public void AgregaErroresCuantizacion(double[,] _errores_)
    {
      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.red[i, j].AgregaErrorCuantizacion(_errores_[i, j]);

    }

    /// <summary>
    /// Obtiene el BMU (Best Match Unit) del dato indicado aplicando la métrica de distancia instanciada.
    /// </summary>
    /// <param name="_dato_">Vector de números flotantes representante del dato.</param>
    /// <returns>Identificador correspondiente a la neurona ganadora (inicia en cero).</returns>
    public int DeterminaBMU(double[] _dato_)
    {
      double d, distancia;
      int id;

      distancia = distanciaMD.Calcula(_dato_, this.red[0, 0].VectorReferencia);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = distanciaMD.Calcula(_dato_, this.red[i, j].VectorReferencia);
          this.red[i, j].Diferencia = this.RestaVectores(_dato_, this.red[i, j].VectorReferencia);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    /// <summary>
    /// Llama al método correspondiente para inicializar los vectores de referencia contenidos en la malla.
    /// </summary>
    /// <param name="_tipoInicioRed_">Indica cómo son inicializados los vectores de referencia, (1 -> aleatorio, 2 -> ceros).</param>
    /// <param name="_dimension_">Dimensión, en común, para los vectores de referencia.</param>
    public void InicializaRed(int _tipoInicioRed_, int _dimension_)
    {
      switch (_tipoInicioRed_)
      {
        case 1: // aleatorio
          this.InicializaRedAleatorio(_dimension_);
          break;
        case 2: // ceros
          this.InicializaRedCeros(_dimension_);
          break;
      }
    }

    /// <summary>
    /// Inicializa todos los vectores de referencia contenidos en la malla con valores dados.
    /// </summary>
    /// <param name="_datos_">Arreglo bidimensionalmente equivalente a la malla con los vectores de referencia.</param>
    public void InicializaRed(double[,][] _datos_)
    {
      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.red[i, j] = new NeuronaSOM(new int[] { i, j }, _datos_[i, j]);
    }

    /// <summary>
    /// Reasigna parámetros de configuración a la malla.
    /// </summary>
    /// <param name="_renglones_">Número de neuronas a lo alto de la malla.</param>
    /// <param name="_columnas_">Número de neuronas a lo ancho de la malla.</param>
    /// <param name="_tipoMalla_">Tipo de red de neuronas por crear (Rectangular o Hexagonal).</param>
    /// <param name="_funcionVecindad_">Función de vecindad por aplicar durante el entrenamiento (Lineal o Sigmoidal).</param>
    /// <param name="_iteracionInicial_">Iteración de inicio de entrenamiento para la nueva malla.</param>
    /// <param name="_iteracionFinal_">Iteración de término del entrenamiento para la nueva malla.</param>
    public void RedimensionaRed(int _renglones_, int _columnas_, int _tipoMalla_, int _funcionVecindad_, int _iteracionInicial_, int _iteracionFinal_)
    {
      double vecindad, s1, s2;
      double[] dato, suma;
      int c, columna, N, cardinalidad, dimension, distancia, i, l, p;

      p = this.renglones - 1;
      this.columnas = _columnas_;
      this.renglones = _renglones_;
      N = this.columnas * this.renglones;
      dimension = this.red[0, 0].VectorReferencia.Length;
      dato = new double[dimension];
      this.redAuxiliar = new NeuronaSOM[this.renglones, this.columnas];
      suma = new double[dimension];

      for (i = 0; i < dimension; i++)
      {
        dato[i] = 0.0;
      }

      for (i = 0; i < this.renglones; i++)
      {
        for (int j = 0; j < this.columnas; j++)
        {
          this.redAuxiliar[i, j] = new NeuronaSOM(new int[] { i, j }, (double[])dato.Clone());
        }
      }

      for (i = 0; i <= p; i += 2)
      {
        this.redAuxiliar[i * 2, i * 2].VectorReferencia = (double[])this.red[i, i].VectorReferencia.Clone();
        this.redAuxiliar[i * 2, i * 2].ConjuntoVoronoi = (ArrayList)this.red[i, i].ConjuntoVoronoi.Clone();
        this.redAuxiliar[i * 2, i * 2].CentroideVoronoi = (double[])this.red[i, i].CentroideVoronoi.Clone();
        this.redAuxiliar[(i * 2) + 1, i * 2].VectorReferencia = (double[])this.red[i + 1, i].VectorReferencia.Clone();
        this.redAuxiliar[(i * 2) + 1, i * 2].ConjuntoVoronoi = (ArrayList)this.red[i + 1, i].ConjuntoVoronoi.Clone();
        this.redAuxiliar[(i * 2) + 1, i * 2].CentroideVoronoi = (double[])this.red[i + 1, i].CentroideVoronoi.Clone();
      }

      this.red = (NeuronaSOM[,])this.redAuxiliar.Clone();
      this.InicializaDistanciasMalla(_tipoMalla_);
      this.iteraciones = _iteracionFinal_ - _iteracionInicial_;
      this.InicializaFuncionVecindad(_funcionVecindad_, _iteracionInicial_, _iteracionFinal_);

      for (i = 1, l = 0; i < this.renglones; i += 2, l++)
      {
        s1 = s2 = 0;
        columna = 0;
        cardinalidad = (c = this.redAuxiliar[i - 1, i].CardinalidadConjuntoVoronoi()) > 0 ? c : 1;
        for (int k = 0; k < N; k++)
        {
          distancia = this.malla.Distancias[l, columna++];
          //EZB 23/Mayo/2008 Revisar vecindad ó la función InicializaFuncionVecindad que altera los valores de vencinda		
          vecindad = this.vecindad[distancia, this.iteraciones - 1];
          s1 = cardinalidad * vecindad;
          s2 += cardinalidad * vecindad;
          suma = this.SumaVectores(suma, this.PorEscalar(s1, this.redAuxiliar[i - 1, i].CentroideVoronoi));
        }
        this.red[i - 1, i].VectorReferencia = this.PorEscalar(1.0 / s2, suma);
      }
    }

    /// <summary>
    /// Reinicia a cero elementos el conjunto de Voronoi asociado a cada neurona.
    /// </summary>
    public void ReiniciaConjuntosVoronoi()
    {
      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.red[i, j].ReiniciaConjuntoVoronoi();
    }

    public double[,][] VectoresReferencia()
    {
      double[,][] aux;

      aux = new double[this.renglones, this.columnas][];

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          aux[i, j] = this.red[i, j].VectorReferencia;

      return aux;
    }

    public double[][] VectoresReferencia(int[] _indices_)
    {
      double[][] aux;
      int longitud, i, j;

      longitud = _indices_.Length;
      aux = new double[longitud][];

      for (int k = 0; k < longitud; k++)
      {
        i = _indices_[k] / this.columnas;
        j = _indices_[k] % this.columnas;
        aux[k] = this.red[i, j].VectorReferencia;
      }

      return aux;
    }

    #endregion
  }
}

