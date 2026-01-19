#region créditos
/* 
 * Mary Carmen Trejo Avila.
 * Creado el 19 julio 2006.
 */
#endregion créditos

#region paquetes

using System;
using System.Collections;
//using System.Collections.;
using System.Text;
//using DataSOMining.DP.FuncionesMatematicas;

#endregion paquetes

namespace SOM.NET.somMary
{
  public class SOM
  {
    #region atributos

    /// <summary>
    /// minimo promedio UMatrix
    /// </summary>
    public double minUM;
    /// <summary>
    /// maximo promedio umatrix
    /// </summary>
    public double maxUM;
    /// <summary>
    /// arreglo de neuronas
    /// </summary>
    public int maxFrec;

    public long iter;

    /// <summary>
    /// numero de neuronas de entrada
    /// </summary>
    public int ne;
    /// <summary>
    /// Numero de neuronas de salida
    /// </summary>
    public int ns;


    double[,] vecindades;

    double[,][] diferencias;

    public double[,][] neuronas;

    int columnas, iteraciones, K, renglones, tao, taoMax;

    int[,] distanciasReticula;

    ArrayList entrada;

    ArrayList etiquetasEntrada;

    ArrayList etiquetasId;

    ArrayList[,] etiquetasSalida;

    String metrica, vecindad;

    #endregion atributos

    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public SOM(ArrayList datosNumericos, ArrayList datosAlfabeticos, int ancho, int alto, String distancia, String funcion, int tandas)

    {
      this.columnas = ancho; // ancho de la malla
      this.renglones = alto; // alto de la malla            
      this.diferencias = new double[this.renglones, this.columnas][]; // malla de diferencias de vectores entre el dato de entrada actual y todas las neuronas
      this.etiquetasEntrada = datosAlfabeticos;
      this.etiquetasId = new ArrayList(datosAlfabeticos.Count);
      this.etiquetasSalida = new ArrayList[this.renglones, this.columnas]; // malla de etiquetas asociadas a los vectores de referencia                      
      this.neuronas = new double[this.renglones, this.columnas][]; // malla de neuronas asociadas a los vectores de referencia
      this.iteraciones = tandas;
      this.K = this.renglones * this.columnas;
      this.tao = -1;
      this.taoMax = -1;
      this.distanciasReticula = new int[this.K, this.K]; // matriz de distancias entre todas las neuronas en la retícula
      this.entrada = datosNumericos;
      this.metrica = distancia;
      this.vecindad = funcion;
    }

    #endregion constructores

    #region modificadores de acceso

    public double[,][] _neuronas_
    {
      get { return this.neuronas; }
    }

    public ArrayList[,] _etiquetasSalida_
    {
      get { return this.etiquetasSalida; }
    }

    #endregion modificadores de acceso

    #region métodos / funciones

    public void calcula(double[][] X)
    {
      this.inicializaDatosEntrada(X);
      this.inicializaNeuronas();
      this.inicializaEtiquetado();
      this.inicializaDistanciasEnReticulaA();
      this.inicializaVecindades();
      //	this.entrena();
      //	this.finalizaEtiquetado();
    }

    #endregion métodos / funciones

    #region métodos / funciones (privadas)

    private void actualizaVectoresReferencia(int ganadora, int iteracion)
    {
      double vecindad;
      int columna, renglon, aux;

      columna = 0;

      renglon = ganadora;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
        {
          aux = this.distanciasReticula[renglon, columna++];
          vecindad = this.vecindades[aux, iteracion];
          this.neuronas[i, j] = this.sumaVectores(this.neuronas[i, j], this.porEscalar(vecindad, this.diferencias[i, j]));
        }
    }

