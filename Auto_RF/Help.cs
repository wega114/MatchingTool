using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Runtime.InteropServices;
using AxAcroPDFLib;
using AcroPDFLib;


namespace Auto_RF
{
    public partial class Help : Form
    {

        public Help()
        {
            InitializeComponent();
        }

        private void axAcroPDF1_Enter(object sender, EventArgs e)
        {

            axAcroPDF1.LoadFile(@"D:\AutoRF\help.pdf");

        }

    }
}
