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
using System.Media;
using System.Net.NetworkInformation;


namespace Auto_RF
{
    public partial class Pre_cali : Form
    {
        public Pre_cali()
        {
            InitializeComponent();
            loadProjectItem();
            checkEcalPath();
            for (int i = 0; i < checkedListBox2.Items.Count; i++)
            {
                checkedListBox2.SetItemChecked(i, true);
            }

        }

        public bool checkInstrument()
        {
            bool ret = pingLAN("192.168.200.2");
            if (ret)
            {
                shareArea.NA_instrument = 1;
                RS_ZNB8 NA = new RS_ZNB8();
                NA.checkNAFolder();
                return true;
            }
            ret = pingLAN("192.168.200.25");
            if (ret)
            {
                shareArea.NA_instrument = 0;
                Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
                NA.checkNAFolder();
                return true;
            }
            MessageBox.Show("Please connect Network Analyzer or check LAN interface\nSet Static IP : 192.168.200.X");
            return false;
        }

        public bool pingLAN(string ip)
        {
            Ping pingSender = new Ping();
            try
            {
                PingReply reply = pingSender.Send(ip, 500);//第一個引數為ip地址,第二個引數為ping的時間

                if (reply.Status == IPStatus.Success)
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        Log.ConsoleOutput("ping " + ip + " OK");
                    });
                    //ping的通
                    return true;

                }
                else
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        Log.ConsoleOutput("ping " + ip + " Fail");
                    });
                    return false;
                    //ping不通

                }
            }
            catch
            {
                return false;
            }

        }
        public void checkEcalPath()
        {
            string EcalPath = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\Ecal";
            if (!Directory.Exists(EcalPath))
            {
                Directory.CreateDirectory(EcalPath);
            }

            EcalPath = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\Ecal";
            if (!Directory.Exists(EcalPath))
            {
                Directory.CreateDirectory(EcalPath);
            }
        }
        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Pre_cali_Load(object sender, EventArgs e)
        {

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
           
            //this.comboBox1.SelectedIndex = shareArea.ProjectSelectIndex;

            dirP = null;
            GC.Collect();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                checkedListBox2.Enabled = true;
            }
            else
            {
                checkedListBox2.Enabled = false;
            }
            loadItem();
        }

        private void loadItem()
        {
            checkedListBox1.Items.Clear();
            string EcalPath = "";
            if (shareArea.NA_instrument == 0)
            {
                EcalPath = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\";
            }
            else
            {
                EcalPath = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\Ecal\";
            }
            //string[] bandList = {"B1","B2","B3","B4","B5","B7","B8","B9","B10","B11","B12","B13","B14","B17","B18","B19","B20","B21","B22","B24","B25","B26","B27","B28","B28a","B28b","B29","B30","B31","B32","B33","B34","B35","B36","B37","B38","B39","B40","B41","B41C","B42","B43","B44","B45","B46","B47","B48","B49","B50","B51","B52","B53","B65","B66","B67","B68","B69","B70","B71","B72","B73","B74","B75","B76","B85","B86","B87"};
            string FileName_in = "";
            string FileName_out = "";
            if (comboBox1.SelectedIndex == 0)
            {
                for (var i = 0; i < BandList.Count; i++)
                {
                    foreach (var item in checkedListBox2.CheckedItems)
                    {
                        if (BandList[i].Contains(item.ToString().ToUpper()))
                        {
                            checkedListBox1.Items.Add(BandList[i]);
                            break;
                        }
                    }
                }
            }
            else if (comboBox1.SelectedIndex == 1)
            { 
                for (var i = 0; i < BandList.Count; i++)
                {
                    if (shareArea.NA_instrument == 0)
                    {
                        FileName_in = EcalPath + comboBox2.Text + "_" + BandList[i] + ".sta";
                        FileName_out = EcalPath + comboBox2.Text + "_" + BandList[i] + "_o.sta";
                    }
                    else
                    {
                        FileName_in = EcalPath + comboBox2.Text + "_" + BandList[i] + ".znx";
                        FileName_out = EcalPath + comboBox2.Text + "_" + BandList[i] + "_o.znx";
                    }
                    Console.WriteLine("Ecal in:" + FileName_in);
                    Console.WriteLine("Ecal out:" + FileName_out);
                    if (File.Exists(FileName_in) && File.Exists(FileName_out))
                    {
                        checkedListBox1.Items.Add(BandList[i]);
                    }
                }
            }
        }
        public static List<string> BandList = new List<string> { };
        public void loadBandItem(string project)
        {
            //AppendMsg("Update Band");
            BandList.Clear();

            string freqTable = shareArea.Location_1 + project + @"\cfg\FreqTable\Customization_Freq.csv";
            if (!File.Exists(freqTable))
            {
                Log.ConsoleOutput(FreqTable.freqFile + " not found!");
                return ;
            }
            var reader = new StreamReader(File.OpenRead(freqTable));
            //捨棄 title (第一行)
            var line1 = reader.ReadLine();
            var values1 = line1.Split(',');

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                //取第一欄
                BandList.Add(values[0]);
                //Console.WriteLine("band:" + values[0]);
            }
            reader.Close();
            GC.Collect();
    
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!checkInstrument()) return;
            Log.ConsoleOutput("shareArea.NA_instrument:" + shareArea.NA_instrument);
            shareArea.projectName = comboBox2.Text;
            shareArea.Location_2_project = shareArea.Location_1 + shareArea.projectName + @"\";
            shareArea.Location_3_cfg = shareArea.Location_2_project + @"cfg\";
            FreqTable.freqFile = shareArea.Location_2_project + @"cfg\FreqTable\Customization_Freq.csv";
            bool ret = true;
            Form1 top = new Form1();
            if (comboBox1.SelectedIndex == 0)
            {
                //string[] bandList = { "B1", "B2", "B3", "B4", "B5", "B7", "B8", "B9", "B10", "B11", "B12", "B13", "B14", "B17", "B18", "B19", "B20", "B21", "B22", "B24", "B25", "B26", "B27", "B28", "B28a", "B28b", "B29", "B30", "B31", "B32", "B33", "B34", "B35", "B36", "B37", "B38", "B39", "B40", "B41", "B41C", "B42", "B43", "B44", "B45", "B46", "B47", "B48", "B49", "B50", "B51", "B52", "B53", "B65", "B66", "B67", "B68", "B69", "B70", "B71", "B72", "B73", "B74", "B75", "B76", "B85", "B86", "B87" };
                if (MessageBox.Show("Out-of Band - Ready to Ecal?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                    return;
                for (var i = 0; i < BandList.Count; i++)
                {
                    if (checkedListBox1.GetItemChecked(i) == true)
                    {
                        shareArea.bandName = checkedListBox1.GetItemText(checkedListBox1.Items[i]);
                        readFreqTable(shareArea.bandName);
                        ret = Ecal(shareArea.bandName);
                        top.RecordUseCount(comboBox2.Text,"Pre-Ecal");
                        if (!ret) break; ;
                    }
                }
                if (ret == true)
                {
                    MessageBox.Show("Ecal is done!");
                }
                else
                {
                    MessageBox.Show("Exit!");
                }
            }
            else
            {
                Console.WriteLine("checkedListBox1.Items.Count:" +checkedListBox1.Items.Count);
                for (var i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    if (checkedListBox1.GetItemChecked(i) == true)
                    {
                        shareArea.bandName = checkedListBox1.GetItemText(checkedListBox1.Items[i]);
                        Log.ConsoleOutput("shareArea.bandName:" + shareArea.bandName);

                        ret = portExtension(shareArea.bandName);
                        top.RecordUseCount(comboBox2.Text, "Pre-PortExt.");
                        if (!ret) break; ;
                    }
                }
                if (ret == true)
                {
                    MessageBox.Show("Port Extension is done!");
                }
                else
                {
                    MessageBox.Show("Exit!");
                }
            }
            
        }

        private void readFreqTable(string band)
        {
            //Read Frequency table
            int index_freq = 0;
            var reader = new StreamReader(File.OpenRead(FreqTable.freqFile));
            var line = reader.ReadLine();
            shareArea.InbandMarker.Clear();
            shareArea.OutbandMarker.Clear();
            List<Label> InBandMarker = new List<Label> { label19, label20, label21, label22, label23, label24 };
            List<Label> OutBandMarker = new List<Label> { label25, label26, label27, label28, label29, label30, label31 };
            int marker_index = 0;
            label32.Text = band;
            label32.Update();
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                var freq = line.Split(',');
                if (string.Compare(freq[0], band) == 0)
                {
                    shareArea.InbandStartFreq = freq[7];
                    shareArea.InbandEndFreq = freq[8];
                    label15.Text = shareArea.InbandStartFreq;
                    label15.Update();
                    label16.Text = shareArea.InbandEndFreq;
                    label16.Update();
                    shareArea.OutbandStartFreq = freq[16];
                    shareArea.OutbandEndFreq = freq[17];
                    label17.Text = shareArea.OutbandStartFreq;
                    label17.Update();
                    label18.Text = shareArea.OutbandEndFreq;
                    label18.Update();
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
            Log.ConsoleOutput("====== Frequency Information=========");
            Log.ConsoleOutput("In band start freq. = " + shareArea.InbandStartFreq);
            Log.ConsoleOutput("In band end freq. = " + shareArea.InbandEndFreq);
            Log.ConsoleOutput("Out of band start freq. = " + shareArea.OutbandStartFreq);
            Log.ConsoleOutput("Out of band end freq. = " + shareArea.OutbandEndFreq);
            Log.ConsoleOutput("In band Marker. = " + shareArea.InbandMarker[0] + "," + shareArea.InbandMarker[1] + "," + shareArea.InbandMarker[2] + "," + shareArea.InbandMarker[3] + "," + shareArea.InbandMarker[4] + "," + shareArea.InbandMarker[5]);
            Log.ConsoleOutput("Out of band Marker. = " + shareArea.OutbandMarker[0] + "," + shareArea.OutbandMarker[1] + "," + shareArea.OutbandMarker[2] + "," + shareArea.OutbandMarker[3] + "," + shareArea.OutbandMarker[4] + "," + shareArea.OutbandMarker[5] + "," + shareArea.OutbandMarker[6]);
            Log.ConsoleOutput("======================================");
        }
        public bool portExtension(string band)
        {
            
            SoundPlayer player = new SoundPlayer();
            List<Label> InBandMarker = new List<Label> { label19, label20, label21, label22, label23, label24 };
            List<Label> OutBandMarker = new List<Label> { label25, label26, label27, label28, label29, label30, label31 };
            label32.Text = band;
            label32.Update();
            for (int i = 0; i < InBandMarker.Count; i++)
            {
                InBandMarker[i].Text = "";
                InBandMarker[i].Update();
            }
            for (int j = 0; j < OutBandMarker.Count; j++)
            {
                OutBandMarker[j].Text = "";
                OutBandMarker[j].Update();
            }
            if (shareArea.NA_instrument == 0)
            {
                string EcalPath = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\";
                string Cal_in = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox2.Text + "_" + band + ".sta";
                string Cal_out = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\" + comboBox2.Text + "_" + band + "_o.sta";
                string NA_FileName_in = @"D:\AutoRF\Calibration\" + comboBox2.Text + "_" + band + "_ecal.sta";
                string NA_FileName_out = @"D:\AutoRF\Calibration\" + comboBox2.Text + "_" + band + "_ecal_o.sta";
                if (File.Exists(Cal_out))
                {
                    File.Delete(Cal_out);
                }
                Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
                NA.loadSTA_name(NA_FileName_out);
                Thread.Sleep(2000);
                NA.PortExtension();
                player.SoundLocation = @"C:\AutoRF\sound\portwait.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
                if (MessageBox.Show(band +": Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_out();
                }
                else
                {
                    return false;
                }
                while (!File.Exists(Cal_out))
                {
                    Thread.Sleep(1000);
                }

                if (File.Exists(Cal_in))
                {
                    File.Delete(Cal_in);
                }
                NA.loadSTA_name(NA_FileName_in);
                Thread.Sleep(2000);
                NA.PortExtension();
                player.SoundLocation = @"C:\AutoRF\sound\portwait.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
                if (MessageBox.Show(band + ": In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA();
                }
                else
                {
                    return false;
                }
                while (!File.Exists(Cal_in))
                {
                    Thread.Sleep(1000);
                }
            }
            else
            {
                string EcalPath = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\Ecal\";
                string Cal_in = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox2.Text + "_" + band + ".znx";
                string Cal_out = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\" + comboBox2.Text + "_" + band + "_o.znx";
                string NA_FileName_in = @"C:\Temp\AutoRF\Calibration\" + comboBox2.Text + "_" + band + "_ecal.znx";
                string NA_FileName_out = @"C:\Temp\AutoRF\Calibration\" + comboBox2.Text + "_" + band + "_ecal_o.znx";
                if (File.Exists(Cal_out))
                {
                    File.Delete(Cal_out);
                }
                RS_ZNB8 NA = new RS_ZNB8();
                NA.loadSTA_name(NA_FileName_out);
                Thread.Sleep(2000);
                DialogResult Result = DialogResult.No;
                while (Result == DialogResult.No)
                {
                    NA.PortExtension();
                    player.SoundLocation = @"C:\AutoRF\sound\portwait.wav";
                    player.Load(); //同步載入聲音
                    player.Play(); //啟用新執行緒播放
                    Result = MessageBox.Show(band + ": Out-of band Calibration now, and click Yes to save Calibration data?\nNo:Port Extension command again.\nCancel:Quit", "Confirm Message", MessageBoxButtons.YesNoCancel);
                    //if (MessageBox.Show(band + ": Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    if (Result == DialogResult.Yes)
                    {
                        NA.saveSTA_out();
                    }
                    else if (Result == DialogResult.Cancel)
                    {
                        return false;
                    }
                }
                while (!File.Exists(Cal_out))
                {
                    Thread.Sleep(1000);
                }

                if (File.Exists(Cal_in))
                {
                    File.Delete(Cal_in);
                }
                NA.loadSTA_name(NA_FileName_in);
                Thread.Sleep(2000);

                Result = DialogResult.No;
                while (Result == DialogResult.No)
                {
                    NA.PortExtension();
                    player.SoundLocation = @"C:\AutoRF\sound\portwait.wav";
                    player.Load(); //同步載入聲音
                    player.Play(); //啟用新執行緒播放
                    Result = MessageBox.Show(band + ": In band Calibration now, and click Yes to save Calibration data?\nNo:Port Extension command again.\nCancel:Quit", "Confirm Message", MessageBoxButtons.YesNoCancel);
                    //if (MessageBox.Show(band + ": In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    if (Result == DialogResult.Yes)
                    {
                        NA.saveSTA();
                    }
                    else if (Result == DialogResult.Cancel)
                    {
                        return false;
                    }
                }
                while (!File.Exists(Cal_in))
                {
                    Thread.Sleep(1000);
                }
            }
            return true;
        }

        public bool Ecal(string band)
        {
            SoundPlayer player = new SoundPlayer();
            string in_fileName = "";
            string out_fileName = "";
            MS MS = new MS();
            if (shareArea.NA_instrument == 0)
            {
                in_fileName = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox2.Text + "_" + band + ".sta";
                out_fileName = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\AgilentE5071C\Ecal\" + comboBox2.Text + "_" + band + "_o.sta";
                Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
                if (File.Exists(out_fileName))
                {
                    File.Delete(out_fileName);
                }
                
                MS.NACaliOneSetting_5071();
                NA.Ecal();
                player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
                if (MessageBox.Show(band + ": Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal_out(comboBox2.Text, band);
                }
                else
                {
                    return false;
                }

                while (!File.Exists(out_fileName))
                {
                    Thread.Sleep(1000);
                }
                   
                
                if (File.Exists(in_fileName))
                {
                    File.Delete(in_fileName);
                }

                MS.NACaliTwoSetting_5071();
                NA.Ecal();
                player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
                if (MessageBox.Show(band + ": In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal(comboBox2.Text, band);
                }
                else
                {
                    return false;
                }
                
                while (!File.Exists(in_fileName))
                {
                    Thread.Sleep(1000);
                }
                
            }
            else
            {
                RS_ZNB8 NA = new RS_ZNB8();
                in_fileName = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox2.Text + "_" + band + ".znx";
                out_fileName = @"D:\AutoRF\Project\" + comboBox2.Text + @"\cfg\Instruments\RS_ZNB\Ecal\" + comboBox2.Text + "_" + band + "_o.znx";
                if (File.Exists(out_fileName))
                {
                    File.Delete(out_fileName);
                }
                
                MS.NACaliOneSetting_RS();
                NA.Ecal();
                player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
                if (MessageBox.Show(band + ": Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal_out(comboBox2.Text, band);
                }
                else
                {
                    return false;
                }
                while (!File.Exists(out_fileName))
                {
                    Thread.Sleep(1000);
                }


                if (File.Exists(in_fileName))
                {
                    File.Delete(in_fileName);
                }
                MS.NACaliTwoSetting_RS();
                NA.Ecal();
                player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
                if (MessageBox.Show(band + ": In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal(comboBox2.Text, band);
                }
                else
                {
                    return false;
                }
                while (!File.Exists(in_fileName))
                {
                    Thread.Sleep(1000);
                }
            }
            return true;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkEcalPath();
            loadBandItem(comboBox2.Text);
            loadItem();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

 
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.CheckState == CheckState.Checked)
            {
                checklistBox1_checkall(true);
            }
            else
            {
                checklistBox1_checkall(false);
            }
        }
        public void checklistBox1_checkall(bool checkStatus)
        {
            for (var i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, checkStatus);
            }
        }

        private void checkedListBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadItem();
        }
    }
}
