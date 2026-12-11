using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Auto_RF
{
   
    public partial class CreateVersion : Form
    {
        public static string newVersion = "";
        public CreateVersion()
        {
            InitializeComponent();
            label3.Text = "Project : " + shareArea.projectName;
            label3.Update();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string dir = shareArea.Location_2_project + textBox1.Text;
            if (Directory.Exists(dir))
            {
                MessageBox.Show("Version Name has existed.");
                return;
            }
            Directory.CreateDirectory(dir);
            if (Directory.Exists(dir))
            {
                MessageBox.Show("Version : " + textBox1.Text + " is created!");
                newVersion = textBox1.Text;
                this.Close();
            }
            else
            {
                MessageBox.Show("Version : " + textBox1.Text + " create fail.");
            }
        }
    }
}
