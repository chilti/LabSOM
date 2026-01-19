using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;


namespace SOM.Controls
{
  public partial class UCtrlMeSHSelector : UserControl
  {

    /// <summary>
    /// Nodos que se
    /// </summary>
    ArrayList nodosMeSH = new ArrayList();
    /// <summary>
    /// para saber cuantos nodos se han chequeado
    /// </summary>
    int numberOfChecked = 0;
    /// <summary>
    /// Si ya ha sido llenado el arbol
    /// </summary>
    bool MeSHFilled = false;



    public UCtrlMeSHSelector()
    {
      InitializeComponent();
    }

    /// <summary>
    /// Devuelve la lista de terminos seleccionados para ser renglones
    /// </summary>
    public ArrayList Renglones
    {
      get { return new ArrayList(ltBoxRows.Items); }
    }

    /// <summary>
    /// Devuelve la lista de terminos seleccionados para ser columnas
    /// </summary>
    public ArrayList Columnas
    {
      get { return new ArrayList(ltBoxColums.Items); }
    }
    
    private void btLoadCate_Click(object sender, EventArgs e)
    {
      loadCategories(sender, e);
    }

    /// <summary>
    /// Loads the categories.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void loadCategories(object sender, System.EventArgs e)
    {
      if (treeView.Nodes.Count == 0)
      {
        DialogResult re = openFile.ShowDialog(this);
        if (re == DialogResult.OK)
        {
          string categories = read(openFile.FileName);
          fillCategories(categories);
        }
      }
      else
      {
        DialogResult result = MessageBox.Show("You already load the categories, do you want reload them?", "Categories", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
          treeView.Nodes.Clear();
          btLoadCate_Click(sender, e);
        }
      }
    }

    /// <summary>
    /// Lee un archivo y lo devuelve como un string
    /// </summary>
    /// <param name="fileName"></param>
    /// <returns></returns>
    public string read(string fileName)
    {
      StreamReader objReader = null;
      string resultado = null;
      try
      {
        objReader = new StreamReader(fileName);
      }
      catch (Exception er) { System.Diagnostics.Debug.WriteLine(er.Message); }
      if (objReader != null)
      {	
        resultado = objReader.ReadToEnd();
      }
      objReader.Close();
      return resultado;
    }

    /// <summary>
    /// Fill the categories at the tree
    /// </summary>
    /// <param name="categories">The categories as in the file</param>		
    private void fillCategories(string categories)
    {
      changeCursor(Cursors.WaitCursor);
      if (treeView.Nodes.Count == 0)
      {
        string[] catego = categories.Split('\n');
        for (int i = 0; i < catego.Length; i++)
        {
          string[] temp = catego[i].Split('\r');
          treeView.Nodes.Add(temp[0]);
        }
      }
      changeCursor(Cursors.Default);
    }

    private void changeCursor(Cursor c)
    {
      this.Cursor = c;
    }

    private void btnLoadTree_Click(object sender, EventArgs e)
    {
      loadTree(sender, e);
    }


    /// <summary>
    /// Loads the tree.
    /// </summary>
    /// <param name="sender">The sender.</param>
    /// <param name="e">The <see cref="System.EventArgs"/> instance containing the event data.</param>
    private void loadTree(object sender, System.EventArgs e)
    {
      if (!MeSHFilled)
      {
        DialogResult re = openFile.ShowDialog(this);
        if (re == DialogResult.OK)
        {
          string categories = read(openFile.FileName);
          fillTree(categories);
        }
        MeSHFilled = true;
      }
      else
      {
        DialogResult result = MessageBox.Show("You already load the tree, do you want reload it?", "MeSH Tree", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result == DialogResult.Yes)
        {
          changeCursor(Cursors.WaitCursor);
          for (int i = 0; i < treeView.Nodes.Count; i++)
          {
            treeView.Nodes[i].Nodes.Clear();
          }
          MeSHFilled = false;
          btnLoadTree_Click(sender, e);
        }
      }
    }

    /// <summary>
    /// Toma el archivo del arbol y lo mete al treeView.
    /// </summary>
    /// <param name="tree">El archivo de texto</param>
    private void fillTree(string tree)
    {
      changeCursor(Cursors.WaitCursor);
      //Raiz actual
      TreeNode actualRoot = treeView.Nodes[0];
      //Nodo actual
      TreeNode actualNode = treeView.Nodes[0];
      //Variable de nivel actual
      int level = 0;
      if (!MeSHFilled)
      {
        //obtener todas las subcategorias
        string[] rows = tree.Split('\n');
        for (int i = 0; i < rows.Length; i++)
        {
          //Obtener la subcategoria y su numero
          string[] subcategory = rows[i].Split(';');
          //Obtener los numeros de la subcategoria. Lo importante es la profundidad, ya que
          //el archivo viene ordenado
          string[] position = subcategory[1].Split('.');
          //Checar si la subcategoria pertenece a este nodo
          if (position[0][0].Equals(actualRoot.Text[0]))
          {
            if (position.Length == (level + 1))//La subcategria es del mismo nivel
            {
              //Agregar otro nodo con esta subcategoria
              actualNode.Nodes.Add(subcategory[0]);
            }
            else if (position.Length > (level + 1))//avanzó un nivel
            {
              //Avanzar de nivel. Al ultimo nodo agragado
              actualNode = actualNode.LastNode;
              //Agragar a este nuevo nivel la categoria
              actualNode.Nodes.Add(subcategory[0]);
              //Aumentar la variable de nivel actual
              level++;
            }
            else //la categoria descendió de nivel
            {
              //descender de nivel hasta que se alcance la categoria
              while (position.Length != (level + 1))
              {
                actualNode = actualNode.Parent;
                level--;
              }
              //agregar al nivel actual(una ves que se descendio) la categoria actual
              actualNode.Nodes.Add(subcategory[0]);
            }
          }
          else //tenemos que avanzar en el nodo raiz
          {
            //Cambiar de nodo raiz. Las categorias raiz estan cargadas desde antes. solo hay que avanza
            //a la categoria siguiente.
            actualRoot = actualRoot.NextNode;
            //El nodo actual es la catagoria actual
            actualNode = actualRoot;
            //bajamos al nivel cero.
            level = 0;
            //Agregar a la categoria actual la subcategoria nueva
            actualNode.Nodes.Add(subcategory[0]);
          }
        }
      }
      changeCursor(Cursors.Default);
    }

