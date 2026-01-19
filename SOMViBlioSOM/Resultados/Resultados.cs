using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;

namespace MineriaDatos.AlgoritmosEntrenamiento
{
	/// <summary>
	/// Summary description for Resultados.
	/// </summary>
	public class Resultados : System.Windows.Forms.UserControl
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.Container components = null;
		private System.Windows.Forms.DataGrid dataGrid1;
		private System.Windows.Forms.DataGrid dataGrid2;
		private System.Windows.Forms.DataGrid dataGrid3;
		private System.Windows.Forms.DataGrid dataGrid4;
		private System.Windows.Forms.DataGrid dataGrid5;
		private System.Windows.Forms.DataGrid dataGrid6;
		private Visualizacion.Mapas.MapaNeuronalConMapeador mapaNeuronalConMapeador1;
		private Visualizacion.Mapas.MapaNeuronalConMapeador mapaNeuronalConMapeador2;
		private System.Windows.Forms.Panel panel1;
		private System.Windows.Forms.TabControl tabControl1;
		private System.Windows.Forms.TabPage tabPage1;
		private System.Windows.Forms.TabPage tabPage2;
		private System.Windows.Forms.TabPage tabPage3;
		private System.Windows.Forms.TabPage tabPage4;
		private System.Windows.Forms.TabPage tabPage5;
		private System.Windows.Forms.TabPage tabPage6;
		private System.Windows.Forms.TabPage tabPage7;
		private System.Windows.Forms.TabPage tabPage8;

		#region variables

		/// <summary>
        /// Indica el estado actual en que se encuentra el mismo.
        /// </summary>
		private int estado;
		/// <summary>
		/// Conjunto de colores para los mapas asociados a criterios evaluadores.
		/// </summary>
		private Color[] colores;

		#endregion

		#region constructores

		/// <summary>
		/// Inicializa los atributos que constituyen esta clase.
		/// </summary>
		public Resultados () {
			InitializeComponent();
			this.AsignaColores();
			this.estado = -1;
		}

		#endregion

		#region propiedades

		/// <value>Estado acceso público de obtención para <c>this.estado</c>.</value>
		/// <summary>
		/// <see cref="estado"/>.
		/// </summary>
        public int Estado {
            get {
				return this.estado;
			}
			set {
                this.estado = value;
            }
		}

		#endregion

		#region métodos (eventos)

		private void mapaNeuronalConMapeador1_Changed (object sender, System.EventArgs e) {
		}
		
		private void mapaNeuronalConMapeador2_Changed (object sender, System.EventArgs e) {
		}

		#endregion

		#region métodos (privados)

		/// <summary>
		/// Asigna los colores, por default, para los mapas.
		/// </summary>
		private void AsignaColores () {
			this.colores = new Color[11];

			this.colores[0] = Color.FromArgb(255, 255, 255, 255);
			this.colores[1] = Color.FromArgb(255, 255, 204, 204);
			this.colores[2] = Color.FromArgb(255, 255, 153, 153);
			this.colores[3] = Color.FromArgb(255, 255, 102, 102);
			this.colores[4] = Color.FromArgb(255, 255, 51, 51);
			this.colores[5] = Color.FromArgb(255, 255, 0, 0);
			this.colores[6] = Color.FromArgb(255, 204, 0, 0);
			this.colores[7] = Color.FromArgb(255, 153, 0, 0);
			this.colores[8] = Color.FromArgb(255, 102, 0, 0);
			this.colores[9] = Color.FromArgb(255, 51, 0, 0);
			this.colores[10] = Color.FromArgb(255, 0, 0, 0);
		}

		private float[] ObtenValores (double[,] _valores_) {
			float[] aux;
			int columnas, renglones;

			columnas = _valores_.GetLength(1);
			renglones = _valores_.GetLength(0);
			aux = new float[columnas * renglones];

			for (int i = 0, k = 0; i < renglones; i++)
				for (int j = 0; j < columnas; j++)
                	aux[k++] = (float)_valores_[i, j];

			return aux;
		}

