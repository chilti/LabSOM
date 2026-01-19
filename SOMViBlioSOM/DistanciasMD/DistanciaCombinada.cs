using System;
using System.Collections.Generic;
using System.Collections;
using System.Text;

namespace SOMViBlioSOM.DistanciaMD
{
  /// <summary>
  /// Esta clase implementa el calcula de una distancia combinada. Recibe como parámetros un conjunto 
  /// de distancias (instancias de las distancias) con un conjunto de componentes asociadas
  /// </summary>
  [Serializable]
  public class DistanciaCombinada : DistanciaMD
  {

    /// <summary>
    /// Garantiza una sola instancia.
    /// </summary>
    public static DistanciaCombinada instancia = null;

    public DistanciaCombinada()
    {
      NombreDistancia = "DistanciaCombinada";
    }

    private ArrayList distanciasDiscretasSelecc = null;

    /// <summary>
    /// Arreglo de distancias discretas seleccionadas como objetos DistanciaYComponentes
    /// </summary>
    public ArrayList DistanciasDiscretasSelecc
    {
      get { return distanciasDiscretasSelecc; }
      set { distanciasDiscretasSelecc = value; }
    }

    private ArrayList distanciasSeleccionadas = null;

    /// <summary>
    /// Arreglo de distancias continuas seleccionadas como objetos DistanciaYComponentes
    /// </summary>
    public ArrayList MetricasSeleccionadas
    {
      get { return distanciasSeleccionadas; }
      set { distanciasSeleccionadas = value; }
    }

    /// <value>Instancia acceso público de obtención para <c>instancia</c>.</value>
    /// <summary>
    /// <see cref="instancia"/>.
    /// </summary>
    public static DistanciaCombinada Instancia
    {
      get
      {
        if (instancia == null)
          instancia = new DistanciaCombinada();
        return instancia;
      }
    }

    public override DistanciaMD newInstance()
    {
      return new DistanciaCombinada();
    }



    /// <summary>
    /// Calcula la distancia Euclidiana entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_)
    {
      //Aqui se van a sumar las distancias
      double resultado = 0;

      //Calcular las distancias
      for (int i = 0; i < distanciasSeleccionadas.Count; i++)
      {
        //Extraer la distancia que sigue
        DistanciaYComponentes temp_distComp = (DistanciaYComponentes)distanciasSeleccionadas[i];
        //Usando la metrica, calcualar la distancia parcial
        resultado += temp_distComp.Calcula(_X_, _Y_);
      }

      /*Si se selecciono la opcion Escalar discreta en la ventana en la que se combinan las metricas, 
      *se ejecuta el código siguiente. 
      * */
      if (distanciasDiscretasSelecc.Count > 0)
      {
        double tempD = 0;
        //Sumar las distancias discretas selccionadas. 
        foreach (DistanciaYComponentes distanDis in distanciasDiscretasSelecc)
        {
          tempD += distanDis.Calcula(_X_, _Y_);
        }

        //Se multiplica la suma de las distancias no discretas con las discretas (ver como se eleva la exponencial e )
        resultado = resultado * Math.Exp(tempD / distanciasDiscretasSelecc.Count);
      }

      return resultado;
    }

    /// <summary>
    /// Calcula la distancia Euclidiana entre dos vectores de números flotantes.
    /// </summary>
    /// <param name="_X_">Primer vector de números flotantes.</param>
    /// <param name="_Y_">Segundo vector de números flotantes.</param>
    /// <returns>Flotante con la distancia Euclidiana obtenida, -1 en caso de que los vectores no sean del mismo tamaño.</returns>
    public override double Calcula(double[] _X_, double[] _Y_, ArrayList componentesDefinidas)
    {
      double tmp = 0;

      for (int i = 0; i < distanciasSeleccionadas.Count; i++)
      {
        //Extraer la distancia que sigue
        DistanciaYComponentes temp_distComp = (DistanciaYComponentes)distanciasSeleccionadas[i];
        //Usando la metrica, calcualar la distancia parcial
        tmp += temp_distComp.Calcula(_X_, _Y_);
      }

      return tmp;
    }
  }
  [Serializable]
  public class DistanciaYComponentes
  {
    private DistanciaMD distancia = null;
    private double peso = 1;
    private ArrayList componentesAsociadas = null;
    private string nombreDistancia = null;

    public DistanciaYComponentes()
    {

    }

    public DistanciaYComponentes(DistanciaMD dis, double pes)
    {
      distancia = dis;
      peso = pes;
      componentesAsociadas = new ArrayList();
    }

    public DistanciaYComponentes(DistanciaMD dis, double pes, string nombre)
    {
      distancia = dis;
      peso = pes;
      componentesAsociadas = new ArrayList();
      nombreDistancia = nombre;
    }

    /// <summary>
    /// Nombre de la distancia
    /// </summary>
    public string NombreDistancia
    {
      get { return nombreDistancia; }
      set { nombreDistancia = value; }
    }
    /// <summary>
    /// Instancia de la métrica
    /// </summary>
    public DistanciaMD Distancia
    {
      get { return distancia; }
      set { distancia = value; }
    }
    /// <summary>
    /// En este arreglo se guardan las componentes asociadas a la metrica        
    /// </summary>
    public ArrayList ComponentesAsociadas
    {
      get { return componentesAsociadas; }
      set { componentesAsociadas = value; }
    }



    /// <summary>
    /// Calcula la distancia y la pesa
    /// </summary>
    /// <param name="_X_"></param>
    /// <param name="_Y_"></param>
    /// <returns></returns>
    public double Calcula(double[] _X_, double[] _Y_)
    {
      return distancia.Calcula(_X_, _Y_, componentesAsociadas) * peso;
    }

    public double Peso
    {
      get { return peso; }
      set { peso = value; }
    }
  }

}
