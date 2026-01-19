using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;
using SOM.NET;
using ComponentesGraficosWPF;

namespace SOM.Controls
{
    public partial class UCtrPanelComponentesWPF : UserControl
    {

        private bool ctrlActive = false;

        // This delegate enables asynchronous calls for removing 
        // the controls from de flowlayout.
        delegate void RemoveControlsCallback();

        SOM.NET.Net net = null;

        private bool maximaComponet = false;


        public UCtrPanelComponentesWPF()
        {
            InitializeComponent();

        }


        /// <summary>
        /// Initializes a new instance of the <see cref="usrCtrlMaps"/> class.
        /// </summary>
        /// <param name="data">The data.</param>
        /// <param name="net_">The net_.</param>
        public UCtrPanelComponentesWPF(SOM.NET.Net net_)
        {
            InitializeComponent();

            net = net_;

            drawComponents(net_);
        }

        /// <summary>
        /// Draws the components.
        /// </summary>
        /// <param name="Snet">The snet.</param>
        public void drawComponents(Net Snet)
        {
            net = Snet;
            flowLayoutPanel.Controls.Clear();
            if (flowLayoutPanel.Controls.Count < 1)
            {
                for (int i = 0; i < net.ne; i++)
                {
                    AddComponentWPFMap(net.ComponentNames[i], net.height, net.width, getComponentValuesM(i));
                }
            }
        }

        /// <summary>
        /// Draws the components.
        /// </summary>
        /// <param name="Snet">The snet.</param>
        public void drawComponents(Net Snet, int from, int to)
        {
            net = Snet;
            if (flowLayoutPanel.Controls.Count < 1)
            {
                for (int i = from; (i < to && i < net.ne); i++)
                {
                    AddComponentWPFMap(net.ComponentNames[i], net.height, net.width, getComponentValuesM(i));
                }
            }
        }


        /// <summary>
        /// Draws the components.
        /// </summary>
        /// <param name="Snet">The snet.</param>
        public void drawMaximaComponents(Net Snet)
        {
            net = Snet;
            maximaComponet = true;
            if (flowLayoutPanel.Controls.Count < 1)
            {
                for (int i = 0; i < net.ne; i++)
                {
                    AddComponentWPFMap(net.ComponentNames[i], net.height, net.width, getMaximaComponentValuesM(i));
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="drawC"></param>
        public void drawLabels(bool drawC)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).drawLabels(drawC);
            }
        }

