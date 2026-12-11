using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Reflection;

namespace Auto_RF
{
    public partial class about : Form
    {
        public about()
        {
            InitializeComponent();
            test();
        }
        public void test()
        {
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            string Version = version.ToString();
            string DateTime = System.IO.File.GetLastWriteTime(this.GetType().Assembly.Location).ToString();
            //Log.ConsoleOutput(Version);
            //Log.ConsoleOutput(DateTime);
            label1.Text = "V 3.2";
            label2.Text = DateTime;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
    }
}
