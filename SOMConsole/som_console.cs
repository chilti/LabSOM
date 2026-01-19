using SOM.NET;
using SOMViBlioSOM.DistanciaMD;
using System;
using System.Collections;
using System.IO;
using System.Text.Json;


namespace SOMConsole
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
    SOM.NET.Mapas.Mapas mapas;
    string dataFileName;
    #endregion

    #region Constructors
    public som_console(string fileName, int SOMType, int metricp, int heightp, int widthp, int iterations)
    {
      dataFileName= fileName;
      //SOMType 0 to basic, 1 to batch
      metric = metricp;
      height = heightp;
      width = widthp;
      iter = iterations;
      sharedData = SharedData.Instance;
      somType = SOMType;
      
      readMatrix(fileName);
      //Normalizar los datos
      divByMaxNormalization_Z3(SOM.util.DivByMaxScaler.Instance.name, fileName);
      //Inicializar la red neuronal
      init();
      //Crear instancia del objeto distancia
      distancia();
      // Ejecutar el entrenamiento
      train();  
      //Salvar los pesos de la red entrenada
      saveRefenceVectors(fileName+".pesos_" + heightp + "x" + widthp + ".txt");
      //Crear valores de los mapas de componentes y guardarlos en archivos
      createAnSaveComponentsMapsValues(fileName);
      //crear valores de la umatrix y guardarlos
      createAndSaveUMatrix(fileName);
      saveSOMJson(fileName);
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



    #region Normalización
       
    public void divByMaxNormalization_Z3(string normalizerName, string fileName)
    {
      double[][] normalizedTemp = SOM.util.DivByMaxScaler.Instance.Scale(sharedData.SelectedData.X);
      sharedData.SelectedData.X_Normalized.Add(normalizedTemp);
      sharedData.SelectedData.X_Normalized_Name.Add(normalizerName);
      SOM.NET.SharedData.Instance.selectedScaler = SOM.util.DivByMaxScaler.Instance;
      sharedData.SelectedData.X = normalizedTemp;

      Console.WriteLine("Saving normalized data. Div by max ."+ fileName + "_divByMax.txt");
      labels = sharedData.Data.SelectedDataSet.ComponentNames;
      dataLabels = sharedData.Data.SelectedDataSet.X_names;

      saveMatriz(fileName + "_divByMax.txt", sharedData.Data.SelectedDataSet.X);
    }

    #endregion


    #region Distance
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
            Console.WriteLine("Error while creating distance dependent on R \n \n" + excep.Message + " \n \n" + excep.StackTrace);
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

    #endregion


    #region Init_and_Train

    private void train()
    {
      if (validateContext())
      {

        DateTime inicio = DateTime.Now;
        Console.WriteLine("Prepair trainning");
        somTrainer.preparTraning(iter);

        sharedData.ParallelFor = true;
        Console.WriteLine("Start trainning");
        somTrainer.Train();

        Console.WriteLine("Finished trainning");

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

    #endregion


    #region Maps

    private void createAndSaveUMatrix(string fileName)
    {
      mapas = new SOM.NET.Mapas.Mapas(sharedData.net, (sharedData.net.somParameters.Distance));
      double[][] um = UMatrixArray();
      Console.WriteLine("Saving UMAtrix values");
      saveComponentValues(fileName+"UMatrixValues.txt", um);
    }

    public double[][] UMatrixArray()
    {
      double[][] valoresColores = mapas.ValoresUMatrix;
      double minUM = mapas.net.minUM;
      double maxUM = mapas.net.maxUM;
      double dif = maxUM - minUM;

      for (int i = 0; i < valoresColores.Length; i++)
      {

        for (int j = 0; j < valoresColores[i].Length; j++)
        {
          valoresColores[i][j] = ((valoresColores[i][j] - minUM) / dif);
          //Voltear los valores
          valoresColores[i][j] = Math.Abs(valoresColores[i][j] - 1);
        }
      }
      return valoresColores;
    }


    private void createAnSaveComponentsMapsValues(string fileName)
    {
      for (int i = 0; i < sharedData.net.ComponentNames.Length; i++)
      {
        double[][] compValues = getComponentValuesM(i);
        string s = sharedData.SelectedData.ComponentNames[i];
        string fileN = "ComponenteValues_"+s.Remove(s.Length - 1) + ".txt";
        Console.WriteLine("Saving values of componente: " + fileN);        
        saveComponentValues(fileName+fileN, compValues);        
      }
    }

    private double[][] getComponentValuesM(int noComponente)
    {
      double[][] result = new double[sharedData.net.neurons.Length][];

      for (int i = 0; i < sharedData.net.neurons.Length; i++)
      {
        result[i] = new double[sharedData.net.neurons[i].Length];
        for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
        {
          result[i][j] = sharedData.net.neurons[i][j].w[noComponente];
        }
      }
      result = getScaled(result, noComponente);
      return result;
    }

    private double[][] getScaled(double[][] result, int noComponente)
    {
      result = SOM.util.DivByMaxScaler.Instance.Inverse_scale(result, noComponente);      
      return result;
    }

    #endregion


    #region

    private void saveSOMJson(string fileName)
    {
      sharedData.net.mapLabels(sharedData.Data.SelectedDataSet.Data, sharedData.Data.SelectedDataSet.X_names);

      var options = new JsonSerializerOptions { WriteIndented = true };
      string jsonString = JsonSerializer.Serialize(sharedData.net, options);      

      StreamWriter sw;
      sw = File.CreateText(fileName+"_labels.json");
      sw.Write(jsonString);
      sw.Close();

      //for (int i = 0; i < sharedData.net.neurons.Length; i++)
      //{
      //  for (int j = 0; j < sharedData.net.neurons[i].Length; j++)
      //  {
      //    if (sharedData.net.neurons[i][j].mapedLabels.Count > 0) //Tiene etiquetas
      //    {
      //      string jsonString = JsonSerializer.Serialize<Neuron>(sharedData.net.neurons[i][j], options);
      //      Console.WriteLine(jsonString);
      //    }
      //  }
      //}

    }

    #endregion


    #region Leer_y_Guardar

    private void readMatrix(string fileName)
    {
      Console.WriteLine("Reading: " + fileName);
      SOM.NET.DataSet tempD = new SOM.NET.DataSet();
      tempD.X = readM_ReadToEnd(fileName);
      tempD.ComponentNames = labels;
      tempD.X_names = dataLabels;
      sharedData.Data.Add(tempD);
      Console.WriteLine("Imported " + sharedData.SelectedData.X.Length + " rows");
      Console.WriteLine(""+ tempD.ComponentNames.Length);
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
      sw.Write(s);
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

    private void saveComponentValues(string fileName, double[][] values)
    {
      StreamWriter sw;
      sw = File.CreateText(fileName);

      for (int i = 0; i < sharedData.net.height; i++)
      {
        for (int j = 0; j < sharedData.net.width; j++)
        {
          sw.WriteLine(""+ values[i][j]);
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
    /// Salvar matris. Primero estableces las variables labels y dataLabels
    /// </summary>
    /// <param name="filename"></param>
    /// <param name="points"></param>
    public void saveMatriz(string filename, double[][] points)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);

      string s = "";
      //escribir las columnas
      s = "Matriz";
      for (int i = 0; i < labels.Length; i++)
      {
        s += ";" + labels[i];
      }
      sw.Write(s);
      for (int i = 0; i < points.Length; i++)
      {
        s = dataLabels[i];
        for (int j = 0; j < points[i].Length; j++)
        {
          s += ";" + points[i][j];
        }
        if (i== (points.Length - 1))
          sw.Write(s);
        else
          sw.WriteLine(s);
      }
      sw.Close();
    }

    #endregion

  }


}
