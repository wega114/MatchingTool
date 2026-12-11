using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Xml;
using System.Xml.Linq;

namespace Auto_RF
{
    public partial class QRCTConfigModify : Form
    {
        public QRCTConfigModify()
        {
            InitializeComponent();
            loadProjectItem();
            loadBandItem();
            showConfig();
        }

        public void showConfig()
        {
            string NewConfigName = shareArea.Location_1 + comboBox1.Text + @"\cfg\QRCT\" + comboBox3.Text + ".qstate";
            Log.ConsoleOutput(NewConfigName);
            if (!File.Exists(NewConfigName))
            {
                label17.Text = "Config file is not existed.";
                return;
            }
            else
            {
                label17.Text = "Config file is existed.";
            }


            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(NewConfigName);
            XmlNode memberlist = xmlDoc.SelectSingleNode("Macro");
            XmlNodeList nodelist = memberlist.ChildNodes;

            textBox1.Text = nodelist[8].ChildNodes[22].InnerText;
            textBox2.Text = nodelist[9].ChildNodes[22].InnerText;
            textBox3.Text = nodelist[10].ChildNodes[22].InnerText;

            textBox4.Text = nodelist[19].ChildNodes[22].InnerText;
            textBox5.Text = nodelist[20].ChildNodes[22].InnerText;
            textBox6.Text = nodelist[21].ChildNodes[22].InnerText;
            textBox7.Text = nodelist[31].ChildNodes[22].InnerText;
            textBox8.Text = nodelist[32].ChildNodes[22].InnerText;
            textBox9.Text = nodelist[33].ChildNodes[22].InnerText;
            

        }

        public void loadProjectItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            //AppendMsg("Update Project");
            //搜尋 Project 下的非 cfg 資料夾
            Log.ConsoleOutput("Top Folder " + shareArea.Location_1);
            if (Directory.Exists(shareArea.Location_1))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_1, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_1.Length);
                    if (!string.Equals(str, "cfg"))
                        this.comboBox1.Items.Add(str);
                    //AppendMsg(dirP.ToString());
                }
            }
            else
            {
                Log.ConsoleOutput("Top Project Folder is not found!");
            }
            //this.comboBox1.SelectedIndex = shareArea.ProjectSelectIndex;
            comboBox1.SelectedIndex = shareArea.ProjectSelectIndex;
        }
        public void loadBandItem()
        {
            //AppendMsg("Update Band");
            string lteFre = @"D:\AutoRF\Project\Merlot\cfg\FreqTable\LTE_Freq.csv";
            //清除band comboBox
            this.comboBox3.Items.Clear();
            this.comboBox3.Text = null;
            if (!File.Exists(lteFre))
            {
                Log.ConsoleOutput(lteFre + " not found!");
                return;
            }
            var reader = new StreamReader(File.OpenRead(lteFre));
            //捨棄 title (第一行)
            var line1 = reader.ReadLine();
            var values1 = line1.Split(',');

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                //取第一欄
                this.comboBox3.Items.Add(values[0]);

            }
            reader.Close();
            comboBox3.SelectedIndex = shareArea.BandSelectIndex;
        }
        private void ConfigFileModify()
        {
            string NewConfigName = shareArea.Location_1 + comboBox1.Text + @"\cfg\QRCT\" + comboBox3.Text + ".qstate";

            if (!File.Exists(NewConfigName))
            {
                Log.ConsoleOutput("Config file is not existed.");
                return;
            }

      
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(NewConfigName);
            XmlNode memberlist = xmlDoc.SelectSingleNode("Macro");
            XmlNodeList nodelist = memberlist.ChildNodes;

            nodelist[8].ChildNodes[22].InnerText = textBox1.Text;
            nodelist[9].ChildNodes[22].InnerText = textBox2.Text;
            nodelist[10].ChildNodes[22].InnerText = textBox3.Text;
            nodelist[19].ChildNodes[22].InnerText = textBox4.Text;
            nodelist[20].ChildNodes[22].InnerText = textBox5.Text;
            nodelist[21].ChildNodes[22].InnerText = textBox6.Text;
            nodelist[31].ChildNodes[22].InnerText = textBox7.Text;
            nodelist[32].ChildNodes[22].InnerText = textBox8.Text;
            nodelist[33].ChildNodes[22].InnerText = textBox9.Text;

            xmlDoc.Save(NewConfigName);
            //File.Copy(NewConfigName, LTEConfig, true);
            Log.ConsoleOutput(NewConfigName + " has been modified.");

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            showConfig();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            showConfig();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Modify setting config?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                ConfigFileModify();
                
                this.Close();
                this.Dispose();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string NewConfigName = shareArea.Location_1 + comboBox1.Text + @"\cfg\QRCT\" + comboBox3.Text + ".qstate";
            if (!File.Exists(NewConfigName))
            {
                Log.ConsoleOutput("Config file is not existed.");
                return;
            }
            if (MessageBox.Show("Delete setting config?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                
                File.Delete(NewConfigName);
                Log.ConsoleOutput(NewConfigName + " has been deleted.");
                this.Close();
                this.Dispose();
            }
        }
    }
}
