using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Drawing;

namespace LabSOM2D.Reports
{
  public partial class compWdReportTrained : Component
  {
    private LabSOM2D.projectSOM proSOM = null;
    public compWdReportTrained()
    {
      InitializeComponent();
    }

    public compWdReportTrained(IContainer container)
    {
      container.Add(this);

      InitializeComponent();
    }
    
    public void makeReport(LabSOM2D.projectSOM proS, Bitmap[] imagesToInsert)
    {
      proSOM = proS;
      //Negritas
      compWordDocument.changeBold();
      compWordDocument.addText("Reporte generado por LabSOM");
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Ficha de Experimento");
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Nombre del proyecto: ");
      compWordDocument.changeBold();//Normal
      compWordDocument.addText("" + proSOM.projectName);

      compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Algoritmo: "+proSOM.SOMTrainer.algorithm);
      compWordDocument.addNewParagraphJustified();
      if (proSOM.Net.randomVector)
      {
        compWordDocument.addText("Configuración inicial de vectores de referencia: Aleatorios");
        compWordDocument.addNewParagraphJustified();
      }
      else
      {
        compWordDocument.addText("Configuración inicial de vectores de referencia: Cero");
        compWordDocument.addNewParagraphJustified();
      }
      compWordDocument.addText("Conjunto de datos"); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Estructura: " + proSOM.Net.dataStruncture); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     No. de puntos: " + proSOM.X.Length); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Numero de iteraciones: " + proSOM.Net.iter); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Numero de Neuronas"); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     NE: " + proSOM.Net.ne); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     NS: " + proSOM.Net.ns); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Alpha"); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Alpha inicial: " + proSOM.Net.somParameters.alfaMaxValue); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Alpha final: " + proSOM.Net.somParameters.alfaValueToChange); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Tiempo de cambio: " + proSOM.Net.somParameters.alfaTimeToChange); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Sigma"); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Radio inicial: " + proSOM.Net.somParameters.initialRadius); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Radio final: " + proSOM.Net.somParameters.radiusAfterChange); compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("     Tiempo de cambio: " + proSOM.Net.somParameters.sigmaTimeToChange); compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Imagen de la red entrenada: "); compWordDocument.addNewParagraphJustified();
      System.Windows.Forms.Clipboard.SetDataObject(imagesToInsert[0]);
      compWordDocument.pasteClipBord();
      compWordDocument.addText("Error de Cuantización: "); compWordDocument.addNewParagraphJustified();
      System.Windows.Forms.Clipboard.SetDataObject(imagesToInsert[1]);
      compWordDocument.pasteClipBord();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Mapa U-Matrix: "); compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();

      System.Windows.Forms.Clipboard.SetDataObject(imagesToInsert[2]);
      compWordDocument.pasteClipBord();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addText("Mapas de componentes: "); compWordDocument.addNewParagraphJustified();
      for (int i = 0; i < (imagesToInsert.Length - 3); i++)
      {
        System.Windows.Forms.Clipboard.SetDataObject(imagesToInsert[i+3]);
        compWordDocument.pasteClipBord();
        compWordDocument.addNewParagraphJustified();
        compWordDocument.addNewParagraphJustified();
      }
      compWordDocument.addNewParagraphJustified();
      compWordDocument.addNewParagraphJustified();
       compWordDocument.addText("Nombre del archivo donde se guardó el proyecto: " + proSOM.fileProjectName); compWordDocument.addNewParagraphJustified();
      
      
    }

  }
}
