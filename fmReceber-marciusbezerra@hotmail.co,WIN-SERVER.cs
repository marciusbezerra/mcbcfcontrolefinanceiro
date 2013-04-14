using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace MCBCF
{
    public partial class fmReceber : Form
    {
        public fmReceber()
        {
            InitializeComponent();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            mnParcelas.Show(button6, 0, button6.Height);
        }
    }
}