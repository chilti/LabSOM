using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Collections;
using LabSOM2D.Util;

namespace LabSOM2D.Forms
{
  public partial class frmMultiTemporalExtraction : Form
  {
    private string fileName = null;
    private ArrayList componentNames = new ArrayList();
    private string indicatorName;
    private string[] indicatorNames;
    private ArrayList dataLabels = new ArrayList();
    private ArrayList data = new ArrayList();
    private int minYear = int.MaxValue;
    private int maxYear = int.MinValue;
    private char separator;
    private bool extracted = false;

    public frmMultiTemporalExtraction()
    {
      InitializeComponent();
    }


    public string[] ComponentNames
    {
      get
      {
        string[] result = new string[componentNames.Count];
        object[] objs = componentNames.ToArray();
        for (int i = 0; i < result.Length; i++)
        {
          result[i] = (string)objs[i];
        }
        return result;
      }
    }

    public string[] DataLabels
    {
      get
      {
        string[] result = new string[dataLabels.Count];
        object[] objs = dataLabels.ToArray();
        for (int i = 0; i < result.Length; i++)
        {
          result[i] = (string)objs[i];
        }
        return result;
      }
    }

    public double[][] Data
    {
      get
      {
        double[][] result = new double[data.Count][];
        for (int i = 0; i < result.Length; i++)
        {
          result[i] = (double[])data[i];
        }
        return result;
      }
    }

    private void buttonOpenTextFile_Click(object sender, EventArgs e)
    {
      DialogResult result = openFileDialog1.ShowDialog(this);
      if (result.Equals(DialogResult.OK))
      {
        listView1.Items.Clear();
        fileName = openFileDialog1.FileName;
        readFilePreview();
      }
    }

    /// <summary>
    /// Lee las primeras 10 lineas del archivo 
    /// </summary>
    /// <param name="fileName"></param>
    private void readFilePreview()
    {
      StreamReader objReader = null;
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        string line = "";
        for (int i = 0; i < 10; i++)
        {
          line = objReader.ReadLine();
          if (line != null)
          {
            listView1.Items.Add(line);
          }
        }
      }
      objReader.Close();
    }

