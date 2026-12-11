using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.IO;
using System.Media;
using System.IO.Ports;
using System.Management;
using System.Threading;
using System.Diagnostics;

namespace Auto_RF
{
    class MS
    {
        public static bool QRCTenable = true;
        public static int Ret_OK = 0;
        public static int Ret_NOK = 1;
        public static int Ret_Cali = 2;
        public static bool SettingOK = false;
        public static bool SettingOK1 = false;
        public static bool SettingOK2 = false;
        public static int script = 0;
        public static string DUT_port = "COM7";
        public static int DUT_Timeout = 0;
        //public static bool record =  false;

        public int load_pull_matching()
        {
            int ret = 0;
           Form1 top = new Form1();
            switch (script)
            {
                case 0://LTE FTM RF
                    ret = checkSTA(shareArea.NA_instrument);
                    if (ret == Ret_Cali)
                    {
                        return Ret_Cali;
                    }
                    else if (ret == Ret_NOK)
                    {
                        return Ret_NOK;
                    }
                    NASetting(shareArea.NA_instrument);
                    OpenQPST();
                    Thread.Sleep(3000);
                    
                    top.RecordUseCount(shareArea.projectName, "LTE-FTM-RF");
                    if (QlibCommand() == false)
                    {
                       // KillQPST();
                        return Ret_NOK;
                    }
                    
                    break;
                case 1://LTE RF Debug
                    
                    ret = checkSTA(shareArea.NA_instrument);
                    if (ret == Ret_Cali)
                    {
                        return Ret_Cali;
                    }
                    else if (ret == Ret_NOK)
                    {
                        return Ret_NOK;
                    }
                    OpenQPST();
                    NASetting(shareArea.NA_instrument);

                   
                    Thread.Sleep(3000);
                    if (!checkSignalPath())
                    {
                        LTE_RF_Debug LTE_RF_Debug = new LTE_RF_Debug();
                        LTE_RF_Debug.Show();
                        return Ret_NOK;
                    }
                    top.RecordUseCount(shareArea.projectName, "LTE-RF-Debug-HI");
                    if (SetRadioConfig() == false)
                    {
                        // KillQPST();
                        return Ret_NOK;
                    }

                    break;
                case 2://Passive
                    ret = checkSTA(shareArea.NA_instrument);
                    if (ret == Ret_Cali)
                    {
                        return Ret_Cali;
                    }
                    else if (ret == Ret_NOK)
                    {
                        return Ret_NOK;
                    }
                    NASetting(shareArea.NA_instrument);
                    break;
                case 3 :
                    //if (DUTon() == Ret_NOK) return Ret_NOK;
                    //if (QRCTall() == Ret_NOK) return Ret_NOK;
                    break;
                default:
                    if (DUTon() == Ret_NOK) return Ret_NOK;
                    //if (QRCTall() == Ret_NOK) return Ret_NOK;
                    //KillQPST();
                    OpenQPST();
                    if (QlibCommand() == false) return Ret_NOK;
                    if (checkSTA(shareArea.NA_instrument) == Ret_Cali) return Ret_Cali;
                    NASetting(shareArea.NA_instrument);
                    break;
            }
            return Ret_OK;
        }
        public void loadINSTCfg(int index)
        {
            string file = shareArea.Location_2_cfg + @"INST.ini";
            var reader = new StreamReader(File.OpenRead(file));
            

            var line = reader.ReadLine();
            var values = line.Split(':');

            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                values = line.Split(':');
                if (index == 0)
                {
                    if (string.Compare(values[0], "K_5071") == 0)
                    {
                        Agilent_E5071C_NA.resourceName = "TCPIP0::"+ values[1].Split(',')[0] +"::inst0::INSTR";
                        Agilent_E5071C_NA.port1 = values[1].Split(',')[1];
                        Agilent_E5071C_NA.port2 = values[1].Split(',')[2];
                        Log.ConsoleOutput("Keysight E5071C:");
                        Log.ConsoleOutput("resourceName:" + Agilent_E5071C_NA.resourceName);
                        Log.ConsoleOutput("port1:" + Agilent_E5071C_NA.port1);
                        Log.ConsoleOutput("port2:" + Agilent_E5071C_NA.port2);
                    }
                }
                
            }
        }
        public int checkSTA(int index)
        {
            switch (index)
            {
                case 0:
                    return checkSTA_5071();
                case 1 :
                    return checkSTA_RS();
                default:
                    Log.ConsoleOutput("Instrument index is " + index.ToString());
                    return Ret_Cali;
            }
        }

