using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Microsoft.VisualBasic.Devices;

namespace Auto_RF
{
    public partial class License : Form
    {
        public License()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please input license key!");
                return;
            }
            string licenseDir = shareArea.Location_2_cfg + "license.txt";
            if (File.Exists(licenseDir))
            {
                if (MessageBox.Show("Are you sure to update license?", "Update license?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                {
                    return;
                }
                File.Delete(licenseDir);
            }
            File.WriteAllText(licenseDir, textBox1.Text);
            MessageBox.Show("License is updated. Please restart tool.");

            Form1.closeForm = true;


            this.Close();
            this.Dispose();

        }

        public void getLiecense()
        {
            bool ret = false;
            String comName = System.Environment.GetEnvironmentVariable("COMPUTERNAME");
            string msg =  $"2200,Tool:LoadPull,PC:{comName}";
            string rev = "";
            SocketClient.sendMsg = msg;
            SocketClient rSocketClient = new SocketClient();

            rSocketClient.connect();
            rev = rSocketClient.sendSocketMsg();
            //MessageBox.Show(rev);
            var values = rev.Split(',');
            if (string.Compare(values[0], "OK") == 0)
            {
                string licenseFile = shareArea.Location_2_cfg + "license.txt";
                if (File.Exists(licenseFile))
                {
                    File.Delete(licenseFile);
                }
                File.WriteAllText(licenseFile, values[1]);
                MessageBox.Show("Status check OK. Please restart tool.");
                Form1.closeForm = true;


                this.Close();
                this.Dispose();
            }
            else
            {
                MessageBox.Show("Status check FAIL.");
            }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
    }
}
