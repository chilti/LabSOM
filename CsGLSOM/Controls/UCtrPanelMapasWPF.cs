using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.NET;
using ComponentesGraficosWPF;
using SOM.NET.Mapas;
using MineriaDatos.DistanciaMultidimensional;

namespace SOM.Controls
{
    public partial class UCtrPanelMapasWPF : UserControl
    {

        // This delegate enables asynchronous calls for removing 
        // the controls from de flowlayout.
        delegate void RemoveControlsCallback();
        SOM.NET.Net net = null;
        DistanciaMD distancia = Euclidiana.Instancia;
        private double[][] X = null;

        public UCtrPanelMapasWPF()
        {
            InitializeComponent();
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="net_">The net_.</param>
        public UCtrPanelMapasWPF(SOM.NET.Net net_, DistanciaMD dis, double[][] x_, Mapas maps)
        {
            InitializeComponent();
            net = net_;
            drawMaps(net_, dis, x_, maps);
            distancia = dis;
            X = x_;
        }



        /// <summary>
        /// 
        /// </summary>
        /// <param name="drawC"></param>
        public void drawLabels(bool drawC)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapa)flowLayoutPanel.Controls[i]).DrawLabels = drawC;
            }
        }


        public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapa)flowLayoutPanel.Controls[i]).showClusterContours(neighborsNotInMyClustering);
            }
        }


        public void hideClusterContours()
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapa)flowLayoutPanel.Controls[i]).hideClusterContours();
            }
        }

        public void updateLabelProperties()
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapa)flowLayoutPanel.Controls[i]).updateLabelProperties();
            }
        }

        /// <summary>
        /// Draws the components.
        /// </summary>
        /// <param name="Snet">The snet.</param>
        public void drawMaps(Net Snet, DistanciaMD dis, double[][] x_, Mapas maps)
        {
            net = Snet;
            distancia = dis;
            X = x_;
            if (flowLayoutPanel.Controls.Count < 1)
            {
                //Dibujar el indicador
                if (net.indicator)
                    agregaMapaIndicador(maps.ValoresIndicador);

                //Dibujar UMatrix
                agregaUMatrix(maps.ValoresUMatrix);


                //Dibujar el promedio de 
                agregaSumaPromediosComp(maps.promedioSumaComponentes, maps.minPromedioComp, maps.maxPromedioComp);

                //Dibujar Mapa de frecuencia
                agregaMapaFrecuencia(maps.ValoresFrec);

                agregaMapaQError(maps.ValoresQerror);

                if (drawColorsMapToolStripMenuItem.Checked)
                    agregaMapaColores();

            }
        }

        ///// <summary>
        ///// Draws the components.
        ///// </summary>
        ///// <param name="Snet">The snet.</param>
        //public void drawMaps(Net Snet, DistanciaMD dis, double[][] x_, SOM.Templates.coloresFloat[][] coloresVI, SOM.Templates.coloresFloat[][] coloresSmoothVI)
        //{
        //    net = Snet;
        //    distancia = dis;
        //    X = x_;
        //    if (flowLayoutPanel.Controls.Count < 1)
        //    {
        //        Mapas maps = new Mapas(net, distancia);

        //        ////Dibujar UMatrix
        //        //agregaUMatrix(maps.ValoresUMatrix);
        //        ////Dibujar Mapa de frecuencia
        //        //agregaMapaFrecuencia(maps.ValoresFrec);
        //        //agregaMapaQError(maps.ValoresQerror);

        //        double[][] valoresR = new double[coloresVI.Length][];
        //        double[][] valoresG = new double[coloresVI.Length][];
        //        double[][] valoresB = new double[coloresVI.Length][];

        //        double[][] valoresSVIR = new double[coloresVI.Length][];
        //        double[][] valoresSVIG = new double[coloresVI.Length][];
        //        double[][] valoresSVIB = new double[coloresVI.Length][];


        //        for (int i = 0; i < coloresVI.Length; i++)
        //        {
        //            valoresR[i] = new double[coloresVI[i].Length];
        //            valoresG[i] = new double[coloresVI[i].Length];
        //            valoresB[i] = new double[coloresVI[i].Length];

        //            valoresSVIR[i] = new double[coloresVI[i].Length];
        //            valoresSVIG[i] = new double[coloresVI[i].Length];
        //            valoresSVIB[i] = new double[coloresVI[i].Length];

        //            for (int j = 0; j < coloresVI[i].Length; j++)
        //            {
        //                valoresR[i][j] = (double)coloresVI[i][j].R;
        //                valoresG[i][j] = (double)coloresVI[i][j].G;
        //                valoresB[i][j] = (double)coloresVI[i][j].B;

        //                valoresSVIR[i][j] = (double)coloresSmoothVI[i][j].R;
        //                valoresSVIG[i][j] = (double)coloresSmoothVI[i][j].G;
        //                valoresSVIB[i][j] = (double)coloresSmoothVI[i][j].B;
        //            }
        //        }

        //        agregaMapa("Voronoi Induced", valoresR, valoresG, valoresB);
        //        agregaMapa("Smooth Voronoi Induced", valoresSVIR, valoresSVIG, valoresSVIB);

        //        //if (drawColorsMapToolStripMenuItem.Checked)
        //        //  agregaMapaColores();

        //    }
        //}

        private System.Drawing.Size createSizeOfCompMap()
        {
            System.Drawing.Size size;
            if (net.height > net.width)
            {
                float ratio = (float)net.height / (float)net.width;
                size = new System.Drawing.Size(400, Convert.ToInt32(410 * ratio));
            }
            else
            {
                float ratio = (float)net.width / (float)net.height;
                size = new System.Drawing.Size(Convert.ToInt32(400 * ratio), 410);
            }
            return size;
        }

        private void agregaMapa(string mapName, double[][] valoresR, double[][] valoresG, double[][] valoresB)
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = mapName;
            compMap.Size = createSizeOfCompMap();
            compMap.dibujaMapaValoresComoColores(net.height, net.width, valoresR, valoresG, valoresB);
            flowLayoutPanel.Controls.Add(compMap);
        }

        /// <summary>
        /// 
        /// </summary>
        private void agregaMapaColores()
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = "Colores";
            compMap.Size = createSizeOfCompMap();
            ArrayList coloresRGB = MapaColores.Instancia(net).getValoresColores();
            if (coloresRGB.Count == 2)
            {
                compMap.dibujaMapaValoresComoColores(net.height, net.width, (double[][])coloresRGB[0], (double[][])coloresRGB[1]);
            }
            else if (coloresRGB.Count >= 3)
                compMap.dibujaMapaValoresComoColores(net.height, net.width, (double[][])coloresRGB[0], (double[][])coloresRGB[1], (double[][])coloresRGB[2]);
            flowLayoutPanel.Controls.Add(compMap);
        }


        private void agregaMapaQError(double[][] valores)
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = "Q Error";
            compMap.Size = createSizeOfCompMap();
            compMap.dibujaQE(net.height, net.width, valores);
            flowLayoutPanel.Controls.Add(compMap);
        }

        private void agregaMapaIndicador(double[][] valores)
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = "Indicator";
            compMap.Size = createSizeOfCompMap();
            compMap.dibujaIndicadores(net.height, net.width, valores);
            flowLayoutPanel.Controls.Add(compMap);
        }

        private void agregaMapaFrecuencia(double[][] valores)
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = "Frecuencia";
            compMap.Size = createSizeOfCompMap();
            compMap.dibujaFrecc(net.height, net.width, valores);
            flowLayoutPanel.Controls.Add(compMap);
        }

        private void agregaUMatrix(double[][] valores)
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = "UMatrix";
            compMap.Size = createSizeOfCompMap();
            compMap.dibujaUMatrix(net.height, net.width, valores, net.minUM, net.maxUM);
            flowLayoutPanel.Controls.Add(compMap);
        }

        private void agregaVI(double[][] colores)
        {

        }

        private void agregaSumaPromediosComp(double[][] valores, double min, double max)
        {
            UCtrlMapa compMap = new UCtrlMapa();
            compMap.NombreMapa = "Mean of components sum";
            compMap.Size = createSizeOfCompMap();
            compMap.dibujaValores(valores, min, max);
            flowLayoutPanel.Controls.Add(compMap);
        }

        /// <summary>
        /// Limpia el control
        /// </summary>
        public void clearComponents()
        {
            if (flowLayoutPanel.InvokeRequired)
            {
                RemoveControlsCallback d = new RemoveControlsCallback(clearCrossThreadComponents);
                this.Invoke(d);
            }
            else
            {
                for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
                {
                    UserControl comp = (UserControl)flowLayoutPanel.Controls[i];
                    comp.Dispose();
                }
                flowLayoutPanel.Controls.Clear();
            }
        }

        /// <summary>
        /// Clears the cross thread components.
        /// </summary>
        public void clearCrossThreadComponents()
        {
            this.clearComponents();
        }

        private void updateToolStripMenuItem_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapa)flowLayoutPanel.Controls[i]).reDibujaMalla();
            }

        }


        /// <summary>
        /// 
        /// </summary>
        public void ClearMaps()
        {
            clearCrossThreadComponents();
        }

        private void UCtrPanelMapasWPF_Scroll(object sender, ScrollEventArgs e)
        {
            //flowLayoutPanel.Refresh();
        }

        private void flowLayoutPanel_Scroll(object sender, ScrollEventArgs e)
        {
            //flowLayoutPanel.Refresh();
        }

        private void drawColorsMapToolStripMenuItem_Click(object sender, EventArgs e)
        {
            agregaMapaColores();
        }

        public void modificaTamaño(int incremento)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                flowLayoutPanel.Controls[i].Size = new System.Drawing.Size(flowLayoutPanel.Controls[i].Size.Width + incremento, flowLayoutPanel.Controls[i].Size.Height + incremento);
            }
        }

        private void flowLayoutPanel_MouseEnter(object sender, EventArgs e)
        {
            this.Focus();
        }

        private void flowLayoutPanel_MouseWheel(object sender, EventArgs e)
        {
            //flowLayoutPanel.Refresh();
        }

        private void saveAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                string fileName = saveFileDialog1.FileName;
                for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
                {
                    string[] temp = fileName.Split('.');
                    UCtrlMapa mapa = ((UCtrlMapa)flowLayoutPanel.Controls[i]);
                    if (temp.Length == 2)
                    {
                        mapa.ExportToPng(temp[0] + "_" + mapa.NombreMapa + "." + temp[1]);
                    }
                    else
                        mapa.ExportToPng(temp[0] + "" + mapa.NombreMapa + ".png");

                }
            }
        }

        private void updateMapsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clearCrossThreadComponents();
            drawMaps(net, distancia, X, new Mapas(net, distancia));
        }

    }
}