        private void SoundHint(string file)
        {
            string soundFile = @"C:\AutoRF\sound\" + file + @".wav";
            SoundPlayer player = new SoundPlayer();
            if (File.Exists(soundFile))
            {
                player.SoundLocation = soundFile;
                player.Load(); //同步載入聲音
                player.Play(); //啟用新執行緒播放
            }
        }
        public int checkSTA_RS()
        {
            RS_ZNB8 NA = new RS_ZNB8();

            int cali = 0;
            string in_fileName = shareArea.Location_3_cfg + @"Instruments\RS_ZNB\" + shareArea.projectName + "_" + shareArea.pathName + ".znx";
            string out_fileName = shareArea.Location_3_cfg + @"Instruments\RS_ZNB\" + shareArea.projectName + "_" + shareArea.pathName + "_o.znx";
            string in_fileName_ecal = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\Instruments\RS_ZNB\Ecal\" + shareArea.projectName + "_" + shareArea.pathName + ".znx";
            string out_fileName_ecal = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\Instruments\RS_ZNB\Ecal\" + shareArea.projectName + "_" + shareArea.pathName + "_o.znx";
            string EcalPath = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\Instruments\RS_ZNB\Ecal\";
            string NA_FileName_in = @"C:\Temp\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + "_ecal.znx";
            string NA_FileName_out = @"C:\Temp\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + "_ecal_o.znx";
            if (NA.connect() == Ret_NOK) return Ret_NOK;
            Form1 top = new Form1();
            SoundPlayer player = new SoundPlayer();
            if (!File.Exists(out_fileName_ecal) || !File.Exists(in_fileName_ecal))
            {
                SoundHint("cali");
                //player.SoundLocation = @"C:\AutoRF\sound\cali.wav";
               // player.Load(); //同步載入聲音
                //player.Play(); //啟用新執行緒播放
            }
            if (!File.Exists(out_fileName_ecal) && !File.Exists(out_fileName))
            {
                NACaliOneSetting_RS();
                Log.ConsoleOutput("Out-of band Calibration setting is ready!");
                SoundHint("E_start_out");
                if (MessageBox.Show("Out-of Band - Ready to Ecal?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.Ecal();
                    SoundHint("bee");
                    //player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                    //player.Load(); //同步載入聲音
                    //player.Play(); //啟用新執行緒播放

                    top.RecordUseCount(shareArea.projectName, "Ecal");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("save_E");
                if (MessageBox.Show(shareArea.pathName + ": Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal_out(shareArea.projectName, shareArea.pathName);
                }
                else
                {
                    return Ret_Cali;
                }
            }
            if (!File.Exists(in_fileName_ecal) && !File.Exists(in_fileName))
            {
                NACaliTwoSetting_RS();
                Log.ConsoleOutput("In band Calibration setting is ready!");
                SoundHint("E_start_in");
                if (MessageBox.Show("In Band - Ready to Ecal?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.Ecal();
                    SoundHint("bee");
                    //player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                    //player.Load(); //同步載入聲音
                    //player.Play(); //啟用新執行緒播放
                    top.RecordUseCount(shareArea.projectName, "Ecal");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("save_E");
                if (MessageBox.Show(shareArea.pathName + ": In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal(shareArea.projectName, shareArea.pathName);
                }
                else
                {
                    return Ret_Cali;
                }
            }
            if (!File.Exists(out_fileName) || !File.Exists(in_fileName))
            {
                SoundHint("portwait");
                //player.SoundLocation = @"C:\AutoRF\sound\portwait.wav";
                //player.Load(); //同步載入聲音
                //player.Play(); //啟用新執行緒播放
            }

            if (!File.Exists(out_fileName))
            {
                NA.loadSTA_name(NA_FileName_out);
                Thread.Sleep(2000);
                SoundHint("P_start_out");
                if (MessageBox.Show("Out-of Band - Do Port Extension?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.PortExtension();
                    top.RecordUseCount(shareArea.projectName,"PortExt.");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("P_save_out");
                if (MessageBox.Show("Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_out();
                }
                else
                {
                    return Ret_Cali;
                }
                cali++;
                while (!File.Exists(out_fileName))
                {
                    Thread.Sleep(1000);
                }

            }
            if (!File.Exists(in_fileName))
            {
                NA.loadSTA_name(NA_FileName_in);
                Thread.Sleep(2000);
                SoundHint("P_start_in");
                if (MessageBox.Show("In Band - Do Port Extension?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.PortExtension();
                    top.RecordUseCount(shareArea.projectName,"PortExt.");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("P_save_in");
                if (MessageBox.Show("In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA();
                }
                else
                {
                    return Ret_Cali;
                }
                cali++;
            }
            if (cali == 0)
            {

                return Ret_OK;
            }
            else
            {
                SoundHint("cali_done");
                //player.SoundLocation = @"C:\AutoRF\sound\cali_done.wav";
                //player.Load(); //同步載入聲音
                //player.Play(); //啟用新執行緒播放
                return Ret_Cali;
            }
        }
        public int checkSTA_5071()
        {
           Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
            Log.ConsoleOutput("checkSTA");
            int cali = 0;
            string in_fileName = shareArea.Location_3_cfg + @"Instruments\AgilentE5071C\" + shareArea.projectName + "_" + shareArea.pathName + ".sta";
            string out_fileName = shareArea.Location_3_cfg + @"Instruments\AgilentE5071C\" + shareArea.projectName + "_" + shareArea.pathName + "_o.sta";
            string in_fileName_ecal = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\Instruments\AgilentE5071C\Ecal\" + shareArea.projectName + "_" + shareArea.pathName + ".sta";
            string out_fileName_ecal = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\Instruments\AgilentE5071C\Ecal\" + shareArea.projectName + "_" + shareArea.pathName + "_o.sta";
            string NA_FileName_in = @"D:\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + "_ecal.sta";
            string NA_FileName_out = @"D:\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + "_ecal_o.sta";
            string EcalPath = @"D:\AutoRF\Project\" + shareArea.projectName + @"\cfg\Instruments\AgilentE5071C\Ecal\";
            if (NA.connect() == Ret_NOK) return Ret_NOK;
            Form1 top = new Form1();
            SoundPlayer player = new SoundPlayer();
            if (!File.Exists(out_fileName_ecal) || !File.Exists(in_fileName_ecal))
            {
                SoundHint("cali");
                //player.SoundLocation = @"C:\AutoRF\sound\cali.wav";
                //player.Load(); //同步載入聲音
                //player.Play(); //啟用新執行緒播放
            }
            if (!File.Exists(out_fileName_ecal) && !File.Exists(out_fileName))
            {
                NACaliOneSetting_5071();

                Log.ConsoleOutput("Out-of band Calibration setting is ready!");
                SoundHint("E_start_out");
                if (MessageBox.Show("Out-of Band - Ready to Ecal?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.Ecal();
                    SoundHint("bee");
                    //player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                    //player.Load(); //同步載入聲音
                    //player.Play(); //啟用新執行緒播放
                    top.RecordUseCount(shareArea.projectName,"Ecal");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("save_E");
                if (MessageBox.Show(shareArea.pathName + ": Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal_out(shareArea.projectName, shareArea.pathName);
                }
                else
                {
                    return Ret_Cali;
                }
            }
            if (!File.Exists(in_fileName_ecal) && !File.Exists(in_fileName))
            {
                NACaliTwoSetting_5071();
                Log.ConsoleOutput("In band Calibration setting is ready!");
                SoundHint("E_start_in");
                if (MessageBox.Show("In Band - Ready to Ecal?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.Ecal();
                    SoundHint("bee");
                    //player.SoundLocation = @"C:\AutoRF\sound\bee.wav";
                    //player.Load(); //同步載入聲音
                    //player.Play(); //啟用新執行緒播放
                    top.RecordUseCount(shareArea.projectName,"Ecal");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("save_E");
                if (MessageBox.Show(shareArea.pathName + ": In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_Ecal(shareArea.projectName, shareArea.pathName);
                }
                else
                {
                    return Ret_Cali;
                }
            }
            if (!File.Exists(out_fileName) || !File.Exists(in_fileName))
            {
                SoundHint("portwait");
                //player.SoundLocation = @"C:\AutoRF\sound\portwait.wav";
                //player.Load(); //同步載入聲音
                //player.Play(); //啟用新執行緒播放
            }
            if (!File.Exists(out_fileName))
            {
                NA.loadSTA_name(NA_FileName_out);
                Thread.Sleep(2000);
                SoundHint("P_start_out");
                if (MessageBox.Show("Out-of Band - Do Port Extension? \n OK - start port extension.\n Cancel - save calibration.", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.PortExtension();
                    top.RecordUseCount(shareArea.projectName,"PortExt.");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("P_save_out");
                if (MessageBox.Show("Out-of band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA_out();
                }
                else
                {
                    return Ret_Cali;
                }
                cali++;
            }
            if (!File.Exists(in_fileName))
            {
                NA.loadSTA_name(NA_FileName_in);
                Thread.Sleep(2000);
                SoundHint("P_start_in");
                if (MessageBox.Show("In Band - Do Port Extension? \n OK - start port extension.\n Cancel - save calibration.", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.PortExtension();
                    top.RecordUseCount(shareArea.projectName,"PortExt.");
                }
                else
                {
                    return Ret_Cali;
                }
                SoundHint("P_save_in");
                if (MessageBox.Show("In band Calibration now, and click OK to save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    NA.saveSTA();
                }
                else
                {
                    return Ret_Cali;
                }
                cali++;
            }
            if (cali == 0)
            {

                return Ret_OK;
            }
            else
            {
                SoundHint("cali_done");
                //player.SoundLocation = @"C:\AutoRF\sound\cali_done.wav";
                //player.Load(); //同步載入聲音
                //player.Play(); //啟用新執行緒播放
                return Ret_Cali;
            }

        }
        public static int DUTcount = 540000 * 10;
        public int DUTon()
        {

            SoundHint("dut");
           // SoundPlayer player_1 = new SoundPlayer();
            //player_1.SoundLocation = @"C:\AutoRF\sound\dut.wav";
           // player_1.Load(); //同步載入聲音
           // player_1.Play(); //啟用新執行緒播放

            //string[] ports = System.IO.Ports.SerialPort.GetPortNames();


            DUTcount = 540000 * 10;
            bool find = false;
            Console.WriteLine("Waiting for port start");

            //Log.ConsoleOutput(DUT_port + "?");
            while (!find)
            {

                Console.WriteLine("=========Detect COM Port...===================");
                string COMport = findComPort();
                if (COMport != "")
                {
                    find = true;

                }
            }
            Console.WriteLine("=========COM Port OK===================");

            return Ret_OK;
        }
        public void NASetting(int index)
        {
            switch (index)
            {
                case 0:
                    NASetting_5071c();
                    break;
                case 1:
                    NASetting_RS();
                    break;
                default:
                    Log.ConsoleOutput("Instrument index is " + index.ToString());
                    break;
            }
        }

        public void NASetting_5071c()
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            NA.reset();
            NA.loadSTA();
            //NA.setSamplePoint();
            //NA.setFrequency();
            //NA.setMarker();
            //NA.setDisplay();
        }
        public void NASetting_RS()
        {
            RS_ZNB8 NA = new RS_ZNB8();

            NA.reset();
            NA.loadSTA();
            //NA.setSamplePoint();
            //NA.setFrequency();
            //NA.setMarker();
            //NA.setDisplay();
        }

        public void NASetting_TX(int index, bool TX)
        {
            switch (index)
            {
                case 0:
                    NATSetting_TX_5071C(TX);
                    break;
                case 1:
                    NATSetting_TX_RS(TX);
                    break;
                default:
                    Log.ConsoleOutput("Instrument index is " + index.ToString());
                    break;
            }
        }
        public void NATSetting_TX_5071C(bool TX)
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            NA.reset();
            NA.loadSTA();
            NA.closeMarker();
            string[] marker = new string[3];
            if (TX == true)
            {
                NA.setFrequency(shareArea.InbandMarker[4], shareArea.InbandMarker[6]);
                marker[0] = shareArea.InbandMarker[4];
                marker[1] = shareArea.InbandMarker[5];
                marker[2] = shareArea.InbandMarker[6];
                NA.setMarker(marker);
            }
            else
            {
                //if (string.Compare(shareArea.wirelessName, "LTE") == 0 || shareArea.pathName.Contains("LTE"))
                    //NA.setPOW();
                NA.setFrequency(shareArea.InbandMarker[1], shareArea.InbandMarker[3]);
                marker[0] = shareArea.InbandMarker[1];
                marker[1] = shareArea.InbandMarker[2];
                marker[2] = shareArea.InbandMarker[3];
                NA.setMarker(marker);
            }
            
            //NA.setSamplePoint();
            //NA.setFrequency();
            //NA.setMarker();
            NA.setDisplay();
            NA.set_45_trace();
        }

        public void NATSetting_TX_RS(bool TX)
        {
            RS_ZNB8 NA = new RS_ZNB8();

            NA.reset();
            NA.loadSTA();
            NA.closeMarker();
            string[] marker = new string[3];
            if (TX == true)
            {
                NA.setFrequency(shareArea.InbandMarker[3], shareArea.InbandMarker[5]);
                marker[0] = shareArea.InbandMarker[3];
                marker[1] = shareArea.InbandMarker[4];
                marker[2] = shareArea.InbandMarker[5];
                NA.setMarker(marker);
            }
            else
            {
                if (string.Compare(shareArea.wirelessName, "LTE") == 0 || shareArea.pathName.Contains("LTE"))
                    NA.setPOW();
                NA.setFrequency(shareArea.InbandMarker[0], shareArea.InbandMarker[2]);
                marker[0] = shareArea.InbandMarker[0];
                marker[1] = shareArea.InbandMarker[1];
                marker[2] = shareArea.InbandMarker[2];
                NA.setMarker(marker);
            }
            
            //NA.setSamplePoint();
            //NA.setFrequency();
            //NA.setMarker();
           // NA.setDisplay();
        }

        public void NAOUTSetting(int index)
        {
            switch (index)
            {
                case 0:
                    NAOUTSetting_5071();
                    break;
                case 1:
                    NAOUTSetting_RS();
                    break;
                default:
                    Log.ConsoleOutput("Instrument index is " + index.ToString());
                    break;
            }
        }
        public void NAOUTSetting_5071()
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            NA.reset();
            NA.loadSTA_out();
            //NA.setSamplePoint();
            //NA.setOutFrequency();
            //NA.setOutMarker();
            //NA.setDisplay();
        }

        public void NAOUTSetting_RS()
        {
            RS_ZNB8 NA = new RS_ZNB8();

            NA.reset();
            NA.loadSTA_out();
            //NA.setSamplePoint();
            //NA.setOutFrequency();
            //NA.setOutMarker();
            //NA.setDisplay();
        }

        public void NACaliOneSetting_5071()
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
            NA.reset();
            NA.setSamplePoint();
            NA.setFrequency(shareArea.OutbandStartFreq, shareArea.OutbandEndFreq);
            NA.setMarker(shareArea.OutbandMarker.ToArray());
            NA.setDisplay();
            NA.set_45_trace();
        }

        public void NACaliOneSetting_RS()
        {
            RS_ZNB8 NA = new RS_ZNB8();
           
            NA.reset();
            Thread.Sleep(2000);
            
            NA.setDisplay();
            Thread.Sleep(1000);
            NA.couple();
            Thread.Sleep(1000);
            NA.setFrequency(shareArea.OutbandStartFreq, shareArea.OutbandEndFreq);
            Thread.Sleep(1000);
            NA.setMarker(shareArea.OutbandMarker.ToArray());
            Thread.Sleep(2000);
            NA.setSamplePoint();
            Thread.Sleep(2000);
        }

        public void NACaliTwoSetting_5071()
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
            NA.reset();
            NA.setSamplePoint();
            NA.setFrequency(strAdd(shareArea.InbandStartFreq, -10), strAdd(shareArea.InbandEndFreq, 10));
            NA.closeMarker();
            NA.setMarker(shareArea.InbandMarker.ToArray());
            NA.setDisplay();
            NA.set_45_trace();
        }

        public void NACaliTwoSetting_RS()
        {
            RS_ZNB8 NA = new RS_ZNB8();
            NA.reset();
            Thread.Sleep(2000);
           
            NA.setDisplay();
            Thread.Sleep(1000);
            NA.couple();
            NA.setFrequency(strAdd(shareArea.InbandStartFreq,-10), strAdd(shareArea.InbandEndFreq, 10));
            Thread.Sleep(1000);
            NA.setMarker(shareArea.InbandMarker.ToArray());
            NA.setSamplePoint();
            Thread.Sleep(1000);


        }

        public string strAdd(string orgValue, int addValue)
        {
            Double Value = Double.Parse(orgValue);
            Value = Value + addValue;

            return Value.ToString();
        }
        public int QRCTall()
        {
            SoundPlayer player_1 = new SoundPlayer();
            player_1.SoundLocation = @"C:\AutoRF\sound\QRCT.wav";
            player_1.Load(); //同步載入聲音
            player_1.Play(); //啟用新執行緒播放

            QRCT QRCT = new QRCT();
            int Q = QRCT.Continue;

            while (Q == QRCT.Continue)
            {
                Q = QRCT.QRCT_FTMRF_setting();
            }
            Console.WriteLine(Q);
            if (Q == QRCT.Ret_NOK)
            {
                Console.WriteLine("QRCT setting Fail!");
                return Ret_NOK;
            }
            else
            {
                Console.WriteLine("QRCT setting Success!");
                return Ret_OK;
            }
        }

        public int QRCTsend()
        {
            SoundPlayer player_1 = new SoundPlayer();
            player_1.SoundLocation = @"C:\AutoRF\sound\QRCT.wav";
            player_1.Load(); //同步載入聲音
            player_1.Play(); //啟用新執行緒播放
            QRCT QRCT = new QRCT();
            QRCT.getQRCTprocess();
            QRCT.bringToFront("Qualcomm Radio Control Tool");
            QRCT.MaxWindow("Qualcomm Radio Control Tool");
            QRCT.setRadioConfig();
            QRCT.MinWindow("Qualcomm Radio Control Tool");
            return QRCT.isRadioConfigOK();
        }

        [DllImport("USER32.DLL", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(String lpClassName, String lpWindowName);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        public const int WM_CLOSE = 0x10;
        private static void KillMessageBox()
        {
            //依MessageBox的標題,找出MessageBox的視窗
            IntPtr ptr = FindWindow(null, "MessageBox");
            if (ptr != IntPtr.Zero)
            {
                //找到則關閉MessageBox視窗
                PostMessage(ptr, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            }
        }
        public static List<string> allComPorts = new List<string>();

        public string findComPort()
        {
            string ret = "";
            allComPorts = SerialPort.GetPortNames().ToList();

            ManagementObjectCollection ManObjReturn;
            ManagementObjectSearcher ManObjSearch;

            ManObjSearch = new ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity WHERE ClassGuid=\"{4d36e978-e325-11ce-bfc1-08002be10318}\"");
            ManObjReturn = ManObjSearch.Get();

            foreach (ManagementObject ManObj in ManObjReturn)
            {
                for (int x = 0; x < allComPorts.Count; x++)
                {
                    string name = ManObj["Name"].ToString();
                    string man = ManObj["Manufacturer"].ToString();
                    string port = name.Substring(name.IndexOf("(")).Replace("(", "").Replace(")", "").Replace(" ", "");

                    //AppendMsg("name:" + name);
                    //AppendMsg("port:" + port);
                    Log.ConsoleOutput("port:" + port);
                    if (string.Equals(man, "Qualcomm Incorporated") && string.Compare(port.ToLower(), allComPorts[x].ToLower()) == 0)
                    {
                        Log.ConsoleOutput("ok:" + port);
                        //AppendMsg(allComPorts[x]);
                        ret = allComPorts[x];
                        break;
                    }
                }
            }


            return ret;
        }
        List<FTM_RF_Mode_Enum> LTEband = new List<FTM_RF_Mode_Enum> { FTM_RF_Mode_Enum.PHONE_MODE_LTE_B1, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B2, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B3, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B4, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B5, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B7, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B8, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B9, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B10, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B11, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B12, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B13, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B14
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B17, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B18, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B19, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B20, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B21, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B22, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B24, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B25, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B26, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B27, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B28, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B29, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B30
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B31, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B32, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B33, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B34, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B35, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B36, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B37, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B38, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B39, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B40, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B41, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B42, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B43, FTM_RF_Mode_Enum.PHONE_MODE_MAX
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B45, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B46, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B47, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B48, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B66, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX
        , FTM_RF_Mode_Enum.PHONE_MODE_LTE_B71, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B72, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B73, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_LTE_B85, FTM_RF_Mode_Enum.PHONE_MODE_MAX, FTM_RF_Mode_Enum.PHONE_MODE_MAX};
        public static int[] TxChannel = { 18300, 18900, 19575, 20175, 20525, 21100, 21625, 21975, 22450, 22850, 23095, 23230, 23330, 23790, 23925, 24075, 24300, 24525, 25000, 25870, 26365, 26865, 27125, 27435, 27210, 27659, 0, 27710, 27785, 0, 0, 0, 0, 0, 0, 0, 0, 39150, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 131522, 132322, 0, 132822, 0, 133047, 133297, 133497, 133547, 133787, 0, 0, 134092, 0, 134207 };
        List<FTM_RF_Mode_Enum> GSMband = new List<FTM_RF_Mode_Enum> { FTM_RF_Mode_Enum.PHONE_MODE_GSM_850, FTM_RF_Mode_Enum.PHONE_MODE_GSM_900, FTM_RF_Mode_Enum.PHONE_MODE_GSM_1800, FTM_RF_Mode_Enum.PHONE_MODE_GSM_1900 };
        public static uint[] GSMChannel = { 190, 37, 661, 698 };
        public bool QlibCommand()
        {
            bool ret = false;
            API API = new API();
            int projectFindIndex = 0;
            if (string.Compare(shareArea.wirelessName, "LTE") == 0  && !shareArea.pathName.Contains("PAIN"))
            {
                ret = API.LTE_FTM_RF_Tx(LTEband[shareArea.BandSelectIndex], (UInt32)TxChannel[shareArea.BandSelectIndex], (FTM_SecondaryChainMode)shareArea.secChain, 3, 3, 0);
                if (!ret) return false;
                //band index 32-53
                if (shareArea.BandSelectIndex > 31 && shareArea.BandSelectIndex < 54)
                {
                    ret = API.LTE_Tx_ON();
                    if (!ret) return false;
                }
            }
            else if (string.Compare(shareArea.wirelessName, "GSM") == 0 )
            {
                ret = API.GSM_FTM_RF(GSMband[shareArea.BandSelectIndex], GSMChannel[shareArea.BandSelectIndex]);
                if (!ret) return false;
            }
            else if (string.Compare(shareArea.wirelessName, "Project") == 0 )
            {
                if (shareArea.pathName.Contains("LTE") && !shareArea.pathName.Contains("PAIN"))
                {
                    Log.ConsoleOutput("Wireless Type : Project");
                    Console.WriteLine("Wireless Type : Project");
                    projectFindIndex = FindBandIndex("LTE", shareArea.pathName);
                    if (projectFindIndex == 999)
                    {
                        MessageBox.Show("BandIndex does not be found!");
                        Log.ConsoleOutput(shareArea.pathName + " LTE BandIndex does not be found!");
                        return false;
                    }
                    Log.ConsoleOutput("QRCT setting Band:" + LTEband[projectFindIndex]);
                    Console.WriteLine("QRCT setting Band:" + LTEband[projectFindIndex]);
                    ret = API.LTE_FTM_RF_Tx(LTEband[projectFindIndex], (UInt32)TxChannel[projectFindIndex], (FTM_SecondaryChainMode)shareArea.secChain, 3, 3, 0);
                    if (!ret) return false;
                    //band index 32-53
                    if (projectFindIndex > 31 && projectFindIndex < 54)
                    {
                        Log.ConsoleOutput("TDD band--> TX on");
                        ret = API.LTE_Tx_ON();
                        if (!ret) return false;
                    }
                }
                else if (shareArea.pathName.Contains("GSM"))
                {
                    projectFindIndex = FindBandIndex("GSM", shareArea.pathName);
                    if (projectFindIndex == 999)
                    {
                        MessageBox.Show("BandIndex does not be found!");
                        Log.ConsoleOutput(shareArea.pathName + " GSM BandIndex does not be found!");
                        return false;
                    }
                    ret = API.GSM_FTM_RF(GSMband[projectFindIndex], GSMChannel[projectFindIndex]);
                    if (!ret) return false;
                }
            }

            return true;
            
            
        }
        public void KillQPST()
        {

            Process[] processes = Process.GetProcessesByName("QPSTServer");
            //Process[] processes = Process.GetProcesses();
            foreach (Process p in processes)
            {
               Console.WriteLine(p.ToString());
                //bringToFront("N7624C");
                p.Kill();
                //Log.ConsoleOutput("[Instrument License] Keysight Signal Studio Pro for LTE-LTE-Advanced FDD - Untitled is opened.");
                //p.CloseMainWindow();
            }

        }
        public void OpenQPST()
        {
            Process p = new Process();

            Console.WriteLine("Start QPST");
            p.StartInfo.WorkingDirectory = @"C:\Program Files (x86)\Qualcomm\QPST\bin\";

            p.StartInfo.FileName = @"C:\Program Files (x86)\Qualcomm\QPST\bin\QPSTServer.exe";

            p.StartInfo.Arguments = "";

            p.Start();

            //p.WaitForExit();
        }
        public int FindBandIndex(string type, string path)
        {
            string freqTable = FreqTable.freqFolder + type + @"_Freq.csv";
            string band = path.Split('_')[1];

            if (string.Compare(type, "LTE") == 0 && shareArea.LTE_Band.Count == 0)
            {
                var reader = new StreamReader(File.OpenRead(freqTable));
                //捨棄 title (第一行)
                var line = reader.ReadLine();


                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                   // Console.WriteLine("line" + line);
                    var values = line.Split(',');
                   // Console.WriteLine("band" + values[0]);
                    shareArea.LTE_Band.Add(values[0]);
                }
            }
            else if (string.Compare(type, "GSM") == 0 && shareArea.GSM_Band.Count == 0)
            {
                var reader = new StreamReader(File.OpenRead(freqTable));
                //捨棄 title (第一行)
                var line = reader.ReadLine();


                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    var values = line.Split(',');
                    shareArea.GSM_Band.Add(values[0]);
                }
            }
            if (string.Compare(type, "LTE") == 0)
            {
                Console.WriteLine("pathBand" +shareArea.LTE_Band.IndexOf(band));
                return shareArea.LTE_Band.IndexOf(band);
            }
            else if (string.Compare(type, "GSM") == 0)
            {
                return shareArea.GSM_Band.IndexOf(band);
            }
            else
                return 999;

        }
        private bool checkSignalPath()
        {
            string signalPath = shareArea.Location_3_cfg + @"QRCT\LTE_RF_debug\signalPath.csv";
            string tmp = shareArea.Location_3_cfg + @"QRCT\LTE_RF_debug\tmp.csv";
            Cmds.Clear();
            if (File.Exists(signalPath))
            {
                File.Copy(signalPath, tmp, true);

                var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    Log.ConsoleOutput("shareArea.pathName=" + shareArea.pathName);
                    Log.ConsoleOutput("values[0]=" + values[0]);
                    Console.WriteLine("line=" + line);
                    if (string.Compare(shareArea.pathName, values[0]) == 0)
                    {
                        foreach (var item in values)
                        {

                            Console.WriteLine("s[" + item + "]");
                            Cmds.Add(item.ToString());
                            
                        }
                        return true;
                    }
                }
            }
            else
            {
                MessageBox.Show("File not found " + signalPath);
                return false;
            }
            return false;
        }
        List<string> Cmds = new List<string> { };
        private bool SetRadioConfig()
        {
            bool ret = false;
            //MessageBox.Show(dataGridView2.CurrentRow.ToString());
            try
            { 
                LTE_debug_API rLTE_debug_API = new LTE_debug_API();
                for (int j = 0; j < Cmds.Count; j++)
                {
                    Console.WriteLine("[" + Cmds[j] + "]");
                }
                ret = rLTE_debug_API.RadioConfig(Cmds);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }
            if (!ret)
            {
                MessageBox.Show("Set Radio Config Fail!");
                return false;
            }
            return ret;
        }
    }
}
