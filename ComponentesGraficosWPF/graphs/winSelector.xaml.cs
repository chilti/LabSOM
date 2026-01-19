using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ComponentesGraficosWPF.graphs
{
  /// <summary>
  /// Lógica de interacción para winSelector.xaml
  /// </summary>
  public partial class winSelector : Window
  {
    double[] _data = null;
    public Path lastSelectedPath = null;
    private int NoClusterings = 0;
    private int maxNumClusters;

    public winSelector(double[] data, double[] labels)
    {
      InitializeComponent();
      _data = data;
      //drawRectangles();
    }

    public winSelector(double[] data, int maxNumClustersp)
    {
      InitializeComponent();
      _data = data;
      maxNumClusters = maxNumClustersp;
      //maxNumClusters = 100;
      // drawRectangles();
    }

    private void drawRectangles()
    {
      if (_data != null)
      {
        double maxWidth = areaDibujo.ActualWidth / 2.0;
        double max = getMax();
        double heigthPerRec = areaDibujo.ActualHeight / (NoClusterings + 1);
        int toIterate;
        if (_data.Length > maxNumClusters)
          toIterate = maxNumClusters;
        else
          toIterate = _data.Length;

        for (int i = 2; i < toIterate; i++)//Excluir el primero
        {
          if (_data[i] > 0 && !Double.IsInfinity(_data[i]) && _data[i] != (-1) && _data[i] < 1000)
          {
            RectangleGeometry myRectangleGeometry = new RectangleGeometry();
            Point location = new Point(1.0, heigthPerRec * i);
            Size size = new Size(_data[i] * maxWidth / max, heigthPerRec);
            myRectangleGeometry.Rect = new Rect(location, size);
            Path myPath = new Path();
            myPath.Fill = Brushes.ForestGreen;
            myPath.Stroke = Brushes.Black;
            myPath.StrokeThickness = 1;
            myPath.Data = myRectangleGeometry;
            myPath.Name = "name_" + i;
            myPath.ToolTip = "" + (i + 1);
            myPath.MouseLeftButtonUp += new MouseButtonEventHandler(ellipse1_MouseUp);
            //myPath.MouseLeftButtonUp += new MouseButtonEventHandler();

            areaDibujo.Children.Add(myPath);
          }
        }
        NoClusterings = 0;
      }
    }

    private double getMax()
    {
      double result = double.MinValue;
      int toIterate;
      if (_data.Length > maxNumClusters)
        toIterate = maxNumClusters;
      else
        toIterate = _data.Length;

      for (int i = 2; i < toIterate; i++)//Excluir el primero
      {
        if (_data[i] > result && !double.IsInfinity(_data[i]) && _data[i] < 1000)
        {
          result = _data[i];
        }
        if (_data[i] != (-1) && !double.IsInfinity(_data[i]) && _data[i] < 1000)
          NoClusterings++;
      }


      return result;
    }

    private void Window_SizeChanged_1(object sender, SizeChangedEventArgs e)
    {
      areaDibujo.Children.Clear();
      drawRectangles();
    }

    private void ellipse1_MouseUp(object sender, MouseButtonEventArgs e)
    {
      Path selectedPath = sender as Path;
      selectedPath.Fill = Brushes.Blue;
      if (lastSelectedPath != null)
        lastSelectedPath.Fill = Brushes.ForestGreen;
      if (lastSelectedPath == selectedPath)
        lastSelectedPath = null;
      else
        lastSelectedPath = selectedPath;
    }

    private void btnClose_Click(object sender, RoutedEventArgs e)
    {
      this.Close();
    }
  }
}
