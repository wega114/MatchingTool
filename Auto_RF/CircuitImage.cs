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
    public partial class CircuitImage : Form
    {
        public CircuitImage()
        {
            InitializeComponent();
            loadPathItem();
            selectItem();

            //comboBox1.Text = shareArea.projectName;
            
        }
        public void selectItem()
        {
            foreach (var item in comboBox1.Items)
            {
                //Log.ConsoleOutput(shareArea.bandName);
                //Log.ConsoleOutput(item.ToString());
                if (item.ToString().Contains(shareArea.bandName))
                {
                    comboBox1.Text = item.ToString();
                    break;
                }
            }
        }

        public void loadPathItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            string circuitPathFolder = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\circuit";
            //AppendMsg("Update Project");
            //搜尋 Project 下的非 cfg 資料夾
            Log.ConsoleOutput("Top Folder " + circuitPathFolder);
            if (Directory.Exists(circuitPathFolder))
            {
                dirP = new List<string>(
                    Directory.GetFiles(circuitPathFolder, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    //str = item.Substring(circuitPathFolder.Length);
                    str = Path.GetFileNameWithoutExtension(item);
                    this.comboBox1.Items.Add(str);
                }
            }
            else
            {
                Log.ConsoleOutput("Top Project Folder is not found!");
            }
            //this.comboBox1.Items.Add("New");
            //this.comboBox1.SelectedIndex = shareArea.ProjectSelectIndex;
        }
        public void showCircuitPic(string picFile)
        {
            
            this.pictureBox1.Image = Image.FromFile(picFile);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string png = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\circuit\" + comboBox1.Text + @".png";
            showCircuitPic(png);
        }
    }
}
