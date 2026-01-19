using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections;

namespace ComponentesGraficosWPF
{
  /// <summary>
  /// Interaction logic for UCtrlBarraComponentes.xaml
  /// </summary>
  public partial class UCtrlBarraComponentes : UserControl
  {
    private int barType = 0;

    private Color minGrayColor = Colors.LightGray;
    private Color maxGrayColor = Colors.DarkGray;
    private Color red = Colors.Red;
    private Color middle = Colors.Yellow;
    private Color green = Colors.Green;
    

    private double Stop = -1.0;

    public UCtrlBarraComponentes()
    {
      InitializeComponent();

      redibujaRectangulo(0, 0.5);
      red.A = 255;
      green.A = 255;
    }

    public void showBar(bool sB)
    {
      rectangulo.IsEnabled = sB;
    }

    public void setRG(Color red_,  Color green_)
    {
      red = red_;
      green = green_;
    }

    public void setRG(Color red_,Color middle_, Color green_)
    {
      red = red_;
      middle = middle_;
      green = green_;
    }

    public void setMinMayGray(Color minGray, Color maxGray)
    {
      minGrayColor = minGray;
      maxGrayColor = maxGray;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="type"></param>
    public void redibujaRectangulo(int type, double stop)
    {
      barType = type;
      if (type == 0)//Verde - Amarillo - Rojp
      {

        Stop = (1 - stop);
        LinearGradientBrush gradienteLinealHorizontal = new LinearGradientBrush();
        gradienteLinealHorizontal.StartPoint = new Point(1, 1);
        gradienteLinealHorizontal.EndPoint = new Point(0, 1);


        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(red, 0));
        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(middle, Stop));
        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(green, 1));

        rectangulo.Fill = gradienteLinealHorizontal;
      }
      else if (type == 1)
      {
        LinearGradientBrush gradienteLinealHorizontal = new LinearGradientBrush();
        gradienteLinealHorizontal.StartPoint = new Point(1, 1);
        gradienteLinealHorizontal.EndPoint = new Point(0, 1);


        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(Colors.Red, 0));
        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(Colors.Yellow, 1));


        rectangulo.Fill = gradienteLinealHorizontal;
      }
      else if (type == 2)
      {
        LinearGradientBrush gradienteLinealHorizontal = new LinearGradientBrush();
        gradienteLinealHorizontal.StartPoint = new Point(1, 1);
        gradienteLinealHorizontal.EndPoint = new Point(0, 1);


        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(minGrayColor, 0));
        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(maxGrayColor, 1));


        rectangulo.Fill = gradienteLinealHorizontal;
      }
      else if (type == 3)
      {
        LinearGradientBrush gradienteLinealHorizontal = new LinearGradientBrush();
        gradienteLinealHorizontal.StartPoint = new Point(1, 1);
        gradienteLinealHorizontal.EndPoint = new Point(0, 1);


        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(green, 0));
        gradienteLinealHorizontal.GradientStops.Add(new GradientStop(red, 1));//Se utiliza la variable green, pero en realidad se envia un color amarillo


        rectangulo.Fill = gradienteLinealHorizontal;
      }

    }



    private void UserControl_SizeChanged(object sender, SizeChangedEventArgs e)
    {
      if (Stop == -1.0)
        redibujaRectangulo(barType, 0.5);
      else
        redibujaRectangulo(barType, Stop);
    }
  }
}