		private float[] ObtenValores (int[,] _valores_) {
			float[] aux;
			int columnas, renglones;

			columnas = _valores_.GetLength(1);
			renglones = _valores_.GetLength(0);
			aux = new float[columnas * renglones];

			for (int i = 0, k = 0; i < renglones; i++)
				for (int j = 0; j < columnas; j++)
									aux[k++] = (float)_valores_[i, j];

			return aux;
		}

		/// <summary>
		/// Coloca en los encabezados de las columnas los textos de cada una de ellas y el ancho respecto al valor de longitud más grande del grid principal.
		/// </summary>
		private void EstiloDataGrid1 () {
			DataGridColumnStyle estiloColumna;
			DataGridTableStyle estiloTabla;
			Graphics graphics;
			int ancho, tmp;

			estiloTabla = new DataGridTableStyle();
			estiloTabla.MappingName = "REGISTROS";
			graphics = this.dataGrid1.CreateGraphics();

			foreach (DataColumn dc in ((DataView)this.dataGrid1.DataSource).Table.Columns)
			{
				estiloColumna =  new DataGridTextBoxColumn();
				estiloColumna.MappingName = dc.ColumnName;
				estiloColumna.HeaderText = dc.Caption;
				ancho = (int)(graphics.MeasureString(estiloColumna.HeaderText, this.dataGrid1.Font).Width);
				foreach (DataRow dr in ((DataView)this.dataGrid1.DataSource).Table.Rows)
				{
					tmp = (int)(graphics.MeasureString(dr[dc.ColumnName].ToString(), this.dataGrid1.Font).Width);
					ancho = System.Math.Max(ancho, tmp);
				}
				estiloColumna.Width = ancho + 4;
				estiloTabla.GridColumnStyles.Add(estiloColumna);
			}
			this.dataGrid1.TableStyles.Clear();
			this.dataGrid1.TableStyles.Add(estiloTabla);
			graphics.Dispose();
		}

		#endregion

		#region métodos (públicos)

		/// <summary>
		/// Visualiza en un tabla los errores de cuantización indicados.
		/// </summary>
		/// <param name="_errores_">Valores </param>
		public void AsignaErroresCuantizacion (double[] _errores_) {
			DataRow renglon;
			DataTable aux;
			int longitud;

			aux = new DataTable();
			longitud = _errores_.Length;

			aux.Columns.Add(new DataColumn("Iteración", typeof(System.Int32)));
			aux.Columns.Add(new DataColumn("Error", typeof(System.Double)));
			
			for (int i = 0; i < longitud; i++)
			{
				renglon = aux.NewRow();
				renglon[0] = i + 1;
				renglon[1] = _errores_[i];
				aux.Rows.Add(renglon);
			}

			this.dataGrid1.DataSource = aux;
		}

		public void AsignaMapaErrorCuantizacion (double[,] _errores_, string[][] _variables_, int _ancho_, int _alto_) {
			this.mapaNeuronalConMapeador1.Dibuja(this.colores, this.ObtenValores(_errores_), _variables_, _ancho_, _alto_);
			this.mapaNeuronalConMapeador1.MuestraEtiquetas(false);
		}

		public void AsignaMapaFrecuencia (int[,] _frecuencias_, string[][] _variables_, int _ancho_, int _alto_) {
			this.mapaNeuronalConMapeador2.Dibuja(this.colores, this.ObtenValores(_frecuencias_), _variables_, _ancho_, _alto_);
			this.mapaNeuronalConMapeador2.MuestraEtiquetas(false);
		}