    /// <summary>
    /// Read the entire file to find the max and min year
    /// </summary>
    private void findMinMaxYear()
    {
      StreamReader objReader = null;
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        int componentIndex = (int)numericUpDownTemporalLabels.Value;
        string line = objReader.ReadLine();
        line = objReader.ReadLine();
        while (line != null)
        {
          string[] temp = line.Split(separator);
          int currY = 0;
          try
          {
            currY = int.Parse(temp[componentIndex].Trim());
          }
          catch (Exception ed) { MessageBox.Show("" + temp[componentIndex]); }

          if (currY < minYear)
            minYear = currY;
          if (currY > maxYear)
            maxYear = currY;

          line = objReader.ReadLine();
        }
        objReader.Close();
        for (int i = minYear; i <= maxYear; i++)
          componentNames.Add("" + i);
      }
    }


    private void extractData()
    {

      StreamReader objReader = null;
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        string line = "";
        line = objReader.ReadLine();

        int labelIndex = (int)numericUpDownDataLabels.Value;
        int componentIndex = (int)numericUpDownTemporalLabels.Value;
        int dataIndex = (int)numericUpDownTemporalData.Value;
        string currentDatum = "";
        bool firstData = true;
        int lengthYearsArray = maxYear - minYear + 1;
        double[] dataRow = null;
        dataLabels = new ArrayList();
        data = new ArrayList();

        //Read indicator name
        string[] temp = line.Split(separator);
        indicatorName = temp[dataIndex];

        line = objReader.ReadLine();
        while (line != null)
        {
          temp = line.Split(separator);

          if (currentDatum != temp[labelIndex])
          {
            //Add data
            if (dataRow != null)
            {
              data.Add(dataRow);
              dataLabels.Add(currentDatum);
              if (firstData)
              {
                listView2.Items.Add(makeString(componentNames.ToArray()));
                firstData = false;
              }
              string dataTemp = currentDatum + makeString(dataRow);
              listView2.Items.Add(dataTemp);
            }
            currentDatum = temp[labelIndex];
            dataRow = new double[lengthYearsArray];
          }

          //Year of the current data
          int currY = int.Parse(temp[componentIndex]);


          //Add data to the corresponding year
          try
          {
            dataRow[currY - minYear] = double.Parse(temp[dataIndex]);
          }
          catch (Exception ex)
          {
            Console.WriteLine(temp[dataIndex]);
            dataRow[currY - minYear] = 0;
          }
          line = objReader.ReadLine();
        }
        //Add last Row
        data.Add(dataRow);
        dataLabels.Add(currentDatum);
        string dataTemp2 = currentDatum + makeString(dataRow);
        listView2.Items.Add(dataTemp2);

      }
      objReader.Close();
    }


    ArrayList objects = null;
    private void extractDataNormalize()
    {
      objects = new ArrayList();
      StreamReader objReader = null;
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {
        string line = "";
        line = objReader.ReadLine();
        //Read indicator names in the first line
        indicatorNames = line.Split(separator);
        string[] temp;

        int labelIndex = (int)numericUpDownDataLabels.Value;
        int yearIndex = (int)numericUpDownTemporalLabels.Value;

        objects.Add(new ArrayList());
        int currentObjectIndex = 0;

        bool starting = true;
        int lengthYearsArray = maxYear - minYear + 1;
        int lastYear = minYear;

        line = objReader.ReadLine();

        string lasttLabel = "";
        while (line != null)
        {
          //Split line to get a new object
          temp = line.Split(separator);
          int rowYear = int.Parse(temp[yearIndex]);
          string currentLabel = temp[labelIndex];

          if (starting)
          {
            lasttLabel = currentLabel;
            starting = false;
          }

          if (lasttLabel != currentLabel)
          {
            objects.Add(new ArrayList());
            currentObjectIndex++;
            //Add year to the label
            temp[labelIndex] = "" + rowYear + "_" + temp[labelIndex];
            //Add row to the list
            ((ArrayList)objects[currentObjectIndex]).Add(temp);
          }
          else
          {
            //Add year to the label
            temp[labelIndex] = "" + rowYear + "_" + temp[labelIndex];
            //Add row to the list
            ((ArrayList)objects[currentObjectIndex]).Add(temp);
          }

          lasttLabel = currentLabel;
          line = objReader.ReadLine();
        }
        if (checkBox1.Checked)
          normalizeByMax();
      }
      objReader.Close();
    }

    private void normalizeByMax()
    {
      int indicatorStartIndex = (int)numericUpDownTemporalData.Value;
      foreach (ArrayList obj in objects)
      {
        if (obj.Count > 0)
        {
          //Max ob the object
          double[][] maxmins = Maxs(obj);
          //Normalize
          foreach (string[] row in obj)
          {
            for (int i = 0; i < maxmins[1].Length; i++)
            {
              if (maxmins[1][i] != 0)
              {
                double d = double.Parse(row[i + indicatorStartIndex]);
                double dif = maxmins[1][i] - maxmins[0][i];
                if (checkBoxDivByMaxç.Checked)
                  row[i + indicatorStartIndex] = "" + (d) / (maxmins[1][i]);//Max in 1 position, min y 0 position
                else
                  row[i + indicatorStartIndex] = "" + (d - maxmins[0][i]) / (dif);
              }
            }
          }
        }
      }

    }

    private double[][] Maxs(ArrayList obj)
    {
      int indicatorStartIndex = (int)numericUpDownTemporalData.Value;
      double[][] result;
      string[] tempData = (string[])obj[0];
      int noIndicators = tempData.Length - indicatorStartIndex;
      result = new double[2][];
      result[0] = new double[noIndicators];
      result[1] = new double[noIndicators];
      for (int i = indicatorStartIndex; i < tempData.Length; i++)
      {
        double min = double.MaxValue;
        double max = double.MinValue;
        foreach (string[] row in obj)
        {
          double d = double.Parse(row[i]);
          if (d < min)
            min = d;
          if (d > max)
            max = d;
        }
        result[0][i - indicatorStartIndex] = min;
        result[1][i - indicatorStartIndex] = max;
      }
      return result;
    }



    private string makeString(double[] objs)
    {
      string result = "";
      foreach (double obj in objs)
      {
        result = result + "," + obj;
      }
      return result;
    }

    private string makeString(object[] objs)
    {
      string result = "";
      foreach (object obj in objs)
      {
        result = result + "," + obj;
      }
      return result;
    }

    private void buttonExtract_Click(object sender, EventArgs e)
    {
      separator = char.Parse(textBox1.Text);
      listView2.Items.Clear();
      findMinMaxYear();
      extractData();
      extracted = true;
    }

    private void buttonSaveExtracted_Click(object sender, EventArgs e)
    {

      string fileName = openFileDialog1.FileName.Split('.')[0] + " " + indicatorName;
      saveFileDialog1.FileName = fileName;
      if (extracted && saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
      {
        (new ReadSavePoints()).saveData(saveFileDialog1.FileName, ComponentNames, DataLabels, Data, checkBoxTranspose.Checked);
      }

    }

    private void button1_Click(object sender, EventArgs e)
    {
      if (fileName == null)
        buttonOpenTextFile_Click(sender, e);
      if (fileName != null)
      {
        separator = char.Parse(textBox1.Text);
        listView2.Items.Clear();
        findMinMaxYear();
        extractDataNormalize();
        if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
        {
          (new ReadSavePoints()).SaveDataWithComma(saveFileDialog1.FileName, indicatorNames, objects);
        }
      }
    }
  }
}