using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Windows.Forms;
using SOM.gsl;
using SOM.Util;
using Clustering;


namespace SOM.Forms
{
	/// <summary>
	/// Descripción breve de ctrlKMeans.
	/// </summary>
	public class ctrlFKMeans : System.Windows.Forms.UserControl
	{
		private uint[] listOfClustersPoints=null;
		private uint listPoints=0;
		private FClusterCollection clusters=null;
		public double[][] X=null;
		public int numClusters;
    public double m;
		/// <summary>
		/// Control para dibujar
		/// </summary>
		private SOM.gsl.GSLUserControl gslUserControl;
		private System.Windows.Forms.Button btnInit;
		private System.Windows.Forms.Button btnRun;
		private System.Windows.Forms.TextBox txtNumClusters;
		private System.Windows.Forms.GroupBox grpInit;
		private System.Windows.Forms.Label lbK;
		private System.Windows.Forms.GroupBox grpRuning;
		private System.Windows.Forms.Label lbError;
		private System.Windows.Forms.TextBox txtIter;
    private Label label1;
    private TextBox txtM;


		/// <summary> 
		/// Variable del diseñador requerida.
		/// </summary>
		private System.ComponentModel.Container components = null;

		public ctrlFKMeans()
		{
			// Llamada necesaria para el Diseñador de formularios Windows.Forms.
			InitializeComponent();

			// TODO: agregar cualquier inicialización después de llamar a InitializeComponent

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

		#region Código generado por el Diseñador de componentes
		/// <summary> 
		/// Método necesario para admitir el Diseñador. No se puede modificar 
		/// el contenido del método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
      this.gslUserControl = new SOM.gsl.GSLUserControl();
      this.btnInit = new System.Windows.Forms.Button();
      this.btnRun = new System.Windows.Forms.Button();
      this.txtNumClusters = new System.Windows.Forms.TextBox();
      this.grpInit = new System.Windows.Forms.GroupBox();
      this.label1 = new System.Windows.Forms.Label();
      this.txtM = new System.Windows.Forms.TextBox();
      this.lbK = new System.Windows.Forms.Label();
      this.grpRuning = new System.Windows.Forms.GroupBox();
      this.lbError = new System.Windows.Forms.Label();
      this.txtIter = new System.Windows.Forms.TextBox();
      this.grpInit.SuspendLayout();
      this.grpRuning.SuspendLayout();
      this.SuspendLayout();
      // 
      // gslUserControl
      // 
      this.gslUserControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                  | System.Windows.Forms.AnchorStyles.Left)
                  | System.Windows.Forms.AnchorStyles.Right)));
      this.gslUserControl.B_W = true;
      this.gslUserControl.Location = new System.Drawing.Point(176, 8);
      this.gslUserControl.MoreThan3Components = false;
      this.gslUserControl.Name = "gslUserControl";
      this.gslUserControl.RGBMode = false;
      this.gslUserControl.RotateDuringTraining = false;
      this.gslUserControl.Size = new System.Drawing.Size(520, 472);
      this.gslUserControl.TabIndex = 0;
      // 
      // btnInit
      // 
      this.btnInit.Location = new System.Drawing.Point(16, 48);
      this.btnInit.Name = "btnInit";
      this.btnInit.Size = new System.Drawing.Size(75, 23);
      this.btnInit.TabIndex = 1;
      this.btnInit.Text = "Init";
      this.btnInit.Click += new System.EventHandler(this.btnInit_Click);
      // 
      // btnRun
      // 
      this.btnRun.Location = new System.Drawing.Point(16, 56);
      this.btnRun.Name = "btnRun";
      this.btnRun.Size = new System.Drawing.Size(75, 23);
      this.btnRun.TabIndex = 2;
      this.btnRun.Text = "Run";
      this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
      // 
      // txtNumClusters
      // 
      this.txtNumClusters.Location = new System.Drawing.Point(40, 22);
      this.txtNumClusters.Name = "txtNumClusters";
      this.txtNumClusters.Size = new System.Drawing.Size(32, 20);
      this.txtNumClusters.TabIndex = 3;
      this.txtNumClusters.Text = "2";
      // 
      // grpInit
      // 
      this.grpInit.Controls.Add(this.label1);
      this.grpInit.Controls.Add(this.txtM);
      this.grpInit.Controls.Add(this.lbK);
      this.grpInit.Controls.Add(this.txtNumClusters);
      this.grpInit.Controls.Add(this.btnInit);
      this.grpInit.Location = new System.Drawing.Point(8, 8);
      this.grpInit.Name = "grpInit";
      this.grpInit.Size = new System.Drawing.Size(160, 88);
      this.grpInit.TabIndex = 4;
      this.grpInit.TabStop = false;
      this.grpInit.Text = "Initialize";
      // 
      // label1
      // 
      this.label1.AutoSize = true;
      this.label1.Location = new System.Drawing.Point(86, 24);
      this.label1.Name = "label1";
      this.label1.Size = new System.Drawing.Size(27, 13);
      this.label1.TabIndex = 4;
      this.label1.Text = "m = ";
      // 
      // txtM
      // 
      this.txtM.Location = new System.Drawing.Point(110, 22);
      this.txtM.Name = "txtM";
      this.txtM.Size = new System.Drawing.Size(32, 20);
      this.txtM.TabIndex = 5;
      this.txtM.Text = "1.3";
      // 
      // lbK
      // 
      this.lbK.AutoSize = true;
      this.lbK.Location = new System.Drawing.Point(16, 24);
      this.lbK.Name = "lbK";
      this.lbK.Size = new System.Drawing.Size(26, 13);
      this.lbK.TabIndex = 0;
      this.lbK.Text = "K = ";
      // 
      // grpRuning
      // 
      this.grpRuning.Controls.Add(this.lbError);
      this.grpRuning.Controls.Add(this.txtIter);
      this.grpRuning.Controls.Add(this.btnRun);
      this.grpRuning.Location = new System.Drawing.Point(8, 104);
      this.grpRuning.Name = "grpRuning";
      this.grpRuning.Size = new System.Drawing.Size(160, 100);
      this.grpRuning.TabIndex = 5;
      this.grpRuning.TabStop = false;
      this.grpRuning.Text = "Runing";
      // 
      // lbError
      // 
      this.lbError.AutoSize = true;
      this.lbError.Location = new System.Drawing.Point(16, 24);
      this.lbError.Name = "lbError";
      this.lbError.Size = new System.Drawing.Size(62, 13);
      this.lbError.TabIndex = 4;
      this.lbError.Text = "Iterations = ";
      // 
      // txtIter
      // 
      this.txtIter.Location = new System.Drawing.Point(80, 24);
      this.txtIter.Name = "txtIter";
      this.txtIter.Size = new System.Drawing.Size(32, 20);
      this.txtIter.TabIndex = 5;
      this.txtIter.Text = "5";
      // 
      // ctrlFKMeans
      // 
      this.Controls.Add(this.grpRuning);
      this.Controls.Add(this.grpInit);
      this.Controls.Add(this.gslUserControl);
      this.Name = "ctrlFKMeans";
      this.Size = new System.Drawing.Size(704, 512);
      this.grpInit.ResumeLayout(false);
      this.grpInit.PerformLayout();
      this.grpRuning.ResumeLayout(false);
      this.grpRuning.PerformLayout();
      this.ResumeLayout(false);

		}
		#endregion

		#region Region de inicio
		/// <summary>
		/// Este método debe ser llamado para iniciar
		/// </summary>
		/// <param name="_numClusters"></param>
		/// <param name="data"></param>
		public void InitKMeans()
		{
			numClusters=Convert.ToInt16(txtNumClusters.Text);
      m = Convert.ToDouble(txtM.Text);
			initClusters();
			//drawPoints(X,0f,1f,0f);
		}

		private void initClusters()
		{
			clusters=new FClusterCollection();
			for(int i=0;i<numClusters;i++)
			{
        clusters.Add(new FCluster(X, numClusters,m,i+3));
			}
			//Eliminar las listas si es que no se esta iniciando por primera ves
			if(listOfClustersPoints!=null && listOfClustersPoints[0]!=0)
			{
				for (int i=0;i<listOfClustersPoints.Length;i++)
				{
					gslUserControl.delLista(listOfClustersPoints[i]);
				}
			}
			listOfClustersPoints=new uint[numClusters];			
			drawClusters();
		}
		#endregion

		#region Kmeans



		private void runKM(int iter)
		{
      for (int i = 0; i < iter; i++)
      {
        step();
        drawClusters();
      }     
		}

		/// <summary>
		/// Check the convergence
		/// </summary>
		/// <returns></returns>
		private bool checkConvergence()
		{/*
      
			int stableClusters=0;
			for(int i=0;i<clusters.Count;i++)
			{
				double[] lastMean=(double[])clusters[i].lastClusterMean.Clone();
				if(euclideanDistance(lastMean,clusters[i].ClusterMean)<0.01)
          stableClusters++;
			}
			if(stableClusters==clusters.Count)
				return true;
			else*/
				return false;
		}
		
		private void step()
		{
      //Recalcular los valores de pertenencia
      //Calcular numerador d(center_k,x)
      double[][] distancias = getdistanciasClusterDatos();
      //PAra cada dato
      for (int i = 0; i < X.Length; i++)
      {       
       //Calcular su pertencia con cada cluster
        for (int j = 0; j < numClusters; j++)
        {
          double numerador = distancias[j][i];
          double suma=0;
          for (int k = 0; k < numClusters; k++)
          {
            suma += Math.Pow((numerador/(distancias[k][i])),(2.0/(m-1.0)));
          }
          //Calcular el grado de pertenencia del dato i al cluster j
          clusters[j].clusterBelongings[i] = 1.0 / suma;          
        }
       
      }
      //Recalcular los centros
      recalculaCentros();
      reasignarClusters();
		}

    private void reasignarClusters()
    {

      for (int i = 0; i < X.Length; i++)
      {
        double maxPertenenciaAlcluster = (double)clusters[0].clusterBelongings[i];
        int indiceDelcluster = 0;
        //Calcular su pertencia con cada cluster
        for (int j = 0; j < numClusters; j++)
        {
          //Checar si es el cluster mas cercano
          if ((double)clusters[j].clusterBelongings[i] > maxPertenenciaAlcluster)
          {
            maxPertenenciaAlcluster = (double)clusters[j].clusterBelongings[i];
            indiceDelcluster = j;
          }
        }
        clusters[indiceDelcluster].Add(X[i]);
      }
    }

    private void recalculaCentros()
    {
      for (int j = 0; j < numClusters; j++)
      {
        clusters[j].calculaCentro(X,m);
        clusters[j].Clear();
      }
    }
    
    private double[][] getdistanciasClusterDatos()
    { 
      //Iniciar los renglones
      double[][] result=new double[numClusters][];
      for (int i = 0; i < numClusters; i++)
      {
        //Iniciar el arreglo del renglon
        result[i]=new double[X.Length];
        for (int j = 0; j < X.Length; j++)
        {
          //Clacular la distancia
          result[i][j] = clusters[i].euclideanDistance(X[j]);
        }
      }
      return result;
    }   
    
    
    
		public double euclideanDistance(double[] dato1, double[] dato2)
		{
			double squareSum=0;
			for(int i=0;i<dato1.Length;i++)
			{
				squareSum+=Math.Pow((dato2[i]-dato1[i]),2);
			}
			return squareSum;
		}
		#endregion

		#region Dibujo

		private void drawClusters()
		{
			float inc=1f/(float)clusters.Count;
			for(int i=0;i<clusters.Count;i++)
			{
				drawPoints(clusters[i],1f-inc*i,inc*i,0.5f,i);
			}
		}

		private void drawPoints(double[][] points, float R, float G, float B)
		{
			 listPoints = gslUserControl.Initlista();
			//Dibujar los puntos
			if(points[0].Length==3)
			{
				for(int i=0;i<points.Length;i++)
				{
					gslUserControl.drawPoint(new CVector((float)points[i][0],(float)points[i][1],(float)points[i][2]),R,G,B);
				}
			}
			else
			{
				for(int i=0;i<points.Length;i++)
				{
					gslUserControl.drawPoint(new CVector((float)points[i][0],(float)points[i][1],0f),R,G,B);
				}
			}
			gslUserControl.endLista(listPoints);
			gslUserControl.Refresh();
		}

		private void drawPoints(FCluster cluster, float R, float G, float B,int ik)
		{
		
			if(listOfClustersPoints[ik]!=0)
				gslUserControl.delLista(listOfClustersPoints[ik]);
				
			uint list = gslUserControl.Initlista();
			listOfClustersPoints[ik]=list;
		
			if(cluster.Count>0)
			{
				//Dibujar los puntos
				if(cluster[0].Length==3)
				{
					for(int i=0;i<cluster.Count;i++)
					{
            gslUserControl.drawPoint(new CVector((float)cluster[i][0], (float)cluster[i][1], (float)cluster[i][2]), R, G, B);
					}
				}
				else
				{
					for(int i=0;i<cluster.Count;i++)
					{
						gslUserControl.drawPoint(new CVector((float)cluster[i][0],(float)cluster[i][1],0f),R,G,B);
					}
				}
			}

			if(cluster.clusterCenter.Length==3)
        gslUserControl.drawSphere(new CVector((float)cluster.clusterCenter[0], (float)cluster.clusterCenter[1], (float)cluster.clusterCenter[2]), R, G, B,0.25f);
			else
        gslUserControl.drawSphere(new CVector((float)cluster.clusterCenter[0], (float)cluster.clusterCenter[1], 0f), R, G, B, 0.25f);

			gslUserControl.endLista(listOfClustersPoints[ik]);
			gslUserControl.Refresh();
		}
  
		#endregion
			
		private void btnInit_Click(object sender, System.EventArgs e)
		{
			InitKMeans();
		}

		private void btnRun_Click(object sender, System.EventArgs e)
		{
			this.Cursor=Cursors.WaitCursor;
      int iter=Convert.ToInt16(txtIter.Text);
			runKM(iter);
			this.Cursor=Cursors.Default;
		}

	}
}
