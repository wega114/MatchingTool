using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Threading;

namespace Auto_RF
{
    public partial class Reuse_K : Form
    {
        public Reuse_K()
        {
            InitializeComponent();
            loadProjectItem();
            loadWirelessItem();
            label12.Text = "";
            label13.Text = "";
            label14.Text = "";
            label15.Text = "";
        }


        private void textBox1_Click(object sender, EventArgs e)
        {
            if (checkBox1.CheckState == CheckState.Checked)
            {
                return;
            }

            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Title = "Select a test tree (.znx) to open";
            dlg.Filter = "Test Tree Files | *.znx";
            dlg.DefaultExt = "znx";
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                string selectPath = "";
                selectPath = dlg.FileName;
                if (selectPath == "") return;
                textBox1.Text = selectPath;
            }
        }

        public void loadProjectItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;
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
                        this.comboBox2.Items.Add(str);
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
            List<string> dir;
            string findCFg = "*_Freq.csv";
            string str;
            string freqFolder = shareArea.Location_1 + comboBox2.Text + @"cfg\FreqTable\";
            //AppendMsg("Update Wireless Type");
            //D:\Project\cfg\**_Freq.csv (LTE,WiFi,5F,Common,GSM,GPS,BlueTooth)
            this.comboBox4.Items.Clear();
            this.comboBox4.Text = null;
            if (!Directory.Exists(freqFolder))
            {
                Log.ConsoleOutput("Please select project.");
                return;
            }
            //找檔案"*_Freq.csv"
            dir = new List<string>(
                     Directory.GetFiles(freqFolder, findCFg, SearchOption.TopDirectoryOnly));

