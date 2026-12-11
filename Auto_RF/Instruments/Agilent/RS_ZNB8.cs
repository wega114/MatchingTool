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
    class RS_ZNB8
    {
        public static string resourceName = "TCPIP0::192.168.200.2::inst0::INSTR"; // GPIB adapter 0, Instrument address 20
        public static int Ret_OK = 0;
        public static int Ret_NOK = 1;
        public static string pointValue = "0.5MHz";

     
        public int connect()
        {
            Log.ConsoleOutput("Network Analyzer connect interface : " + resourceName);
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("*IDN?\n"); // write to instrument
                    string res = visa.RawIO.ReadString(); // read from instrument
                    Log.ConsoleOutput("Network Analyzer connection is Successful!");
                }
                GC.Collect();
                return Ret_OK;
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
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void getPeridofTime()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("SWE:TIME?\n"); // write to instrument
                    string res = visa.RawIO.ReadString(); // read from instrument
                    Log.ConsoleOutput("A full sweep time is " + res);
                    if (Int32.Parse(res.Split('.')[0]) > 0)
                    {
                        Thread.Sleep(Int32.Parse(res.Split('.')[0]) * 1000);
                        return ;
                    }
              
                }
                GC.Collect();
                return;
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
                    string cmd = ":SWE:STEP " + pointValue;
                   
                    //visa.RawIO.Write(":INIT1:CONT ON");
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
                    cmd_1 = ":SENSe1:FREQuency1:STARt " + startFreq;
                    Log.ConsoleOutput("Start Frequency(MHz) = " + startFreq);
                    //":SENSe1:FREQuency1:STARt 1920000000"
                    visa.RawIO.Write(cmd_1);

                    freqss = Double.Parse(stopFreq) * 1000000;
                    stopFreq = freqss.ToString();
                    cmd_2 = ":SENSe1:FREQuency1:STOP " + stopFreq;
                    Log.ConsoleOutput("Stop Frequency(MHz) = " + stopFreq);
                    //":SENSe1:FREQuency1:STOP 2170000000"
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
                            cmd = "CALC:MARK" + (i+1).ToString() + " ON";
                            visa.RawIO.Write(cmd);
                            var markvalue = Double.Parse(Marker[i]) * 1000000;
                            Marker[i] = markvalue.ToString();
                            cmd = "CALC:MARK" + (i + 1).ToString() + ":X " + Marker[i];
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

                cmd = "CALC:MARK:AOFF";
                visa.RawIO.Write(cmd);
            }
            GC.Collect();
        }

        public void saveSTAdebug()
        {
            try
            {
                using (var visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string fileName = shareArea.Location_1 + @"Debug\" + shareArea.projectName + "_" + shareArea.bandName + ".znx";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"C:\Temp\AutoRF\Debug\" + shareArea.bandName + ".znx";

                    string cmd = "MMEM:STOR:STAT 1, " + "\'" + NA + "\'";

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
                    string fileName = shareArea.Location_1 + @"Debug\" + shareArea.projectName + "_" + shareArea.bandName + ".znx";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"C:\Temp\AutoRF\Debug\" + shareArea.pathName + ".znx";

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

        public void setPOW()
        {
            string cmd = "";
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    cmd = "SOUR:POW " + shareArea.NA_Power;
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
        public void checkNAFolder()
        {
            string cmd = "";
            string readcmd = "";
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    cmd = "MMEMory:CATalog? " + "\'" + @"C:\temp" + "\'";
                    visa.RawIO.Write(cmd);
                    readcmd = visa.RawIO.ReadString();
                    Console.WriteLine("readcmd:" + readcmd);
                    if (!readcmd.Contains("AutoRF"))
                    {
                        cmd = "MMEM:MDIR " + "\'" + @"C:\Temp\AutoRF" + "\'";
                        visa.RawIO.Write(cmd);
                        cmd = "MMEM:MDIR " + "\'" + @"C:\Temp\AutoRF\Calibration" + "\'";
                        visa.RawIO.Write(cmd);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return ;
            }
        }
        public void saveSTA_Ecal(string project, string band)
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = @"D:\AutoRF\Project\" + project + @"\cfg\Instruments\RS_ZNB\Ecal\" + project + "_" + band + ".znx";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"C:\Temp\AutoRF\Calibration\" + project + "_" + band + "_ecal.znx";

                    string cmd = "MMEM:STOR:STAT 1, " + "\'" + NA + "\'";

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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string fileName = shareArea.Location_3_cfg + @"Instruments\RS_ZNB\" + shareArea.projectName + "_" + shareArea.pathName + ".znx";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"C:\Temp\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + ".znx";

                    string cmd = "MMEM:STOR:STAT 1, " + "\'" + NA + "\'";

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

        public void saveSTA_Ecal_out(string project, string band)
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string fileName = @"D:\AutoRF\Project\" + project + @"\cfg\Instruments\RS_ZNB\Ecal\" + project + "_" + band + "_o.znx";
                    //D:\AutoRF\Merlot\B1_o.sta
                    string NA = @"C:\Temp\AutoRF\Calibration\" + project + "_" + band + "_ecal_o.znx";

                    string cmd = "MMEM:STOR:STAT 1, " + "\"" + NA + "\"";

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

        public List<string> CatlogFile(string path)
        {
            List<string> FileName = new List<string> { };
            string res = "";
            string fileName = @"D:\AutoRF\Project\cfg\tmp.csv";
            using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
            {

                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }
                string cmd = "MMEMory:CDIRectory " + "\"" + path + "\"";

                visa.RawIO.Write(cmd);
                cmd = "MMEM:CAT:ALL?";
                visa.RawIO.Write(cmd);
                res = visa.RawIO.ReadString().Replace(",", ",\n");
                File.AppendAllText(fileName, res);
                int indexer = 0;
                try
                {
                    while (true)
                    {

                        res = visa.RawIO.ReadString().Replace(",", ",\n");
                        //Console.WriteLine("RES : " + res);
                        File.AppendAllText(fileName, res);
                        indexer++;
                    }
                }
                catch (Exception ex)
                {
                    //Log.ConsoleOutput(__Function() + "-" + ex.Message);
                }

            }
            var reader = new StreamReader(File.Open(fileName, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line = reader.ReadLine();
            var values = line.Split(',');
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine().Replace(" ", String.Empty);
                //Console.WriteLine("line:" + line);
                values = line.Split(',');

                for (int i = 0; i < values.Length; i++)
                {
                    if (values[i].Contains("znx"))
                    {
                        Console.WriteLine("value:" + values[i]);
                        FileName.Add(values[i]);
                    }
                }
            }
            
            return FileName;
        }
        public void saveSTA_out()
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_3_cfg + @"Instruments\RS_ZNB\" + shareArea.projectName + "_" + shareArea.pathName + "_o.znx";
                    //D:\AutoRF\Merlot\B1_o.sta
                    string NA = @"C:\Temp\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + "_o.znx";

                    string cmd = "MMEM:STOR:STAT 1, " + "\"" + NA + "\""; 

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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_3_cfg + @"Instruments\RS_ZNB\" + shareArea.projectName + "_" + shareArea.pathName + ".znx";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"C:\Temp\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + ".znx";

                    string cmd = "MMEM:LOAD:STAT 1, " + "\'" + NA + "\'";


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

        public bool loadSTA_name(string file)
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    string cmd = "MMEM:LOAD:STAT 1, " + "\"" + file + "\"";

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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string fileName = shareArea.Location_3_cfg + @"Instruments\RS_ZNB\" + shareArea.projectName + "_" + shareArea.pathName + "_o.znx";
                    //D:\AutoRF\Merlot\B1.sta
                    string NA = @"C:\Temp\AutoRF\Calibration\" + shareArea.projectName + "_" + shareArea.pathName + "_o.znx";

                    string cmd = "MMEM:LOAD:STAT 1, " + "\'" + NA + "\'";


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

        public bool saveFile(string NA_File, string file_name)
        {
            string cmd = "";
            byte[] byte_array = null;
            int size_length = 0;
            int file_size = 0;
            using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
            {
                if (File.Exists(file_name))
                {
                    File.Delete(file_name);
                }

                cmd = "MMEM:DATA? " + "\'" + NA_File + "\'";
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
                    Log.ConsoleOutput("ZNB saveFile() Received data is not complete!");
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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("TRIG:SOUR EXT");
                    Log.ConsoleOutput("NA Holdon");
                }
                GC.Collect();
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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("TRIG:SOUR IMM");
                    Log.ConsoleOutput("NA Holdon Release");
                }
                GC.Collect();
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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    //string cmd = "";
                    string Folder = "";

                    //string NA_s2p = @"D:\AutoRF\tmp.s2p";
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

                    saveData(fileName_s2p, "s2p", "1,2");
                    //cmd = "MMEM:STOR:SNP:FORM DB";//DB, RI, MA
                    // Console.WriteLine(cmd);
                    //visa.RawIO.Write(cmd);

                    //cmd = ":MMEM:STOR:SNP " + "\"" + NA_s2p + "\"";
                    //Console.WriteLine(cmd);
                    //visa.RawIO.Write(cmd);

                    // if (saveFile(NA_s2p, fileName_s2p) == true)
                    // Log.ConsoleOutput("Data save : " + fileName_s2p);
                    //else
                    //Log.ConsoleOutput("Download file from Network Analyzer fail!");

                    string fileName_png = "";
                    string fileName_png_noMarker = "";
                    if (string.Compare(input, "in") == 0)
                    {
                        fileName_png = shareArea.Location_4_measure + index + ".png";
                        fileName_png_noMarker = shareArea.Location_4_measure + index + "_noMarker.png";
                    }
                    else if (string.Compare(input, "in_T") == 0)
                    {
                        fileName_png = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + index + ".png";
                        fileName_png_noMarker = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + index + "_noMarker.png"; 
                    }
                    else
                    {
                        fileName_png = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + index + ".png";
                        fileName_png_noMarker = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + index + "_noMarker.png";
                    }
                    savePng(fileName_png);
                    
                    Thread.Sleep(2000);
                    closeMarker();
                    
                    Thread.Sleep(2000);
                    savePng(fileName_png_noMarker);
                    //string NA_png = @"D:\AutoRF\tmp.png";

                    //cmd = ":MMEM:STOR:IMAG " + "\"" + NA_png + "\"";

                    //visa.RawIO.Write(cmd);

                    //saveFile(NA_png, fileName_png);
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public bool saveData(string path, string snp, string port)
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string cmd = "";

                    string NA_snp = @"C:\Temp\AutoRF\tmp." + snp;

                    string fileName_snp = path;


                    cmd = "MMEM:STOR:TRAC:PORT 1, \'" + NA_snp + "\', LOGPhase, CIMPedance," + port.Replace("4", "3");
                    Log.ConsoleOutput(cmd);
                    visa.RawIO.Write(cmd);

                    if (saveFile(NA_snp, fileName_snp) == true)
                    {
                        Log.ConsoleOutput("Data save : " + fileName_snp);
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("Download file from Network Analyzer fail!");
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

        public bool savePng(string path)
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    string cmd = "";
                    string NA_png = @"C:\Temp\AutoRF\tmp.png";

                    cmd = "HCOP:DEV:LANG PNG";
                    visa.RawIO.Write(cmd);

                    cmd = "HCOP:PAGE:COL DBAC";
                    visa.RawIO.Write(cmd);

                    cmd = "MMEM:NAME " + "\"" + NA_png + "\"";
                    visa.RawIO.Write(cmd);

                    cmd = "HCOP:DEST 'MMEM'; :HCOP";
                    visa.RawIO.Write(cmd);
                    saveFile(NA_png, path);
                }
                GC.Collect();
                return true;
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return false;
            }
        }
        public void saveData_press(string input, string index)
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    // string cmd = "";
                    string Folder = "";

                    //string NA_s2p = @"D:\AutoRF\tmp.s2p";

                    Folder = @"D:\AutoRF\press\";
                    string fileName_s2p = Folder + index + "_" + input + ".s2p";
                    saveData(fileName_s2p, "s2p", "1,2");

                    //cmd = "MMEM:STOR:SNP:FORM DB";//DB, RI, MA
                    //Console.WriteLine(cmd);
                    //visa.RawIO.Write(cmd);

                    //cmd = ":MMEM:STOR:SNP " + "\"" + NA_s2p + "\"";
                    //Console.WriteLine(cmd);
                    //visa.RawIO.Write(cmd);

                    //if (saveFile(NA_s2p, fileName_s2p) == true)
                    //Log.ConsoleOutput("Data save : " + fileName_s2p);
                    //else
                    //Log.ConsoleOutput("Download file from Network Analyzer fail!");

                    string fileName_png = Folder + index + "_" + input + ".png";

                    //string NA_png = @"D:\AutoRF\tmp.png";
                    savePng(fileName_png);
                    //cmd = ":MMEM:STOR:IMAG " + "\"" + NA_png + "\"";

                    //visa.RawIO.Write(cmd);

                    //(NA_png, fileName_png);
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void couple()
        {
            try
            {
                //IMessageBasedSession
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("CALC:MARK:COUP ON");
                    Log.ConsoleOutput("NA COUPLE");
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void power(string value)
        { 
            try
            {
                string cmd = "SOUR:POW " + value;
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write(cmd);
                    Log.ConsoleOutput(cmd);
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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("CORR:COLL:AUTO:PORT '', 1, 1, 2,2");
                }
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(__Function() + ":" + ex.Message);
                return;
            }
        }

        public void PowerSweep()
        {
            try
            {
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    visa.RawIO.Write("SENSe1:CORRection:COLLect:PMETer:ID 1,1");
                    Thread.Sleep(1000);
                    visa.RawIO.Write("SOURce1:POWer1:CORRection:ACQuire PORT,1");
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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {

                    visa.RawIO.Write("CORR:COLL:FIXT:LMP:LOSS 1");
                    //visa.RawIO.Write("*OPC?");
                    //Thread.Sleep(1000);
                    visa.RawIO.Write("CORRection:OFFS:COMP 1");
                    //visa.RawIO.Write("*OPC?");
                    //Thread.Sleep(1000);
                    visa.RawIO.Write("CORR:COLL:FIXT:ACQ OPEN, 1, 2");
                    visa.RawIO.Write("*OPC?");
                    Thread.Sleep(3000);
                    visa.RawIO.Write("CORR:COLL:FIXT:SAVE");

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
                using (IMessageBasedSession visa = GlobalResourceManager.Open(resourceName) as IMessageBasedSession)
                {
                    //visa.RawIO.Write("DISPlay:WINDow2:TRACe2:FEED 'Trc2'");
                    //visa.RawIO.Write("DISPlay:WINDow3:TRACe3:FEED 'Trc3'");


                    visa.RawIO.Write("CALCulate1:PARameter:SDEFine 'Trc1', 'S11'");
                    visa.RawIO.Write("DISPlay:WINDow1:TRACe1:FEED 'Trc1'");
                    visa.RawIO.Write("CALCulate1:FORMat SMITh");
                    visa.RawIO.Write("CALC:MARK:STAT:AREA LEFT, TOP");


                    visa.RawIO.Write("DISPlay:WINDow2:STATe ON");
                    visa.RawIO.Write("CALC1:PAR:SDEF 'Trc2', 'S22'");
                    visa.RawIO.Write("DISPlay:WINDow2:TRACe2:FEED 'Trc2'");
                    visa.RawIO.Write("CALCulate1:FORMat SMITh");
                    visa.RawIO.Write("CALC:MARK:STAT:AREA LEFT, TOP");



                    visa.RawIO.Write("DISPlay:WINDow3:STATe ON");
                    visa.RawIO.Write("CALC1:PAR:SDEF 'Trc3', 'S12'");
                    visa.RawIO.Write("DISPlay:WINDow3:TRACe3:FEED 'Trc3'");
                   

                    visa.RawIO.Write("CALC1:PAR:SDEF 'Trc4', 'S11'");
                    visa.RawIO.Write("DISPlay:WINDow1:TRACe4:FEED 'Trc4'");

                  
                    visa.RawIO.Write("CALC1:PAR:SDEF 'Trc5', 'S22'");
                    visa.RawIO.Write("DISPlay:WINDow2:TRACe5:FEED 'Trc5'");

                    visa.RawIO.Write("DISP:CMAP13:RGB 1,1,0");
                    visa.RawIO.Write("DISP:RFS 100");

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