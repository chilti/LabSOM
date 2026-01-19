using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using SOM.Controls;

namespace SOM.Forms
{
	/// <summary>
	/// Descripción breve de frmKMeans.
	/// </summary>
	public class frmKMeans : System.Windows.Forms.Form
  {
    private ctrlKMeans ctrlKMeans1;
		/// <summary>
		/// Variable del diseñador requerida.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public frmKMeans()
		{
			//
			// Necesario para admitir el Diseñador de Windows Forms
			//
			InitializeComponent();

			//
			// TODO: agregar código de constructor después de llamar a InitializeComponent
			//
		}
		
		public frmKMeans(double[][] data)
		{
			//
			// Necesario para admitir el Diseñador de Windows Forms
			//
			InitializeComponent();
			ctrlKMeans1.X=data;
			//
			// TODO: agregar código de constructor después de llamar a InitializeComponent
			//
		}

		/// <summary>
		/// Limpiar los recursos que se estén utilizando.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if(components != null)
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
		}

		#region Código generado por el Diseñador de Windows Forms
		/// <summary>
		/// Método necesario para admitir el Diseñador. No se puede modificar
		/// el contenido del método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
      this.ctrlKMeans1 = new ctrlKMeans();
      this.SuspendLayout();
      // 
      // ctrlKMeans1
      // 
      this.ctrlKMeans1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.ctrlKMeans1.Location = new System.Drawing.Point(2, 9);
      this.ctrlKMeans1.Name = "ctrlKMeans1";
      this.ctrlKMeans1.Size = new System.Drawing.Size(714, 512);
      this.ctrlKMeans1.TabIndex = 0;
      // 
      // frmKMeans
      // 
      this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
      this.ClientSize = new System.Drawing.Size(728, 533);
      this.Controls.Add(this.ctrlKMeans1);
      this.Name = "frmKMeans";
      this.Text = "K-Means";
      this.ResumeLayout(false);

		}
		#endregion

		
	}
}
