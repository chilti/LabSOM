using System;

namespace SOMViBlioSOM.AlgoritmosEntrenamiento.Mallas
{
  /// <summary>
  /// Summary description for MallaHexagonal.
  /// </summary>
  public class MallaHexagonal : Malla
  {
    #region constructores

    /// <summary>
    /// Inicializa los atributos que constituyen esta clase.
    /// </summary>
    public MallaHexagonal()
    {
    }

    #endregion

    #region métodos

    /// <summary>
    /// Inicializa las distancias en la retícula con un orden preestablecido.
    /// </summary>
    /// <param name="_renglones_">Número de celdas a lo largo.</param>
    /// <param name="_columnas_">Número de celdas a lo ancho.</param>
    /*
			_   _   _
		  _/ \_/ \_/ \
		 / \_/ \_/ \_/
		 \_/ \_/ \_/ \
		   \_/ \_/ \_/

		 */
    /*
		public override void InicializaDistancias (int _renglones_, int _columnas_) {
			double flag1, flag2;
			int distancia, K, tmp, x1, y1, x2, y2;

			x1 = y1 = x2 = y2 = 0; // punto inicial = punto final = (0,0)
			K = _renglones_ * _columnas_;
			this.distancias = new int[K, K];

			for (int i = 0; i < K; i++)
			{
				flag1 = y1 % 2; // flag1 = 0 si estoy en columna inicial par
				for (int j = i; j < K; j++)
				{
					flag2 = y2 % 2; // flag2 = 0 si estoy en columna final par
					tmp = (int)Math.Sqrt(Math.Pow(y2 - y1, 2));
					distancia = tmp; // movimientos diagonales
					tmp = x1 + (tmp / 2); // misma columna || columnas pares || columnas impares || columna impar -> par
					if (flag1 == 0 && flag2 != 0) // de columna par -> impar
						tmp++; // movimiento parcial horizontalmente
					if (x1 == x2 || tmp > x2) // mismo renglón
						tmp = x2; // movimiento parcial horizontalmente
					distancia += (int)Math.Sqrt(Math.Pow(x2 - tmp, 2)); // movimiento vertical
					this.distancias[i, j] = distancia;
					this.distancias[j, i] = distancia;
					x2 += (y2 + 1) / _columnas_;
					y2 = (y2 + 1) % _columnas_;
				}
				x1 += (y1 + 1) / _columnas_;
				y1 = (y1 + 1) % _columnas_;
				x2 = x1;
				y2 = y1;
			}
		}
		*/

    /// <summary>
    /// Inicializa las distancias en la retícula con un orden preestablecido.
    /// </summary>
    /// <param name="_renglones_">Número de celdas a lo largo.</param>
    /// <param name="_columnas_">Número de celdas a lo ancho.</param>
    /*
		  _   _   _
		 / \_/ \_/ \_
		 \_/ \_/ \_/ \
		 / \_/ \_/ \_/
		 \_/ \_/ \_/

		 */
    public override void InicializaDistancias(int _renglones_, int _columnas_)
    {
      double flag1, flag2;
      int distancia, K, tmp, x1, y1, x2, y2;

      x1 = y1 = x2 = y2 = 0; // punto inicial = punto final = (0,0)
      K = _renglones_ * _columnas_;
      this.distancias = new int[K, K];

      for (int i = 0; i < K; i++)
      {
        flag1 = y1 % 2; // flag1 = 0 si estoy en columna inicial par
        for (int j = i; j < K; j++)
        {
          flag2 = y2 % 2; // flag2 = 0 si estoy en columna final par
          tmp = (int)Math.Sqrt(Math.Pow(y2 - y1, 2));
          distancia = tmp; // movimientos diagonales
          tmp = x1 + (tmp / 2); // misma columna || columnas pares || columnas impares || columna par -> impar
          if (flag1 != 0 && flag2 == 0) // de columna impar -> par
            tmp++; // movimiento parcial horizontalmente
          if (x1 == x2 || tmp > x2) // mismo renglón
            tmp = x2; // movimiento parcial horizontalmente
          distancia += (int)Math.Sqrt(Math.Pow(x2 - tmp, 2)); // movimiento vertical
          this.distancias[i, j] = distancia;
          this.distancias[j, i] = distancia;
          x2 += (y2 + 1) / _columnas_;
          y2 = (y2 + 1) % _columnas_;
        }
        x1 += (y1 + 1) / _columnas_;
        y1 = (y1 + 1) % _columnas_;
        x2 = x1;
        y2 = y1;
      }
    }

    #endregion
  }
}
