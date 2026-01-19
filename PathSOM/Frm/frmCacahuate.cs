using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using SOM.Util;

namespace LabSOM2D.Frm
{
    public partial class frmCacahuate : Form
    {
        public int points = 1000;
        public double[][] data = null;
        
        public frmCacahuate()
        {
            InitializeComponent();
        }

        private void btnAcept_Click(object sender, EventArgs e)
        {
            points = Convert.ToInt16(txtNoPoints.Text);
            dataGenerator dataGen = new dataGenerator();
            data = dataGen.cacahute(points);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
