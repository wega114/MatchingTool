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
    public partial class FreqTable : Form
    {
        public static string freqFolder = shareArea.Location_2_cfg + @"FreqTable\";
        public static string freqFile = "";
        public FreqTable()
        {
            InitializeComponent();
            showFreqTable();
            loadWirelessItem();
            showFreqVersion();
        }

        public void showFreqVersion()
        {
            string readme = freqFolder + "Readme.txt";
            var reader = new StreamReader(File.OpenRead(readme));

            var line0 = reader.ReadLine();
            label2.Text = line0;
        }

        public void showFreqTable()
        {
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
           
            if (!File.Exists(freqFile))
            {
                Log.ConsoleOutput(freqFile + " File not found!");
                return;
            }

            var reader = new StreamReader(File.OpenRead(freqFile));

            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            dataGridView1.ColumnCount = values0.Length;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0[i];
            }
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                dataGridView1.Rows.Add(values);

            }
            reader.Close();

#if commonFreq //append common path 
            var reader_c = new StreamReader(File.OpenRead(shareArea.commonfreqFile));
            var line0_c = reader_c.ReadLine();
            var values0_c = line0_c.Split(',');
            dataGridView1.ColumnCount = values0_c.Length;
            for (var i = 0; i < values0_c.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0_c[i];
            }
            while (!reader_c.EndOfStream)
            {
                var line_c = reader_c.ReadLine();
                var values_c = line_c.Split(',');
                dataGridView1.Rows.Add(values_c);

            }
            reader_c.Close();
#endif
        }
        public void loadWirelessItem()
        {
            List<string> dir;
            string findCFg = "*_Freq.csv";
            string str;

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
            }
            comboBox2.SelectedIndex = shareArea.WirelessSelectIndex - 1;

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            freqFile = freqFolder + comboBox2.Text + "_Freq.csv";            
            showFreqTable();
        }


    }
}