        public void showClusterContours(NeighborsNotInMyClustering[][] neighborsNotInMyClustering)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).showClusterContours(neighborsNotInMyClustering);
            }
        }

        public void hideClusterContours()
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).hideClusterContours();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="drawC"></param>
        public void updateLabelProperties()
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).updateLabelProperties();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="drawC"></param>
        public void drawYearsLabels(bool drawC)
        {
            for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
            {
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).drawYearsLabels(drawC);
            }
        }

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

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nombreComponente"></param>
        /// <param name="ancho"></param>
        /// <param name="alto"></param>
        /// <param name="valores"></param>
        public void AddComponentWPFMap(string nombreComponente, int height, int width, double[][] valores)
        {
            UCtrlMapaComponenteH compMap = new UCtrlMapaComponenteH();
            compMap.NombreComponente = nombreComponente;
            compMap.Size = createSizeOfCompMap();
            flowLayoutPanel.Controls.Add(compMap);
            compMap.Refresh();
            compMap.dibujaMalla(height, width, valores);//Esta al reves el alto y el ancho
        }

        public void AddComponentWPFMap(FlowLayoutPanel flp, string nombreComponente, int height, int width, double[][] valores)
        {
            UCtrlMapaComponenteH compMap = new UCtrlMapaComponenteH();
            compMap.NombreComponente = nombreComponente;
            compMap.Size = createSizeOfCompMap();
            flp.Controls.Add(compMap);
            compMap.Refresh();
            compMap.dibujaMalla(height, width, valores);
        }

        /// <summary>
        /// Gets the component color M.
        /// </summary>
        /// <returns></returns>
        private double[][] getComponentValuesM(int noComponente)
        {
            double[][] result = new double[net.neurons.Length][];

            for (int i = 0; i < net.neurons.Length; i++)
            {
                result[i] = new double[net.neurons[i].Length];
                for (int j = 0; j < net.neurons[i].Length; j++)
                {
                    result[i][j] = net.neurons[i][j].w[noComponente];
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the component color M.
        /// </summary>
        /// <returns></returns>
        private double[][] getComponentValuesM(Net sNet, int noComponente)
        {
            double[][] result = new double[sNet.neurons.Length][];

            for (int i = 0; i < sNet.neurons.Length; i++)
            {
                result[i] = new double[sNet.neurons[i].Length];
                for (int j = 0; j < sNet.neurons[i].Length; j++)
                {
                    result[i][j] = sNet.neurons[i][j].w[noComponente];
                }
            }
            return result;
        }

        /// <summary>
        /// Gets the maximun component in the voronoi set
        /// </summary>
        /// <returns></returns>
        private double[][] getMaximaComponentValuesM(int noComponente)
        {
            double[][] result = new double[net.neurons.Length][];

            for (int i = 0; i < net.neurons.Length; i++)
            {
                result[i] = new double[net.neurons[i].Length];
                for (int j = 0; j < net.neurons[i].Length; j++)
                {
                    double maxTemp = double.MinValue;
                    double compG = maxTemp;
                    for (int g = 0; g < net.neurons[i][j].voronoiVectors.Count; g++)
                    {
                        compG = ((double[])net.neurons[i][j].voronoiVectors[g])[noComponente];
                        if (compG > maxTemp)
                            maxTemp = compG;
                    }
                    result[i][j] = compG;
                }
            }
            return result;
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
            updateDrawing();
        }


        public void updateDrawing()
        {
            clearCrossThreadComponents();
            if (maximaComponet)
                drawMaximaComponents(net);
            else
                drawComponents(net);
        }

        private void flowLayoutPanel_Scroll(object sender, ScrollEventArgs e)
        {
            ////PAra que se repinten los mapas
            //flowLayoutPanel.Refresh();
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

        private void flowLayoutPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (ctrlActive)
            {
                int dl = e.Delta;
            }
        }

        private void flowLayoutPanel_MouseWheel(object sender, MouseEventArgs e)
        {

            //if (ctrlActive)
            //{
            //  int dl = e.Delta;
            //  int numberOfTextLinesToMove = e.Delta * SystemInformation.MouseWheelScrollLines / 120;
            //}
            //flowLayoutPanel.Refresh();
        }

        private void flowLayoutPanel_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            ctrlActive = e.Control;
        }

        private void UCtrPanelComponentesWPF_KeyDown(object sender, KeyEventArgs e)
        {
            ctrlActive = e.Control;
        }

        private void UCtrPanelComponentesWPF_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void saveAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                string fileName = saveFileDialog1.FileName;
                for (int i = 0; i < flowLayoutPanel.Controls.Count; i++)
                {
                    saveMap(fileName, i);
                }
            }
        }

        private void saveMap(FlowLayoutPanel flp, string fileName, int i)
        {
            string[] temp = fileName.Split('.');
            if (temp.Length == 2)
            {
                ((UCtrlMapaComponenteH)flp.Controls[0]).ExportToPng(temp[0] + "" + i + "." + temp[1]);
            }
            else
                ((UCtrlMapaComponenteH)flp.Controls[0]).ExportToPng(temp[0] + "" + i + ".png");
        }

        private void saveMap(string fileName, int i)
        {
            string[] temp = fileName.Split('.');
            if (temp.Length == 2)
            {
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).ExportToPng(temp[0] + "" + i + "." + temp[1]);
            }
            else
                ((UCtrlMapaComponenteH)flowLayoutPanel.Controls[i]).ExportToPng(temp[0] + "" + i + ".png");
        }


        public void saveAllWithShowing(Net sNet)
        {
            if (saveFileDialog1.ShowDialog().Equals(DialogResult.OK))
            {
                string fileName = saveFileDialog1.FileName;
                flowLayoutPanel.Controls.Clear();

                for (int i = 0; i < sNet.ne; i++)
                {
                    //Add map to panel
                    AddComponentWPFMap(sNet.ComponentNames[i], sNet.width, sNet.height, getComponentValuesM(sNet, i));
                    this.Refresh();
                    System.Threading.Thread.Sleep(1);
                    saveMap(flowLayoutPanel, fileName, i);
                    flowLayoutPanel.Controls.Clear();
                }

            }
        }


    }
}