    private int determinaBMUCanberra(double[] dato)
    {
      double d, distancia;
      int id;

      distancia = Distancia.Canberra(dato, (double[])this.neuronas[0, 0]);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = Distancia.Canberra(dato, (double[])this.neuronas[i, j]);
          this.diferencias[i, j] = this.restaVectores(dato, this.neuronas[i, j]);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    private int determinaBMUEuclideana(double[] dato)
    {
      double d, distancia;
      int id;

      distancia = Distancia.Euclideana(dato, (double[])this.neuronas[0, 0]);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = Distancia.Euclideana(dato, (double[])this.neuronas[i, j]);
          this.diferencias[i, j] = this.restaVectores(dato, this.neuronas[i, j]);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    private int determinaBMUManhattan(double[] dato)
    {
      double d, distancia;
      int id;

      distancia = Distancia.Manhattan(dato, (double[])this.neuronas[0, 0]);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = Distancia.Manhattan(dato, (double[])this.neuronas[i, j]);
          this.diferencias[i, j] = this.restaVectores(dato, this.neuronas[i, j]);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    private int determinaBMUMinkowski(double[] dato)
    {
      double d, distancia;
      int id;

      distancia = Distancia.Minkowski(dato, (double[])this.neuronas[0, 0], 1);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = Distancia.Minkowski(dato, (double[])this.neuronas[i, j], 1);
          this.diferencias[i, j] = this.restaVectores(dato, this.neuronas[i, j]);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    private int determinaBMUPearson(double[] dato)
    {
      double d, distancia;
      int id;

      distancia = Distancia.Pearson(dato, (double[])this.neuronas[0, 0]);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = Distancia.Pearson(dato, (double[])this.neuronas[i, j]);
          this.diferencias[i, j] = this.restaVectores(dato, this.neuronas[i, j]);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    private int determinaBMUSeparacionAngular(double[] dato)
    {
      double d, distancia;
      int id;

      distancia = Distancia.SeparacionAngular(dato, (double[])this.neuronas[0, 0]);
      id = 0;

      for (int i = 0, k = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++, k++)
        {
          d = Distancia.SeparacionAngular(dato, (double[])this.neuronas[i, j]);
          this.diferencias[i, j] = this.restaVectores(dato, this.neuronas[i, j]);
          if (d < distancia)
          {
            distancia = d;
            id = k;
          }
        }

      return id;
    }

    public void entrena()
    {
      int longitud, bmu;

      longitud = this.entrada.Count;

      switch (this.metrica)
      {
        case "Canberra":
          for (int i = 0; i < this.iteraciones; i++)
            for (int j = 0; j < longitud; j++)
            {
              bmu = this.determinaBMUCanberra((double[])this.entrada[j]);
              this.actualizaVectoresReferencia(bmu, i);
              //this.etiquetasId[j] = bmu;
            }
          break;
        case "Euclideana":
          for (int i = 0; i < this.iteraciones; i++)
            for (int j = 0; j < longitud; j++)
            {
              bmu = this.determinaBMUEuclideana((double[])this.entrada[j]);
              this.actualizaVectoresReferencia(bmu, i);
              //this.etiquetasId[j] = bmu;
            }
          break;
        case "Manhattan":
          for (int i = 0; i < this.iteraciones; i++)
            for (int j = 0; j < longitud; j++)
            {
              bmu = this.determinaBMUManhattan((double[])this.entrada[j]);
              this.actualizaVectoresReferencia(bmu, i);
              //this.etiquetasId[j] = bmu;
            }
          break;
        case "Minkowski":
          for (int i = 0; i < this.iteraciones; i++)
            for (int j = 0; j < longitud; j++)
            {
              bmu = this.determinaBMUMinkowski((double[])this.entrada[j]);
              this.actualizaVectoresReferencia(bmu, i);
              //this.etiquetasId[j] = bmu;
            }
          break;
        case "Pearson":
          for (int i = 0; i < this.iteraciones; i++)
            for (int j = 0; j < longitud; j++)
            {
              bmu = this.determinaBMUPearson((double[])this.entrada[j]);
              this.actualizaVectoresReferencia(bmu, i);
              //this.etiquetasId[j] = bmu;
            }
          break;
        case "Separación Angular":
          for (int i = 0; i < this.iteraciones; i++)
            for (int j = 0; j < longitud; j++)
            {
              bmu = this.determinaBMUSeparacionAngular((double[])this.entrada[j]);
              this.actualizaVectoresReferencia(bmu, i);
              //this.etiquetasId[j] = bmu;
            }
          break;
      }
    }

    private void finalizaEtiquetado()
    {
      int columna, renglon;

      for (int i = 0; i < this.renglones; i++)
        for (int j = 0; j < this.columnas; j++)
          this.etiquetasSalida[i, j] = new ArrayList();

      for (int i = 0; i < this.etiquetasId.Count; i++)
      {
        renglon = (int)this.etiquetasId[i] / this.columnas;
        columna = (int)this.etiquetasId[i] % this.columnas;
        this.etiquetasSalida[renglon, columna].Add(this.etiquetasEntrada[i]);
      }
    }

    /**
        _   _   
      _/ \_/ \_      
     / \_/ \_/ \     
     \_/ \_/ \_/               
                       
     */
    private void inicializaDistanciasEnReticulaA()
    {
      double flag1, flag2;
      int distancia, tmp, x1, y1, x2, y2;

      x1 = y1 = x2 = y2 = 0; // punto inicial = punto final = (0,0)

      for (int i = 0; i < this.K; i++)
      {
        flag1 = y1 % 2; // flag1 = 0 si estoy en columna inicial par
        for (int j = i; j < this.K; j++)
        {
          flag2 = y2 % 2; // flag2 = 0 si estoy en columna final par
          tmp = (int)Math.Sqrt(Math.Pow(y2 - y1, 2));
          distancia = tmp; // movimientos diagonales
          tmp = x1 + (tmp / 2); // misma columna || columnas pares || columnas impares || columna impar -> par
          if (flag1 == 0 && flag2 != 0) // de columna par -> impar
            tmp++; // movimiento parcial horizontalmente
          if (x1 == x2 || tmp > x2) // mismo renglón
            tmp = x2; // movimiento parcial horizontalmente
          distancia += (int)Math.Sqrt(Math.Pow(x2 - tmp, 2)); // movimiento vertical

          this.distanciasReticula[i, j] = distancia;
          this.distanciasReticula[j, i] = distancia;

          x2 += (y2 + 1) / this.columnas;
          y2 = (y2 + 1) % this.columnas;
        }
        x1 += (y1 + 1) / this.columnas;
        y1 = (y1 + 1) % this.columnas;
        x2 = x1;
        y2 = y1;
      }
    }

    /**
      _   _   _ 
     / \_/ \_/ \
     \_/ \_/ \_/
       \_/ \_/
     
     */
    private void inicializaDistanciasEnReticulaB()
    {
      double flag1, flag2;
      int distancia, tmp, x1, y1, x2, y2;

      x1 = y1 = x2 = y2 = 0; // punto inicial = punto final = (0,0)

      for (int i = 0; i < this.K; i++)
      {
        flag1 = y1 % 2; // flag1 = 0 si estoy en columna inicial par
        for (int j = i; j < this.K; j++)
        {
          flag2 = y2 % 2; // flag2 = 0 si estoy en columna final par
          tmp = (int)Math.Sqrt(Math.Pow(y2 - y1, 2));
          distancia = tmp; // movimientos diagonales
          tmp = x1 + (tmp / 2); // misma columna || columnas pares || columnas impares || columna par -> impar
          if (flag1 != 0 && flag2 == 0) // de columna impar -> par
            tmp++; // movimiento parcial horizontalmente
          if (x1 == x2 || tmp > x2) // mismo renglón
            tmp = x2; // movimiento parcial horizontalmente
          distancia += (int)Math.Sqrt(Math.Pow(x2 - tmp, 2)); // movimiento vertical

          this.distanciasReticula[i, j] = distancia;
          this.distanciasReticula[j, i] = distancia;

          x2 += (y2 + 1) / this.columnas;
          y2 = (y2 + 1) % this.columnas;
        }
        x1 += (y1 + 1) / this.columnas;
        y1 = (y1 + 1) % this.columnas;
        x2 = x1;
        y2 = y1;
      }
    }

    private void inicializaEtiquetado()
    {
      for (int i = 0; i < this.etiquetasEntrada.Count; i++)
        this.etiquetasId.Add(-1);
    }

    private void inicializaNeuronas()
    {
      double[] dato;
      int D;
      Random r;

      D = ((double[])this.entrada[0]).Length;
      dato = new double[D];
      r = new Random();

      for (int i = 0; i < this.renglones; i++) // (renglones * columnas) neuronas...            
        for (int j = 0; j < this.columnas; j++)
        {
          for (int k = 0; k < D; k++) // ...con vectores de referencia de dimensión igual a los datos de entrada
            dato[k] = (r.NextDouble() * 10) - 5;
          this.neuronas[i, j] = (double[])dato.Clone();
        }
    }

    private void inicializaDatosEntrada(double[][] X)
    {
      for (int i = 0; i < X.Length; i++)
        entrada.Add(X[i]);
    }

    private void inicializaVecindades()
    {
      double tmp, factor;
      int radio, dMax;

      dMax = this.distanciasReticula[0, this.K - 1]; // NOTA: no se contemplan los radios propuestos por el usuario
      for (int i = 0; i < this.K; i++)
        for (int j = i; j < this.K; j++)
          if (dMax < this.distanciasReticula[i, j])
            dMax = this.distanciasReticula[i, j];
      radio = dMax / 2;
      this.vecindades = new double[dMax + 1, this.iteraciones]; // tabla de vecindades

      switch (vecindad)
      {
        case "Gaussiana":
          for (int i = 0; i <= dMax; i++) // renglón
            for (int j = 1; j <= this.iteraciones; j++) // columna
            {
              tmp = Math.Exp((-Math.Pow(i, 2)) / (2.0 * Math.Pow((-radio * ((j - 1.0) / (this.iteraciones - 1.0))) + radio, 2)));
              if (tmp.Equals(double.NaN))
                tmp = 0.0f;
              factor = 0.95 * (1.0 - (double)(1.0 / (1.0 + Math.Exp(((-1.0) * j) + (this.iteraciones * (0.875))))));
              this.vecindades[i, j - 1] = tmp * factor;
            }
          break;
        case "Lineal":
          for (int i = 0; i <= dMax; i++) // renglón
            for (int j = 1; j <= this.iteraciones; j++) // columna
            {
              tmp = Math.Exp((-Math.Pow(i, 2)) / (2.0 * Math.Pow((-radio * ((j - 1.0) / (this.iteraciones - 1.0))) + radio, 2)));
              if (tmp.Equals(double.NaN))
                tmp = 0.0f;
              factor = 0.95 * ((this.iteraciones - j) / (this.iteraciones - 1.0));
              this.vecindades[i, j - 1] = tmp * factor;
            }
          break;
        case "Sigmoidal en [0,1]":
          break;
        case "Sigmoidal en [-1,1]":
          break;
        case "Unmbral":
          break;
      }
    }

    private double[] porEscalar(double escalar, double[] X)
    {
      double[] Z;
      int longitud;

      longitud = X.Length;
      Z = new double[longitud];

      for (int i = 0; i < longitud; i++)
        Z[i] = X[i] * escalar;

      return Z;
    }

    private double[] restaVectores(double[] X, double[] Y)
    {
      double[] Z;
      int longitud;

      longitud = X.Length;
      Z = new double[longitud];

      if (longitud == Y.Length)
        for (int i = 0; i < longitud; i++)
          Z[i] = X[i] - Y[i];
      else
        return null;

      return Z;
    }

    private double[] sumaVectores(double[] X, double[] Y)
    {
      double[] Z;
      int longitud;

      longitud = X.Length;
      Z = new double[longitud];

      if (longitud == Y.Length)
        for (int i = 0; i < longitud; i++)
          Z[i] = X[i] + Y[i];
      else
        return null;

      return Z;
    }

    #endregion métodos / funciones (privadas)
  }
}
