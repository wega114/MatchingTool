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
    public partial class DeleteSTA : Form
    {
        public DeleteSTA()
        {
            InitializeComponent();
            loadProjectItem();
            label2.Visible = false;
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

        }

        public void loadWirelessItem()
        {
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;
            List<string> dir;
            string findCFg = "*_Freq.csv";
            string str;
            string freqFolder = shareArea.Location_1 + @"cfg\FreqTable\";
            //AppendMsg("Update Wireless Type");
            //D:\Project\cfg\**_Freq.csv (LTE,WiFi,5F,Common,GSM,GPS,BlueTooth)

            //找檔案"*_Freq.csv"
            dir = new List<string>(
                     Directory.GetFiles(freqFolder, findCFg, SearchOption.TopDirectoryOnly));

            foreach (var item in dir)
            {
                //摘除路徑前面
                str = item.Substring(freqFolder.Length);
                //摘除路徑後面
                this.comboBox2.Items.Add(str.Replace("_Freq.csv", ""));
                //AppendMsg(item.ToString());
            }
        }

        public void loadBandItem()
        {
            //AppendMsg("Update Band");

            //清除band comboBox
            this.comboBox3.Items.Clear();
            this.comboBox3.Text = null;
            string freqFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\FreqTable\" + comboBox2.Text + "_Freq.csv";

            if (!File.Exists(freqFile))
            {
                Log.ConsoleOutput(FreqTable.freqFile + " not found!");
                return;
            }
            var reader = new StreamReader(File.OpenRead(freqFile));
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
            
        }

        

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadBandItem();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            showStatus();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".sta is deleted.");
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".znx is deleted.");
                }
            }
            showStatus();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadWirelessItem();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.sta is deleted.");
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.znx is deleted.");
                }
            }
            showStatus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                string fileName_o = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                string fileName_ecal = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                string fileName_o_ecal = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox3.Text + ".sta is deleted.");
                    File.Delete(fileName_o);
                    Log.ConsoleOutput(comboBox3.Text + "_o.sta is deleted.");
                    File.Delete(fileName_ecal);
                    Log.ConsoleOutput(comboBox3.Text + ".sta is deleted.");
                    File.Delete(fileName_o_ecal);
                    Log.ConsoleOutput(comboBox3.Text + "_o.sta is deleted.");
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                string fileName_o = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                string fileName_ecal = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                string fileName_o_ecal = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".znx is deleted.");
                    File.Delete(fileName_o);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.znx is deleted.");
                    File.Delete(fileName_ecal);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".znx is deleted.");
                    File.Delete(fileName_o_ecal);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.znx is deleted.");
                }
            }
            showStatus();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        public void showStatus()
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                string fileName_o = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                string in_fileName_ecal = @"D:\AutoRF\Project\" + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                string out_fileName_ecal = @"D:\AutoRF\Project\" + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                label2.Text = "";
                if (File.Exists(fileName))
                {
                    label2.Visible = true;
                    //label2.Text = "File exists.";
                    label2.Text = File.GetLastWriteTime(fileName).ToString();
                    label2.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label2.Visible = true;
                    label2.Text = "File does not found.";
                    label2.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                label7.Text = "";
                if (File.Exists(fileName_o))
                {
                    label7.Visible = true;
                    //label7.Text = "File exists.";
                    label7.Text = File.GetLastWriteTime(fileName_o).ToString();
                    label7.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label7.Visible = true;
                    label7.Text = "File does not found.";
                    label7.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                label11.Text = "";
                if (File.Exists(in_fileName_ecal))
                {
                    label11.Visible = true;
                    //label2.Text = "File exists.";
                    label11.Text = File.GetLastWriteTime(in_fileName_ecal).ToString();
                    label11.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label11.Visible = true;
                    label11.Text = "File does not found.";
                    label11.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                label12.Text = "";
                if (File.Exists(out_fileName_ecal))
                {
                    label12.Visible = true;
                    //label2.Text = "File exists.";
                    label12.Text = File.GetLastWriteTime(out_fileName_ecal).ToString();
                    label12.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label12.Visible = true;
                    label12.Text = "File does not found.";
                    label12.ForeColor = System.Drawing.SystemColors.ControlText;
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                string fileName_o = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                string fileName_ecal = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                string fileName_o_ecal = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                label2.Text = "";
                if (File.Exists(fileName))
                {
                    label2.Visible = true;
                    //label2.Text = "File exists.";
                    label2.Text = File.GetLastWriteTime(fileName).ToString();
                    label2.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label2.Visible = true;
                    label2.Text = "File does not found.";
                    label2.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                label7.Text = "";
                if (File.Exists(fileName_o))
                {
                    label7.Visible = true;
                    //label7.Text = "File exists.";
                    label7.Text = File.GetLastWriteTime(fileName_o).ToString();
                    label7.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label7.Visible = true;
                    label7.Text = "File does not found.";
                    label7.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                label11.Text = "";
                if (File.Exists(fileName_ecal))
                {
                    label11.Visible = true;
                    //label2.Text = "File exists.";
                    label11.Text = File.GetLastWriteTime(fileName_ecal).ToString();
                    label11.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label11.Visible = true;
                    label11.Text = "File does not found.";
                    label11.ForeColor = System.Drawing.SystemColors.ControlText;
                }
                label12.Text = "";
                if (File.Exists(fileName_o_ecal))
                {
                    label12.Visible = true;
                    //label2.Text = "File exists.";
                    label12.Text = File.GetLastWriteTime(fileName_o_ecal).ToString();
                    label12.ForeColor = System.Drawing.Color.Blue;
                }
                else
                {
                    label12.Visible = true;
                    label12.Text = "File does not found.";
                    label12.ForeColor = System.Drawing.SystemColors.ControlText;
                }
            }
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            showStatus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".sta is deleted.");
                    fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".sta is deleted.");
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".znx is deleted.");
                    fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".znx is deleted.");
                }
            }

            
            showStatus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.sta is deleted.");
                    fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.sta is deleted.");
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.znx is deleted.");
                    fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.znx is deleted.");
                }
            }
           
            showStatus();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedIndex == 0)
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".sta";
                string fileName_o = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.sta";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox3.Text + ".sta is deleted.");
                    File.Delete(fileName_o);
                    Log.ConsoleOutput(comboBox3.Text + "_o.sta is deleted.");
                }
            }
            else
            {
                string fileName = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + ".znx";
                string fileName_o = shareArea.Location_1 + comboBox1.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox1.Text + "_" + comboBox3.Text + "_o.znx";
                if (MessageBox.Show("Delete STA File?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(fileName);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + ".znx is deleted.");
                    File.Delete(fileName_o);
                    Log.ConsoleOutput(comboBox1.Text + "_" + comboBox3.Text + "_o.znx is deleted.");
                }
            }
            showStatus();
        }
    }
}
