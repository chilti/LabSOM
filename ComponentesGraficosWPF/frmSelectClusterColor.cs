using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ComponentesGraficosWPF
{
   public partial class frmSelectClusterColor : Form
   {
      public int indexOfselectedColor = -1;
      private int[,] RGBs;
      public frmSelectClusterColor()
      {
         InitializeComponent();
      }
      public frmSelectClusterColor(int[,] colors, int indexOfselectedColor_)
      {
         InitializeComponent();
         RGBs = colors;
         int len = colors.Length;
         for (int i = 0; i < 50;i ++)
         {
            listBox1.Items.Add(colors[i,0]+","+ colors[i, 1] + ","+colors[i, 2]);
         }
         listBox1.SelectedIndex = indexOfselectedColor_;
         Color color = Color.FromArgb(RGBs[indexOfselectedColor_, 0], RGBs[indexOfselectedColor_, 1], RGBs[indexOfselectedColor_, 2]);
         groupBox1.BackColor = color;
      }
      private void frmSelectClusterColor_Load(object sender, EventArgs e)
      {

      }

      private void button1_Click(object sender, EventArgs e)
      {
         if (listBox1.SelectedIndices.Count > 0)
         {
            indexOfselectedColor = listBox1.SelectedIndices[0];
         }
      }

         private void listView1_SelectedIndexChanged(object sender, EventArgs e)
      {
         if (listBox1.SelectedIndices.Count > 0)
         {
            int indexOfselectedColor_ = listBox1.SelectedIndices[0];
            Color color = Color.FromArgb(RGBs[indexOfselectedColor_, 0], RGBs[indexOfselectedColor_, 1], RGBs[indexOfselectedColor_, 2]);
            groupBox1.BackColor = color;
         }
      }
   }
}
