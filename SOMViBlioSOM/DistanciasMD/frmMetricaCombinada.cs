using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace SOMViBlioSOM.DistanciaMD
{
  public partial class frmMetricaCombinada : Form
  {
    /// <summary>
    /// Array de objetos DistanciaYComponentes
    /// </summary>
    private ArrayList metricasSeleccionadas = null;
    private ArrayList metricasDiscretasSelecc = null;

    /// <summary>
    /// Componentes de los datos que el usuario puede seleccionar. Es un parametro pasado por el constructor
    /// </summary>
    private object[] componentes = null;
    /// <summary>
    /// Este contador sirve para agregar la msima metrica mas de una vez
    /// </summary>
    int contadorMetricasAgregadas = 0;

    //public event CancelEventHandler Closing;

    public frmMetricaCombinada()
    {
      InitializeComponent();
    }

    public frmMetricaCombinada(object[] componentes_)
    {
      InitializeComponent();
      metricasSeleccionadas = new ArrayList();
      metricasDiscretasSelecc = new ArrayList();
      listBoxComponentes.Items.AddRange(componentes_);
      componentes = componentes_;
    }

    public frmMetricaCombinada(object[] componentes_, DistanciaMD distanciaMD)
    {
      InitializeComponent();
      metricasSeleccionadas = new ArrayList();
      metricasDiscretasSelecc = new ArrayList();
      listBoxComponentes.Items.AddRange(componentes_);
      componentes = componentes_;
      seleccionaConestaMetrica(distanciaMD);
    }

    #region Propiedades
    /// <summary>
    /// Conjunto de metricas seleccionadas por el usuario. Dentro lleva instancias de DiastanciasYMetricas
    /// </summary>
    public ArrayList MetricasSeleccionadas
    {
      get { return metricasSeleccionadas; }
    }

    public ArrayList MetricasDiscretasSelecc
    {
      get { return metricasDiscretasSelecc; }
    }
    #endregion

    #region Métodos

    private void seleccionaConestaMetrica(DistanciaMD distanciaMD)
    {
      if (distanciaMD.NombreDistancia.Equals("DistanciaCombinada"))
      {


        if (((DistanciaCombinada)distanciaMD).MetricasSeleccionadas != null)
        {
          metricasSeleccionadas = ((DistanciaCombinada)distanciaMD).MetricasSeleccionadas;
          for (int i = 0; i < metricasSeleccionadas.Count; i++)
          {
            agregarMetricaListasGraficas(((DistanciaYComponentes)metricasSeleccionadas[i]).NombreDistancia);
            contadorMetricasAgregadas++;
            quitaComponentesDeListagrafica(((DistanciaYComponentes)metricasSeleccionadas[i]).ComponentesAsociadas);
            ActualizaListaComponentesSeleccionadas();
          }
        }

        if (((DistanciaCombinada)distanciaMD).DistanciasDiscretasSelecc != null)
        {
          metricasDiscretasSelecc = ((DistanciaCombinada)distanciaMD).DistanciasDiscretasSelecc;
          metricasSeleccionadas.AddRange(((DistanciaCombinada)distanciaMD).DistanciasDiscretasSelecc.ToArray());
          for (int i = 0; i < metricasDiscretasSelecc.Count; i++)
          {
            agregarMetricaListasGraficas(((DistanciaYComponentes)metricasDiscretasSelecc[i]).NombreDistancia);
            contadorMetricasAgregadas++;
            quitaComponentesDeListagrafica(((DistanciaYComponentes)metricasDiscretasSelecc[i]).ComponentesAsociadas);
            ActualizaListaComponentesSeleccionadas();
          }
        }
      }
    }

    private void quitaComponentesDeListagrafica(ArrayList compon)
    {
      foreach (int indiceC in compon)
      {
        listBoxComponentes.Items.Remove(componentes[indiceC]);
      }
    }

    private void borrarMetrica(int indiceMetrica)
    {
      //Agregar las componentes a borrar a la lista de componentes disponibles
      listBoxComponentes.Items.AddRange(listBoxComponentesSelecc.Items);
      //Quitar la metrica de la lista grafica de metricas
      listBoxMetricasSeleccionadas.Items.RemoveAt(indiceMetrica);
      //Borrar la metrica de la lista
      metricasSeleccionadas.RemoveAt(indiceMetrica);
      if (listBoxMetricasSeleccionadas.Items.Count > 0)//SEleccioanr la primer metrica en case de que queden
        listBoxMetricasSeleccionadas.SelectedIndex = 0;
      ActualizaListaComponentesSeleccionadas();
    }

    private void borrarComponenteAsociadaAMetrica(int indiceMetrica, int indiceComponente)
    {
      if (listBoxComponentesSelecc.SelectedIndex >= 0)
      {
        //Quitar la componente de la listta de la metrica
        ((DistanciaYComponentes)metricasSeleccionadas[indiceMetrica]).ComponentesAsociadas.RemoveAt(indiceComponente);

        //Agregar la componente a la lista grafica de componentes disponibles
        listBoxComponentes.Items.Add(listBoxComponentesSelecc.Items[indiceComponente]);

        //Quitar la componente de la lista grafica de componentes seleccionadas
        listBoxComponentesSelecc.Items.RemoveAt(indiceComponente);
        //Seleccionar el primer elemento si es que quedan
        if (listBoxComponentesSelecc.Items.Count > 0)
          listBoxComponentesSelecc.SelectedIndex = 0;
      }
    }

    private void ActualizaListaComponentesSeleccionadas()
    {
      if (listBoxMetricasSeleccionadas.SelectedIndex >= 0)
      {
        listBoxComponentesSelecc.Items.Clear();
        foreach (int indiceCom in ((DistanciaYComponentes)metricasSeleccionadas[listBoxMetricasSeleccionadas.SelectedIndex]).ComponentesAsociadas)
          listBoxComponentesSelecc.Items.Add(componentes[indiceCom]);
      }
      else
        listBoxComponentesSelecc.Items.Clear();
    }

    private void agregarMetricaListasGraficas(string metrica)
    {
      //Agregar la metrica a la lista agregando el contador
      listBoxMetricasSeleccionadas.Items.Add(metrica + contadorMetricasAgregadas.ToString());
      listBoxMetricasSeleccionadas.SelectedItem = metrica + contadorMetricasAgregadas.ToString();
      contadorMetricasAgregadas++;
    }

    #endregion

    #region Eventos

    private void borrarMétricaSeleccionadaToolStripMenuItem_Click(object sender, EventArgs e)
    {
      borrarMetrica(listBoxMetricasSeleccionadas.SelectedIndex);
    }

    private void btnAgregarMetricas_Click(object sender, EventArgs e)
    {
      if (listBoxComponentes.Items.Count > 0)
      {
        double peso = Double.Parse(txtPesoMetrica.Text);
        switch (listBoxMetricas.SelectedIndex)
        {
          /*
          Euclidiana
          Canberra
          Manhattan
          Minkowski
          Pearson
          Separación Angular
          */

          case 0:
            metricasSeleccionadas.Add(new DistanciaYComponentes(Euclidiana.Instancia, peso, "Euclidiana"));
            agregarMetricaListasGraficas("Euclidiana");
            break;
          case 1:
            metricasSeleccionadas.Add(new DistanciaYComponentes(Canberra.Instancia, peso, "Canberra"));
            agregarMetricaListasGraficas("Canberra");
            break;
          case 2:
            metricasSeleccionadas.Add(new DistanciaYComponentes(Manhattan.Instancia, peso, "Manhattan"));
            agregarMetricaListasGraficas("Manhattan");
            break;
          case 3:
            metricasSeleccionadas.Add(new DistanciaYComponentes(Minkowski.Instancia, peso, "Minkowski"));
            agregarMetricaListasGraficas("Minkowski");
            break;
          case 4:
            metricasSeleccionadas.Add(new DistanciaYComponentes(Pearson.Instancia, peso, "Pearson"));
            agregarMetricaListasGraficas("Pearson");
            break;
          case 5:
            metricasSeleccionadas.Add(new DistanciaYComponentes(SeparacionAngular.Instancia, peso, "SeparacionAngular"));
            agregarMetricaListasGraficas("SeparacionAngular");
            break;
          case 6:
            metricasSeleccionadas.Add(new DistanciaYComponentes(Discreta.Instancia, peso, "Discreta"));

            agregarMetricaListasGraficas("Discreta");
            break;

        };
      }
    }

    private void textBox1_TextChanged(object sender, EventArgs e)
    {
      //if (!Regex.IsMatch(txtPesoMetrica.Text, @"[0-9]"))
      //{
      //    MessageBox.Show("Por favor ingrese un número. Si es real, use coma en lugar de punto");
      //    txtPesoMetrica.Text = "";
      //}
    }

    private void listBoxMetricasSeleccionadas_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (Char)Keys.S)
      {
        borrarMetrica(listBoxMetricasSeleccionadas.SelectedIndex);
      }
    }


    private void contextMenuStripMetricasSeleccionadas_Opening(object sender, CancelEventArgs e)
    {
      toolStripTextBoxPeso.Text = "" + ((DistanciaYComponentes)metricasSeleccionadas[listBoxMetricasSeleccionadas.SelectedIndex]).Peso;
    }

    private void toolStripTextBoxPeso_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (Char)Keys.Enter)
      {
        ((DistanciaYComponentes)metricasSeleccionadas[listBoxMetricasSeleccionadas.SelectedIndex]).Peso = double.Parse(toolStripTextBoxPeso.Text);
        contextMenuStripMetricasSeleccionadas.Hide();
      }
    }

    private void toolStripTextBoxPeso_TextChanged(object sender, EventArgs e)
    {
      //if (!Regex.IsMatch(txtPesoMetrica.Text, @"[0-9]"))
      //{
      //  MessageBox.Show("Por favor ingrese un número. Si es real, use coma en lugar de punto");
      //  toolStripTextBoxPeso.Text = "" + ((DistanciaYComponentes)metricasSeleccionadas[listBoxMetricasSeleccionadas.SelectedIndex]).Peso;
      //}
    }


    private void btnAgregarComponentes_Click(object sender, EventArgs e)
    {
      if (listBoxMetricasSeleccionadas.SelectedIndex >= 0)
      {
        if (listBoxComponentes.SelectedIndex >= 0)
        {

          //Buscar la componente
          int indiceDelaComponente = -1;
          for (int i = 0; i < componentes.Length; i++)
          {
            if (componentes[i].Equals(listBoxComponentes.SelectedItem.ToString()))
            {
              indiceDelaComponente = i;
              break;
            }
          }

          //Agregar el indice de la componente a la lista de componentes de la metrica seleccionada
          ((DistanciaYComponentes)metricasSeleccionadas[listBoxMetricasSeleccionadas.SelectedIndex]).ComponentesAsociadas.Add(indiceDelaComponente);

          //Borrar la componente de la lista gráfica de componentes disponibles
          listBoxComponentes.Items.RemoveAt(listBoxComponentes.SelectedIndex);
          //Seleccionar la primer componente de ser posible

          if (listBoxComponentes.Items.Count > 0)
            listBoxComponentes.SelectedIndex = 0;

          //Actualziar componentes asociadas a la metrica
          ActualizaListaComponentesSeleccionadas();


        }
        else
          MessageBox.Show("Por favor seleccione la componente", "Falta seleccionar la componente", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
      }
      else
        MessageBox.Show("Por favor seleccione una métrica para agregarle componentes", "Falta seleccionar una métrica", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
    }
    #endregion

    private void listBoxMetricasSeleccionadas_SelectedIndexChanged(object sender, EventArgs e)
    {
      ActualizaListaComponentesSeleccionadas();
      lbPesoVal.Text = "" + ((DistanciaYComponentes)metricasSeleccionadas[listBoxMetricasSeleccionadas.SelectedIndex]).Peso;
    }

    private void listBoxComponentesSelecc_KeyPress(object sender, KeyPressEventArgs e)
    {
      if (e.KeyChar == (Char)Keys.S)
      {
        borrarComponenteAsociadaAMetrica(listBoxMetricasSeleccionadas.SelectedIndex, listBoxComponentesSelecc.SelectedIndex);
      }
    }

    private void borrarComponenteToolStripMenuItem_Click(object sender, EventArgs e)
    {
      borrarComponenteAsociadaAMetrica(listBoxMetricasSeleccionadas.SelectedIndex, listBoxComponentesSelecc.SelectedIndex);
    }

    private void frmMetricaCombinada_Closing(object sender, CancelEventArgs e)
    {
      //El argumente "e" tiene una propiedad Cancel. Si se establece como true, entonces se cancela la cancela
      //cion de cerrar la ventana
      if (this.DialogResult == DialogResult.OK)
      {
        if (listBoxMetricasSeleccionadas.Items.Count > 0)
        {
          if (listBoxComponentes.Items.Count > 0)
          {
            if (MessageBox.Show("No ha seleccionado todas las componentes, ¿desea proseguir sin considerarlas en el calculo de las distancias?", "Componentes sin asignar", MessageBoxButtons.YesNo, MessageBoxIcon.Question).Equals(DialogResult.Yes))
              e.Cancel = false;//Se cierra la ventana porque el usuario no quiere prioseguir
            else
              e.Cancel = true;//No se cierra la ventata porque el usuario no quiere proseguier sin als componentes que no ha seleccionado
          }
          else
            e.Cancel = false;//Se cierra la ventana porque ya no hay componentes que seleccionar
        }
        else if (MessageBox.Show("No ha seleccionado ninguna métrica, ¿Desea cancelar la combinación de métricas?", "Sin selección de métricas", MessageBoxButtons.YesNo, MessageBoxIcon.Question).Equals(DialogResult.Yes))
        {
          //Se cancela la seleccion que haya hecho el usuario de las metricas y se cierra la ventana
          this.DialogResult = DialogResult.Cancel;
          e.Cancel = false;
        }
        else
          e.Cancel = true;//No se cierra la ventana para que el usuario siga configurando su metrica
      }

    }

    private void btnAceptar_Click(object sender, EventArgs e)
    {
      //Si el checkbox de las metricas discretas esta seleccionado
      if (checkBoxDis.Checked)
      {
        metricasDiscretasSelecc.Clear();
        for (int i = 0; i < metricasSeleccionadas.Count; i++)
        {
          if (((DistanciaYComponentes)metricasSeleccionadas[i]).NombreDistancia.Equals("Discreta"))
          {
            metricasDiscretasSelecc.Add(metricasSeleccionadas[i]);
          }
        }
        for (int i = 0; i < metricasDiscretasSelecc.Count; i++)
        {
          metricasSeleccionadas.Remove(metricasDiscretasSelecc[i]);
        }
      }
      this.Close();
    }

    private void btnCancelar_Click_1(object sender, EventArgs e)
    {
      this.Close();
    }

    private void btnQuitarComponente_Click(object sender, EventArgs e)
    {
      borrarComponenteAsociadaAMetrica(listBoxMetricasSeleccionadas.SelectedIndex, listBoxComponentesSelecc.SelectedIndex);
    }

    private void btnBorrarMetrica_Click(object sender, EventArgs e)
    {
      borrarMetrica(listBoxMetricasSeleccionadas.SelectedIndex);
    }


  }
}