		public void AsignaEstadisticas (string[] _componentes_, ArrayList _estadisticas_) {
			DataRow renglon;
			DataTable aux;
			double[] tmp;
			int longitud;

			aux = new DataTable();
			longitud = _estadisticas_.Count;

			aux.Columns.Add(new DataColumn(" ", typeof(string)));
			aux.Columns.Add(new DataColumn("Mínimo", typeof(System.Double)));
			aux.Columns.Add(new DataColumn("Media", typeof(System.Double)));
			aux.Columns.Add(new DataColumn("Máximo", typeof(System.Double)));
			aux.Columns.Add(new DataColumn("Desviación estándar", typeof(System.Double)));
			aux.Columns.Add(new DataColumn("Suma", typeof(System.Double)));

			for (int i = 0; i < longitud; i++)
			{
				renglon = aux.NewRow();
				tmp = (double[])_estadisticas_[i];
				renglon[1] = tmp[0];
				renglon[2] = tmp[1];
				renglon[3] = tmp[2];
				renglon[4] = tmp[3];
				renglon[5] = tmp[4];
				aux.Rows.Add(renglon);
			}

			longitud = _componentes_.Length;
			for (int i = 0; i < longitud; i++)
				aux.Rows[i][0] = _componentes_[i];
			aux.Rows[longitud][0] = "Error cuantización";
			aux.Rows[longitud + 1][0] = "Cardinalidad";

			this.dataGrid2.DataSource = aux;
		}

        private string ArregloDoblesACadena (double[] _arreglo_) {
			int longitud;
			string aux;

			aux = "";
			longitud = _arreglo_.Length;

			for (int i = 0; i < longitud - 1; i++)
				aux += _arreglo_[i].ToString() + ",";
			aux += _arreglo_[longitud - 1].ToString();

			return aux;
		}

		public void AsignaCoordenadasNeuronas (Hashtable _datos_) {
			DataRow renglon;
			DataTable aux;
			string tmp;

			aux = new DataTable();

			aux.Columns.Add(new DataColumn("Vector de localización", typeof(string)));
			aux.Columns.Add(new DataColumn("Vector de referencia", typeof(string)));

			foreach (DictionaryEntry e in _datos_)
			{
				renglon = aux.NewRow();
				tmp = "(" + ((int[])e.Key)[0] + ", " + ((int[])e.Key)[1] + ")";
				renglon[0] = tmp;
				tmp = this.ArregloDoblesACadena((double[])e.Value); 
				renglon[1] = tmp;
				aux.Rows.Add(renglon);
			}

			this.dataGrid3.DataSource = aux;
			this.tabControl1.Controls.Add(this.tabPage5);
		}

		public void AsignaConfiguracionFinal (double[][] _vectores_) {
			DataRow renglon;
			DataTable aux;
			int longitud;

			aux = new DataTable();
			longitud = _vectores_.Length;
			
			aux.Columns.Add(new DataColumn("Vector de referencia", typeof(string)));

			for (int i = 0; i < longitud; i++)
			{
				renglon = aux.NewRow();
				renglon[0] = this.ArregloDoblesACadena(_vectores_[i]);
				aux.Rows.Add(renglon);
			}

			this.dataGrid4.DataSource = aux;
			this.tabControl1.Controls.Add(this.tabPage6);
		}

		public void AsignaCentroidesVoronoiSin (double[][] _datos_) {
        	DataRow renglon;
			DataTable aux;
			int longitud;

			aux = new DataTable();
			longitud = _datos_.Length;

			aux.Columns.Add(new DataColumn("Dato de entrada", typeof(string)));

			for (int i = 0; i < longitud; i++)
			{
				renglon = aux.NewRow();
				renglon[0] = this.ArregloDoblesACadena(_datos_[i]);
				aux.Rows.Add(renglon);
			}

			this.dataGrid5.DataSource = aux;
			this.tabControl1.Controls.Add(this.tabPage7);
		}

		public void AsignaEtiquetas (string[] _etiquetas_) {
        	DataRow renglon;
			DataTable aux;
			int longitud;

			aux = new DataTable();
			longitud = _etiquetas_.Length;

			aux.Columns.Add(new DataColumn("Etiqueta", typeof(string)));

			for (int i = 0; i < longitud; i++)
			{
				renglon = aux.NewRow();
				renglon[0] = _etiquetas_[i];
				aux.Rows.Add(renglon);
			}

			this.dataGrid6.DataSource = aux;
			this.tabControl1.Controls.Add(this.tabPage8);
		}