            foreach (var item in dir)
            {
                //摘除路徑前面
                str = item.Substring(freqFolder.Length);
                //摘除路徑後面
                this.comboBox4.Items.Add(str.Replace("_Freq.csv", ""));
                //AppendMsg(item.ToString());
            }
        }

        public void loadBandItem()
        {
            //AppendMsg("Update Band");

            //清除band comboBox
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            string freqFile = shareArea.Location_1 + comboBox2.Text + @"\cfg\FreqTable\" + comboBox4.Text + "_Freq.csv";

            if (!File.Exists(freqFile))
            {
                Log.ConsoleOutput(freqFile + " not found!");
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
                this.comboBox1.Items.Add(values[0]);

            }
            reader.Close();

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            shareArea.wirelessName = comboBox4.Text;
            loadBandItem();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            checkInput();

            string NA_FileName = @"C:\Temp\AutoRF\Calibration\" + Path.GetFileName(textBox1.Text);
            RS_ZNB8 NA = new RS_ZNB8();
            NA.loadSTA_name(NA_FileName);


        }

        public void checkInput()
        {
            if (textBox1.Text == "")
            {
                Log.ConsoleOutput("Please select status file.(ZNX)");
                return;
            }
            if (comboBox2.Text == "")
            {
                Log.ConsoleOutput("Please select project.");
                return;
            }
            if (comboBox4.Text == "")
            {
                Log.ConsoleOutput("Please select wireless type.");
                return;
            }
            if (comboBox1.Text == "")
            {
                Log.ConsoleOutput("Please select band.");
                return;
            }
            if (comboBox3.Text == "")
            {
                Log.ConsoleOutput("Please select in or out band.");
                return;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.CheckState == CheckState.Checked)
            {
                textBox1.Text = @"C:\Temp\AutoRF\Calibration\";
                showCalibrationFile();
            }
            else
            {
                textBox1.Text = "";
                dataGridView1.Columns.Clear();

            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            FreqTable.freqFile = shareArea.Location_1 + comboBox2.Text + @"\cfg\FreqTable\" + comboBox4.Text + "_Freq.csv";
            List<TextBox> InBandMarker = new List<TextBox> { textBox6, textBox7, textBox8, textBox9, textBox10, textBox11 };
            List<TextBox> OutBandMarker = new List<TextBox> { textBox12, textBox13, textBox14, textBox15, textBox16, textBox17, textBox18 };
            //Read Frequency table
            int index_freq = 0;
            var reader = new StreamReader(File.OpenRead(FreqTable.freqFile));
            var line = reader.ReadLine();
            int marker_index = 0;
            shareArea.bandName = comboBox1.Text;
            shareArea.InbandMarker.Clear();
            shareArea.OutbandMarker.Clear();
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                if (index_freq == comboBox1.SelectedIndex)
                {
                    var freq = line.Split(',');
                    shareArea.InbandStartFreq = freq[7];
                    shareArea.InbandEndFreq = freq[8];
                    label12.Text = shareArea.InbandStartFreq;
                    label12.Update();
                    label13.Text = shareArea.InbandEndFreq;
                    label13.Update();
                    shareArea.OutbandStartFreq = freq[16];
                    shareArea.OutbandEndFreq = freq[17];
                    label14.Text = shareArea.OutbandStartFreq;
                    label14.Update();
                    label15.Text = shareArea.OutbandEndFreq;
                    label15.Update();
                    for (int k = 1; k < 7; k++)
                    {
                        shareArea.InbandMarker.Add(freq[k]);
                        InBandMarker[marker_index].Text = freq[k];
                        InBandMarker[marker_index].Update();
                        marker_index++;
                    }
                    marker_index = 0;
                    for (int r = 9; r < 16; r++)
                    {
                        shareArea.OutbandMarker.Add(freq[r]);
                        OutBandMarker[marker_index].Text = freq[r];
                        OutBandMarker[marker_index].Update();
                        marker_index++;
                    }
                    break;
                }
                index_freq++;
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            RS_ZNB8 NA = new RS_ZNB8();

            List<TextBox> InBandMarker = new List<TextBox> { textBox6, textBox7, textBox8, textBox9, textBox10, textBox11 };
            List<TextBox> OutBandMarker = new List<TextBox> { textBox12, textBox13, textBox14, textBox15, textBox16, textBox17, textBox18 };
            shareArea.InbandMarker.Clear();
            shareArea.OutbandMarker.Clear();

            for (int k = 0; k < 6; k++)
            {

                shareArea.InbandMarker.Add(InBandMarker[k].Text);
            }
            
            for (int r =0 ; r < 7; r++)
            {
                shareArea.OutbandMarker.Add(OutBandMarker[r].Text);
                
            }

            
            Thread.Sleep(1000);
            //NA.setDisplay();
            //Thread.Sleep(1000);
            //NA.couple();
            //Thread.Sleep(1000);
            NA.closeMarker();
            Thread.Sleep(1000);
            if (comboBox3.SelectedIndex == 0)
            {
                //NA.setFrequency(strAdd(shareArea.InbandStartFreq, -10), strAdd(shareArea.InbandEndFreq, 10));
                //Thread.Sleep(1000);
                NA.setMarker(shareArea.InbandMarker.ToArray());
                Thread.Sleep(1000);
            }
            else
            {
                //NA.setFrequency(shareArea.OutbandStartFreq, shareArea.OutbandEndFreq);
                //Thread.Sleep(1000);
                NA.setMarker(shareArea.OutbandMarker.ToArray());
                Thread.Sleep(1000);
            }
            NA.setSamplePoint();
        }
        public string strAdd(string orgValue, int addValue)
        {
            Double Value = Double.Parse(orgValue);
            Value = Value + addValue;

            return Value.ToString();
        }
        public void showCalibrationFile()
        {
            RS_ZNB8 NA = new RS_ZNB8();
            List<string> FileName = new List<string> { };
            FileName = NA.CatlogFile(@"C:\Temp\AutoRF\Calibration\");
            //richTextBox1.Clear();
            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格

            dataGridView1.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView1.ColumnCount = 1;
            dataGridView1.Columns[0].Width = 500;
            foreach (var item in FileName)
            {
                //richTextBox1.AppendText(item + "\n");
                dataGridView1.Rows.Add(item);
            }
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            RS_ZNB8 NA = new RS_ZNB8();
            if (comboBox3.SelectedIndex == 0)
            {
                NA.saveSTA();
            }
            else
            {
                NA.saveSTA_out();
            }
            Form1 top = new Form1();
            top.RecordUseCount(comboBox2.Text, "Cal-Reuse");
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            shareArea.projectName = comboBox2.Text;
            shareArea.Location_2_project = shareArea.Location_1 + shareArea.projectName + @"\";
            shareArea.Location_3_cfg = shareArea.Location_2_project + @"cfg\";
            Form1 top = new Form1();
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            //comboBox2.Text = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[1].Value.ToString();
            textBox1.Text = @"C:\Temp\AutoRF\Calibration\" + dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }
    }
}
