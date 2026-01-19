using System;
using System.Collections;
using System.Text;
using System.IO;
using System.Data;
using SOM.NET;
using SOMViBlioSOM.DistanciaMD;


namespace SOM_Console
{
  public class som_console
  {

    #region Fields
    private SharedData sharedData = null;
    private string[] labels = null;
    private string[] dataLabels = null;
    private int height;
    private int width;
    private int somType;
    private SOM.NET.SOMTrainer somTrainer;
    private int iter;
    private int metric;
    private bool divByMaxNomalization = false;

    #endregion

    #region Constructors
    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName"></param>
    /// <param name="SOMType"></param>
    /// <param name="metricp"></param>
    /// <param name="heightp"></param>
    /// <param name="widthp"></param>
    /// <param name="iterations"></param>
    public som_console(string fileName, int SOMType, int metricp, int heightp, int widthp, int iterations)
    {
      //SOMType 0 to basic, 1 to batch
      metric = metricp;
      height = heightp;
      width = widthp;
      iter = iterations;
      sharedData = SharedData.Instance;
      somType = SOMType;

      readMatrix(fileName);
      if (divByMaxNomalization)
        divByMaxNormalization_Z3(SOM.util.DivByMaxScaler.Instance.name);

      init();
      distancia();
      train();
      saveRefenceVectors("pesos_" + heightp + "x" + widthp + "_" + fileName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="fileName">Data Faile name</param>
    /// <param name="RFFileName">Reference VEctor's file name</param>
    /// <param name="SOMType"></param>
    /// <param name="metricp"></param>
    /// <param name="heightp"></param>
    /// <param name="widthp"></param>
    /// <param name="iterations"></param>
    public som_console(string fileName, string RFFileName, int SOMType, int metricp, int heightp, int widthp, int iterations)
    {
      //SOMType 0 to basic, 1 to batch
      metric = metricp;
      height = heightp;
      width = widthp;
      iter = iterations;
      sharedData = SharedData.Instance;
      somType = SOMType;
      readMatrix(fileName);
      Console.WriteLine("Inicializando ...");
      init();
      Console.WriteLine("Creando instancia de la Distancia ...");

      distancia();
      Console.WriteLine("Inicializando ...");

      loadTrainedVEctors(RFFileName);
      train();
      saveRefenceVectors("pesos_" + heightp + "x" + widthp + "_" + fileName);
    }

    public som_console()
    {
      Console.WriteLine("Parameters");
      Console.WriteLine(" - Data File Name");
      Console.WriteLine(" - SOM Type - 0 for Basic, 1 for Batch");
      printMetrics();
      Console.WriteLine(" - Height");
      Console.WriteLine(" - Width");
      Console.WriteLine(" - Iterations");

    }

    #endregion
    public void printMetrics()
    {
      Console.WriteLine(" - Available metrics");
      Console.WriteLine("     * Canberra: 1");
      Console.WriteLine("     * Euclidiana: 2");
      Console.WriteLine("     * Minkowski 5");
      Console.WriteLine("     * Pearson: 6");
      Console.WriteLine("     * SeparacionAngular: 7");
      Console.WriteLine("     * Discreta: 8");
      Console.WriteLine("     * Infinito: 9");
      Console.WriteLine("     * LInfinito: 11");
      Console.WriteLine("     * FourierDistance: 13");
      Console.WriteLine("     * DTWDistance in R: 14");
      Console.WriteLine("     * DTW_Cost_Function_ndtw: 15");
    }

    private void distancia()
    {
      switch (metric)
      {
        case 1: // canberra
          sharedData.net.somParameters.Distance = Canberra.Instancia;
          Console.WriteLine(" Canberra");
          break;
        case 2: // euclidiana
          sharedData.net.somParameters.Distance = Euclidiana.Instancia;
          Console.WriteLine(" Euclidiana");
          break;
        case 4: // manhattan
          sharedData.net.somParameters.Distance = Manhattan.Instancia;
          break;
        case 5: // minkowski
          sharedData.net.somParameters.Distance = Minkowski.Instancia;
          Console.WriteLine(" Minkowski");
          break;
        case 6: // pearson
          sharedData.net.somParameters.Distance = Pearson.Instancia;
          Console.WriteLine(" Pearson");
          break;
        case 7: // separación angular
          sharedData.net.somParameters.Distance = SeparacionAngular.Instancia;
          Console.WriteLine(" SeparacionAngular");
          break;
        case 8://Discreta
          sharedData.net.somParameters.Distance = Discreta.Instancia;
          Console.WriteLine(" Discreta");
          break;
        case 9://Infinito
          sharedData.net.somParameters.Distance = Infinito.Instancia;
          Console.WriteLine(" Infinito");
          break;
        case 10://Combinada
          sharedData.net.somParameters.Distance = DistanciaCombinada.Instancia;
          break;
        case 11:
          sharedData.net.somParameters.Distance = LInfinito.Instancia;
          Console.WriteLine(" LInfinito");
          break;
        case 13:
          try
          {
            sharedData.net.somParameters.Distance = TSdist_R.newInstance("FourierDistance");
            Console.WriteLine(" Fourier Distance");
          }
          catch (Exception excep)
          {
            Console.WriteLine("Error while creating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
            sharedData.net.somParameters.Distance = Euclidiana.Instancia;
          }
          break;
        case 14:
          try
          {
            sharedData.net.somParameters.Distance = DTW_TSdist.Instancia;
            Console.WriteLine("DTWDistance");
          }
          catch (Exception excep)
          {
            Console.WriteLine("Error while Númerocreating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
            sharedData.net.somParameters.Distance = Euclidiana.Instancia;
          }

          break;
        case 15:
          sharedData.net.somParameters.Distance = DTW_Cost_Function_ndtw.Instancia;

          Console.WriteLine(" DTW_Cost_Function_ndtw");
          break;
        case 17:
          sharedData.net.somParameters.Distance = Ranking.Instancia;
          Console.WriteLine(" ");
          break;

      }
    }

    #region Distance


    #endregion

    private void train()
    {
      if (validateContext())
      {

        DateTime inicio = DateTime.Now;
        somTrainer.preparTraning(iter);

        sharedData.ParallelFor = true;

        somTrainer.Train();

        Console.WriteLine("Finished trainging");

      }
    }


    private bool validateContext()
    {
      if (sharedData.SelectedData.X != null)
      {
        if (sharedData.net != null)
        {
          if (sharedData.net.ne == sharedData.SelectedData.X[0].Length)
          {
            return true;
          }
          else
          {
            Console.WriteLine("The dimension of reference vectors and the data does not correspond");
            return false;
          }
        }
        else
        {
          Console.WriteLine("The net have not been initialized");
          return false;
        }
      }
      else
      {
        Console.WriteLine("There is not data loaded");
        return false;
      }
    }

    private void init()
    {
      Console.WriteLine("Initializing SOM");
      int ne = sharedData.SelectedData.X[0].Length;


      sharedData.initNet(ne, height, width, true, somType);

      hacerHexagonalLaMalla();
      if (somType == 0)
      {
        somTrainer = new SOM.NET.SOMTrainer();
      }
      else if (somType == 1)
      {
        somTrainer = new SOM.NET.Batch.BatchSOMTrainer();
      }

      somTrainer.sharedData = sharedData;

      //sharedData.net.dataStruncture = dataStruncture;
      sharedData.net.ComponentNames = sharedData.SelectedData.ComponentNames;
    }
    private void hacerHexagonalLaMalla()
    {
      //
      float FactorAngulo = (float)Math.Cos(Math.PI / 6);// 30 grados
                                                        //Hacer la red hexagonal
      for (int i = 0; i < sharedData.net.neurons.Length; i++)
      {
        for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
        {
          sharedData.net.neurons[i][j].graphicalPos.x = i * FactorAngulo;
          if (!(i % 2 == 0))
            sharedData.net.neurons[i][j].graphicalPos.y += 0.5f;
        }
      }
    }

    private void readMatrix(string fileName)
    {
      Console.WriteLine("Reading: " + fileName);
      SOM.NET.DataSet tempD = new SOM.NET.DataSet();
      tempD.X = readM_ReadToEnd(fileName);
      tempD.ComponentNames = labels;
      tempD.X_names = dataLabels;

      sharedData.Data.Add(tempD);
      Console.WriteLine("Imported " + sharedData.SelectedData.X.Length + " rows");
    }

    public void divByMaxNormalization_Z3(string normalizerName)
    {
      double[][] normalizedTemp = SOM.util.DivByMaxScaler.Instance.Scale(sharedData.SelectedData.X);     

      sharedData.SelectedData.X = normalizedTemp;
    }


    private void saveRefenceVectors(string fileName)
    {
      double[,][] Vectores = new double[sharedData.net.height, sharedData.net.width][];

      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          Vectores[i, j] = sharedData.net.neurons[i][j].w;
        }
      }

      saveVectors(fileName, Vectores, sharedData.net.height, sharedData.net.width, sharedData.net.ComponentNames);
    }

    /// <summary>
    /// Guarda los datos del arreglo bidimensional
    /// </summary>
    /// <param name="filename">Nombre del archivo</param>
    /// <param name="points">Datos</param>
    private void saveVectors(string filename, double[,][] v, int renglones, int columnas, string[] componentNames)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s;

      //Write component names
      s = componentNames[0];
      for (int i = 1; i < componentNames.Length; i++)
      {
        s += ";" + componentNames[i];
      }
      sw.WriteLine(s);
      for (int m = 0; m < renglones; m++)
      {
        for (int n = 0; n < columnas; n++)
        {
          s = "" + v[m, n][0];
          for (int j = 1; j < v[m, n].Length; j++)
          {
            s += ";" + v[m, n][j];
          }
          sw.WriteLine(s);
        }
      }
      sw.Close();
    }

    /// <summary>
    /// Lee la matriz de datos de entrenamiento
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public double[][] readM_ReadToEnd(string fileName)
    {
      StreamReader objReader = null;

      String file = "";
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {

        file = objReader.ReadToEnd();
        objReader.Close();
        string[] lines = file.Split('\n');

        char separador = ';';
        //Tratar de identificar el separador
        //Leer las etiquetas de la primera linea
        string[] rengTemp = lines[0].Split(separador);
        if (rengTemp.Length == 1)
        {
          //Cambiar de separador
          rengTemp = lines[0].Split(',');
          separador = ',';
        }
        int rows = lines.Length;



        //El `primer elemento no tiene nada
        labels = new string[rengTemp.Length - 1];
        for (int i = 0; i < labels.Length; i++)
        {
          labels[i] = rengTemp[i + 1];
        }

        ArrayList registros = new ArrayList();
        ArrayList labelsA = new ArrayList();

        for (int i = 1; i < lines.Length; i++)
        {
          if (lines[i] != "")
          {
            string[] temp = lines[i].Split(separador);
            labelsA.Add(temp[0]);
            double[] registro = new double[temp.Length - 1];
            for (int j = 0; j < registro.Length; j++)
            {
              registro[j] = Convert.ToDouble(temp[j + 1]);
            }
            registros.Add(registro);
          }
        }

        double[][] reg = new double[registros.Count][];
        dataLabels = new string[labelsA.Count];

        for (int i = 0; i < dataLabels.Length; i++)
        {
          reg[i] = (double[])registros[i];
          dataLabels[i] = (string)labelsA[i];
        }
        return reg;
      }
      return null;
    }


    /// <summary>
    /// Load trained vectors
    /// </summary>
    /// <param name="fileName"></param>
    public void loadTrainedVEctors(string fileName)
    {
      try
      {
        if (sharedData.Data.SelectedDataSet.X != null && sharedData.net != null)
        {
          ArrayList vectors = readTrainedVectors(fileName);
          if (vectors != null)
          {
            //Copy reference vectors to the network
            for (int i = 0; i < sharedData.net.height; i++)
            {
              for (int j = 0; j < sharedData.net.width; j++)
              {
                sharedData.net.neurons[i][j].w = ((double[])vectors[i * sharedData.net.width + j]);
              }
            }
            //Map the data
            sharedData.net.mapData(sharedData.Data.SelectedDataSet.X, sharedData.SelectedData.X_names);

          }
        }
        else
        {
          if (sharedData.Data == null)
          {
            Console.WriteLine("Firts load data, then create a SOM with the desire size", "Missing data");
          }
          else
            Console.WriteLine("Firts create a SOM with the desire size", "Missing SOM");
        }
      }
      catch (Exception ex) { Console.WriteLine("Error opening file \n " + ex.Message); }
    }

    /// <summary>
    /// Lee vectores de una red entrenada
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public ArrayList readTrainedVectors(string fileName)
    {
      StreamReader objReader = null;
      ArrayList vectors = new ArrayList();

      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }

      if (objReader != null)
      {
        string line = "";
        //Read componentes names. This names are not used
        line = objReader.ReadLine();
        while (line != null)
        {
          line = objReader.ReadLine();
          if (line != null)
          {
            string[] temp = line.Split(';');
            double[] vector = new double[temp.Length];
            for (int i = 0; i < temp.Length; i++)
            {
              vector[i] = Convert.ToDouble(temp[i]);
            }
            vectors.Add(vector);
          }
        }
      }
      objReader.Close();

      return vectors;
    }



  }


}