		/// <summary>
		/// Almacena en el archivo indicado la configuración del estado actual del componente.
		/// </summary>
		/// <param name="_nombreArchivo_">Ruta absoluta donde se guardan los datos.</param>
		public void GuardaEstado (string _nombreArchivo_) {
		}

		/// <summary>
		/// Lee del archivo indicado la configuración de un determinado estado del componente.
		/// </summary>
        /// <param name="_nombreArchivo_">Ruta absoluta a partir de la cual se obtienen los datos.</param>
		public void RecuperaEstado (string _nombreArchivo_) {
		}

		#endregion

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose (bool disposing)
		{
			if (disposing)
			{
				if (components != null)
					components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code
		/// <summary>
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.panel1 = new System.Windows.Forms.Panel();
			this.tabControl1 = new System.Windows.Forms.TabControl();
			this.tabPage1 = new System.Windows.Forms.TabPage();
			this.dataGrid1 = new System.Windows.Forms.DataGrid();
			this.tabPage2 = new System.Windows.Forms.TabPage();
			this.mapaNeuronalConMapeador1 = new Visualizacion.Mapas.MapaNeuronalConMapeador();
			this.tabPage3 = new System.Windows.Forms.TabPage();
			this.mapaNeuronalConMapeador2 = new Visualizacion.Mapas.MapaNeuronalConMapeador();
			this.tabPage4 = new System.Windows.Forms.TabPage();
			this.dataGrid2 = new System.Windows.Forms.DataGrid();
			this.tabPage5 = new System.Windows.Forms.TabPage();
			this.dataGrid3 = new System.Windows.Forms.DataGrid();
			this.tabPage6 = new System.Windows.Forms.TabPage();
			this.dataGrid4 = new System.Windows.Forms.DataGrid();
			this.tabPage7 = new System.Windows.Forms.TabPage();
			this.dataGrid5 = new System.Windows.Forms.DataGrid();
			this.tabPage8 = new System.Windows.Forms.TabPage();
			this.dataGrid6 = new System.Windows.Forms.DataGrid();
			this.panel1.SuspendLayout();
			this.tabControl1.SuspendLayout();
			this.tabPage1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).BeginInit();
			this.tabPage2.SuspendLayout();
			this.tabPage3.SuspendLayout();
			this.tabPage4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid2)).BeginInit();
			this.tabPage5.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid3)).BeginInit();
			this.tabPage6.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid4)).BeginInit();
			this.tabPage7.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid5)).BeginInit();
			this.tabPage8.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)(this.dataGrid6)).BeginInit();
			this.SuspendLayout();
			// 
			// panel1
			// 
			this.panel1.Controls.Add(this.tabControl1);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(528, 536);
			this.panel1.TabIndex = 0;
			// 
			// tabControl1
			// 
			this.tabControl1.Controls.Add(this.tabPage1);
			this.tabControl1.Controls.Add(this.tabPage2);
			this.tabControl1.Controls.Add(this.tabPage3);
			this.tabControl1.Controls.Add(this.tabPage4);
			this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.tabControl1.Location = new System.Drawing.Point(0, 0);
			this.tabControl1.Name = "tabControl1";
			this.tabControl1.SelectedIndex = 0;
			this.tabControl1.Size = new System.Drawing.Size(528, 536);
			this.tabControl1.TabIndex = 0;
			// 
			// tabPage1
			// 
			this.tabPage1.Controls.Add(this.dataGrid1);
			this.tabPage1.Location = new System.Drawing.Point(4, 22);
			this.tabPage1.Name = "tabPage1";
			this.tabPage1.Size = new System.Drawing.Size(520, 510);
			this.tabPage1.TabIndex = 0;
			this.tabPage1.Text = "Errores de cuantización";
			// 
			// dataGrid1
			// 
			this.dataGrid1.AllowSorting = false;
			this.dataGrid1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.dataGrid1.CaptionVisible = false;
			this.dataGrid1.DataMember = "";
			this.dataGrid1.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid1.Location = new System.Drawing.Point(0, 0);
			this.dataGrid1.Name = "dataGrid1";
			this.dataGrid1.ReadOnly = true;
			this.dataGrid1.Size = new System.Drawing.Size(520, 512);
			this.dataGrid1.TabIndex = 0;
			// 
			// tabPage2
			// 
			this.tabPage2.Controls.Add(this.mapaNeuronalConMapeador1);
			this.tabPage2.Location = new System.Drawing.Point(4, 22);
			this.tabPage2.Name = "tabPage2";
			this.tabPage2.Size = new System.Drawing.Size(520, 541);
			this.tabPage2.TabIndex = 1;
			this.tabPage2.Text = "Mapa de error de cuantización";
			// 
			// mapaNeuronalConMapeador1
			// 
			this.mapaNeuronalConMapeador1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.mapaNeuronalConMapeador1.Estado = -1;
			this.mapaNeuronalConMapeador1.Location = new System.Drawing.Point(8, 8);
			this.mapaNeuronalConMapeador1.Name = "mapaNeuronalConMapeador1";
			this.mapaNeuronalConMapeador1.Size = new System.Drawing.Size(504, 504);
			this.mapaNeuronalConMapeador1.TabIndex = 0;
			this.mapaNeuronalConMapeador1.Changed += new Visualizacion.Mapas.MapaNeuronalConMapeador.ChangedEventHandler(this.mapaNeuronalConMapeador1_Changed);
			// 
			// tabPage3
			// 
			this.tabPage3.Controls.Add(this.mapaNeuronalConMapeador2);
			this.tabPage3.Location = new System.Drawing.Point(4, 22);
			this.tabPage3.Name = "tabPage3";
			this.tabPage3.Size = new System.Drawing.Size(520, 541);
			this.tabPage3.TabIndex = 2;
			this.tabPage3.Text = "Mapa de frecuencia";
			// 
			// mapaNeuronalConMapeador2
			// 
			this.mapaNeuronalConMapeador2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.mapaNeuronalConMapeador2.Estado = -1;
			this.mapaNeuronalConMapeador2.Location = new System.Drawing.Point(8, 8);
			this.mapaNeuronalConMapeador2.Name = "mapaNeuronalConMapeador2";
			this.mapaNeuronalConMapeador2.Size = new System.Drawing.Size(504, 504);
			this.mapaNeuronalConMapeador2.TabIndex = 0;
			this.mapaNeuronalConMapeador2.Changed += new Visualizacion.Mapas.MapaNeuronalConMapeador.ChangedEventHandler(this.mapaNeuronalConMapeador2_Changed);
			// 
			// tabPage4
			// 
			this.tabPage4.Controls.Add(this.dataGrid2);
			this.tabPage4.Location = new System.Drawing.Point(4, 22);
			this.tabPage4.Name = "tabPage4";
			this.tabPage4.Size = new System.Drawing.Size(520, 541);
			this.tabPage4.TabIndex = 3;
			this.tabPage4.Text = "Estadística de componentes";
			// 
			// dataGrid2
			// 
			this.dataGrid2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.dataGrid2.CaptionVisible = false;
			this.dataGrid2.DataMember = "";
			this.dataGrid2.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid2.Location = new System.Drawing.Point(0, 0);
			this.dataGrid2.Name = "dataGrid2";
			this.dataGrid2.ReadOnly = true;
			this.dataGrid2.Size = new System.Drawing.Size(520, 543);
			this.dataGrid2.TabIndex = 0;
			// 
			// tabPage5
			// 
			this.tabPage5.Controls.Add(this.dataGrid3);
			this.tabPage5.Location = new System.Drawing.Point(4, 22);
			this.tabPage5.Name = "tabPage5";
			this.tabPage5.Size = new System.Drawing.Size(520, 541);
			this.tabPage5.TabIndex = 4;
			this.tabPage5.Text = "Neuronas en la red";
			// 
			// dataGrid3
			// 
			this.dataGrid3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.dataGrid3.CaptionVisible = false;
			this.dataGrid3.DataMember = "";
			this.dataGrid3.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid3.Location = new System.Drawing.Point(0, -1);
			this.dataGrid3.Name = "dataGrid3";
			this.dataGrid3.ReadOnly = true;
			this.dataGrid3.Size = new System.Drawing.Size(520, 543);
			this.dataGrid3.TabIndex = 1;
			// 
			// tabPage6
			// 
			this.tabPage6.Controls.Add(this.dataGrid4);
			this.tabPage6.Location = new System.Drawing.Point(4, 22);
			this.tabPage6.Name = "tabPage6";
			this.tabPage6.Size = new System.Drawing.Size(520, 541);
			this.tabPage6.TabIndex = 4;
			this.tabPage6.Text = "Configuración final";
			// 
			// dataGrid4
			// 
			this.dataGrid4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.dataGrid4.CaptionVisible = false;
			this.dataGrid4.DataMember = "";
			this.dataGrid4.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid4.Location = new System.Drawing.Point(0, -1);
			this.dataGrid4.Name = "dataGrid4";
			this.dataGrid4.ReadOnly = true;
			this.dataGrid4.Size = new System.Drawing.Size(520, 543);
			this.dataGrid4.TabIndex = 1;
			// 
			// tabPage7
			// 
			this.tabPage7.Controls.Add(this.dataGrid5);
			this.tabPage7.Location = new System.Drawing.Point(4, 22);
			this.tabPage7.Name = "tabPage7";
			this.tabPage7.Size = new System.Drawing.Size(520, 541);
			this.tabPage7.TabIndex = 5;
			this.tabPage7.Text = "Conjuntos de Voronoi con etiquetas";
			// 
			// dataGrid5
			// 
			this.dataGrid5.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.dataGrid5.CaptionVisible = false;
			this.dataGrid5.DataMember = "";
			this.dataGrid5.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid5.Location = new System.Drawing.Point(0, -1);
			this.dataGrid5.Name = "dataGrid5";
			this.dataGrid5.ReadOnly = true;
			this.dataGrid5.Size = new System.Drawing.Size(520, 543);
			this.dataGrid5.TabIndex = 1;
			// 
			// tabPage8
			// 
			this.tabPage8.Controls.Add(this.dataGrid6);
			this.tabPage8.Location = new System.Drawing.Point(4, 22);
			this.tabPage8.Name = "tabPage8";
			this.tabPage8.Size = new System.Drawing.Size(520, 541);
			this.tabPage8.TabIndex = 6;
			this.tabPage8.Text = "Conjuntos de Voronoi sin etiquetas";
			// 
			// dataGrid6
			// 
			this.dataGrid6.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
						| System.Windows.Forms.AnchorStyles.Left) 
						| System.Windows.Forms.AnchorStyles.Right)));
			this.dataGrid6.CaptionVisible = false;
			this.dataGrid6.DataMember = "";
			this.dataGrid6.HeaderForeColor = System.Drawing.SystemColors.ControlText;
			this.dataGrid6.Location = new System.Drawing.Point(0, -1);
			this.dataGrid6.Name = "dataGrid6";
			this.dataGrid6.ReadOnly = true;
			this.dataGrid6.Size = new System.Drawing.Size(520, 543);
			this.dataGrid6.TabIndex = 1;
			// 
			// Resultados
			// 
			this.Controls.Add(this.panel1);
			this.Name = "Resultados";
			this.Size = new System.Drawing.Size(528, 536);
			this.panel1.ResumeLayout(false);
			this.tabControl1.ResumeLayout(false);
			this.tabPage1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid1)).EndInit();
			this.tabPage2.ResumeLayout(false);
			this.tabPage3.ResumeLayout(false);
			this.tabPage4.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid2)).EndInit();
			this.tabPage5.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid3)).EndInit();
			this.tabPage6.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid4)).EndInit();
			this.tabPage7.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid5)).EndInit();
			this.tabPage8.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)(this.dataGrid6)).EndInit();
			this.ResumeLayout(false);
		}
		#endregion	
	}
}