    private void treeView_AfterCheck(object sender, TreeViewEventArgs e)
    {

      /*
       * Cuando se chequea el primero se genera el evento. Al empezar a checar a sus hijos se vuelve 
       * a generar el evento, de tal forma que se van checando en profundidad. Solamente queremos que 
       * se chequen los hijos, por lo que solamente le haremos caso al primer evento generado.
       * A Los demas no les hacemos caso. Con la variable numberOfChecked aumentada antes de que se
       * de el evento nos damos cuenta de cuantos eventos van, asi para los que son despues del primer
       * simplemente no se hace nada y se sale del evento, regresando a donde fue generado.
       * Al final hay que poner en cero la variable para que se vuelva a llevar a cabo la misma cosa
       * cuado se genere un nuevo evento
       * */
      //Agregar el MeSH a la lista de MeSH seleccionados
      if (e.Node.Checked)
        addMeSH(e.Node.Text);
      else
        removeMeSH(e.Node.Text);

      if (numberOfChecked == 1 && chboxExplode.Checked && !chBoxExplodeAllLevels.Checked)
      {
        for (int i = 0; i < e.Node.Nodes.Count; i++)
        {
          e.Node.Nodes[i].Checked = e.Node.Checked;
          //Agregar el MeSH a la lista de MeSH seleccionados
          if (e.Node.Checked)
            addMeSH(e.Node.Nodes[i].Text);
          else
            removeMeSH(e.Node.Nodes[i].Text);
        }


        //Agregar el nodo a la lista de nodos seleccionado
        if (e.Node.Checked)
          nodosMeSH.Add(e.Node);
        else
          nodosMeSH.Remove(e.Node);

        numberOfChecked = 0;
      }
      else if (chboxExplode.Checked && chBoxExplodeAllLevels.Checked)
      {
        for (int i = 0; i < e.Node.Nodes.Count; i++)
        {
          e.Node.Nodes[i].Checked = e.Node.Checked;
          //Agregar el MeSH a la lista de MeSH seleccionados
          if (e.Node.Checked)
            addMeSH(e.Node.Nodes[i].Text);
          else
            removeMeSH(e.Node.Nodes[i].Text);
        }


        //Agregar el nodo a la lista de nodos seleccionado
        if (e.Node.Checked)
          nodosMeSH.Add(e.Node);
        else
          nodosMeSH.Remove(e.Node);

        numberOfChecked = 0;
      }
      else
      {
        lbNoColumns.Text = "" + ltBoxColums.Items.Count;
        lbNoRows.Text = "" + ltBoxRows.Items.Count;
        return;
      }
      lbNoColumns.Text = "" + ltBoxColums.Items.Count;
      lbNoRows.Text = "" + ltBoxRows.Items.Count;
    }

    /// <summary>
    /// Adds me SH.
    /// </summary>
    /// <param name="MeSH">Me SH.</param>
    private void addMeSH(string MeSH)
    {
      if (rdbtnColumns.Checked)
      {
        if (!ltBoxColums.Items.Contains(MeSH))
          ltBoxColums.Items.Add(MeSH);
      }
      else
      {
        if (!ltBoxRows.Items.Contains(MeSH))
          ltBoxRows.Items.Add(MeSH);
      }
    }

    /// <summary>
    /// Removes me SH.
    /// </summary>
    /// <param name="MeSH">Me SH.</param>
    private void removeMeSH(string MeSH)
    {
      if (rdbtnColumns.Checked)
        ltBoxColums.Items.Remove(MeSH);
      else
        ltBoxRows.Items.Remove(MeSH);
    }

    private void treeView_BeforeCheck(object sender, TreeViewCancelEventArgs e)
    {
      numberOfChecked++;
    }

    private void btnDelCol_Click(object sender, EventArgs e)
    {
      if (ltBoxColums.SelectedItem != null)
        ltBoxColums.Items.Remove(ltBoxColums.SelectedItem);
    }

    private void btnDelRow_Click(object sender, EventArgs e)
    {
      if (ltBoxRows.SelectedItem != null)
        ltBoxRows.Items.Remove(ltBoxRows.SelectedItem);
    }

    private void btnDeleteAll_Click(object sender, EventArgs e)
    {
      if (rdbtnColumns.Checked)
        ltBoxColums.Items.Clear();
      else
        ltBoxRows.Items.Clear();
    }


  }
}
