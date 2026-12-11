using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ivi.Visa;
using System.IO;
using System.Threading;
using System.Diagnostics;

namespace Auto_RF
{
    class Agilent_E5071C_NA
    {
        public static string resourceName = "TCPIP0::192.168.200.25::inst0::INSTR"; // GPIB adapter 0, Instrument address 20
        public static int Ret_OK = 0;
        public static int Ret_NOK = 1;
        public static string pointValue = "1601";
        public static string port1 = "1";
        public static string port2 = "4";

        public int connect()
        {
            Log.ConsoleOutput("Network Analyzer connect interface : " + resourceName);
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("*IDN?\n"); // write to instrument
                    string res = visa.RawIO.ReadString(); // read from instrument
                    if (res.Contains("5071"))
                    {
                        Log.ConsoleOutput("Network Analyzer connection is Successful!");
                        return Ret_OK;
                    }
                    else
                    {
                        return Ret_NOK;
                    }
                }
                
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return Ret_NOK;
            }

        }

        public string __Function()
        {
            StackTrace stackTrace = new StackTrace();
            return stackTrace.GetFrame(1).GetMethod().Name;
        }
        public void reset()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("*RST");
                    Thread.Sleep(1000); //Delay 1秒
                    Log.ConsoleOutput("Reset Network Analyzer");
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void setSamplePoint()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string cmd = ":SENS1:SWE:POIN " + pointValue;
                    visa.RawIO.Write(":INIT1:CONT ON");
                    visa.RawIO.Write(cmd);
                    Log.ConsoleOutput("Number of points = " + pointValue);
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }


        public void setPOW()
        {
            string cmd = "";
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    cmd = ":SOUR1:POW " +  shareArea.NA_Power;
                    visa.RawIO.Write(cmd);
                    Log.ConsoleOutput("Set power :" + shareArea.NA_Power);
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void setFrequency(string startFreq, string stopFreq)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                   
                    string cmd_1 = "";
                    string cmd_2 = "";
                        
                    var freqss = Double.Parse(startFreq) * 1000000;
                    startFreq = freqss.ToString();
                    cmd_1 = ":SENS1:FREQ:STAR " + startFreq;
                    Log.ConsoleOutput("Start Frequency(MHz) = " + startFreq);
                    //":SENS1:FREQ:STAR 1920000000"
                    visa.RawIO.Write(cmd_1);

                    freqss = Double.Parse(stopFreq) * 1000000;
                    stopFreq = freqss.ToString();
                    cmd_2 = ":SENS1:FREQ:STOP " + stopFreq;
                    Log.ConsoleOutput("Stop Frequency(MHz) = " + stopFreq);
                    //":SENS1:FREQ:STOP 2170000000"
                    visa.RawIO.Write(cmd_2);
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
            
        }

        public void checkNAFolder()
        {
            string cmd = "";
            string readcmd = "";
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    cmd = "MMEMory:CATalog? " + "\'" + @"D:\" + "\'";
                    visa.RawIO.Write(cmd);
                    readcmd = visa.RawIO.ReadString();
                    Console.WriteLine("readcmd:" + readcmd);
                    if (!readcmd.Contains("AutoRF"))
                    {
                        cmd = ":MMEM:MDIR " + "\'" + @"D:\AutoRF" + "\'";
                        visa.RawIO.Write(cmd);
                        cmd = ":MMEM:MDIR " + "\'" + @"D:\AutoRF\Calibration" + "\'";
                        visa.RawIO.Write(cmd);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void setMarker(string[] Marker)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    
                    string cmd = "";
                    string log = "";
                    log = shareArea.bandName + " Marker point(MHz) : ";
                    for (var j = 0; j < Marker.Length; j++)
                    {
                        log = log + "," + Marker[j];
                    }

                    Log.ConsoleOutput(log);

                    for (var i = 0; i < Marker.Length; i++)
                    {
                        if (Marker[i] != "")//只設定有值的欄位
                        {
                            cmd = ":CALC1:MARK" + (i + 1).ToString() + ":ACT";
                            visa.RawIO.Write(cmd);
                            var markvalue = Double.Parse(Marker[i]) * 1000000;
                            Marker[i] = markvalue.ToString();
                            cmd = ":CALC1:MARK" + (i + 1).ToString() + ":X " + Marker[i];
                            visa.RawIO.Write(cmd);

                         }
                     }
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }

        }

        

        public void closeMarker()
        {
            using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
            {
                string cmd = "";

                for (var i = 1; i < 8; i++)
                {
                    cmd = ":CALC1:TRAC1:MARK" + i.ToString() + " OFF";
                    visa.RawIO.Write(cmd);
                }
            }
            GC.Collect();
        }
        

        public void saveSTAdebug()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string fileName = shareArea.Location_1 + @"Debug\" + shareArea.bandName + ".sta";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"D:\AutoRF\Debug\" + shareArea.bandName + ".sta";

                    string cmd = ":MMEM:STOR " + "\"" + NA + "\""; 

                    visa.RawIO.Write(cmd);

                    if (saveFile(NA, fileName) == true)
                        Log.ConsoleOutput("In-band STA file saved successfully!");
                    else
                        Log.ConsoleOutput("In-band STA file saved failed!");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }
        public bool loadSTAdebug()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_1 + @"Debug\" + shareArea.bandName + ".sta";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"D:\AutoRF\Debug\" + shareArea.pathName + ".sta";

                    string cmd = ":MMEM:LOAD " + "\"" + NA + "\"";


                    if (!File.Exists(fileName))
                    {
                        Log.ConsoleOutput("In-band STA File is not found!");
                        return false;
                    }

                    try
                    {
                        visa.RawIO.Write(cmd);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Log.ConsoleOutput(__Function() + ":" + ex.Message);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return false;
            }
        
        }

        public void saveSTA_Ecal(string project, string band)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = @"D:\AutoRF\Project\" + project + @"\cfg\Instruments\AgilentE5071C\Ecal\" + project + "_" + band + ".sta";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"D:\AutoRF\Calibration\" + project + "_" + band + "_ecal.sta";

                    string cmd = ":MMEM:STOR " + "\"" + NA + "\""; 

                    visa.RawIO.Write(cmd);

                    if (saveFile(NA, fileName) == true)
                        Log.ConsoleOutput("In-band STA file saved successfully!");
                    else
                        Log.ConsoleOutput("In-band STA file saved failed!");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void saveSTA()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_3_cfg + @"Instruments\AgilentE5071C\" + shareArea.projectName + "_" + shareArea.bandName + ".sta";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"D:\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.bandName + ".sta";

                    string cmd = ":MMEM:STOR " + "\"" + NA + "\""; 

                    visa.RawIO.Write(cmd);

                    if (saveFile(NA, fileName) == true)
                        Log.ConsoleOutput("In-band STA file saved successfully!");
                    else
                        Log.ConsoleOutput("In-band STA file saved failed!");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void Ecal()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    //visa.RawIO.Write(":SENS1:CORR:COLL:ECAL:SOLT2 1,2");
                    visa.RawIO.Write(":SENS1:CORR:COLL:ECAL:SOLT2 "+ port1+","+ port2);
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

       

        

        public void PortExtension()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write(":SENS1:CORR:EXT ON");
                    Thread.Sleep(1000);
                    visa.RawIO.Write(":SENS1:CORR:EXT:AUTO:LOSS ON");
                    Thread.Sleep(1000);
                    visa.RawIO.Write(":SENS1:CORR:EXT:AUTO:PORT" + port1 + " ON");
                    Thread.Sleep(1000);
                    visa.RawIO.Write(":SENS1:CORR:EXT:AUTO:PORT" + port2 + " ON");
                    Thread.Sleep(1000);
                    visa.RawIO.Write(":SENS1:CORR:EXT:AUTO:MEAS OPEN");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void saveSTA_Ecal_out(string project, string band)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string fileName = @"D:\AutoRF\Project\" + project + @"\cfg\Instruments\AgilentE5071C\Ecal\" + project + "_" + band + "_o.sta";
                    //D:\AutoRF\Merlot\B1_o.sta
                    string NA = @"D:\AutoRF\Calibration\" + project + "_" + band + "_ecal_o.sta";

                    string cmd = ":MMEM:STOR " + "\"" + NA + "\""; 

                    visa.RawIO.Write(cmd);

                    if (saveFile(NA, fileName) == true)
                        Log.ConsoleOutput("Out-of STA file saved successfully!");
                    else
                        Log.ConsoleOutput("Out-of STA file saved failed!");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void saveSTA_out()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string fileName = shareArea.Location_3_cfg + @"Instruments\AgilentE5071C\" + shareArea.projectName + "_" + shareArea.bandName + "_o.sta";
                    //D:\AutoRF\Merlot\B1_o.sta
                    string NA = @"D:\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.bandName  + "_o.sta";

                    string cmd = ":MMEM:STOR " + "\"" + NA + "\""; 

                    visa.RawIO.Write(cmd);

                    if (saveFile(NA, fileName) == true)
                        Log.ConsoleOutput("Out-of STA file saved successfully!");
                    else
                        Log.ConsoleOutput("Out-of STA file saved failed!");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public bool loadSTA()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_3_cfg + @"Instruments\AgilentE5071C\" + shareArea.projectName + "_" + shareArea.bandName + ".sta";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"D:\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.bandName + ".sta";

                    string cmd = ":MMEM:LOAD " + "\"" + NA + "\"";


                    if (!File.Exists(fileName))
                    {
                        Log.ConsoleOutput("In-band STA File is not found!");
                        return false;
                    }

                    try
                    {
                        Log.ConsoleOutput(cmd);
                        visa.RawIO.Write(cmd);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Log.ConsoleOutput(__Function() + ":" + ex.Message);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message);
                return false;
            }
        }

        public bool loadSTA_name(string file)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string cmd = ":MMEM:LOAD " + "\"" + file + "\"";

                    try
                    {
                        visa.RawIO.Write(cmd);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Log.ConsoleOutput(ex.Message);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return false;
            }
        }

        public bool loadSTA_out()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_3_cfg + @"Instruments\AgilentE5071C\" + shareArea.projectName + "_" + shareArea.bandName + "_o.sta";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"D:\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.bandName  + "_o.sta";

                    string cmd = ":MMEM:LOAD " + "\"" + NA + "\"";


                    if (!File.Exists(fileName))
                    {
                        Log.ConsoleOutput("Out-of STA File is not found!");
                        return false;
                    }

                    try
                    {
                        visa.RawIO.Write(cmd);
                        return true;
                    }
                    catch (Exception ex)
                    {
                        Log.ConsoleOutput(__Function() + ":" + ex.Message);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return false;
            }
        }

        public bool saveFile(string NA_File, string file_name)
        {
            string cmd = "";
            byte[] byte_array = null;
            int size_length = 0;
            int file_size = 0;
            using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
            {

                if (File.Exists(file_name))
                {
                    File.Delete(file_name);
                }

                cmd = ":MMEM:TRAN? " + "\"" + NA_File + "\"";
                Log.ConsoleOutput("NA saveFile() cmd --> " + cmd);
                visa.RawIO.Write(cmd);

                //wait 2s
                Thread.Sleep(2000);
                // first read for screen capture

                byte_array = visa.RawIO.Read();
                //Log.ConsoleOutput(ReadData);
                //byte_array = Encoding.UTF8.GetBytes(ReadData);

                // return, if it fails.
                if (byte_array == null)
                {
                    //CTestConsole.ConsoleOutput(MsgTypes.ERRORS, "ESG.read.string.Gpib.Read() returns failed.\r\n");
                    return false;
                }

                Log.ConsoleOutput("NA saveFile() byte_array.Length = " + byte_array.Length.ToString());

                if (byte_array.Length > 0)
                {
                    // first byte must be '#'
                    if (byte_array[0] != 0x23)
                    {
                        Log.ConsoleOutput("NA saveFile() Error, first is invalid', byte_array[0] = " + byte_array[0].ToString());
                        return false;
                    }
                }
                if (byte_array.Length > 1)
                {
                    // second byte indicates the string length behind this byte, the string indicates the file size for the screen file.
                    if (byte_array[1] < 0x30 || byte_array[1] > 0x39)
                    {
                        Log.ConsoleOutput("NA saveFile() byte_array[1] = " + byte_array[1].ToString());
                        return false;
                    }

                    size_length = Convert.ToInt32(byte_array[1]) - 48;
                }

                if (size_length == 0) return false;

                try
                {
                    // get file size
                    file_size = int.Parse(Encoding.ASCII.GetString(byte_array, 2, size_length));
                }
                catch (Exception ex)
                {
                    Log.ConsoleOutput(ex.Message);
                    return false;
                }
                Log.ConsoleOutput("NA saveFile() file_size = " + file_size.ToString());

                // update received bytes first time.

                int received_size = byte_array.Length - 2 - size_length;

                // create file & write to file 
                FileStream hGif = null;

                try
                {
                    // read reminding data and write to file

                    hGif = new FileStream(file_name, FileMode.CreateNew);

                    hGif.Write(byte_array, size_length + 2, received_size);

                    while (received_size < file_size)
                    {
                        byte_array = visa.RawIO.Read();

                        if (byte_array == null) break;

                        int write_size = byte_array.Length;

                        received_size += byte_array.Length;

                        if (received_size > file_size) write_size -= (received_size - file_size);

                        // write to file
                        hGif.Write(byte_array, 0, write_size);

                    }
                }
                catch (Exception ex)
                {
                    Log.ConsoleOutput(__Function() + ":" + ex.Message);
                    return false;
                }

                finally
                {
                    if (hGif != null) hGif.Close();
                }


                if (received_size < file_size)
                {
                    Log.ConsoleOutput("Agilent_E5071C_NA saveFile() Received data is not complete!");
                    return false;
                }
            }

            GC.Collect();

            return true;
        }

        public void Holdon()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write(":INIT1:CONT OFF");
                    Log.ConsoleOutput("NA Holdon");
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void ReleaseHoldon()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write(":INIT1:CONT ON");
                    Log.ConsoleOutput("NA Holdon Release");
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void saveData(string input, string index)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string cmd = "";
                    string Folder = "";

                    string NA_s2p = @"D:\AutoRF\tmp.s2p";
                    if (string.Compare(input, "in") == 0)
                    {
                        Folder = shareArea.Location_4_measure;

                    }
                    else if (string.Compare(input, "in_T") == 0)
                    {
                        Folder = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\";

                    }
                    else
                    {
                        Folder = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\";

                    }
                    string fileName_s2p = Folder + index + ".s2p";


                    cmd = "MMEM:STOR:SNP:FORM DB";//DB, RI, MA
                    Console.WriteLine(cmd);
                    visa.RawIO.Write(cmd);
                    cmd = ":MMEMory:STORe:SNP:TYPE:S2P " + port1 + "," + port2;
                    Console.WriteLine(cmd);
                    visa.RawIO.Write(cmd);
                    cmd = ":MMEM:STOR:SNP " + "\"" + NA_s2p + "\"";
                    Console.WriteLine(cmd);
                    visa.RawIO.Write(cmd);

                    if (saveFile(NA_s2p, fileName_s2p) == true)
                        Log.ConsoleOutput("Data save : " + fileName_s2p);
                    else
                        Log.ConsoleOutput("Download file from Network Analyzer fail!");

                    string fileName_png = "";
                    if (string.Compare(input, "in") == 0)
                    {
                        fileName_png = shareArea.Location_4_measure + index + ".png";
                    }
                    else if (string.Compare(input, "in_T") == 0)
                    {
                        fileName_png = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + index + ".png";
                    }
                    else
                    {
                        fileName_png = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + index + ".png";
                    }
                    string NA_png = @"D:\AutoRF\tmp.png";

                    cmd = ":MMEM:STOR:IMAG " + "\"" + NA_png + "\"";

                    visa.RawIO.Write(cmd);

                    saveFile(NA_png, fileName_png);
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        
        }

        public void saveData_press(string input, string index)
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string cmd = "";
                    string Folder = "";

                    string NA_s2p = @"D:\AutoRF\tmp.s2p";

                    Folder = @"D:\AutoRF\press\";
                    string fileName_s2p = Folder + index + "_" + input + ".s2p";


                    cmd = "MMEM:STOR:SNP:FORM DB";//DB, RI, MA
                    Console.WriteLine(cmd);
                    visa.RawIO.Write(cmd);

                    cmd = ":MMEM:STOR:SNP " + "\"" + NA_s2p + "\"";
                    Console.WriteLine(cmd);
                    visa.RawIO.Write(cmd);

                    if (saveFile(NA_s2p, fileName_s2p) == true)
                        Log.ConsoleOutput("Data save : " + fileName_s2p);
                    else
                        Log.ConsoleOutput("Download file from Network Analyzer fail!");

                    string fileName_png = Folder + index + "_" + input + ".png";

                    string NA_png = @"D:\AutoRF\tmp.png";

                    cmd = ":MMEM:STOR:IMAG " + "\"" + NA_png + "\"";

                    visa.RawIO.Write(cmd);

                    saveFile(NA_png, fileName_png);
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void set_45_trace()
        {
             try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write(":CALC1:PAR5:SEL");
                    //time.sleep(4)
                    visa.RawIO.Write(":CALC1:PAR4:SEL");
                }
                GC.Collect();
            }
             catch (Exception ex)
             {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
             }
        }

        public void setDisplay()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write(":CALC1:PAR:COUN 5");
                    visa.RawIO.Write(":DISP:WIND1:SPL D12_33");

                    visa.RawIO.Write(":CALC1:PAR1:DEF S"+port1+port1);
                    visa.RawIO.Write(":CALC1:PAR1:SEL");
                    visa.RawIO.Write(":CALC1:FORM SMIT ");


                    visa.RawIO.Write(":CALC1:PAR4:DEF S" + port1 + port1);
                    visa.RawIO.Write(":CALC1:PAR4:SEL");
                    visa.RawIO.Write(":CALC1:FORM MLOG");



                    visa.RawIO.Write(":CALC1:PAR2:DEF S" + port2 + port2);
                    visa.RawIO.Write(":CALC1:PAR2:SEL");
                    visa.RawIO.Write(":CALC1:FORM SMIT");


                    visa.RawIO.Write(":CALC1:PAR5:DEF S" + port2 + port2);
                    visa.RawIO.Write(":CALC1:PAR5:SEL ");
                    visa.RawIO.Write(":CALC1:FORM MLOG");

                    visa.RawIO.Write(":CALC1:PAR3:DEF S" + port1 + port2);
                    visa.RawIO.Write(":CALC1:PAR3:SEL");
                    visa.RawIO.Write(":CALC1:FORM MLOG");

                    visa.RawIO.Write(":CALC1:PAR3:SEL ");
                    visa.RawIO.Write(":DISP:WIND1:Y:DIV 8");
                    visa.RawIO.Write(":DISP:WIND1:TRAC3:Y:PDIV 10");
                    visa.RawIO.Write(":DISP:WIND1:TRAC3:Y:RLEV -40");

                    visa.RawIO.Write(":CALC1:PAR5:SEL");
                    //time.sleep(4)
                    visa.RawIO.Write(":CALC1:PAR4:SEL");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }
    }
}
