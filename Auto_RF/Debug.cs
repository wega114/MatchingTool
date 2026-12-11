using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Media;

namespace Auto_RF
{
    public partial class Debug : Form
    {
        public Debug()
        {
            InitializeComponent();
            loadBandItem();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            QRCT QRCT = new QRCT();
            QRCT.Open();
        }
        public static string[] bandMap = { "0", "1", "2", "3", "4", "6", "7", "8", "9", "10", "11", "12", "13", "16", "17", "18", "19", "20", "21", "23", "24", "25", "26", "27", "27", "27", "28", "29", "30", "31", "32", "33", "34", "35", "36", "37", "38", "39", "40", "40", "41", "42", "43", "N", "44", "45", "46", "47", "N", "N", "N", "48", "N", "49", "50", "51", "N", "N", "52", "53", "N", "54", "N", "N", "N", "N", "N" };
        public static string[] RxChannel = { "300", "900", "1200", "1950", "2525", "3100", "3625", "3975", "4450", "4850", "5095", "5230", "5330", "5790", "8925", "6075", "6300", "6525", "7000", "7870", "8365", "8865", "9125", "9435", "N", "N", "9715", "9820", "9895", "10140", "36100", "36275", "36650", "37250", "37650", "38000", "38450", "39150", "40620", "N", "42590", "44590", "46090", "46690", "50665", "54890", "55990", "57490", "58665", "59115", "59640", "60197", "65986", "66886", "67436", "67686", "68086", "68461", "68761", "68961", "69011", "69251", "69891", "70341", "70456", "N", "70571" };
        public static string[] TxChannel = { "18300", "18900", "19575", "20175", "20525", "21100", "21625", "21975", "22450", "22850", "23095", "23230", "23330", "23790", "23925", "24075", "24300", "24525", "25000", "25870", "26365", "26865", "27125", "27435", "N", "N", "N", "27710", "27785", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "N", "131522", "132322", "N", "132822", "N", "133047", "133297", "133497", "133547", "133787", "N", "N", "134092", "N", "134207" };
        
        public void showChannel()
        {
            label2.Text = "TX channel : " + TxChannel[comboBox3.SelectedIndex];
            label4.Text = "RX channel : " + RxChannel[comboBox3.SelectedIndex];
        }

        public void Marker()
        {
            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格

            string lteFre = @"D:\AutoRF\Project\cfg\FreqTable\LTE_Freq.csv";
            var reader = new StreamReader(File.OpenRead(lteFre));

            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView1.ColumnCount = values0.Length;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0[i];
            }
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                if (string.Compare(values[0], comboBox3.Text)==0)
                {
                    dataGridView1.Rows.Add(values);
                }

            }
            reader.Close();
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
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            showChannel();
            Marker();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            string debugFolder = shareArea.Location_1 + @"Debug\";
            if (!Directory.Exists(debugFolder))
            {
                Directory.CreateDirectory(debugFolder);
            }
            if (checkSTA() != MS.Ret_OK)
                return;

            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            NA.reset();
            NA.loadSTAdebug();

        }

        public int checkSTA()
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            string debugFile = shareArea.Location_1 + @"Debug\" + comboBox3.Text + ".sta";

            if (NA.connect() == MS.Ret_NOK) return MS.Ret_NOK;
            shareArea.Location_2_project = @"D:\AutoRF\Project\Merlot\";
            FreqTable.freqFile = @"D:\AutoRF\Project\Merlot\cfg\FreqTable\LTE_Freq.csv";
            shareArea.wirelessName = "LTE";
            SoundPlayer player = new SoundPlayer();

            if (!File.Exists(debugFile))
            {
                try
                {
                    NA.reset();
                    NA.setSamplePoint();
                    NA.setFrequency(shareArea.OutbandStartFreq, shareArea.OutbandEndFreq);
                    NA.setMarker(shareArea.OutbandMarker.ToArray());
                    NA.setDisplay();
                }
                catch
                { return MS.Ret_NOK; }

                Log.ConsoleOutput("Calibration setting is ready!");

                player.SoundLocation = @"C:\AutoRF\sound\cali.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放


                if (MessageBox.Show("Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTAdebug();
                }
                return MS.Ret_Cali;
            }
            return MS.Ret_OK;
        }
    }
}
