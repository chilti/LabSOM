using System;
using System.IO;
using System.Collections;
using System.Data;




namespace LabSOM2D.Util
{
	/// <summary>
	/// Summary description for ReadFile.
	/// </summary>
	public class ReadFile
	{
    public string[] cols = null;
		public string[] labels = null;
    public string[] dataLabels = null;
    public double[] dataIndicators = null;
		public ReadFile()
		{
			//
			// TODO: Add constructor logic here
			//
		}
		

		/// <summary>
		/// Lee un archivo y lo devuelve como un string
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public string read(string fileName)
		{
			StreamReader objReader=null;			
			
			//ArrayList strings=null;
			string resultado=null;
			try
			{
				objReader = new StreamReader(fileName);
			}
			catch (Exception er){System.Diagnostics.Debug.WriteLine(er.Message);}
			if (objReader!=null)
			{
				//string line="";
				//strings=new ArrayList();			
				resultado=objReader.ReadToEnd();
				/*
				while(line!=null)
				{
					line=objReader.ReadLine();
					if (line!=null)
						strings.Add(line);
				}*/
			}
			objReader.Close();

			return resultado;
		}

	


		
		
		/// <summary>
		/// Lee la matriz de datos de entrenamiento
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public double[][] readM(string fileName)
		{
			StreamReader objReader=null;			
			ArrayList strings=new ArrayList();		
			try
			{
				objReader = new StreamReader(fileName);
			}
			catch (Exception er){System.Diagnostics.Debug.WriteLine(er.Message);}
			if (objReader!=null)
			{
				string line="";
				line=objReader.ReadLine();
				labels=line.Split(';');
				while(line!=null)
				{
					line=objReader.ReadLine();
					if (line!=null)
						strings.Add(line.Split(';'));
				}
			}
			objReader.Close();
			int rows=strings.Count;
			int cols=((string[])strings[0]).Length;
			double[][] reg=new double[rows][];
			for (int i=0;i<rows;i++)
			{
				string[] temp=(string[])strings[i];
				reg[i]=new double[cols];
				for (int j=0;j<temp.Length;j++)
				{
					reg[i][j]=Convert.ToDouble(temp[j]);
				}
			}
			return reg;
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
                        for (int i = 0; i < temp.Length; i++ )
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
        string[] lines=file.Split('\n');
        int rows = lines.Length;
        
        //Leer las etiquetas de la primera linea
        string[] rengTemp=lines[0].Split(';');
        //El `primer elemento no tiene nada
        labels=new string[rengTemp.Length-1];
        for (int i = 0; i < labels.Length; i++)
        {
          labels[i] = rengTemp[i + 1];
        }
        
        double[][] reg = new double[rows-1][];
        dataLabels = new string[rows - 1];
        for (int i = 0; i < reg.Length; i++)
        {
          string[] temp = lines[i+1].Split(';');
          //El primer elemento es la etiqueta del dato
          reg[i] = new double[temp.Length-1];
          dataLabels[i] = temp[0];

          for (int j = 0; j < reg[i].Length; j++)
          {
            reg[i][j] = Convert.ToDouble(temp[j+1]);
          }
        }
        return reg;
      }
      return null;
    }

    /// <summary>
    /// Lee la matriz de datos de entrenamiento
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public double[][] readM_ReadToEndIndicators(string fileName)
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
        int rows = lines.Length;

        //Leer las etiquetas de la primera linea
        string[] rengTemp = lines[0].Split(';');
        //El `primer elemento no tiene nada
        labels = new string[rengTemp.Length - 1];
        for (int i = 0; i < labels.Length; i++)
        {
          labels[i] = rengTemp[i + 1];
        }

        double[][] reg = new double[rows - 1][];
        
        dataLabels = new string[rows - 1];
        dataIndicators = new double[rows - 1];

