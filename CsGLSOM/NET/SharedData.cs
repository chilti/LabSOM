using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOM.NET
{
  [Serializable]
  public class SharedData
  {
    /*
      /// <summary>
      /// Arreglo de ejemplos
      /// Normalmente se pasa desde el control principal
      /// por lo que es un apuntador al ar5reglo original
      /// </summary>

    */
    public double[][] X;
    public string[] X_names;
    public String[] ComponentNames = null;

    private DataSets dataSets = null;


    /// <summary>
    /// Objeto que representa la red neuronal 
    /// </summary>
    public NET.Net net = null;

    public string fileName = null;

    /// <summary>
    /// Bandera para saber si se esta en etapa de entrenamiento
    /// </summary>
    public bool training = false;

    /// <summary>
    /// Bandera para saber si se esta continuiando un entrenamiento
    /// </summary>
    public bool continuingTraining = false;

    public SOM.util.Scaler selectedScaler;
    private static SharedData instance = null;
    /// <summary>
    /// 
    /// </summary>
    private bool parallelFor;

    public SharedData()
    {
      dataSets = new DataSets();
      parallelFor = true;
    }

    public static SharedData Instance
    {
      get
      {
        if (instance == null)
          instance = new SharedData();
        return instance;
      }
    }

    public DataSet SelectedData
    {
      get
      {
        if (dataSets != null && dataSets.SelectedDataSet != null)
          return dataSets.SelectedDataSet;
        else
          return null;
      }
    }
    public DataSets Data
    {
      get
      {
        if (dataSets == null)
          dataSets = new DataSets();
        return dataSets;
      }
      set { dataSets = value; }
    }

    /// <summary>
    /// Sets an Gets if parallel version is udsed durong the training
    /// </summary>
    public bool ParallelFor
    {
      get { return parallelFor; }
      set { parallelFor = value; }
    }

    /// <summary>
    /// /
    /// </summary>
    /// <param name="X_"></param>
    /// <param name="X_names_"></param>
    /// <param name="net_"></param>
    public void getReferences(out double[][] X_, out string[] X_names_, out Net net_)
    {
      X_ = SelectedData.X;
      X_names_ = SelectedData.X_names;
      net_ = net;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    private double[] getMaxComponentDataValues()
    {
      double[] maxValue = new double[SelectedData.X[0].Length];
      for (int i = 0; i < SelectedData.X.Length; i++)
      {
        for (int j = 0; j < SelectedData.X[i].Length; j++)
        {
          if (SelectedData.X[i][j] > maxValue[j])
            maxValue[j] = SelectedData.X[i][j];
        }
      }
      return maxValue;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ne"></param>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="random"></param>
    /// <param name="size"></param>
    public void initNet(int ne, int height, int width, bool random, double size)
    {
      if (net != null)
        net = new NET.Net(ne, height, width, random, size, net.somParameters);
      else
        net = new NET.Net(ne, height, width, random, size);

    }
    public void initNet(int ne, int height, int width, bool random)
    {
      if (net != null)
        net = new NET.Net(ne, height, width, random, net.somParameters);
      else
        net = new NET.Net(ne, height, width, random);

    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ne"></param>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="random"></param>
    /// <param name="size"></param>
    /// <param name="type"></param>
    public void initNet(int ne, int height, int width, bool random, double size, int type)
    {
      if (type == 0)
      {
        if (net != null)
          net = new NET.Net(ne, height, width, random, size, net.somParameters);
        else
          net = new NET.Net(ne, height, width, random, size);

      }
      else
      {
        if (net != null)
          net = new NET.Batch.BatchSOM(ne, height, width, random, net.somParameters);
        else
          net = new NET.Batch.BatchSOM(ne, height, width, random);

      }
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="ne"></param>
    /// <param name="height"></param>
    /// <param name="width"></param>
    /// <param name="random"></param>
    /// <param name="type"></param>
    public void initNet(int ne, int height, int width, bool random, int type)
    {
      if (type == 0)
      {
        Console.WriteLine("Basic SOM");
        if (net != null)
          net = new NET.Net(ne, height, width, random, net.somParameters);
        else if (random)
          net = new NET.Net(ne, height, width, random);
        else
          net = new NET.Net(ne, height, width, getMaxComponentDataValues());


      }
      else //if (type == 1) //Executing for batch an som_pak
      {
        Console.WriteLine("Batch SOM");
        if (net != null)
          net = new NET.Batch.BatchSOM(ne, height, width, random, net.somParameters);
        else if (random)
          net = new NET.Batch.BatchSOM(ne, height, width, random);
        else
          net = new NET.Batch.BatchSOM(ne, height, width, getMaxComponentDataValues());

      }

    }

    public void initNet(int ne, int height, int width, int type, double[][][] weigths)
    {
      if (type == 0)
      {
        net = new NET.Net(ne, height, width, weigths);
      }
      else if (type == 1)
      {
        net = new NET.Batch.BatchSOM(ne, height, width, weigths);
      }
    }
  }

  [Serializable]
  public class DataSet
  {

    /// <summary>
    /// Nombre del conjunto de datos
    /// </summary>
    String dataSetName = "No Name";
    /// <summary>
    /// Arreglo de ejemplos
    /// Normalmente se pasa desde el control principal
    /// por lo que es un apuntador al ar5reglo original
    /// </summary>
    public double[][] OriginalData = null;
    private double[][] minMeanMaxOriginalData = null;

    /// <summary>
    /// Arreglo de ejemplos
    /// Normalmente se pasa desde el control principal
    /// por lo que es un apuntador al ar5reglo original
    /// </summary>
    public double[][] Data = null;


    /// <summary>
    /// X mixed
    /// </summary>
    public double[][] X_mixed = null;

    /// <summary>
    /// Arreglo con los nombres de los datos
    /// </summary>
    public string[] X_names;
    /// <summary>
    /// Arreglo cn los nombres de las componentes
    /// </summary>
    public String[] ComponentNames = null;

    public ArrayList X_Normalized = null;

    public ArrayList X_Normalized_Name = null;

    public double[][] X
    {
      get
      {
        if (X_mixed != null)
          return X_mixed;
        else
          return Data;
      }
      set
      { Data = value; }
    }

    /// <summary>
    /// Calcula los valores mínimo, promedio y máximo parada componente en los datos
    /// </summary>
    /// <returns></returns>
    public double[][] MinMeanMaxOriginalData()
    {
      if (minMeanMaxOriginalData == null)
      {
        minMeanMaxOriginalData = new double[OriginalData[0].Length][];

        for (int j = 0; j < OriginalData[0].Length; j++)
        {
          minMeanMaxOriginalData[j] = new double[3];
          minMeanMaxOriginalData[j][0] = double.MaxValue; // Se guardará el mínimo
          minMeanMaxOriginalData[j][1] = 0; // Se guardará el promedio
          minMeanMaxOriginalData[j][2] = double.MinValue;// Se guardará el máximo
        }

        for (int i = 0; i < OriginalData.Length; i++)
        {
          for (int j = 0; j < OriginalData[i].Length; j++)
          {
            // Se guardará el mínimo
            if (OriginalData[i][j] < minMeanMaxOriginalData[j][0])
              minMeanMaxOriginalData[j][0] = OriginalData[i][j];
            // Se guardará el promedio
            minMeanMaxOriginalData[j][1] += OriginalData[i][j];
            // Se guardará el máximo
            if (OriginalData[i][j] > minMeanMaxOriginalData[j][2])
              minMeanMaxOriginalData[j][2] = OriginalData[i][j];

          }
        }
        for (int j = 0; j < OriginalData[0].Length; j++)
        {
          //Dividir por el total apra obtener el primedio 
          minMeanMaxOriginalData[j][1] = minMeanMaxOriginalData[j][1] / OriginalData.Length;
        }
      }

      return minMeanMaxOriginalData;
    }

    public DataSet(string name)
    {
      dataSetName = name;
    }



    public DataSet()
    {

    }
  }

  [Serializable]
  public class DataSets : System.Collections.CollectionBase
  {
    private DataSet selectedDataSet = null;

    #region Properties

    /// <summary>
    /// Gets and sets the selected data set
    /// </summary>
    public DataSet SelectedDataSet
    {
      get { return selectedDataSet; }
      set { selectedDataSet = value; }
    }
    #endregion

    #region Public Methods

    /// <summary>
    /// Adds a set of labels to the collection
    /// </summary>
    /// <param name="labelS">The LabelSet to be added</param>
    public virtual void Add(DataSet dataS)
    {
      this.List.Add(dataS);
      dataS.X_Normalized = new ArrayList();
      dataS.X_Normalized_Name = new ArrayList();
      selectedDataSet = dataS;
    }

    /// <summary>
    /// Remove the first apearence of the specified LAbelSet
    /// </summary>
    /// <param name="labelS">The LAbelSet</param>
    public virtual void Remove(DataSet dataS)
    {
      this.List.Remove(dataS);
    }

    /// <summary>
    /// Returns the LabelSet at this index
    /// </summary>
    /// <param name="index">The index</param>
    /// <returns>The LabelSet at this index</returns>
    public virtual DataSet this[int index]
    {
      get { return (DataSet)this.List[index]; }
    }

    #endregion

  }
}
