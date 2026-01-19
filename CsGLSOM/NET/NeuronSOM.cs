using System;

namespace SOM.NET
{
	/// <summary>
	/// Descripción breve de NeuronSOM.
	/// </summary>
	public class NeuronSOM
	{
		public NeuronSOM()
		{
			//
			// TODO: agregar aquí la lógica del constructor
			//
		}
		/// <summary>
		/// vector de pesos
		/// </summary>
		public double[] w=null;
		/// <summary>
		/// nombre de la neurona(posicion i,j en la red)
		/// </summary>
		public string name="Noname";
		/// <summary>
		/// activacion actual
		/// </summary>
		public double activacion=0;
		/// <summary>
		/// renglon en el arregle de neuronas
		/// </summary>
		public int ia;
		/// <summary>
		/// columna en el que se encuantra la neurona
		/// </summary>
		public int ja;
		/// <summary>
		/// coordenada en z
		/// </summary>
		public int ka;
		/// <summary>
		/// si los pesos se inicializaron aleatoriamente
		/// </summary>
		public bool isRandom=false;

		public double promUM;

		public ArrayList Asociatedfeatures=new ArrayList();
		

		public NeuronSOM(int numEn, int i_, int j_)
		{
			//
			// TODO: Add constructor logic here
			//
			w=new double[numEn];
			graphicalPos = new CVector(i_,j_,0);
			name=""+i_+""+j_;
			ia=i_;
			ja=j_;
		}		

		public NeuronSOM(int numEn, int i_, int j_,bool random, double size)
		{
			//
			// TODO: Add constructor logic here
			//
			isRandom=random;
			w=new double[numEn];
			graphicalPos = new CVector(i_,j_,0);
			name=""+i_+""+j_;
			ia=i_;
			ja=j_;
			if(random)
				initializeW2(i_*j_,size);
			else
				initializeW();
		}
		public NeuronSOM(int numEn, int i_, int j_,bool random)
		{
			//
			// TODO: Add constructor logic here
			//
			isRandom=random;
			w=new double[numEn];
			graphicalPos = new CVector(i_,j_,0);
			name=""+i_+""+j_;
			ia=i_;
			ja=j_;
			if(random)
				initializeW2(i_*j_);
			else
				initializeW();

		}

		public NeuronSOM(int numEn, int i_, int j_,bool random, bool data)
		{
			//
			// TODO: Add constructor logic here
			//
			isRandom=random;
			w=new double[numEn];
			graphicalPos = new CVector(i_,j_,0);
			name=""+i_+""+j_;
			ia=i_;
			ja=j_;
			if(random)
				initializeW(random);
			else
				initializeW();

		}


		/// <summary>
		/// Calcula la ectivacion de la neurona dado el patron
		/// </summary>
		/// <param name="x">el vector patron</param>
		/// <returns></returns>
		public double getActiva(double[] x)
		{
			double act=0;
			for (int i=0;i<x.Length;i++)
			{
				act+=Math.Pow((x[i]-w[i]),2);
			}
			act=Math.Sqrt(act);
			activacion=act;
			return act;
		}

		public void actualizaW(double[] x, double h,Neuron win,int t)
		{
			if(t<1000 && isRandom)
			{
				for(int i=0;i<x.Length;i++)
				{
					w[i]=w[i]+h*(x[i]-w[i]);
				}
			}
			else
			{
				for(int i=0;i<x.Length;i++)
				{
					w[i]=w[i]+h*(x[i]-win.w[i]);
				}
			}
		}

		public void actualizaWWin(double[] x, double h,Neuron win,int t)
		{			
			for(int i=0;i<x.Length;i++)
			{
				w[i]=w[i]+h*(x[i]-win.w[i]);
			}
		}

		public void actualizaWWin(double[] x, double h,Neuron win,int t)
		{			
			for(int i=0;i<x.Length;i++)
			{
				w[i]=w[i]+h*(x[i]-win.w[i]);
			}
		}

		public void actualizaWYo(double[] x, double h,Neuron win,int t)
		{			
			for(int i=0;i<x.Length;i++)
			{
				w[i]=w[i]+h*(x[i]-w[i])*win.activacion/activacion;
			}
		}

		public void actualizaWTeuvo(double[] x, double h,Neuron win,int t)
		{			
			for(int i=0;i<x.Length;i++)
			{					
				w[i]=w[i]+h*(x[i]-w[i]);
			}			
		}

			
		/// <summary>
		/// inicializa los pesos en cero
		/// </summary>
		public void initializeW()
		{			
			for(int i=0;i<w.Length;i++)
				w[i]=0;
		}
		/// <summary>
		/// inicializa los pesos entre cero y uno
		/// </summary>
		public void initializeW(bool random)
		{
			Thread.Sleep(10);
			Random ri=new Random();
			for(int i=0;i<w.Length;i++)
				w[i]=ri.Next();
		}


		/// <summary>
		/// inicializa los pesos entre el tamaño dado
		/// </summary>
		public void initializeW2(int seed, double size)
		{
			Thread.Sleep(10);
			Random ri=new Random();
			for(int i=0;i<w.Length;i++)
			{
				w[i]=((double)ri.Next((int)size))-(size/2.0);
			}			
		}

		public void initializeW2(int seed)
		{			
			double size=12.0;
			Random ri=new Random(seed);
			for(int i=0;i<w.Length;i++)
			{
				w[i]=((double)ri.Next((int)size))-(size/2.0);
			}
		}


		//*********************************************
		public double getDistancia(Neuron n)
		{
			double d=0;
			for (int i=0;i<w.Length;i++)
			{
				d+=Math.Pow((w[i]-n.w[i]),2);
			}
			d=Math.Sqrt(d);
			return d;
		}
	}
}