        for (int i = 0; i < reg.Length; i++)
        {
          string[] temp = lines[i + 1].Split(';');

          //El primer elemento es la etiqueta del dato
          //el ultimo elemento es el indicador
          reg[i] = new double[temp.Length - 2];

          dataLabels[i] = temp[0];
          dataIndicators[i] = Convert.ToDouble(temp[temp.Length - 1]);

          for (int j = 0; j < reg[i].Length; j++)
          {
            reg[i][j] = Convert.ToDouble(temp[j + 1]);
          }
        }
        return reg;
      }
      return null;
    }

   


    /// <summary>
    /// Lee la matriz de datos de entrenamiento sin las etiquetas
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public double[][] readM2(string fileName)
    {
      StreamReader objReader = null;
      ArrayList strings = new ArrayList();
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        string line = "";
        line = objReader.ReadLine();        
        while (line != null)
        {          
          if (line != null)
            strings.Add(line.Split(';'));
          line = objReader.ReadLine();
        }
      }
      objReader.Close();
      int rows = strings.Count;
      int cols = ((string[])strings[0]).Length;
      double[][] reg = new double[rows][];
      for (int i = 0; i < rows; i++)
      {
        string[] temp = (string[])strings[i];
        reg[i] = new double[cols];
        for (int j = 0; j < temp.Length; j++)
        {
          reg[i][j] = Convert.ToDouble(temp[j]);
        }
      }
      return reg;
    }
		

		/// <summary>
		/// Lee un archivo que contiene las etiquetas de los datos de entrtenamiento
		/// </summary>
		/// <param name="fileName"></param>
		/// <returns></returns>
		public string[] readL(string fileName)
		{
			StreamReader objReader=null;			
			string[] resul=null;
			string line;
			try
			{
				objReader = new StreamReader(fileName);
			}
			catch (Exception er){System.Diagnostics.Debug.WriteLine(er.Message);}
			if (objReader!=null)
			{		
				line=objReader.ReadLine();
				if (line!=null)
					resul=line.Split(';');
			}
			objReader.Close();

			return resul;
		}

    public double[] readLaL(string fileName)
    {
      StreamReader objReader = null;
      string[] resul = null;
      double[] result = null;
      string line;
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        line = objReader.ReadLine();
        if (line != null)
          resul = line.Split(';');
        result = new double[resul.Length];
        for (int i = 0; i < resul.Length; i++)
        {
          result[i] = double.Parse(resul[i]);
        }
      }
      objReader.Close();

      return result;
    }

    /// <summary>
    /// Lee un archivo que contiene lun conjunto de datos con etiquetas para mapear al som
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public ArrayList readLabels(string fileName)
    {
      StreamReader objReader = null;
      ArrayList strings = new ArrayList();
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        string line = "";
        line = objReader.ReadLine();
        while (line != null)
        {
          if (line != null)
            strings.Add(line.Split(';'));
          line = objReader.ReadLine();
        }
      }
      objReader.Close();
      int rows = strings.Count;
      int cols = ((string[])strings[0]).Length-1;
      double[][] reg = new double[rows][];
      string[] lab=new string[rows];
      for (int i = 0; i < rows; i++)
      {
        string[] temp = (string[])strings[i];
        //Leer la etiqueta
        lab[i]=temp[0];
        reg[i] = new double[cols];
        for (int j = 1; j < reg.Length; j++)//El vector esta a partir de la segunda columna
        {
          reg[i][j] = Convert.ToDouble(temp[j]);
        }
      }
      ArrayList res = new ArrayList();
      res.Add(lab);
      res.Add(reg);

      return res;
    }		

		/// <summary>
		/// Guarda los datos del arreglo bidimensional
		/// </summary>
		/// <param name="filename">Nombre del archivo</param>
		/// <param name="points">Datos</param>
		public void savePoints(string filename,double[][] points)
		{		
			StreamWriter sw;
			sw=File.CreateText(filename);
			
			string s="";
			//escribir las columnas
			s="x1";
			for(int i=1;i<points[0].Length;i++)
			{
				s+="x"+(i+1);
			}
			sw.WriteLine(s);

			for (int i=0;i<points.Length;i++)
			{
				s=""+points[i][0];
				for (int j=1;j<points[i].Length;j++)
				{
					s+=";"+points[i][j];
				}
				sw.WriteLine(s);
			}
			sw.Close();
		}

    /// <summary>
    /// Guarda los datos de la lista
    /// </summary>
    /// <param name="listaDeArrayListDeArregloDouble">ArrayList de ArrayList con los vectores</param>
    public void saveData(string filename, ArrayList lista)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);
      string s = "";
      for (int i = 0; i < lista.Count; i++)
      {
        s = ((Object)((ArrayList)lista[i])[0]).ToString();
        for (int j = 1; j < ((ArrayList)lista[i]).Count; j++)
        {
          s += ";" + ((Object)((ArrayList)lista[i])[j]).ToString();
        }
        sw.WriteLine(s);
      }
      sw.Close();
    }

    /// <summary>
    /// Lee la matriz de datos de entrenamiento en el formato SNNS
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public void readM_SNNSData(string fileName)
    {
      StreamReader objReader = null;
      double[][] reg = null;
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
        int rows = lines.Length;

        int NoPatterns = Convert.ToInt32((lines[4].Split(':'))[1].Trim());
        int NoInputUnits = Convert.ToInt16((lines[5].Split(':'))[1].Trim());

        reg = new double[NoPatterns][];
        int PatternCounter = 0;

        for (int i = 7; i < rows; i++)
        {
          if (lines[i].Contains("Input"))//Nuevo dato
          {
            reg[PatternCounter] = new double[NoInputUnits];
            int counter = 1;
            while (!lines[i + counter].Contains("Output"))
            {
              reg[PatternCounter][counter - 1] = Convert.ToDouble(lines[i + counter]);
              counter++;
            }
            i = i + counter - 1;
            PatternCounter++;
          }
        }
        saveConvertedSNNSWithOutOutput(fileName + ".WithOutOut.txt", reg, NoPatterns, NoInputUnits);
      }
           
    }

    /// <summary>
    /// Lee la matriz de datos de entrenamiento en el formato SNNS
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public void readM_SNNSData_WithOutput(string fileName)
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
        int rows = lines.Length;

        int NoPatterns = Convert.ToInt32((lines[4].Split(':'))[1].Trim());
        int NoInputUnits = Convert.ToInt16((lines[5].Split(':'))[1].Trim());
        int NoOutputUnits = Convert.ToInt16((lines[6].Split(':'))[1].Trim());

        double[][] reg = new double[NoPatterns][];
        int PatternCounter = 0;

        for (int i = 7; i < rows; i++)
        {
          if (lines[i].Contains("Input"))//Nuevo dato
          {
            reg[PatternCounter] = new double[NoInputUnits + NoOutputUnits];
            int counter = 1;
            while (!lines[i + counter].Contains("Output"))
            {
              reg[PatternCounter][counter - 1] = Convert.ToDouble(lines[i + counter]);
              counter++;
            }

            //Leer los datos de la salida
            string[] outputTemp = lines[i + counter + 1].Split(' ');
            i = i + counter - 1;
            reg[PatternCounter][counter - 1] = Convert.ToDouble(outputTemp[1]);
            reg[PatternCounter][counter] = Convert.ToDouble(outputTemp[4]);
            PatternCounter++;
          }
        }
        //Guardar datos
        saveConvertedSNNSWithOutput(fileName + ".txt", reg, NoPatterns, NoInputUnits, NoOutputUnits);
      }

    }

    /// <summary>
    /// Guarda los datos del arreglo bidimensional
    /// </summary>
    /// <param name="filename">Nombre del archivo</param>
    /// <param name="points">Datos</param>
    public void saveConvertedSNNSWithOutput(string filename, double[][] points, int NoPatterns, int NoInputU, int NoOutpuU)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);
      string s = "";
     
      //escribir la información de los datos
      sw.WriteLine("No. of patterns : "+ NoPatterns);
      sw.WriteLine("No. of input units : " + NoInputU);
      sw.WriteLine("No. of output units : " + NoOutpuU);

      for (int i = 0; i < points.Length; i++)
      {
        s = "" + points[i][0];
        for (int j = 1; j < points[i].Length; j++)
        {
          s += ";" + points[i][j];
        }
        sw.WriteLine(s);
      }
      sw.Close();
    }

    /// <summary>
    /// Guarda los datos del arreglo bidimensional
    /// </summary>
    /// <param name="filename">Nombre del archivo</param>
    /// <param name="points">Datos</param>
    public void saveConvertedSNNSWithOutOutput(string filename, double[][] points, int NoPatterns, int NoInputU)
    {
      StreamWriter sw;
      sw = File.CreateText(filename);
      string s = "";

      //escribir la información de los datos
      sw.WriteLine("No. of patterns : " + NoPatterns);
      sw.WriteLine("No. of input units : " + NoInputU);
      

      for (int i = 0; i < points.Length; i++)
      {
        s = "" + points[i][0];
        for (int j = 1; j < points[i].Length; j++)
        {
          s += ";" + points[i][j];
        }
        sw.WriteLine(s);
      }
      sw.Close();
    }


	}
}
