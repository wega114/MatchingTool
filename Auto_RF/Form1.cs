using Ionic.Zip;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Media;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Forms;


namespace Auto_RF
{
    public partial class Form1 : Form
    {

        bool stopDUT = false;
        public Form1()
        {   
            InitializeComponent();
            initFormLayout();
            toolStripButton11.Enabled = false;
            toolStripButton13.Enabled = false;
            toolStripButton9.Enabled = false;
            toolStripButton7.Enabled = false;
            createSaveLog();
            //if (shareArea.licenseEnable)
            if(true)
            {
                //loadProjectItem();
                //loadBandItem();
                toolStripButton11.Enabled = true;
                toolStripButton13.Enabled = true;
                toolStripButton9.Enabled = true;
                toolStripButton7.Enabled = true;
                AppendMsg("System Success");
            }
            else
            {
                AppendMsg("System Fail");
                System.Windows.Forms.MessageBox.Show("Register Fail!\nGet Environment  > Register to get license.");
                return;
            }
            double Sheight = Screen.PrimaryScreen.Bounds.Height;

            double Swidth = Screen.PrimaryScreen.Bounds.Width;

            if (Swidth == 1366 && Sheight == 768)
            {
                this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            }

            logToolStripMenuItem.CheckState = CheckState.Unchecked;
           
            loadDefaultCfg();
           
           // ftp.DoWork += new DoWorkEventHandler(updateLogServer);
           
            //InitControl();
            logToolStripMenuItem.Checked = false;
            //ftpWorker.RunWorkerAsync();
            Log.SetConsoleOutputDelegate(this.AppendMsg);
        }

        IniManager _iniManager;
        private void initFormLayout()
        {

            List<string> Case = new List<string> { "Default", "Now", "User_1", "User_1", "User_2", "User_3" };
            List<string> pannelT = new List<string> { "p5_x0", "p5_x1", "p8_y0", "p8_y1", "p13_x0", "p13_x1" };
            List<float> value = new List<float> { tableLayoutPanel5.ColumnStyles[0].Width, tableLayoutPanel5.ColumnStyles[1].Width, tableLayoutPanel8.RowStyles[0].Height, tableLayoutPanel8.RowStyles[1].Height, tableLayoutPanel13.ColumnStyles[0].Width, tableLayoutPanel13.ColumnStyles[1].Width };
            List<int> defaultV = new List<int> { 25, 75, 35, 65, 60, 40 };

            if (!File.Exists(shareArea.Location_2_cfg + @"layoutConfig.ini"))
            {
                for (int i = 0; i < Case.Count; i++)
                {
                    for (int j = 0; j < pannelT.Count; j++)
                    {
                        _iniManager.WriteIniFile(Case[i], pannelT[j], defaultV[j]);
                    }
                }
            }
            _iniManager = new IniManager(shareArea.Location_2_cfg + @"layoutConfig.ini");


            tableLayoutPanel5.ColumnStyles[0].Width = float.Parse(_iniManager.ReadIniFile("Now", pannelT[0], "no-match-data"));
            tableLayoutPanel5.ColumnStyles[1].Width = float.Parse(_iniManager.ReadIniFile("Now", pannelT[1], "no-match-data"));
            tableLayoutPanel8.RowStyles[0].Height = float.Parse(_iniManager.ReadIniFile("Now", pannelT[2], "no-match-data"));
            tableLayoutPanel8.RowStyles[1].Height = float.Parse(_iniManager.ReadIniFile("Now", pannelT[3], "no-match-data"));
            tableLayoutPanel13.ColumnStyles[0].Width = float.Parse(_iniManager.ReadIniFile("Now", pannelT[4], "no-match-data"));
            tableLayoutPanel13.ColumnStyles[1].Width = float.Parse(_iniManager.ReadIniFile("Now", pannelT[5], "no-match-data"));


        }

        BackgroundWorker ftp = new BackgroundWorker();
        BackgroundWorker dut = new BackgroundWorker();
        BackgroundWorker plotWorker = new BackgroundWorker();
        private void InitControl()
        {
            try
            {
                //AppendMsg(__Function() + " - Init");


                ftpWorker.WorkerReportsProgress = true;
                ftpWorker.WorkerSupportsCancellation = true;
                ftpWorker.DoWork += updateLogServer;

                dut.WorkerReportsProgress = true;
                dut.WorkerSupportsCancellation = true;
                dut.DoWork += DUTon;

                plotWorker.WorkerReportsProgress = true;
                plotWorker.WorkerSupportsCancellation = true;
                plotWorker.DoWork += plotWorker_DoWork;
                plotWorker.RunWorkerCompleted += plotWorker_RunWorkerCompleted;
            }
            catch (Exception ex)
            {
                AppendMsg(__Function() + " - " + ex.Message + " : " + ex.ToString());
            }
        }
        BackgroundWorker ftpWorker = new BackgroundWorker();
        private void ftpWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {

                runLogCollection();
            }
            catch (Exception ex)
            {
                AppendMsg(__Function() + " - " + ex.Message + " : " + ex.ToString());
            }


        }


        private void plotWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                Plot p = new Plot();
                //BackgroundWorker worker = sender as BackgroundWorker;
                p.runEXE("", "");
            }
            catch (Exception ex)
            {
                AppendMsg(ex.Message + " : " + ex.ToString());

            }

        }

        private void plotWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

            // First, handle the case where an exception was thrown.
            if (e.Error != null)
            {
                MessageBox.Show(e.Error.Message);
            }
            else if (e.Cancelled)
            {
                // Next, handle the case where the user canceled the operation.
                // Note that due to a race condition in the DoWork event handler, the Cancelled flag may not have been set, even though CancelAsync was called.
                //lblResult.Text = "Canceled";
            }
            else
            {
                // Finally, handle the case where the operation succeeded.
                // RunWorkerCompletedEventArgs.Result 是接收 DoWorkEventArgs.Result 的值
                //lblResult.Text = e.Result.ToString();
                MoveImageInput();
                string mFile = shareArea.Location_4_measure + shareArea.pIndex + @"\MarkerValue.csv";
                if (File.Exists(mFile))
                {
                    showMarkerTable(mFile);
                }
                RecordUseCount("", "plot");
            }
        }

        private void MoveImageInput()
        {
            string newFolder = shareArea.Location_4_measure + dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[0].ToString() + @"\";
            //string genInput = @"D:\AutoRF\Report\Generator\MultiPlot\Input\";
            string genOutput = @"D:\AutoRF\Report\Generator\MultiPlot\Output\";
            string newInput = newFolder + @"\Input\";
            if (Directory.Exists(newFolder))
            {
                Directory.Delete(newFolder, true);
            }
            Directory.CreateDirectory(newFolder);
            Directory.CreateDirectory(newInput);

            File.Copy(genOutput + @"image.jpg", newFolder + @"image.jpg");
            File.Copy(genOutput + @"MarkerValue.csv", newFolder + @"MarkerValue.csv");
            File.Delete(genOutput + @"image.jpg");
            File.Delete(genOutput + @"MarkerValue.csv");
        }
        public void runLogCollection()
        {
            Process p = new Process();

            p.StartInfo.WorkingDirectory = @"D:\AutoRF\LogCollection\";

            p.StartInfo.FileName = @"D:\AutoRF\LogCollection\LogCollection.exe";

            p.StartInfo.Arguments = "";

            p.Start();

            p.WaitForExit();
        }
        public string __Function()
        {
            StackTrace stackTrace = new StackTrace();
            return stackTrace.GetFrame(1).GetMethod().Name;
        }
        public void getDatabase(string pn)
        {
            string url = @"http://usi-si-server:3002/api/part/partdetails/" + pn;
            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
            request.Method = "Get";
            request.ContentType = "application/x-www-form-urlencoded";
            //API回傳的字串
            string responseStr = "";
            //發出Request
            using (WebResponse response = request.GetResponse())
            {
                using (StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                {
                    responseStr = sr.ReadToEnd();
                }//end using  
            }


            string[] text = { responseStr };

            Console.WriteLine(responseStr);//印出回傳字串
            File.AppendAllLines(@"D:\test.json", text);
        }
       
        public bool checkInstrument()
        {
            if (pingLAN("192.168.200.2"))
            {
                shareArea.NA_instrument = 1;
                RS_ZNB8 NA = new RS_ZNB8();
                toolStripButton15.Image = System.Drawing.Bitmap.FromFile(@"C:\AutoRF\LoadPull\bin\R.png");
                NA.checkNAFolder();
                return true;
            }
            else if (pingLAN("192.168.200.25"))
            {
                shareArea.NA_instrument = 0;
                Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
                toolStripButton15.Image = System.Drawing.Bitmap.FromFile(@"C:\AutoRF\LoadPull\bin\K.png");
                NA.checkNAFolder();
                return true;
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Please connect Network Analyzer or check LAN interface\nSet Static IP : 192.168.200.X");
                return false;
            }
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
                        AppendMsg("ping " + ip + " OK");
                    });
                    //ping的通
                    return true;

                }
                else
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        AppendMsg("ping " + ip + " Fail");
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

        private void updateLogServer(object sender, DoWorkEventArgs e)
        {
            //Console.WriteLine("upload");
            List<string> dirP;
            string dataFolder = @"D:\AutoRF\Project\cfg\FTP\";
            string rev = "";
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }
            try
            {
                dirP = new List<string>(
                        Directory.EnumerateFiles(dataFolder, "**", SearchOption.AllDirectories));

                foreach (var item in dirP)
                {
                    SocketClient.sendMsg = $"0200," + Path.GetFileName(item);
                    SocketClient rSocketClient = new SocketClient();

                    rSocketClient.connect();
                    rev = rSocketClient.sendSocketMsg();
                    if (string.Compare(rev, "OK!") == 0)
                    {
                        File.Delete(item);
                    }
                }
                dirP.Clear();
                dirP = null;
                GC.Collect();
            }
            catch
            {
                AppendMsg("Network does not connect.");
            }    

        }
        public void updateFTP(object sender, DoWorkEventArgs e)
        {
            FTP FTP = new FTP();
            List<string> dirP;
            string dataFolder = @"D:\AutoRF\Project\cfg\FTP\";
            
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }
            //for (var i = 0; i < 3; i++)
            // {

            //LTE_Mod_Setting("0_12RB.scp");
            //Wait(5);
            // }
            /*
            if (!pingLAN("8.8.8.8") && !pingLAN("yahoo.com.tw"))
            {
                this.Invoke((MethodInvoker)delegate
                {
                    AppendMsg("Internet is not connected.");
                });
                return;
            }*/
            try
            {
                dirP = new List<string>(
                        Directory.EnumerateFiles(dataFolder, "**", SearchOption.AllDirectories));

                foreach (var item in dirP)
                {

                    FTP.Upload(item);

                    Console.WriteLine("Log File " + item + " is save.");
                    File.Delete(item);
                }
                dirP.Clear();
                dirP = null;
                GC.Collect();
            }
            catch
            {
                AppendMsg("Network does not connect.");
            }
           
        }
        public void RecordUseCount(string Project, string meas)
        {

            DateTime myDate = DateTime.Now;
            string myDateString = myDate.ToString("yyyyMMdd-HHmmss");
            string Date = myDate.ToString("yyyy-MM-dd"); 
            string comName = System.Environment.GetEnvironmentVariable("COMPUTERNAME");
            System.Globalization.Calendar TW = new System.Globalization.CultureInfo("zh-TW").Calendar;
            string week = TW.GetWeekOfYear(myDate, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Sunday).ToString();
            //Log.ConsoleOutput("週別:" + TW.GetWeekOfYear(myDate, System.Globalization.CalendarWeekRule.FirstDay, DayOfWeek.Sunday).ToString());
            //if (string.Compare("TWN28528-26709", comName) == 0) return;
            string FileName = "LoadPull" + "_" + Project.Replace('_', '-') + "_Wk" + week + "_" + meas.Replace('_', '-') + "_" + comName.Replace('_', '-') + "_" + myDateString   + ".log";
            string dataFolder = @"D:\AutoRF\Project\cfg\FTP\";
            if (!Directory.Exists(dataFolder))
                Directory.CreateDirectory(dataFolder);
            string SavePath = dataFolder + FileName;
            int index = 0;
            while (File.Exists(SavePath))
            {
                FileName = "LoadPull" + "_" + Project.Replace('_', '-') + "_Wk" + week + "_" + meas.Replace('_', '-') + "_" + comName.Replace('_', '-') + "_" + myDateString + "_" + index.ToString() + ".log";
                SavePath = dataFolder + FileName;
                index++;
            }
            System.IO.File.WriteAllLines(SavePath, new string[0]);
            

        }
        public void loadDefaultCfg()
        {
            string file = shareArea.Location_2_cfg + @"default.cfg"; 
            var reader = new StreamReader(File.OpenRead(file));
            int index = 0;
            
            //AppendMsg("Load Default config " + file);
            Console.WriteLine("Load Default config " + file);
            var line = reader.ReadLine();
            var values = line.Split(':');
            if (string.Compare(line, "FEDs") != 0)
            {
                System.Windows.Forms.MessageBox.Show("File Format Error!");
                return;
            }
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                values = line.Split(':');
                if (string.Compare(values[0], "NAPoint") == 0)
                {
                    Agilent_E5071C_NA.pointValue = values[1];
                }
                else if (string.Compare(values[0], "PSIndex") == 0)
                {
                    index = Int32.Parse(values[1]);
                    InstrumentSetting.PS_1_index = index;
                    var tmp = "GPIB0::" + index.ToString() + "::INSTR";
                    Agilent_66319B_PS.resourceName = tmp;
                }
                else if (string.Compare(values[0], "PSVol") == 0)
                {
                    Agilent_66319B_PS.voltage = values[1];
                }
                else if (string.Compare(values[0], "PSCurr") == 0)
                {
                    Agilent_66319B_PS.current = values[1];
                }
                else if (string.Compare(values[0], "DUTIndex") == 0)
                {
                    index = Int32.Parse(values[1]);
                    InstrumentSetting.DUT_1_index = index;
                    var tmp = "COM" + index.ToString();
                    MS.DUT_port = tmp;
                }
                else if (string.Compare(values[0], "Location") == 0)
                {
                    shareArea.Location_0 = values[1] + @"\";
                }
                else if (string.Compare(values[0], "Stress") == 0)
                {
                    if (string.Compare(values[1], "true") == 0)
                        toolStripButton5.Visible = true;
                    else
                        toolStripButton5.Visible = false;
                }
                else if (string.Compare(values[0], "PSCheck") == 0)
                {
                    if (string.Compare(values[1], "true") == 0)
                        shareArea.PowerSupplyCheck = true;
                    else
                        shareArea.PowerSupplyCheck = false;
                }
                else if (string.Compare(values[0], "NA_Power") == 0)
                {
                    shareArea.NA_Power = values[1];
                }
                else if (string.Compare(values[0], "secChain") == 0)
                {
                    shareArea.secChain = Int32.Parse(values[1]);
                }

            }
            GC.Collect();
        }

        private void saveDefaultConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string strFile = shareArea.Location_2_cfg + @"default.cfg";
            File.Delete(strFile);
            //AppendMsg("Default config " + strFile);
            File.AppendAllText(strFile, "FEDs\r\n");
            File.AppendAllText(strFile, "Location:" + shareArea.Location_0 + "\r\n");
            File.AppendAllText(strFile, "NAPoint:" + Agilent_E5071C_NA.pointValue + "\r\n");
            File.AppendAllText(strFile, "PSIndex:" + InstrumentSetting.PS_1_index + "\r\n");
            File.AppendAllText(strFile, "PSVol:" + Agilent_66319B_PS.voltage + "\r\n");
            File.AppendAllText(strFile, "PSCurr:" + Agilent_66319B_PS.current + "\r\n");
            File.AppendAllText(strFile, "DUTIndex:" + InstrumentSetting.DUT_1_index + "\r\n");

            AppendMsg("Default config has been modified!");
            GC.Collect();
        }


        private void saveSettingConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string strFile = "";

            strFile = ShowSaveFileDialog();
            if (File.Exists(strFile))
            {
                File.Delete(strFile);
            }
            File.AppendAllText(strFile, "FEDs\r\n");
            File.AppendAllText(strFile, "Project:" + comboBox1.Text + "\r\n");
            File.AppendAllText(strFile, "Wireless:" + comboBox2.Text + "\r\n");
            File.AppendAllText(strFile, "Band:" + comboBox3.Text + "\r\n");
            File.AppendAllText(strFile, "Path:" + comboBox4.Text + "\r\n");
            File.AppendAllText(strFile, "Step:" + comboBox21.Text + "\r\n");
            //File.AppendAllText(strFile, "NAPoint:" + Agilent_E5071C_NA.pointValue + "\r\n");
            //File.AppendAllText(strFile, "PSIndex:" + InstrumentSetting.PS_1_index + "\r\n");
            //File.AppendAllText(strFile, "PSVol:" + Agilent_66319B_PS.voltage + "\r\n");
            //File.AppendAllText(strFile, "PSCurr:" + Agilent_66319B_PS.current + "\r\n");
            //File.AppendAllText(strFile, "DUTIndex:" + InstrumentSetting.DUT_1_index + "\r\n");

            AppendMsg("Save Log " + strFile);
       
        }

        private string ShowSaveFileDialog()
        {
            string localFilePath = "";
            //string localFilePath, fileNameExt, newFileName, FilePath; 
            SaveFileDialog sfd = new SaveFileDialog();
            //設定檔案型別 
            sfd.Filter = "TXT（*.txt）|*.txt";

            //設定預設檔案型別顯示順序 
            sfd.FilterIndex = 1;

            //儲存對話方塊是否記憶上次開啟的目錄 
            sfd.RestoreDirectory = true;

            //點了儲存按鈕進入 
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                localFilePath = sfd.FileName.ToString(); //獲得檔案路徑 
                string fileNameExt = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1); //獲取檔名，不帶路徑

                //獲取檔案路徑，不帶檔名 
                //FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\")); 

                //給檔名前加上時間 
                //newFileName = DateTime.Now.ToString("yyyyMMdd") + fileNameExt; 

                //在檔名里加字元 
                //saveFileDialog1.FileName.Insert(1,"dameng"); 

                //System.IO.FileStream fs = (System.IO.FileStream)sfd.OpenFile();//輸出檔案 

                ////fs輸出帶文字或圖片的檔案，就看需求了 
            }

            return localFilePath;
        }


        private string ShowSaveFileDialog_csv()
        {
            string localFilePath = "";
            //string localFilePath, fileNameExt, newFileName, FilePath; 
            SaveFileDialog sfd = new SaveFileDialog();
            //設定檔案型別 
            sfd.Filter = "CSV（*.csv）|*.csv";

            //設定預設檔案型別顯示順序 
            sfd.FilterIndex = 1;

            //儲存對話方塊是否記憶上次開啟的目錄 
            sfd.RestoreDirectory = true;

            //點了儲存按鈕進入 
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                localFilePath = sfd.FileName.ToString(); //獲得檔案路徑 
                string fileNameExt = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1); //獲取檔名，不帶路徑

                //獲取檔案路徑，不帶檔名 
                //FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\")); 

                //給檔名前加上時間 
                //newFileName = DateTime.Now.ToString("yyyyMMdd") + fileNameExt; 

                //在檔名里加字元 
                //saveFileDialog1.FileName.Insert(1,"dameng"); 

                //System.IO.FileStream fs = (System.IO.FileStream)sfd.OpenFile();//輸出檔案 

                ////fs輸出帶文字或圖片的檔案，就看需求了 
            }

            return localFilePath;
        }


        //comboBox1, Project
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if (comboBox1.Text != "")
            {
                settingStatusToolStripMenuItem.Visible = true;
            }
            string statusFolder = shareArea.Location_1 + comboBox1.Text + @"\cfg\RegisterSettingStatus\";
            if (!Directory.Exists(statusFolder))
            {
                SaveStatus SaveStatus = new SaveStatus();
                SaveStatus.copyStatusFolder();
                Thread.Sleep(2000);
            }
            
            #region save project
            shareArea.projectName = comboBox1.Text;
            shareArea.Location_2_project = shareArea.Location_1 + shareArea.projectName + @"\";
            shareArea.Location_3_cfg = shareArea.Location_2_project + @"cfg\";
            shareArea.ProjectSelectIndex = comboBox1.SelectedIndex;
            shareArea.Location_4_InBand = shareArea.Location_2_project + @"InBand\";
            shareArea.Location_4_OutOfBand = shareArea.Location_2_project + @"OutOfBand\";
            #endregion save project
            //AppendMsg("Project Folder " + shareArea.Location_2_project);
           // AppendMsg("Project config Folder " + shareArea.Location_3_cfg);
            FreqTable.freqFolder = shareArea.Location_2_project + @"cfg\FreqTable\";
            #region 新增專案
            Form ControlForm;
            if (shareArea.newProject != "")
            {
                loadProjectItem();
                return;
            }
            if (comboBox1.Text == "New")
            {
                ControlForm = new NewProjectForm();
                ControlForm.Show();
                return;
            }
            #endregion 新增專案
            if (!checkLCxml())
            {
                MessageBox.Show("LC File Error!");
                return;
            }
            #region load wireless items
            loadWirelessItem();
            #endregion load wireless items
            comboBox2.SelectedItem = "Customization";
            comboBox2.SelectedItem = "Project";
            

            loadPathItem();
            loadVersionItem();
            runTimeSettingLoad();

            GC.Collect();

            //if (File.Exists(shareArea.Location_3_cfg + @"mClass.csv")) return;
           // MPNClass MPNClass = new MPNClass();
            //MPNClass.Show();

        }
        string LC_xml = "";
        private bool checkLCxml()
        {
            string file = shareArea.Location_3_cfg + @"RLC.xml";
            string simFile = @"D:\AutoRF\pathcfg\RLC.xlsx";
            if (!File.Exists(simFile)) return false;
            if (!File.Exists(file))
            {
                MPNClass MPNClass = new MPNClass();
                if (!MPNClass.CreateLCxml(simFile, file))
                    return false;
            }
            LC_xml = file;
            return true;
        }
        private void loadVersionItem()
        {
            List<string> dirP;
            string str;

            this.comboBox6.Items.Clear();
            this.comboBox6.Text = null;

            if (Directory.Exists(shareArea.Location_2_project))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_2_project, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_2_project.Length);
                    if (string.Equals(str, "New"))
                        Directory.Delete(item, true);
                    if (!string.Equals(str, "cfg") && !string.Equals(str, "New") && !string.Equals(str, "InBand") && !string.Equals(str, "OutOfBand"))
                        this.comboBox6.Items.Add(str);
                }
            }
            else
            {
                AppendMsg("Project Folder is not found!");
            }
            //暫時不支援新增 Version
            //this.comboBox6.Items.Add("New");
            

            dirP = null;
            GC.Collect();
        }

        private void runTimeSettingLoad()
        {
            string file = shareArea.Location_3_cfg + @"SettingCfg.csv";
            string filetmp = shareArea.Location_3_cfg + @"SettingCfg_tmp.csv";
            if (!File.Exists(file)) return;
            File.Copy(file, filetmp, true);
            var reader = new StreamReader(File.Open(filetmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            while (!reader.EndOfStream)
            {
                try
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (string.Compare(values[0], "Version") == 0)
                    {
                        comboBox6.SelectedIndex = Int16.Parse(values[1]);
                    }
                    else if (string.Compare(values[0], "ValueDetail") == 0)
                    {
                        if (string.Compare(values[1], "true") == 0)
                            radioButton1.Checked = true;
                        else
                            radioButton2.Checked = true;
                    }
                    else
                    {
                        if (string.Compare(values[1], "0") == 0)
                        {
                            captureWithMarkersToolStripMenuItem.Checked = true;
                        }
                        else if (string.Compare(values[1], "1") == 0)
                        {
                            captureWithoutMarkersToolStripMenuItem.Checked = true;
                        }
                        else
                        {
                            plotToolStripMenuItem.Checked = true;
                        }
                    }
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return;
                }
            }
        }
        private void runTimeSettingSave()
        {
            string file = shareArea.Location_3_cfg + @"SettingCfg.csv";
            List<string> Tmp = new List<string> { };
            string line = "";


            line = "Version," + comboBox6.SelectedIndex.ToString();
            Tmp.Add(line);
            if (radioButton1.Checked)
                line = "ValueDetail,true" ;
            else
                line = "ValueDetail,false";
            Tmp.Add(line);
            if (captureWithMarkersToolStripMenuItem.Checked)
                line = "FreqRange,0";
            else if (captureWithoutMarkersToolStripMenuItem.Checked)
                line = "FreqRange,1";
            else
                line = "FreqRange,2";
            Tmp.Add(line);

            File.WriteAllLines(file, Tmp);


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
            //AppendMsg("Top Folder " + shareArea.Location_1);
          
            if (Directory.Exists(shareArea.Location_1))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_1, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_1.Length);
                    if (string.Equals(str, "New"))
                        Directory.Delete(item, true);
                    if (!string.Equals(str, "cfg") && !string.Equals(str, "New"))
                        this.comboBox1.Items.Add(str);
                    
                    //AppendMsg(dirP.ToString());
                }
            }
            else
            {
                AppendMsg("Top Project Folder is not found!");
            }
            this.comboBox1.Items.Add("New");
            //this.comboBox1.SelectedIndex = shareArea.ProjectSelectIndex;

            dirP = null;
            GC.Collect();
        }


        public void loadPathItem()
        {
            List<string> dirP;
            string str;
            string Substr;

            //AppendMsg("Update Path");

            //清除path comboBox
            this.comboBox4.Items.Clear();
            this.comboBox4.Text = null;
            //this.pictureBox1.

            if (shareArea.wirelessName == "")
                shareArea.wirelessName = "all";

            if (Directory.Exists(shareArea.Location_4_InBand))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_4_InBand, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_4_InBand.Length);

                    if (!string.Equals(str, "TX"))//filter TX folder
                    {
                        Substr = str.Substring(0, str.IndexOf("_"));
                        if (Substr.Contains("co"))
                        {
                            Substr = str.Substring(4);
                            Substr = Substr.Substring(0, Substr.IndexOf("_"));
                        }
                        //bool result = Substr.IndexOf(shareArea.wirelessName, StringComparison.OrdinalIgnoreCase) >= 0;
                        if (string.Equals(shareArea.wirelessName, "all"))
                        {
                            this.comboBox4.Items.Add(str);
                        }
                        else
                        {
                            if (str.ToLower().Contains(comboBox2.Text.ToLower()))
                            {
                                
                                if (str.ToLower().Contains(comboBox3.Text.ToLower()))
                                {
                                    this.comboBox4.Items.Add(str);
                                }
                            }
                        }
                        
                    }
                }
            }

            dirP = null;
            GC.Collect();
        }

        public void loadBandItem()
        {
            //AppendMsg("Update Band");

            //清除band comboBox
            this.comboBox3.Items.Clear();
            this.comboBox3.Text = null;
            if (!File.Exists(FreqTable.freqFile))
            {
                AppendMsg(__Function() + FreqTable.freqFile + " not found!");
                return;
            }
            //AppendMsg("loadbanditem freq table:" + FreqTable.freqFile);
            var reader = new StreamReader(File.OpenRead(FreqTable.freqFile));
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
            GC.Collect();
        }

        public void loadWirelessItem()
        {
            List<string> dir;
            string findCFg = "*_Freq.csv";
            string str;
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;
            //AppendMsg("Update Wireless Type");
            //D:\Project\cfg\**_Freq.csv (LTE,WiFi,5F,Common,GSM,GPS,BlueTooth)
            
            //找檔案"*_Freq.csv"
            dir = new List<string>(
                     Directory.GetFiles(FreqTable.freqFolder, findCFg, SearchOption.TopDirectoryOnly));
            this.comboBox2.Items.Add("all");
            foreach (var item in dir)
            {
                //摘除路徑前面
                str = item.Substring(FreqTable.freqFolder.Length);
                //摘除路徑後面
                if (string.Compare(str, "Customization_Freq.csv") != 0 && string.Compare(str, "Project_Freq.csv") != 0)
                {
                    this.comboBox2.Items.Add(str.Replace("_Freq.csv", ""));
                }
                //AppendMsg(item.ToString());
            }
            dir.Clear();
            dir = null;
            GC.Collect();
        }


        //comboBox2, Wireless type
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

            #region save Wireless Type
            shareArea.wirelessName = comboBox2.Text;
            shareArea.WirelessSelectIndex = comboBox2.SelectedIndex;
            FreqTable.freqFile = shareArea.Location_2_project + @"cfg\FreqTable\" + shareArea.wirelessName + "_Freq.csv";
            AppendMsg("Wireless Type Frequency table " + FreqTable.freqFile);
            //AppendMsg("Select Wireless Type : " + shareArea.wirelessName);
            #endregion save Wireless Type
            comboBox3.Enabled = true;
            if (string.Compare(comboBox2.Text, "LTE") == 0)
            {
                //comboBox21.SelectedIndex = 0;
               
            }
            else if (string.Compare(comboBox2.Text, "WWAN") == 0)
            {
                comboBox21.SelectedIndex = 2;
               
            }
            else if (string.Compare(comboBox2.Text, "all") == 0)
            {
                comboBox3.Enabled = false;

            }
            else
            {
                //comboBox21.SelectedIndex = 2;
               
            }

            #region load Band items
            loadBandItem();
            #endregion load Band items

            #region Filter path
            loadPathItem();
            #endregion Filter path

            #region append common path
#if commonFreq // 
            var reader_c = new StreamReader(File.OpenRead(shareArea.commonfreqFile));

            var line1_c = reader_c.ReadLine();
            var values1_c = line1_c.Split(',');

            while (!reader_c.EndOfStream)
            {
                var line_c = reader_c.ReadLine();
                var values_c = line_c.Split(',');
                this.comboBox3.Items.Add(values_c[0]);

            }
            
            reader_c.Close();
#endif
            #endregion append common path
            GC.Collect();


        }

        private void frequencyTableToolStripMenuItem_CheckStateChanged(object sender, EventArgs e)
        {
            
        }
        //comboBox3, Band
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            radioButton1.Checked = true;
            #region save Band
            shareArea.BandSelectIndex = comboBox3.SelectedIndex;
            shareArea.bandName = comboBox3.Text;
            //AppendMsg("Select Band : " + shareArea.bandName);
            #endregion save Band

            loadPathItem();

            if (comboBox4.Items.Count != 0)
            {
                comboBox4.SelectedIndex = 0;
            }


            

        }

        
        public void showMeasurement()
        {
            string backupMesa = "";
            if (radioButton1.Checked == true)
            {
                shareArea.Location_4_measurefile = shareArea.Location_4_measure + shareArea.pathName + @".csv";
                backupMesa = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";
            }
            else if (radioButton2.Checked == true)
            {
                shareArea.Location_4_measurefile = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";
                backupMesa = shareArea.Location_4_measure + shareArea.pathName + @".csv";
            }
                //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
                int fileIndex = 0;
            int spliteCell = 2;//每二行換一個顏色
            int index = 0;
            //AppendMsg("Read measuremet file " + shareArea.Location_4_measurefile);
            if (!File.Exists(shareArea.Location_4_measurefile))
            {
                AppendMsg(__Function() + shareArea.Location_4_measurefile + " not found!");
                return;
            }


            #region 清除record表格
            //dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
           // dataGridView1.DataSource = null;
            //dataGridView2.CancelEdit();
            dataGridView2.Columns.Clear();
            //dataGridView2.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;



            dataGridView1.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            //value csv
            var reader = new StreamReader(File.Open(shareArea.Location_4_measurefile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView1.ColumnCount = values0.Length;
            //dataGridView1.Columns[0].Width = 500;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0[i];
            }

           

            while (!reader.EndOfStream)
            {
                string simFile = shareArea.Location_4_measure + fileIndex.ToString() + ".png";
                var line = reader.ReadLine();
                //AppendMsg(line);
                var values = line.Split(',');
                if (File.Exists(simFile))
                {
                    dataGridView1.Rows.Add(values);

                }
                fileIndex++;
            }
            //MPN csv
            var reader_b = new StreamReader(File.Open(backupMesa, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var lineb = reader_b.ReadLine();
            var valuesb = lineb.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView2.ColumnCount = valuesb.Length;
            dataGridView2.Columns[0].Width = 500;
            for (var i = 0; i < valuesb.Length; i++)
            {
                dataGridView2.Columns[i].Name = valuesb[i];
            }
            fileIndex = 0;
            while (!reader_b.EndOfStream)
            {
                string simFile = shareArea.Location_4_measure + fileIndex.ToString() + ".png";
                lineb = reader_b.ReadLine();
                //AppendMsg(line);
                valuesb = lineb.Split(',');
                if (File.Exists(simFile))
                {
                    dataGridView2.Rows.Add(valuesb);

                }
                fileIndex++;
            }

            #region 標示已select
            string num = "";
            if (true)
            {
                
                string lockFile = shareArea.Location_3_cfg + @"lock.xml";
                MPNClass LC = new MPNClass();
                num = LC.GetLockPropertyPathIndexValue(lockFile, comboBox4.Text.Split('.')[0],comboBox6.Text);
                shareArea.nowPathSelectNum = num;
                AppendMsg(shareArea.pathName + " is already selected NO. " + num);
            }
            else 
            { 
                string uploadPath = shareArea.Location_2_project + comboBox6.Text;
                //AppendMsg("Upload path " + uploadPath);
                List<string> dirP;
                string str;
                num = "";

                if (Directory.Exists(uploadPath))
                {
                    dirP = new List<string>(
                        Directory.EnumerateFiles(uploadPath, "**", SearchOption.TopDirectoryOnly));

                    foreach (var item in dirP)
                    {

                        if (string.Compare(Path.GetExtension(item), ".s2p") == 0)
                        {
                            string tmp = shareArea.pathName + "_";
                            str = Path.GetFileNameWithoutExtension(item);
                            if (item.Contains(tmp))
                            {
                                var numall = str.Split('_');
                                num = numall[numall.Length - 1];
                                shareArea.nowPathSelectNum = num;
                                AppendMsg(shareArea.pathName + " is already selected NO. " + num);
                            }
                        }
                    }
                }
                else
                {
                    AppendMsg(__Function() + uploadPath + " Folder is not found!");
                }
                dirP = null;
            }
            #endregion 標示已select
            #region 標示已delete

            string deleteFile = shareArea.Location_3_cfg + "deleteMeas.csv";
            string deleteItem = comboBox4.Text + "," + shareArea.dataSelectIndex;

            List<string> listDelete = new List<string>();

            if (File.Exists(deleteFile))
            {
                var reader_delete = new StreamReader(File.Open(deleteFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));


                while (!reader_delete.EndOfStream)
                {
                    var line = reader_delete.ReadLine();
                    var value = line.Split(',');
                    if (string.Compare(value[0], comboBox4.Text) == 0)
                    {
                        listDelete.Add(value[1]);
                    }
                }
            }
            #endregion 標示已delete
            foreach (DataGridViewRow dgv in dataGridView1.Rows)
            {
                if (index % spliteCell == 0)
                    dgv.DefaultCellStyle.BackColor = Color.LightGray; //改row的顏色
                if (num != "")
                {
                    int select = Int32.Parse(num);
                    if (index == select)
                        dgv.DefaultCellStyle.BackColor = Color.Green;
                }
                if (listDelete.Contains(index.ToString()))
                {
                    dgv.DefaultCellStyle.BackColor = Color.DimGray;
                }
                //else if (index % spliteCell == 1)
                    //dgv.DefaultCellStyle.BackColor = Color.Blue; //改row的顏色
                index++;
            }
            reader.Close();

          
            
            GC.Collect();
        }
        //path
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            shareArea.pathName = comboBox4.Text;
            shareArea.PathSelectIndex = comboBox4.SelectedIndex;
            shareArea.Location_4_measure = shareArea.Location_4_InBand + shareArea.pathName + @"\";
            

            //AppendMsg("Path Folder " + shareArea.Location_4_measure);
            //AppendMsg("Path File " + shareArea.Location_4_measurefile);
            

           
           

            this.pictureBox1.Image = null;

            showMeasurement();
            dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[0];
            showUnitModify();
            comboBox6.Enabled = true;
            comboBox6.Text = comboBox1.Text;
            radioButton1.Enabled = true;
            radioButton2.Enabled = true;
            runTimeSettingLoad();
            checkDefaultVersion();

            //Read Frequency table
          
            string freqF = shareArea.Location_2_project + @"cfg\FreqTable\Customization_Freq.csv"; 
            if (!File.Exists(freqF))
            {
                freqF = shareArea.Location_2_project + @"cfg\FreqTable\Project_Freq.csv";
            }
            var reader = new StreamReader(File.OpenRead(freqF));
            var line = reader.ReadLine();
            shareArea.InbandMarker.Clear();
            shareArea.OutbandMarker.Clear();
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                var freq = line.Split(',');

                if (string.Compare(comboBox4.Text, freq[0]) == 0)
                {
                    shareArea.InbandStartFreq = freq[7];
                    shareArea.InbandEndFreq = freq[8];
                    shareArea.OutbandStartFreq = freq[16];
                    shareArea.OutbandEndFreq = freq[17];
                    for (int k = 1; k < 7; k++)
                    {
                        shareArea.InbandMarker.Add(freq[k]);
                    }
                    for (int r = 9; r < 16; r++)
                    {
                        shareArea.OutbandMarker.Add(freq[r]);
                    }
                    break;
                }
                
            }
            if (shareArea.InbandStartFreq == "")
            {
                MessageBox.Show("Frequency information is not be found!");
                return;
            }
            
            AppendMsg("====== Frequency Information=========");
            AppendMsg("In band start freq. = " + shareArea.InbandStartFreq);
            AppendMsg("In band end freq. = " + shareArea.InbandEndFreq);
            AppendMsg("Out of band start freq. = " + shareArea.OutbandStartFreq);
            AppendMsg("Out of band end freq. = " + shareArea.OutbandEndFreq);
            AppendMsg("In band Marker. = " + shareArea.InbandMarker[0] + "," + shareArea.InbandMarker[1] + "," + shareArea.InbandMarker[2] + "," + shareArea.InbandMarker[3] + "," + shareArea.InbandMarker[4] + "," + shareArea.InbandMarker[5]);
            AppendMsg("Out of band Marker. = " + shareArea.OutbandMarker[0] + "," + shareArea.OutbandMarker[1] + "," + shareArea.OutbandMarker[2] + "," + shareArea.OutbandMarker[3] + "," + shareArea.OutbandMarker[4] + "," + shareArea.OutbandMarker[5] + "," + shareArea.OutbandMarker[6]);
            AppendMsg("======================================");
            GC.Collect();
        }

        private void NshowMarkerTable(string DetailFile)
        {
            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int spliteCell = 3;// Int16.Parse(dataGridView3.CurrentRow.Cells[11].Value.ToString()) + 2;//每 data 數目 + 2 行換一個顏色
            //Log.ConsoleOutput("spliteCell=" + spliteCell.ToString());
            int index = 0;
            //Log.ConsoleOutput(dataGridView3.CurrentRow.Cells[11].Value.ToString());
            if (!File.Exists(DetailFile))
            {
                Log.ConsoleOutput(DetailFile + " not found!");
                return;
            }

            #region 清除record表格
            dataGridView3.CancelEdit();
            dataGridView3.Columns.Clear();
            dataGridView3.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView3.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView3.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            var reader = new StreamReader(File.Open(DetailFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView3.ColumnCount = 8;
            //dataGridView3.Columns[0].Width = 500;
            dataGridView3.Columns[0].Name = "";
            for (int i = 1; i < dataGridView3.ColumnCount; i++)
            {
                dataGridView3.Columns[i].Name = "M" + i.ToString();
            }

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                //AppendMsg(line);
                var values = line.Split(',');
                dataGridView3.Rows.Add(values);
            }

            foreach (DataGridViewRow dgv in dataGridView3.Rows)
            {
                if (index % spliteCell == 0)
                {
                    dgv.DefaultCellStyle.BackColor = Color.DarkGreen; //改row的顏色
                    dgv.DefaultCellStyle.ForeColor = Color.White;
                }

                index++;
            }
            reader.Close();

            GC.Collect();
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

            if (dataGridView1.CurrentCell.RowIndex >= dataGridView1.RowCount) return;

            List<string> comName = new List<string> { };
            List<string> comValue = new List<string> { };
            List<string> comMPN = new List<string> { };
            //最後一筆
            try
            {

                for (var j = 1; j < dataGridView1.ColumnCount - 3; j++)
                {

                    comName.Add(dataGridView1.Columns[j].Name);
                    comValue.Add(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[j].Value.ToString());
                    comMPN.Add(dataGridView2.Rows[dataGridView1.CurrentCell.RowIndex].Cells[j].Value.ToString());

                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
            loadCompValue(comName, comValue, comMPN);
            string markerFile = shareArea.Location_2_project + @"InBand\" + shareArea.pathName + @"\" + dataGridView1.CurrentCell.RowIndex.ToString() + "_MarkerValue.csv";
            
            if (File.Exists(markerFile))
            {
                AppendMsg("markerFile:" + markerFile);
                NshowMarkerTable(markerFile);
            }
            else
            {
                try
                {
                    bool ret = false;
                    SocketClient rSocketClient = new SocketClient();
                    rSocketClient.connect_server("10.3.0.80", 3008);
                    SocketClient.sendMsg = $"D," + comboBox1.Text + ",M," + shareArea.pathName.Split('.')[0] + "," + dataGridView1.CurrentCell.RowIndex.ToString();
                    Console.WriteLine("sendMsg:" + SocketClient.sendMsg);
                    ret = rSocketClient.getFile(shareArea.Location_2_project + @"InBand\" + shareArea.pathName + @"\" + dataGridView1.CurrentCell.RowIndex.ToString() + "_MarkerValue.csv");
                    rSocketClient.stop();
                    if (!ret)
                    {
                        string s2p = shareArea.Location_2_project + @"OutOfBand\" + shareArea.pathName + @"\" + dataGridView1.CurrentCell.RowIndex.ToString() + ".s2p";
                        uploadFile(s2p);
                    }
                }
                catch (Exception ex)
                {
                    Log.ConsoleOutput(ex.ToString());
                }
            }
            shareArea.Location_4_measure = shareArea.Location_4_InBand + shareArea.pathName + @"\";
            string MeasName = "";
            if (dataGridView1.CurrentCell.RowIndex == 0)
            {
                MeasName = "0";
            }
            else if (dataGridView1.CurrentCell.RowIndex == 1)
            {
                return;
            }
            else
            {
                MeasName = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0].Value.ToString();
            }
            


            //string picFile = shareArea.Location_4_measure + dataGridView1.CurrentCell.RowIndex + @".png";
            string picFile = "";
            if (string.Compare(comboBox2.Text, "WWAN") == 0
                || string.Compare(comboBox2.Text, "WIFI") == 0
                || string.Compare(comboBox2.Text, "GPS") == 0
                || string.Compare(comboBox2.Text, "BT") == 0
                || string.Compare(comboBox2.Text, "UWB") == 0
                || comboBox4.Text.Contains("WWAN")
                || comboBox4.Text.Contains("WIFI")
                || comboBox4.Text.Contains("GPS")
                || comboBox4.Text.Contains("BT")
                || comboBox4.Text.Contains("UWB")
                || comboBox4.Text.Contains("PAIN")
                || shareArea.InbandMarker.Count != 6)
            {
                picFile = shareArea.Location_2_project + @"InBand\" + shareArea.pathName + @"\" + MeasName + @".png";
            }
            else
            {
                picFile = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + MeasName + @".png";

            }
            Console.WriteLine(picFile);
            shareArea.dataSelectIndex = dataGridView1.CurrentCell.RowIndex;
            if (!File.Exists(picFile))
            {
                //AppendMsg("png File not found!");
                this.pictureBox1.Image = null;
                if (string.Compare(comboBox2.Text, "WWAN") == 0
                || string.Compare(comboBox2.Text, "WIFI") == 0
                || string.Compare(comboBox2.Text, "GPS") == 0
                || string.Compare(comboBox2.Text, "BT") == 0
                || string.Compare(comboBox2.Text, "UWB") == 0
                || comboBox4.Text.Contains("WWAN")
                || comboBox4.Text.Contains("WIFI")
                || comboBox4.Text.Contains("GPS")
                || comboBox4.Text.Contains("BT")
                || comboBox4.Text.Contains("UWB")
                || comboBox4.Text.Contains("PAIN")
                || shareArea.InbandMarker.Count != 6)
                {
                    label25.Text = " Capture Image  TRX    < " + MeasName + " >";
                }
                else
                {
                    label25.Text = " Capture Image  TX    < " + MeasName + " >";
                }
                label25.Update();
                return;
            }
            if (string.Compare(comboBox2.Text, "WWAN") == 0
                || string.Compare(comboBox2.Text, "WIFI") == 0
                || string.Compare(comboBox2.Text, "GPS") == 0
                || string.Compare(comboBox2.Text, "BT") == 0
                || string.Compare(comboBox2.Text, "UWB") == 0
                || comboBox4.Text.Contains("WWAN")
                || comboBox4.Text.Contains("WIFI")
                || comboBox4.Text.Contains("GPS")
                || comboBox4.Text.Contains("BT")
                || comboBox4.Text.Contains("UWB")
                || comboBox4.Text.Contains("PAIN")
                || shareArea.InbandMarker.Count != 6)
            {
                label25.Text = " Capture Image  TRX    < " + MeasName + " >";
            }
            else
            {
                label25.Text = " Capture Image  TX    < " + MeasName + " >";
            }
            label25.Update();
            this.pictureBox1.Image = Image.FromFile(picFile);
            string mFile = shareArea.Location_4_measure + MeasName + @"\MarkerValue.csv";
            if (File.Exists(mFile))
            {
                showMarkerTable(mFile);
            }
            /*
            else
            {
                shareArea.pIndex = dataGridView1.CurrentCell.RowIndex.ToString();
                writeInputCfg(shareArea.pIndex);
                plotWorker.RunWorkerAsync();
            }*/
            GC.Collect();
        }

        public void showUnitModify()
        {

            string png = shareArea.Location_4_measure + "0.png";

            if (File.Exists(png))
                panel1.Enabled = true;
            else
                panel1.Enabled = false;


            #region 清除所有欄位且隱藏
            TextBoxList_L.Clear();
            LabelList.Clear();
            TextBoxList.Clear();
            ComboBoxList.Clear();
            ComboBoxListMPN.Clear();
            
            textBox15.Text = "";
            #endregion 清除所有欄位且隱藏


            List<string> comName = new List<string> { };
            List<string> comValue = new List<string> { };
            List<string> comMPN = new List<string> { };

            //最後一筆
            for (var j = 1; j < dataGridView1.ColumnCount - 3; j++)
            {
                comName.Add(dataGridView1.Columns[j].Name);
                comValue.Add(dataGridView1.Rows[dataGridView1.RowCount - 2].Cells[j].Value.ToString());
                comMPN.Add(dataGridView2.Rows[dataGridView2.RowCount - 2].Cells[j].Value.ToString());

            }

            TableGenerate(comName, comValue, comMPN);
            loadCompValue(comName, comValue, comMPN);


            comName.Clear();
            comValue.Clear();
            comMPN.Clear();
            System.GC.Collect();
        }
        private void loadCompValue(List<string> comName, List<string> comValue, List<string> ALL)
        {

            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();
            List<string> Keys = new List<string> { };
            for (int i = 0; i < comName.Count; i++)
            {
                try
                {
                    //AppendMsg("comName[i]:" + comName[i]);
                    if (!comName[i].Contains("s1_") && !comName[i].Contains("s2_") && !comName[i].Contains("s_") && !comName[i].Contains("t_"))
                        continue;
                    //AppendMsg("comName[i]:" + comName[i]);
                    //AppendMsg("ALL[i]:" + ALL[i]);
                    //AppendMsg("comValue[i]:" + comValue[i]);
                    string sALL = LC.GetPropertybyALL(LC_xml, ALL[i]);
                    //AppendMsg("sALL:" + sALL);
                    ComboBoxList[i].Text = sALL;
                    if (string.Compare(sALL, "DNI") != 0)
                    {
                        //AppendMsg("ysALL:" + sALL);
                        Keys = LC.GetPropertyValues(LC_xml, ComboBoxList[i].Text);

                        int index = Keys.IndexOf(comValue[i]);
                        ComboBoxListMPN[i].SelectedIndex = index;
                    }
                    else
                    {
                        ComboBoxListMPN[i].Text = "";
                    }
                    LabelALLInfo[i].Text = ALL[i];
                    int ret = LC.GetLockPropertyALL(lockFile, comName[i], LabelALLInfo[i].Text, comboBox6.Text);
                    if (ret == 0)
                    {
                        TextBoxList_L[i].BackColor = Color.Gray;
                        TextBoxList_L[i].Text = "0";
                    }
                    else if (ret == 1)
                    {
                        TextBoxList_L[i].BackColor = Color.Green;
                        TextBoxList_L[i].Text = "1";
                    }
                    else
                    {
                        TextBoxList_L[i].BackColor = Color.Red;
                        TextBoxList_L[i].Text = "2";
                    }
                }
                catch (Exception ex)
                {
                    AppendMsg(ex.ToString());
                }
            }

        }

        DoubleBufferedTableLayoutPanel table = new DoubleBufferedTableLayoutPanel();
        List<TextBox> TextBoxList_L = new List<TextBox> { };
        List<Label> LabelList = new List<Label> { };//Ref Des
        List<TextBox> TextBoxList = new List<TextBox> { };//
        List<ComboBox> ComboBoxList = new List<ComboBox> { };//Series
        List<ComboBox> ComboBoxListMPN = new List<ComboBox> { };//value
        List<Label> LabelALLInfo = new List<Label> { };//all
        public void TableGenerate(List<string> comName, List<string> comValue, List<string> MPN)
        {
            table.Visible = false;
            table.AutoScroll = true;
            table.Controls.Clear();
            table.RowStyles.Clear();
            table.RowCount = 0;

            // 默认添加一行数据
            table.Dock = DockStyle.Top;     //顶部填充
            panel1.Controls.Add(table);
            table.ColumnCount = 5;          //4行
            table.Height = table.RowCount * 20; //table的整体高度，每行40

            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 30));    //利用百分比计算，0.2f表示占用本行长度的20%
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.4f));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.3f));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.2f));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180));

            table.RowCount++;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20));

            Label label1 = new Label();
            label1.Text = "";
            label1.Width = 20;
            label1.Height = 20;
            label1.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            label1.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label1, 0, 0);

            Label label2 = new Label();
            label2.Text = "Component";
            label2.Width = 300;
            label2.Height = 20;
            label2.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            label2.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label2, 1, 0);

            Label label3 = new Label();
            label3.Text = "Series";
            label3.Width = 300;
            label3.Height = 20;
            label3.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            label3.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label3, 2, 0);

            Label label4 = new Label();
            label4.Text = "Value";
            label4.Width = 150;
            label4.Height = 20;
            label4.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            label4.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label4, 3, 0);

            // 动态添加一行
            table.RowCount = table.RowCount + comName.Count + 3;
            //AppendMsg("table.RowCount=" + table.RowCount);
            //设置高度,边框线也算高度，所以将40修改大一点
            table.Height = table.RowCount * 30 - 30;
            // 行高
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24));
            // 设置cell样式，增加线条
            table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;



            Label label5 = new Label();
            label5.Text = "Port 1";
            label5.Width = 300;
            label5.Height = 20;
            label5.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            label5.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label5, 1, 1);
 
            
            for (int i = 0; i < comName.Count; i++)
            {
                AddRow(i + 2, comName[i]);
            }
       
            Label label6 = new Label();
            label6.Text = "Port 2";
            label6.Width = 300;
            label6.Height = 20;
            label6.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
            label6.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label6, 1, table.RowCount);
            table.Visible = true;
            GC.Collect();
        }

        

        private void AddRow(int i, string compName)
        {
            string[] unitSelect = { "nF", "uF", "pF", "nH", "uH", "pH", "R", "DNI" };
            char[] charsToTrim = { 'p', 'F', 'u', 'H', 'R', 'n', 'D', 'N', 'I' };
            List<string> SectionCom = new List<string> { };
            try
            {
                

                Label label = new Label();
                label.Text = compName;
                label.Width = 300;
                label.Height = 20;
                label.Font = new Font("Arial", 8, System.Drawing.FontStyle.Regular);
                table.Controls.Add(label, 1, i);
                LabelList.Add(label);
               

                //if (!compName.Contains("s1_") && !compName.Contains("s2_") && !compName.Contains("s_") && !compName.Contains("t_"))
                    //textbox.Visible = false;
                //textbox.TextChanged += new System.EventHandler(this.TChange);
                ComboBox combobox = new ComboBox();

                combobox.Width = 300;
                combobox.Height = 20;
                //SectionCom = _iniNowProjLC.GetSectionNames();
                MPNClass LC = new MPNClass();
                SectionCom = LC.GetPropertyNames(LC_xml);
                combobox.Items.Add("DNI");
                foreach (var secction in SectionCom)
                {
                    combobox.Items.Add(secction);
                }
                combobox.Font = new Font("Arial", 8, System.Drawing.FontStyle.Regular);
                combobox.Name = "Com_" + ComboBoxListMPN.Count.ToString();
                combobox.SelectedIndexChanged += new System.EventHandler(this.SectionSelect);
                combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                combobox.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
                combobox.DropDownWidth = 200;
                table.Controls.Add(combobox, 2, i);
                
                
                ComboBoxList.Add(combobox);
                //combobox.SelectedIndexChanged += new System.EventHandler(this.SelectDNI);
                if (!compName.Contains("s1_") && !compName.Contains("s2_") && !compName.Contains("s_") && !compName.Contains("t_"))
                    combobox.Visible = false;

                ComboBox comboboxMPN = new ComboBox();

                comboboxMPN.Width = 300;
                comboboxMPN.Height = 20;
                //comboboxMPN.DropDownWidth = 300;
                comboboxMPN.Font = new Font("Arial", 8, System.Drawing.FontStyle.Regular);
                comboboxMPN.Enabled = true;
                comboboxMPN.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
                comboboxMPN.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
                comboboxMPN.Name = "MPNCom_" + ComboBoxListMPN.Count.ToString();
                comboboxMPN.Dock = DockStyle.Fill;
                table.Controls.Add(comboboxMPN, 3, i);
                comboboxMPN.SelectedIndexChanged += new System.EventHandler(this.MPN_Filter);
                ComboBoxListMPN.Add(comboboxMPN);


                Label labelall = new Label();
                labelall.Text = "";
                labelall.Width = 300;
                labelall.Height = 20;
                labelall.Font = new Font("Arial", 8, System.Drawing.FontStyle.Regular);
                labelall.Click += new System.EventHandler(this.allinfoClick);
                table.Controls.Add(labelall, 4, i);
                LabelALLInfo.Add(labelall);

                string lockFile = shareArea.Location_3_cfg + @"lock.xml";
                TextBox textBox = new TextBox();
                textBox.Width = 20;
                textBox.Height = 20;
                int ret = LC.GetLockPropertyALL(lockFile, label.Text, labelall.Text,comboBox6.Text);
                if (ret == 0)
                {
                    textBox.BackColor = Color.Gray;
                    textBox.Text = "0";
                }
                else if (ret == 1)
                {
                    textBox.BackColor = Color.Green;
                    textBox.Text = "1";
                }
                else
                {
                    textBox.BackColor = Color.Red;
                    textBox.Text = "2";
                }
                textBox.Enabled = false;
                table.Controls.Add(textBox, 0, i);
                TextBoxList_L.Add(textBox);

                /*
                for (int index = 0; index < comboboxMPN.Items.Count; index++)
                {
                    //AppendMsg("comboboxMPN.Items[index].ToString()=" + comboboxMPN.Items[index].ToString());
                    comboboxMPN.SelectedIndex = 0;
                    if (comboboxMPN.Items[index].ToString().Contains(MPN))
                    {
                        Log.ConsoleOutput("MPN=" + MPN);
                        comboboxMPN.SelectedIndex = index;
                        break;
                    }
                }
                */
                //if (!compName.Contains("s1_") && !compName.Contains("s2_") && !compName.Contains("s_") && !compName.Contains("t_"))
                if (!ContainsSubstring(compName))
                {
                    comboboxMPN.Visible = false;
                    combobox.Visible = false;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show(ex.Message.PadRight(30, ' '), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            GC.Collect();
        }



        public static bool closeForm = false;

        private void Form1_Load_1(object sender, EventArgs e)
        {
            #region 新增專案
            if (shareArea.newProject != "")
            {
                loadProjectItem();
                AppendMsg("Creat Project : \"" + shareArea.newProject +  "\" Success!");
                shareArea.newProject = "";
                
            }

           
            #endregion 新增專案
            if (shareArea.modify != "")
            {
                shareArea.modify = "";
                showMeasurement();
                showUnitModify();
            }
            if (closeForm)
            {
                if (System.Windows.Forms.MessageBox.Show("Exit now?", "Exit?", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    this.Close();
                    this.Dispose();
                }
                else
                {
                    closeForm = false;
                }
            }

            if (CreateVersion.newVersion != "")
            {
                loadVersionItem();
                
                CreateVersion.newVersion = "";
            }
           
        }
  

        private void frequencyTableToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (shareArea.FreqTable_t == null || shareArea.FreqTable_t.IsDisposed) 
            {

                shareArea.FreqTable_t = new FreqTable();
                shareArea.FreqTable_t.Show();
            }
            else
            {
                shareArea.FreqTable_t.Close();
                shareArea.FreqTable_t = new FreqTable();
                shareArea.FreqTable_t.Show();
            }
            
        }      
             

        private void Form1_Load_2(object sender, EventArgs e)
        {  
            loadProjectItem();
            
        }

        public bool saveMeasurement(string input)
        {
            //List<CheckBox> CheckBoxList = new List<CheckBox> { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6, checkBox7, checkBox8, checkBox9, checkBox10, checkBox11, checkBox12, checkBox13, checkBox14};
            //List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14 };
            //List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };
            string str = "";
            string modStr = "";
            string simFile = "";
            string png = "";
            string s2p = "";
            string Folder = "";
            string Filecsv = "";
            string sound = "";
            bool record = false;
            SoundPlayer player = new SoundPlayer();
            string tmp = shareArea.Location_4_measure + shareArea.pathName + @"_tmp.csv"; ;
            #region 設定儲存位置
            if (string.Compare(input, "in") == 0)
            {
                Folder = shareArea.Location_4_measure;
                simFile = shareArea.Location_4_measure + "1.png";
                
            }
            else if (string.Compare(input, "in_T") == 0)
            {
                Folder = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\";
                simFile = Folder + "1.png";
            }
            else
            {
                Folder = shareArea.Location_4_OutOfBand + shareArea.pathName + @"\";
                //Filecsv = Folder + shareArea.pathName + @".csv";
                simFile = Folder + "1.png";
                record = true;
            }
            #endregion 設定儲存位置


            try
            {
                #region 網儀 Hold on 指令
                Agilent_E5071C_NA NA_5071 = new Agilent_E5071C_NA();
                RS_ZNB8 NA_ZNB = new RS_ZNB8();

                DialogResult Result = DialogResult.No;
                while (Result == DialogResult.No)
                {
                    string tmpstr = "";
                    if (string.Compare(input, "in") == 0)
                    {
                        tmpstr = "In Band TX + RX";
                        sound = "trx";
                    }
                    else if (string.Compare(input, "in_T") == 0)
                    {
                        tmpstr = "In Band TX/RX";
                        sound = "tx";
     
                    }
                    else
                    {
                        tmpstr = "Out-Of Band";
                        sound = "out";
                        
                    }
                    if (shareArea.NA_instrument == 1)
                    {
                        NA_ZNB.getPeridofTime();
                    }
                    SoundHint(sound);

                    if (System.Windows.Forms.MessageBox.Show(tmpstr + " setting Hold on?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                    {
                        if (shareArea.NA_instrument == 0)
                        {
                            //Log.ConsoleOutput("== Hold on ==");
                            NA_5071.Holdon();
                        }
                        else
                        {
                            //Log.ConsoleOutput("== Hold on ==");
                            NA_ZNB.Holdon();
                        }
                    }
                    else
                    {
                        return false;
                    }


                    SoundHint("save_" + sound);
                   
                    // if (MessageBox.Show(tmpstr + " save Measurement data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                    Result = System.Windows.Forms.MessageBox.Show(tmpstr + " save Measurement data?\nYes:Save data\nNo:Released hold on.\nCancel:Quit", "Confirm Message", MessageBoxButtons.YesNoCancel);
                    if (Result == DialogResult.No)
                    {
                        AppendMsg("Released hold on.");
                        if (shareArea.NA_instrument == 0)
                        {
                            //Log.ConsoleOutput("== Release Hold on ==");
                            NA_5071.ReleaseHoldon();
                        }
                        else
                        {
                            //Log.ConsoleOutput("== Release Hold on ==");
                            NA_ZNB.ReleaseHoldon();
                        }


                    }
                    else if (Result == DialogResult.Cancel)
                    {
                        return false;
                    }
                }
                #endregion 網儀 Hold on 指令

                #region 讀取最後一筆
                List<string> allLine = new List<string> { };
                File.Copy(shareArea.Location_4_measurefile, tmp, true);
                var reader = new StreamReader(File.OpenRead(tmp));
                int lineCount = 0;
                var line = reader.ReadLine();
                lineCount++;
                var values = line.Split(',');
                allLine.Add(line);
                while (!reader.EndOfStream)
                {
                    lineCount++;
                    line = reader.ReadLine();
                    values = line.Split(',');
                    allLine.Add(line);
                }
                reader.Close();
                #endregion 讀取最後一筆

                Filecsv = shareArea.Location_4_measurefile;
                string DetailMeasFile = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";
                
                if (File.Exists(simFile))
                {
                    //Log.ConsoleOutput("line count = " + lineCount.ToString());
                    if (lineCount == 3)
                    {
                        str = "2";
                        png = Folder + str + ".png";
                        s2p = Folder + str + ".s2p";
                        //File.Copy(copyPNG, png, true);
                        //File.Copy(copys2p, s2p, true);
                    }
                    else
                    {

                        int index = Int32.Parse(values[0]);
                        index++;
                        str = index.ToString();
                        png = Folder + str + ".png";
                        s2p = Folder + str + ".s2p";
                        //File.Copy(copyPNG, png, true);
                        //File.Copy(copys2p, s2p, true);
                    }
                   
                    #region 網儀儲存data

                    player.SoundLocation = @"C:\AutoRF\sound\wait.wav";
                    player.Load(); //同步載入聲音
                    player.Play(); //啟用新執行緒播放
                    
                    if (shareArea.NA_instrument == 0)
                        NA_5071.saveData(input, str);
                    else
                        NA_ZNB.saveData(input, str);
                    #endregion 網儀儲存data

                    #region 確認儲存成功後記錄
                    
                    if (record)
                    {
                        uploadFile(s2p);
                        string Line = "";

                        if (!File.Exists(Filecsv))
                        {
                            AppendMsg(__Function() + Filecsv + " not found!");
                            
                            return false;
                        }
                        if (!File.Exists(DetailMeasFile))
                        {
                            AppendMsg(__Function() + DetailMeasFile + " not found!");
                            return false;
                        }
                        if (!SaveStatus(str))
                        {
                            AppendMsg("Measurement save fail.");
                           
                            return false;
                        }
                        else
                        {
                            AppendMsg("Measurement save success.");
                            
                        }
                        DateTime myDate = DateTime.Now;
                        Line = str;
                        for (var j = 1; j < values.Length - 3; j++)
                        {
                            //if (CheckBoxList[j - 1].CheckState == CheckState.Checked)
                            if (ContainsSubstring(LabelList[j - 1].Text))
                            {
                                if (string.Compare(ComboBoxList[j - 1].Text, "DNI") == 0)
                                {
                                    modStr = "DNI";
                                }
                                else 
                                {
                                    modStr = ComboBoxListMPN[j - 1].Text;
                                }
                            }
                            else
                                modStr = values[j];//完整檔名
                                                   //modStr = "";

                            Line = Line + "," + modStr;
                        }
                        Line = Line + "," + myDate.ToString("yyyy-MM-dd HH:mm:ss ") + "," + textBox15.Text + "," + comboBox2.Text + "_" + comboBox3.Text;
                        string[] text = { Line };
                        File.AppendAllLines(Filecsv, text);
                        Line = "";
                        Line = str;
                        for (var j = 1; j < values.Length - 3; j++)
                        {
                            //if (CheckBoxList[j - 1].CheckState == CheckState.Checked)
                            if (ContainsSubstring(LabelList[j-1].Text))
                            {
                                if (string.Compare(ComboBoxList[j - 1].Text, "DNI") == 0)
                                {
                                    modStr = "DNI";
                                }
                                else
                                {
                                    modStr = LabelALLInfo[j - 1].Text;
                                }
                            }
                            else
                                modStr = values[j];//完整檔名

                            Line = Line + "," + modStr;
                        }
                        Line = Line + "," + myDate.ToString("yyyy-MM-dd HH:mm:ss ") + "," + textBox15.Text + "," + comboBox2.Text + "_" + comboBox3.Text;
                        string[] textMPN = { Line };
                        File.AppendAllLines(DetailMeasFile, textMPN);

                        uploadFile(DetailMeasFile);
                        
                        try
                        {
                            Thread.Sleep(5000);
                            SocketClient rSocketClient = new SocketClient();
                            rSocketClient.connect_server("10.3.0.80", 3008);
                            SocketClient.sendMsg = $"D," + comboBox1.Text + ",M," + str;
                            rSocketClient.getFile(shareArea.Location_2_project + @"InBand\" + shareArea.pathName + @"\" + str + "_MarkerValue.csv");
                            rSocketClient.stop();
                        }
                        catch(Exception ex)
                        {
                            AppendMsg(ex.ToString());
                        }
                        //AppendMsg(shareArea.Location_4_measurefile);
                        //AppendMsg(str);


                    }
                    #endregion 確認儲存成功後記錄
                }
                else
                {
                    Console.WriteLine(simFile);
                    png = Folder + "1.png";
                    s2p = Folder + "1.s2p";

                    #region 網儀儲存data
                    player.SoundLocation = @"C:\AutoRF\sound\wait.wav";
                    player.Load(); //同步載入聲音
                    player.Play(); //啟用新執行緒播放
                   
                    if (shareArea.NA_instrument == 0)
                        NA_5071.saveData(input, "1");
                    else
                        NA_ZNB.saveData(input, "1");
                    #endregion 網儀儲存data

                    if (File.Exists(png)) AppendMsg(png + " measurement save!");

                    if (File.Exists(s2p)) AppendMsg(s2p + " measurement save!");

                    if (record)
                    {
                        AppendMsg("Save File");
                        #region 讀取MPN
                        File.Copy(DetailMeasFile, tmp, true);
                        List<string> allLine_MPN = new List<string> { };
                        var readerM = new StreamReader(File.OpenRead(tmp));

                        var lineM = readerM.ReadLine();
                        var valuesM = lineM.Split(',');
                        allLine_MPN.Add(lineM);
                        while (!readerM.EndOfStream)
                        {
                            lineM = readerM.ReadLine();
                            valuesM = lineM.Split(',');
                            allLine_MPN.Add(lineM);
                        }
                        readerM.Close();
                        File.Delete(tmp);
                        #endregion 讀取MPN
                        if (!SaveStatus("1"))
                        {
                            AppendMsg("Measurement save fail.");
                            
                            return false;
                        }
                        else
                        {
                            AppendMsg("Measurement save success.");
                           
                        }
                        #region 紀錄時間
                        DateTime myDate = DateTime.Now;
                        List<string> rItem = new List<string> { };
                        List<string> mItem = new List<string> { };
                        for (int i = 0; i < values.Length - 3; i++)
                        {
                            rItem.Add(values[i]);
                            mItem.Add(valuesM[i]);
                        }
                        rItem.Add(myDate.ToString("yyyy-MM-dd HH:mm:ss "));
                        rItem.Add(textBox15.Text);
                        rItem.Add(comboBox2.Text + "_" + comboBox3.Text);
                        mItem.Add(myDate.ToString("yyyy-MM-dd HH:mm:ss "));
                        mItem.Add(textBox15.Text);
                        mItem.Add(comboBox2.Text + "_" + comboBox3.Text);

                        allLine[allLine.Count - 1] = String.Join(",", rItem);
                        allLine_MPN[allLine_MPN.Count- 1] = String.Join(",", mItem);
                        File.WriteAllLines(Filecsv, allLine);
                        File.WriteAllLines(DetailMeasFile, allLine_MPN);
                        //time.csv
                        //string timeFile = shareArea.Location_4_measure + @"time.csv";
                        //DateTime myDate = DateTime.Now;
                        //string[] tmp = { myDate.ToString("yyyy-MM-dd HH:mm:ss ") + "," + textBox15.Text + "," + comboBox2.Text + "_" + comboBox3.Text };
                        // File.AppendAllLines(timeFile, tmp);
                        #endregion 紀錄時間
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString()+ex.Message);
                return false;
            }

            GC.Collect();
            return true;
            
        }
        private bool ContainsSubstring(string input)
        {
            string[] substrings = { "s_", "t_", "s1_", "s2_", "t1_", "t2_" };
            foreach (string substring in substrings)
            {
                if (input.Contains(substring))
                {
                    return true;
                }
            }
            return false;
        }

        public static int counter = 0;
        public bool saveMeasurement_press(string input)
        {
            //List<CheckBox> CheckBoxList = new List<CheckBox> { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6, checkBox7, checkBox8, checkBox9, checkBox10, checkBox11, checkBox12, checkBox13, checkBox14};
           // List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14 };
           // List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };
           
            SoundPlayer player = new SoundPlayer();

            
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            NA.Holdon();


            string str = counter.ToString();
            NA.saveData_press(input, str);
            GC.Collect();
            return true;

        }

        public bool saveMeasurement_debug(string input)
        {
           // List<CheckBox> CheckBoxList = new List<CheckBox> { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6, checkBox7, checkBox8, checkBox9, checkBox10, checkBox11, checkBox12, checkBox13, checkBox14};
            //List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14};
           // List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };
            string str = "";
            string modStr = "";
            string simFile = "";
            string png = "";
            string s2p = "";
            string Folder = "";
            string Filecsv = "";
            bool record = false;

            #region 設定儲存位置
            if (string.Compare(input, "in") == 0)
            {
                Folder = shareArea.Location_4_measure;
                simFile = shareArea.Location_4_measure + "0.png";

            }
            else if (string.Compare(input, "in_T") == 0)
            {
                Folder = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\";
                simFile = Folder + "0.png";
            }
            else
            {
                Folder = shareArea.Location_4_OutOfBand + shareArea.pathName + @"\";
                //Filecsv = Folder + shareArea.pathName + @".csv";
                simFile = Folder + "0.png";
                record = true;
            }
            #endregion 設定儲存位置


            #region 網儀 Hold on 指令
            //Agilent_E5071C_NA NA = new Agilent_E5071C_NA();

            //NA.Holdon();
            string tmpstr = "";
            if (string.Compare(input, "in") == 0)
            {
                tmpstr = "In Band TX + RX";
            }
            else if (string.Compare(input, "in_T") == 0)
            {
                tmpstr = "In Band TX";
            }
            else
            {
                tmpstr = "Out-Of Band";
            }
            
            if (System.Windows.Forms.MessageBox.Show(tmpstr + " save Measurement data?", "Confirm Message", System.Windows.Forms.MessageBoxButtons.OKCancel) == DialogResult.Cancel)
            {
                //NA.ReleaseHoldon();
                return false;
            }
            #endregion 網儀 Hold on 指令

            #region 讀取最後一筆
            var reader = new StreamReader(File.OpenRead(shareArea.Location_4_measurefile));

            var line = reader.ReadLine();
            var values = line.Split(',');

            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                values = line.Split(',');
            }
            reader.Close();
            #endregion 讀取最後一筆


            if (File.Exists(simFile))
            {
                if (string.Compare(values[0], "Simulation") == 0)
                {
                    str = "1";
                    png = Folder + str + ".png";
                    s2p = Folder + str + ".s2p";
                    //File.Copy(copyPNG, png, true);
                    //File.Copy(copys2p, s2p, true);
                }
                else
                {

                    int index = Int32.Parse(values[0]);
                    index++;
                    str = index.ToString();
                    png = Folder + str + ".png";
                    s2p = Folder + str + ".s2p";
                    //File.Copy(copyPNG, png, true);
                    //File.Copy(copys2p, s2p, true);
                }

                #region 網儀儲存data
                //NA.saveData(input, str);
                saveData_debug(input, str);
                #endregion 網儀儲存data

                #region 確認儲存成功後記錄
                if (record)
                {
                    Filecsv = shareArea.Location_4_measurefile;
                    if (!File.Exists(Filecsv))
                    {
                        AppendMsg(__Function() + Filecsv + " not found!");
                        return false;
                    }
                    if (!SaveStatus(str))
                    {
                        AppendMsg("Measurement save fail.");
                        return false;
                    }
                    else
                    {
                        AppendMsg("Measurement save success.");
                    }
                    for (var j = 1; j < values.Length; j++)
                    {
                        //if (CheckBoxList[j - 1].CheckState == CheckState.Checked)
                        if (ContainsSubstring(LabelList[j - 1].Text))
                                modStr = TextBoxList[j - 1].Text + ComboBoxList[j - 1].Text;
                        else
                            modStr = values[j];//完整檔名
                        //modStr = "";

                        str = str + "," + modStr;
                    }
                    string[] text = { str };
                    //AppendMsg(shareArea.Location_4_measurefile);
                    //AppendMsg(str);
                    File.AppendAllLines(Filecsv, text);
                    #region 紀錄時間
                    //time.csv
                    string timeFile = shareArea.Location_4_measure + @"time.csv";
                    DateTime myDate = DateTime.Now;
                    string[] tmp = { myDate.ToString("yyyy-MM-dd HH:mm:ss ") };
                    File.AppendAllLines(timeFile, tmp);
                    #endregion 紀錄時間
                }
                #endregion 確認儲存成功後記錄
            }
            else
            {

                png = Folder + "0.png";
                s2p = Folder + "0.s2p";

                #region 網儀儲存data
                //NA.saveData(input, "0");
                saveData_debug(input, "0");
                #endregion 網儀儲存data

                if (File.Exists(png)) AppendMsg(png + " measurement save!");

                if (File.Exists(s2p)) AppendMsg(s2p + " measurement save!");

                if (record)
                {
                    if (!SaveStatus("0"))
                    {
                        AppendMsg("Measurement save fail.");
                        return false;
                    }
                    else
                    {
                        AppendMsg("Measurement save success.");
                    }
                    #region 紀錄時間
                    //time.csv
                    string timeFile = shareArea.Location_4_measure + @"time.csv";
                    DateTime myDate = DateTime.Now;
                    string[] tmp = { myDate.ToString("yyyy-MM-dd HH:mm:ss ") };
                    File.AppendAllLines(timeFile, tmp);
                    #endregion 紀錄時間
                }
            }


            GC.Collect();
            return true;

        }

        public void saveData_debug(string input, string index)
        {
            try
            {

                string Folder = "";

                string NA_s2p = "";
                string NA_png = "";
                if (string.Compare(input, "in") == 0)
                {
                    NA_s2p = @"D:\test\TR.s2p";
                    Folder = shareArea.Location_4_measure;

                }
                else if (string.Compare(input, "in_T") == 0)
                {
                    NA_s2p = @"D:\test\T.s2p";
                    Folder = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\";

                }
                else
                {
                    NA_s2p = @"D:\test\OUT.s2p";
                    Folder = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\";

                }
                string fileName_s2p = Folder + index + ".s2p";

                File.Copy(NA_s2p, fileName_s2p, true);

                string fileName_png = "";
                if (string.Compare(input, "in") == 0)
                {
                    NA_png = @"D:\test\TR.png";
                    fileName_png = shareArea.Location_4_measure + index + ".png";
                }
                else if (string.Compare(input, "in_T") == 0)
                {
                    NA_png = @"D:\test\T.png";
                    fileName_png = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + index + ".png";
                }
                else
                {
                    NA_png = @"D:\test\OUT.png";
                    fileName_png = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + index + ".png";
                }
                File.Copy(NA_png, fileName_png, true);



            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message);
                return;
            }
            GC.Collect();
        }

        private bool SaveStatus(string str)
        {
            string TRX_Folder = shareArea.Location_4_measure;
            string TX_Folder = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\";
            string OUT_Folder = shareArea.Location_4_OutOfBand + shareArea.pathName + @"\"; 

            string TRX_s2p = TRX_Folder + str + @".s2p";
            string TRX_png = TRX_Folder + str + @".png";
            string OUT_s2p = OUT_Folder + str + @".s2p";
            string OUT_png = OUT_Folder + str + @".png";
            string TX_png = TRX_Folder + str + @".png";
            string TX_s2p = TRX_Folder + str + @".s2p";

            int cout = 0;

            if (!File.Exists(TRX_s2p))
            {
                Log.ConsoleOutput(TRX_s2p + " is not found.");
                cout++;
            }
            if (!File.Exists(TRX_png))
            {
                Log.ConsoleOutput(TRX_png + " is not found.");
                cout++;
            }
            if (!File.Exists(OUT_s2p))
            {
                Log.ConsoleOutput(OUT_s2p + " is not found.");
                cout++;
            }
            if (!File.Exists(OUT_png))
            {
                Log.ConsoleOutput(OUT_png + " is not found.");
                cout++;
            }
            if (!File.Exists(TX_png))
            {
                Log.ConsoleOutput(TX_png + " is not found.");
                cout++;
            }
            if (!File.Exists(TX_s2p))
            {
                Log.ConsoleOutput(TX_s2p + " is not found.");
                cout++;
            }


            if (cout == 0)
            {
                return true;
            }
            else
            {
                File.Delete(TRX_s2p);
                File.Delete(TRX_png);
                File.Delete(OUT_s2p);
                File.Delete(OUT_png);
                File.Delete(TX_png);
                File.Delete(TX_s2p);
                return false;
            }
           
        }


        private HookKeyBoard hkb = null;

        private void DisabledMouseKey()
        {
            hkb = new HookKeyBoard();
            hkb.keyeventhandler += new KeyEventHandler(keyhandler);
            hkb.InstallHook(this);
            HookKeyBoard.tagMSG Msgs;
            while (HookKeyBoard.GetMessage(out Msgs, IntPtr.Zero, 0, 0) > 0)
            {
                HookKeyBoard.TranslateMessage(ref Msgs);
                HookKeyBoard.DispatchMessage(ref Msgs);
            }
        }

        private void EnableMouseKey()
        {
            hkb.Hook_Clear();
        }

        /// <summary>
        /// 設立一個口子，以防禁用完還得重啟
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void keyhandler(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyData.ToString() == "a" || e.KeyData.ToString() == "A")
            {
                hkb.Hook_Clear();
            }
        }

        private string DVersion(string csvFile)
        {
            
            var reader = new StreamReader(File.Open(csvFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
            var line = reader.ReadLine();//title
            line = reader.ReadLine();//simulation
            line = reader.ReadLine();//default
            var values = line.Split(',');
            //AppendMsg("values[0];" + values[0]);
            return values[0];
        }
        private void checkDefaultVersion()
        {
            
            try
            {
                List<string> dirP;
                string str = "";
                string defulatDir = DVersion(shareArea.Location_4_measure + comboBox4.Text + @".csv");
                if (!Directory.Exists(shareArea.Location_2_project + defulatDir))
                {
                    Directory.CreateDirectory(shareArea.Location_2_project + defulatDir);
                }
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_4_OutOfBand, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_4_OutOfBand.Length);

                    List<string> dirD;
                   
                    string default_data_in = shareArea.Location_4_InBand  + str + @"\2.s2p";
                    string default_data_out = shareArea.Location_4_OutOfBand + str + @"\2.s2p";
                    string default_matching = shareArea.Location_4_InBand + str + @"\" + str + @".csv";
                    string default_matching_MPN = shareArea.Location_4_InBand + str + @"\" + str + @"_MPN.csv";
                    
                    if (!File.Exists(default_data_in)) continue;

                    string default_upload_data_in = shareArea.Location_2_project + defulatDir + @"\" + str + @"__2.s2p";
                    string default_upload_data_out = shareArea.Location_2_project + defulatDir + @"\" + str + @".s2p";
                    string default_upload_matching = shareArea.Location_2_project + defulatDir + @"\" + str + @".csv";
                    string default_upload_matching_MPN = shareArea.Location_2_project + defulatDir + @"\" + str + @"_MPN.csv";
                    string modi = str + "*";
                    
                    dirD = new List<string>(
                        Directory.GetFiles(shareArea.Location_2_project + defulatDir, modi, SearchOption.TopDirectoryOnly));
                    //曾經存過就把舊的刪掉
                    if (dirD.Count == 0 )
                    {
                        File.Copy(default_data_in, default_upload_data_in, true);
                        File.Copy(default_data_out, default_upload_data_out, true);
                        File.Copy(default_matching, default_upload_matching, true);
                        File.Copy(default_matching_MPN, default_upload_matching_MPN, true);
                    }
                    dirD.Clear();
                }
                AppendMsg( "Default file are selected!");
            }
            catch(Exception ex)
            {
                AppendMsg(ex.ToString());
            }
            
        }

        

        private void button3_Click(object sender, EventArgs e)
        {
            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();

            if (dataGridView1.CurrentCell.RowIndex == 0)
            {
                MessageBox.Show("Please select measurement item.");
                return;
            }
            
            if (!checkLockstatus())
            {
                MessageBox.Show("Please check locked value.");
                return;
            }

            if (comboBox6.Text == "")
            {
                MessageBox.Show("Please select version.");
                return;
            }
            if (LC.GetLockPropertyPathStatus(lockFile, comboBox4.Text.Split('.')[0], comboBox6.Text))
            {
                MessageBox.Show("Please unlock path first.");
                return ;
            }
            if (shareArea.dataSelectIndex < 2)
            {
                MessageBox.Show(dataGridView1.Rows[shareArea.dataSelectIndex].Cells[0].Value.ToString() + " can't selecte.");
                return;
            }
            addLockRefDes(comboBox4.Text.Split('.')[0]);
            showMeasurement();
            dataGridView1.CurrentCell = dataGridView1.Rows[shareArea.dataSelectIndex].Cells[0];
            string filename = "";
            uploadFile(lockFile);
            return;
            List<string> dir;
            List<string> dirD;
            //string defulatDir = dataGridView1.Rows[1].Cells[0].Value.ToString();
            string defulatDir = "Default";
            string default_data_in = shareArea.Location_4_measure +  @"2.s2p";
            string default_data_out = shareArea.Location_4_OutOfBand + shareArea.pathName  + @"\1.s2p";
            string default_matching = shareArea.Location_4_measure + shareArea.pathName + @".csv";
            string default_matching_MPN = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";

            string default_upload_data_in = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @"__1.s2p";
            string default_upload_data_out = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @".s2p";
            string default_upload_matching = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @".csv";
            string default_upload_matching_MPN = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @"_MPN.csv";

            string local_data_in = shareArea.Location_4_measure + shareArea.dataSelectIndex + @".s2p";
            string local_data_out = shareArea.Location_4_OutOfBand + shareArea.pathName + @"\" + shareArea.dataSelectIndex + @".s2p";
            string local_matching = shareArea.Location_4_measure + shareArea.pathName + @".csv";
            string local_matching_MPN = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";

            string upload_data_in = shareArea.Location_2_project + comboBox6.Text + @"\" + shareArea.pathName + "__" + shareArea.dataSelectIndex + @".s2p";     
            string upload_data_out = shareArea.Location_2_project + comboBox6.Text + @"\" + shareArea.pathName + @".s2p";           
            string upload_matching = shareArea.Location_2_project + comboBox6.Text + @"\" + shareArea.pathName + @".csv";
            string upload_matching_MPN = shareArea.Location_2_project + comboBox6.Text + @"\" + shareArea.pathName + @"_MPN.csv";



            string modi = shareArea.pathName + "*";
            //default
            try
            {
                if (!Directory.Exists(shareArea.Location_2_project + defulatDir))
                {
                    Directory.CreateDirectory(shareArea.Location_2_project + defulatDir);
                    dirD = new List<string>(
                         Directory.GetFiles(shareArea.Location_2_project + defulatDir, modi, SearchOption.TopDirectoryOnly));
                    //僅第一次自動抓
                    if (dirD.Count == 0)
                    {
                        File.Copy(default_data_in, default_upload_data_in, true);
                        File.Copy(default_data_out, default_upload_data_out, true);
                        File.Copy(default_matching, default_upload_matching, true);
                        File.Copy(default_matching_MPN, default_upload_matching_MPN, true);
                        AppendMsg(defulatDir + " file is selected!");
                    }
                }
                
            }
            catch
            {
                Log.ConsoleOutput("Selected is canceled.");
            }
            if (shareArea.dataSelectIndex < 2)
            {
                MessageBox.Show(dataGridView1.Rows[shareArea.dataSelectIndex].Cells[0].Value.ToString() + " can't selecte.");
                return;
            }
            try
            {
                dir = new List<string>(
                         Directory.GetFiles(shareArea.Location_2_project + comboBox6.Text, modi, SearchOption.TopDirectoryOnly));
                //曾經存過就把舊的刪掉
                foreach (var item in dir)
                {
                    File.Delete(item);
                }
                File.Copy(local_data_in, upload_data_in, true);
                File.Copy(local_data_out, upload_data_out, true);
                File.Copy(local_matching, upload_matching, true);
                File.Copy(local_matching_MPN, upload_matching_MPN, true);
                AppendMsg(upload_data_in + " file is selected!");
            }
            catch 
            {
                Log.ConsoleOutput("Selected is canceled.");
            }
           
            
            dir = null;
            GC.Collect();

        }

        private void uploadFile(string filename)
        {
            Console.WriteLine(filename);
            SocketClient rSocketClient = new SocketClient();
            rSocketClient.connect_server("10.3.0.80", 3008);
            rSocketClient.sendSocketFile(comboBox1.Text, comboBox4.Text.Split('.')[0],  filename);
        }

        private bool checkLockstatus()
        {

            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();
            List<string> comName = new List<string> { };
            List<string> comValue = new List<string> { };
            List<string> comMPN = new List<string> { };



            for (var j = 1; j < dataGridView1.ColumnCount - 3; j++)
            {
                comName.Add(dataGridView1.Columns[j].Name);
                comValue.Add(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[j].Value.ToString());
                comMPN.Add(dataGridView2.Rows[dataGridView1.CurrentCell.RowIndex].Cells[j].Value.ToString());

            }
            for (int i = 0; i < comName.Count; i++)
            {
                if (!comName[i].Contains("s1_") && !comName[i].Contains("s2_") && !comName[i].Contains("s_") && !comName[i].Contains("t_"))
                    continue;
                int ret = LC.GetLockPropertyALL(lockFile, comName[i], comMPN[i], comboBox6.Text);
                if (ret == 2) return false;
            }
            return true;
        }

    
        private void addLockRefDes(string sPath)
        {
            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();
            List<string> comName = new List<string> { };
            List<string> comValue = new List<string> { };
            List<string> comMPN = new List<string> { };

            
            
            for (var j = 1; j < dataGridView1.ColumnCount - 3; j++)
            {
                comName.Add(dataGridView1.Columns[j].Name);
                comValue.Add(dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[j].Value.ToString());
                comMPN.Add(dataGridView2.Rows[dataGridView1.CurrentCell.RowIndex].Cells[j].Value.ToString());

            }
            DateTime myDate = DateTime.Now;
            string sTime = myDate.ToString("yyyy-MM-dd HH:mm:ss");
            LC.AddLockPathProperty(lockFile, sPath, dataGridView1.CurrentCell.RowIndex.ToString(), comboBox6.Text, sTime);
            for (int i = 0; i < comName.Count; i++)
            {
                if (!comName[i].Contains("s1_") && !comName[i].Contains("s2_") && !comName[i].Contains("s_") && !comName[i].Contains("t_"))
                    continue;
                RecordUseCount(comboBox1.Text, "lock");
                LC.AddLockProperty(lockFile, comName[i], sPath, comMPN[i], comValue[i],comboBox6.Text, sTime);
            }
        }

        public delegate void pSetText(MsgTypes type, string szText);

        int _appended_msg_count = 0;
        int g_nMaxMessageLines = 1000;
        public uint LogFilter_Flag = 0;
        //public void AppendMsg(MsgTypes type, string szText)
        public void AppendMsg(string szText)
        {
            
            string sendText = "";


            //if (((uint)type & LogFilter_Flag) == 0) return;

            if (richTextBox1.InvokeRequired)
            {
                //richTextBox1.BeginInvoke((pSetText)AppendMsg, type, szText);

                _appended_msg_count++;

                if (_appended_msg_count % 100 == 0)
                {
                    System.Windows.Forms.Application.DoEvents();
                    CMyTimer.WaitMS(50);
                }
                return;
            }

            if (richTextBox1 == null) return;
            if (this.IsDisposed) return;
            if (richTextBox1.IsDisposed) return;


            richTextBox1.SuspendLayout();


            try
            {
                /*if (richTextBox1.Lines.Length > g_nMaxMessageLines)
                {
                    //autoSaveLog();
                    int n_over = richTextBox1.Lines.Length - g_nMaxMessageLines;
                    richTextBox1.SelectionStart = 0;
                    for (int q = 0; q < n_over; q++)
                    {
                        if (q == 0) richTextBox1.SelectionLength = richTextBox1.Lines[q].Length;
                        else richTextBox1.SelectionLength += richTextBox1.Lines[q].Length;

                    }

                    richTextBox1.Cut();
                    richTextBox1.DeselectAll();
                    richTextBox1.ClearUndo();

                    GC.Collect();
                }*/
                DateTime myDate = DateTime.Now;
                sendText = myDate.ToString("yyyy-MM-dd HH:mm:ss ") + " [Log] : " + szText + "\r\n";
                richTextBox1.AppendText(sendText);
                richTextBox1.ScrollToCaret();
                richTextBox1.ResumeLayout();

                Write_LOG_FILE(sendText);

            }
            catch (Exception ex)
            {
                // System.Windows.Forms.MessageBox.Show(__Function() + "-" + ex.Message);
            }
            finally
            {
            }

            GC.Collect();


        }

        private void createSaveLog()
        {
            DateTime myDate = DateTime.Now;
            
            string Date = myDate.ToString("yyyy-MM-dd");
            
            shareArea.logFile = shareArea.Location_2_cfg + @"log\" + Date;
            if (!Directory.Exists(shareArea.logFile))
            {
                Directory.CreateDirectory(shareArea.logFile);
            }
    
        }
        private void createSaveEvent()
        {
            DateTime myDate = DateTime.Now;

            string Date = myDate.ToString("yyyy-MM-dd");

           
            

        }
        private void Write_LOG_FILE(string log)
        {
            DateTime myDate = DateTime.Now;
            string myDateString = myDate.ToString("yyyyMMddHHmmss");
            string FileName =  "Matching_LOG_" + myDateString + ".log";
            //Console.WriteLine(shareArea.logFile + @"\" + FileName);
            File.AppendAllText(shareArea.logFile + @"\" + FileName, log);
        }


        private void status(int status)
        {
            if (status == 0)
            {
                toolStripStatusLabel3.BackColor = System.Drawing.SystemColors.Control;
                toolStripStatusLabel3.BackColor = System.Drawing.SystemColors.Control;
                toolStripStatusLabel4.BackColor = System.Drawing.SystemColors.Control;
            }
            else if (status == 1)
            {
                toolStripStatusLabel3.BackColor = System.Drawing.SystemColors.Highlight;
            }
            else if (status == 2)
            {
                toolStripStatusLabel4.BackColor = System.Drawing.SystemColors.Highlight;
            }
            else if (status == 3)
            {
                toolStripStatusLabel5.BackColor = System.Drawing.SystemColors.Highlight;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            status(0);
            printStatus();
            if (!checkInputStatus())
                return;
            runScript();
            GC.Collect();

        }

        private void runScript()
        {
            MS MS = new MS();
            int status = MS.Ret_OK;

            checkInstrument();
            status = MS.load_pull_matching();

            if (status == MS.Ret_OK)
            {
                AppendMsg("Setting is OK! --> Please start measuring.");
                MS.SettingOK = true;
                DownloadDataFromNA();
            }
            else if (status == MS.Ret_Cali)
            {
                AppendMsg("Calibration is done.");
            }
            else
            {
                AppendMsg("Setting Error!");
            }
            GC.Collect();
            
        }


       

        private bool checkInputStatus()
        {
            #region 確認欄位
            if (comboBox1.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Project is not selected!");
                return false;
            }
            else if (comboBox2.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Wireless Type is not selected!");
                return false;
            }
            //else if (comboBox3.Text == "")
           // {
                //System.Windows.Forms.MessageBox.Show("Band is not selected!");
                //return false;
            //}
            else if (comboBox4.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Path is not selected!");
                return false;
            }

            if (!File.Exists(shareArea.Location_4_measurefile))
            {
                AppendMsg(__Function() + shareArea.Location_4_measurefile + " not found!");
                return false;
            }
            #endregion 確認欄位

            if (MS.SettingOK1 == true)
            {
                if (System.Windows.Forms.MessageBox.Show("TX data does not be saved, do you want to restart and discard this measurement?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                {
                    return false;
                }
            }
            else if (MS.SettingOK2 == true)
            {
                if (System.Windows.Forms.MessageBox.Show("Out-Of band data does not be saved, do you want to restart and discard this measurement?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                {
                    return false;
                }
            }


            #region 判斷資料是否與上一筆相同
            //List<CheckBox> CheckBoxList = new List<CheckBox> { checkBox1, checkBox2, checkBox3, checkBox4, checkBox5, checkBox6, checkBox7, checkBox8, checkBox9, checkBox10, checkBox11, checkBox12, checkBox13, checkBox14 };
            //List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14 };
            //List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };
            string str = "";
            string modStr = "";
            string simFile = shareArea.Location_4_measure + "1.png";
            try
            {
                var reader = new StreamReader(File.OpenRead(shareArea.Location_4_measurefile));

                var line = reader.ReadLine();
                var values = line.Split(',');

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    values = line.Split(',');
                }
                //get the last one measurement
                reader.Close();

                str = values[0];//index

                DeleteNotcompleteData(str);//TBC

                for (var j = 1; j < values.Length - 3; j++)
                {
                    //AppendMsg(values.Length.ToString());
                    //AppendMsg(CheckBoxList.Count.ToString());
                    //AppendMsg("CheckBoxList[j - 1]_1" + CheckBoxList[j - 1].Text);
                    //if (!CheckBoxList[j - 1].Text.Contains("s1_") && !CheckBoxList[j - 1].Text.Contains("s2_") && !CheckBoxList[j - 1].Text.Contains("s_") && !CheckBoxList[j - 1].Text.Contains("t_"))
                    if (ContainsSubstring(LabelList[j - 1].Text))
                        continue;
                    //AppendMsg("CheckBoxList[j - 1]_2" + CheckBoxList[j - 1].Text);
                    //AppendMsg(j.ToString());
                    //if (CheckBoxList[j - 1].CheckState == CheckState.Checked)
                    if (ContainsSubstring(LabelList[j - 1].Text))
                        modStr = TextBoxList[j - 1].Text + ComboBoxList[j - 1].Text;
                    else
                        modStr = values[j];//get the data in file
                                           //modStr = "";

                    str = str + "," + modStr;
                }

                if (string.Compare(str, line) == 0 && File.Exists(simFile))
                {
                    if (System.Windows.Forms.MessageBox.Show("Input is the same as the previous one, still continue?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                        return false;
                }
                #endregion 判斷資料是否與上一筆相同

                

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
            MS.SettingOK = false;
            MS.SettingOK1 = false;
            MS.SettingOK2 = false;
            //MS.record = false;
            return true;
        }

        public void DeleteNotcompleteData(string str)
        {
            string TX = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\";
            string TXRX = shareArea.Location_4_measure;
            string OUT = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\";
            string index ="";
            int tmp = 0;
            string TX_s2p = "";
            string TX_png = "";
            string TXRX_s2p = "";
            string TXRX_png = "";
            string OUT_s2p = "";
            string OUT_png = "";
            
            

            if (string.Compare(str, "Simulation") == 0)
            {
                TX_s2p = TX + @"1.s2p";
                TX_png = TX + @"1.png";
                TXRX_s2p = TXRX + @"1.s2p";
                TXRX_png = TXRX + @"1.png";
                OUT_s2p = OUT + @"1.s2p";
                OUT_png = OUT + @"1.png";
                File.Delete(TX_s2p);
                File.Delete(TX_png);
                File.Delete(TXRX_s2p);
                File.Delete(TXRX_png);
                File.Delete(OUT_s2p);
                File.Delete(OUT_png);

                TX_s2p = TX + @"0.s2p";
                TX_png = TX + @"0.png";
                TXRX_s2p = TXRX + @"0.s2p";
                TXRX_png = TXRX + @"0.png";
                OUT_s2p = OUT + @"0.s2p";
                OUT_png = OUT + @"0.png";
                //有一個不存在就刪掉全部
                if (!(File.Exists(TX_s2p) && File.Exists(TX_png) && File.Exists(TXRX_s2p) && File.Exists(TXRX_png) && File.Exists(OUT_s2p) && File.Exists(OUT_png)) && string.Compare(comboBox2.Text, "Common") != 0)
                {
                    this.pictureBox1.Image = null;
                    File.Delete(TX_s2p);
                    File.Delete(TX_png);
                    File.Delete(TXRX_s2p);
                    File.Delete(TXRX_png);
                    File.Delete(OUT_s2p);
                    File.Delete(OUT_png);
                }
                else if (!(File.Exists(TX_s2p) && File.Exists(TXRX_s2p) && File.Exists(TXRX_png) && File.Exists(OUT_s2p) && File.Exists(OUT_png)) && string.Compare(comboBox2.Text, "Common") == 0)
                {
                    this.pictureBox1.Image = null;
                    File.Delete(TX_s2p);
                    File.Delete(TX_png);
                    File.Delete(TXRX_s2p);
                    File.Delete(TXRX_png);
                    File.Delete(OUT_s2p);
                    File.Delete(OUT_png);
                }
               
            }
            else if (Regex.Matches(str, "[a-zA-Z]").Count > 0)
            {
                TX_s2p = TX + @"2.s2p";
                TX_png = TX + @"2.png";
                TXRX_s2p = TXRX + @"2.s2p";
                TXRX_png = TXRX + @"2.png";
                OUT_s2p = OUT + @"2.s2p";
                OUT_png = OUT + @"2.png";
                File.Delete(TX_s2p);
                File.Delete(TX_png);
                File.Delete(TXRX_s2p);
                File.Delete(TXRX_png);
                File.Delete(OUT_s2p);
                File.Delete(OUT_png);
 

            }
            else
            {
                tmp = Int32.Parse(str) + 1;
                index = tmp.ToString();

                TX_s2p = TX + index + @".s2p";
                TX_png = TX + index + @".png";
                TXRX_s2p = TXRX + index + @".s2p";
                TXRX_png = TXRX + index + @".png";
                OUT_s2p = OUT + index + @".s2p";
                OUT_png = OUT + index + @".png";
                File.Delete(TX_s2p);
                File.Delete(TX_png);
                File.Delete(TXRX_s2p);
                File.Delete(TXRX_png);
                File.Delete(OUT_s2p);
                File.Delete(OUT_png);
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            DownloadDataFromNA();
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
        public void DownloadDataFromNA()
        {
            if (MS.SettingOK == true)
            {
               
                if (!saveMeasurement("in")) return;
                status(1);
                MS LP = new MS();
                if (string.Compare(comboBox2.Text, "WWAN") != 0 
                    && string.Compare(comboBox2.Text, "WIFI") != 0 
                    && string.Compare(comboBox2.Text, "GPS") != 0 
                    && string.Compare(comboBox2.Text, "BT") != 0 
                    && string.Compare(comboBox2.Text, "UWB") != 0
                    && !comboBox4.Text.Contains("WWAN")
                    && !comboBox4.Text.Contains("WIFI")
                    && !comboBox4.Text.Contains("GPS")
                    && !comboBox4.Text.Contains("BT")
                    && !comboBox4.Text.Contains("UWB")
                    && !comboBox4.Text.Contains("PAIN")
                    && shareArea.InbandMarker.Count == 6)
                {
                    //bool TX = true;
                    //if (string.Compare(comboBox5.Text, "RX") == 0 || comboBox4.Text.Contains("RX")) TX = false;
                    LP.NASetting_TX(shareArea.NA_instrument, true);

                }
                //Hold on 按鍵無效
                MS.SettingOK = false;
                MS.SettingOK1 = true;

            }
            if (MS.SettingOK1 == true)
            {
                if (string.Compare(comboBox2.Text, "WWAN") != 0
                    && string.Compare(comboBox2.Text, "WIFI") != 0
                    && string.Compare(comboBox2.Text, "GPS") != 0
                    && string.Compare(comboBox2.Text, "BT") != 0
                    && string.Compare(comboBox2.Text, "UWB") != 0
                    && !comboBox4.Text.Contains("WWAN")
                    && !comboBox4.Text.Contains("WIFI")
                    && !comboBox4.Text.Contains("GPS")
                    && !comboBox4.Text.Contains("BT")
                    && !comboBox4.Text.Contains("UWB")
                    && !comboBox4.Text.Contains("PAIN")
                    && shareArea.InbandMarker.Count == 6)
                {
                    if (!saveMeasurement("in_T")) return;
                    status(2);
                }
                MS LP = new MS();
                LP.NAOUTSetting(shareArea.NA_instrument);
   
                //Hold on 按鍵無效
                MS.SettingOK1 = false;
                MS.SettingOK2 = true;

            }
            if (MS.SettingOK2 == true)
            {
                if (!saveMeasurement("out")) return;
                status(3);
                MS.SettingOK2 = false;
                //MS.record = true;
            }
            /* plot
            writeInputCfg(dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[0].ToString());
            plotWorker.RunWorkerAsync();*/

            radioButton1.Checked = true;
            showMeasurement();
            dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.Rows.Count-2].Cells[0];
            showUnitModify();
 
            RecordUseCount(comboBox1.Text,"Measure");
            MS.DUTcount = 0;//中斷DUT Detect --> DUT timeout
            if (comboBox21.SelectedIndex < 2)
            {
                QLib QLib = new QLib();
                QLib.DisconnectToServer();
            }
            if (comboBox21.SelectedIndex == 1)
            {
                LTE_debug_API LTE_debug_API = new LTE_debug_API();
                LTE_debug_API.TearDown(true);
                LTE_debug_API.TearDown(false);
            }
            shareArea.pIndex = dataGridView1.Rows[dataGridView1.Rows.Count - 2].Cells[0].ToString();
             /* plot
            writeInputCfg(shareArea.pIndex);
            plotWorker.RunWorkerAsync();*/
        }

        private void writeInputCfg(string index)
        {
            string inputFolder = @"D:\AutoRF\Report\Generator\MultiPlot\Input\";
            string Marker = inputFolder + @"marker.csv";
            string S2pList = inputFolder + @"s2pList.csv";
            string Plot = inputFolder + @"plot.csv";
            List<string> tmp = new List<string> { };
            List<string> item = new List<string> { };
            string line = "";

            //set plot.csv
            line = @"Title,smithMarker(1:true 0:false),returnlossPlot(1:true 0:false),Size Scale(dpi*int)";
            tmp.Add(line);
            item.Add(comboBox4.Text + " - " + index);
            item.Add("0");
            item.Add("1");
            item.Add("5");
            line = String.Join(",", item);
            tmp.Add(line);
            File.WriteAllLines(Plot, tmp);

            //set marker
            item.Clear();
            tmp.Clear();
            line = @"startFreq,endFreq,M1,M2,M3,M4,M5,M6,M7,M8,M9,M10";
            tmp.Add(line);
            //inband
            item.Add(shareArea.InbandStartFreq);
            item.Add(shareArea.InbandEndFreq);
            for (int i = 0; i < shareArea.InbandMarker.Count; i++)
            {
                item.Add(shareArea.InbandMarker[i]);
            }
            item.Add("");
            item.Add("");
            item.Add("");
            line = String.Join(",", item);
            tmp.Add(line);
            //out band
            item.Clear();
            item.Add(shareArea.OutbandStartFreq);
            item.Add(shareArea.OutbandEndFreq);
            for (int i = 0; i < shareArea.OutbandMarker.Count; i++)
            {
                item.Add(shareArea.OutbandMarker[i]);
            }
            item.Add("");
            item.Add("");
            item.Add("");
            line = String.Join(",", item);
            tmp.Add(line);
            File.WriteAllLines(Marker, tmp);

            //s2p file
            item.Clear();
            tmp.Clear();

            item.Clear();
            item.Add(index);
            item.Add(shareArea.Location_2_project + @"OutOFBand\" + comboBox4.Text + @"\" + index + @".s2p");
            item.Add("");
            item.Add("");
            item.Add("");
            item.Add("");
            line = String.Join(",", item);
            tmp.Add(line);

            File.WriteAllLines(S2pList, tmp);
        }

        private void showMarkerTable(string DetailFile)
        {
            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int spliteCell = Int16.Parse(dataGridView3.CurrentRow.Cells[11].Value.ToString()) + 2;//每 data 數目 + 2 行換一個顏色
            //Log.ConsoleOutput("spliteCell=" + spliteCell.ToString());
            int index = 0;
            //Log.ConsoleOutput(dataGridView3.CurrentRow.Cells[11].Value.ToString());
            if (!File.Exists(DetailFile))
            {
                Log.ConsoleOutput(__Function() + DetailFile + " not found!");
                return;
            }

            #region 清除record表格
            dataGridView3.CancelEdit();
            dataGridView3.Columns.Clear();
            dataGridView3.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView3.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView3.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            var reader = new StreamReader(File.Open(DetailFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView3.ColumnCount = 8;
            //dataGridView3.Columns[0].Width = 500;
            dataGridView3.Columns[0].Name = "";
            for (int i = 1; i < dataGridView3.ColumnCount; i++)
            {
                dataGridView3.Columns[i].Name = "M" + i.ToString();
            }

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                //AppendMsg(line);
                var values = line.Split(',');
                dataGridView3.Rows.Add(values);
            }

            foreach (DataGridViewRow dgv in dataGridView3.Rows)
            {
                if (index % spliteCell == 0)
                {
                    dgv.DefaultCellStyle.BackColor = Color.DarkGreen; //改row的顏色
                    dgv.DefaultCellStyle.ForeColor = Color.White;
                }

                index++;
            }
            reader.Close();

            GC.Collect();
        }
        public void DownloadDataFromNA_debug()
        {
            if (MS.SettingOK == true)
            {
                if (!saveMeasurement_debug("in")) return;

                MS LP = new MS();
                //LP.NATSetting();
                //Hold on 按鍵無效
                MS.SettingOK = false;
                MS.SettingOK1 = true;

            }
            if (MS.SettingOK1 == true)
            {
                if (System.Windows.Forms.MessageBox.Show("Hold on?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (!saveMeasurement_debug("in_T")) return;
                }
                else
                {
                    return;
                }

                MS LP = new MS();
                //LP.NAOUTSetting();
                //Hold on 按鍵無效
                MS.SettingOK1 = false;
                MS.SettingOK2 = true;

            }
            if (MS.SettingOK2 == true)
            {
                if (System.Windows.Forms.MessageBox.Show("Hold on?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    if (!saveMeasurement_debug("out")) return;
                }
                else
                {
                    return;
                }
                MS.SettingOK2 = false;
                //MS.record = true;
            }

            showMeasurement();
            showUnitModify();
           
            if (MS.script < 2)
            {
                //Agilent_66319B_PS PS = new Agilent_66319B_PS();
                //PS.outputOff();
            }
            MS.DUTcount = 0;//中斷DUT Detect --> DUT timeout
        }


        public void printStatus()
        {
            toolStripStatusLabel2.Visible = false;
            AppendMsg("Project :" + shareArea.projectName);
            AppendMsg("Wireless Type :" + shareArea.wirelessName);
            AppendMsg("Band :" + shareArea.bandName);
            AppendMsg("Path :" + shareArea.pathName);
            //AppendMsg("Power supply :" + Agilent_66319B_PS.resourceName);
            if (shareArea.NA_instrument == 0)
            {
                AppendMsg("Network Analyzer :" + Agilent_E5071C_NA.resourceName);
            }
            else if (shareArea.NA_instrument == 1)
            {
                AppendMsg("Network Analyzer :" + RS_ZNB8.resourceName);
            }
            //AppendMsg("DUT com port :" + MS.DUT_port);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (shareArea.dataSelectIndex == 0)
            {
                System.Windows.Forms.MessageBox.Show("Simulation result can not be modified!");
                return;
            }
            for (var j = 1; j < dataGridView1.ColumnCount - 3; j++)
            {
                ModifyData.comName_Modify.Add(dataGridView1.Columns[j].Name);
                // Log.ConsoleOutput(dataGridView1.Columns[j].Name);
            }

            //把每個元件值與 MPN 存起來
            for (var j = 1; j < dataGridView1.ColumnCount - 3; j++)
            {
                //Log.ConsoleOutput("ROW=" + (dataGridView1.RowCount - 2).ToString());
                ModifyData.comValue_Modify.Add(dataGridView1.Rows[shareArea.dataSelectIndex].Cells[j].Value.ToString());
                ModifyData.comMPN_Modify.Add(dataGridView2.Rows[shareArea.dataSelectIndex].Cells[j].Value.ToString());
            }
            ModifyData.datagridColCount = dataGridView1.ColumnCount;
            ModifyData.TimeNoteBand = dataGridView1.Rows[shareArea.dataSelectIndex].Cells[dataGridView1.ColumnCount - 3].Value.ToString() + "," + dataGridView1.Rows[shareArea.dataSelectIndex].Cells[dataGridView1.ColumnCount - 2].Value.ToString() + "," + dataGridView1.Rows[shareArea.dataSelectIndex].Cells[dataGridView1.ColumnCount - 1].Value.ToString();
            Form ControlForm;
            ControlForm = new ModifyData();
            ControlForm.Show();
        }

        private void richTextBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            DateTime myDate = DateTime.Now;
            string myDateString = myDate.ToString("yyyyMMddHHmmss");
            string FileName = shareArea.projectName + "_LOG_" + myDateString + ".log";
            string SavePath = "";

            FolderBrowserDialog path = new FolderBrowserDialog();
            path.ShowDialog();
            SavePath = path.SelectedPath + FileName;
            if (System.Windows.Forms.MessageBox.Show("Save log file?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                richTextBox1.SaveFile(SavePath, RichTextBoxStreamType.RichNoOleObjs);
                AppendMsg("Log File " + SavePath + " is save.");
            }
            
        }

        private void loadSettingConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();

            fileDialog.Multiselect = true;
            fileDialog.Title = "請選擇檔案";
            fileDialog.Filter = ""; //設定要選擇的檔案的型別
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = fileDialog.FileName;//返回檔案的完整路徑
                var reader = new StreamReader(File.OpenRead(file));

                var line = reader.ReadLine();
                var values = line.Split(':');
                if (string.Compare(line, "FEDs") != 0)
                {
                    System.Windows.Forms.MessageBox.Show("File Format Error!");
                    return;
                }
                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    values = line.Split(':');


                    if (string.Compare(values[0], "Project") == 0)
                    {
                        comboBox1.Text = values[1];
                    }
                    else if (string.Compare(values[0], "Wireless") == 0)
                    {
                        comboBox2.Text = values[1];
                    }
                    else if (string.Compare(values[0], "Band") == 0)
                    {
                        comboBox3.Text = values[1];
                    }
                    else if (string.Compare(values[0], "Path") == 0)
                    {
                        comboBox4.Text = values[1];
                    }
                    else if (string.Compare(values[0], "Step") == 0)
                    {
                        comboBox21.Text = values[1];
                    }
                }
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Read File Error!");
                return;
            }

            
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.F5)
            {
                showMeasurement();
                showUnitModify();
            }


        }

        private void agilent66319BToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (shareArea.InstrumentTable_t == null || shareArea.InstrumentTable_t.IsDisposed)
            {
                InstrumentSetting.InsNO = InstruNO.PS_1;
                shareArea.InstrumentTable_t = new InstrumentSetting();
                shareArea.InstrumentTable_t.Show();
            }
            else
            {
                shareArea.InstrumentTable_t.Close();
                InstrumentSetting.InsNO = InstruNO.PS_1;
                shareArea.InstrumentTable_t = new InstrumentSetting();
                shareArea.InstrumentTable_t.Show();
            }
            
        }

        private void agilentE5071CToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            if (shareArea.InstrumentTable_t == null || shareArea.InstrumentTable_t.IsDisposed)
            {
                InstrumentSetting.InsNO = InstruNO.NA_1;
                shareArea.InstrumentTable_t = new InstrumentSetting();
                shareArea.InstrumentTable_t.Show();
            }
            else
            {
                shareArea.InstrumentTable_t.Close();
                InstrumentSetting.InsNO = InstruNO.NA_1;
                shareArea.InstrumentTable_t = new InstrumentSetting();
                shareArea.InstrumentTable_t.Show();
            }
        }

        private void dUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (shareArea.InstrumentTable_t == null || shareArea.InstrumentTable_t.IsDisposed)
            {
                InstrumentSetting.InsNO = InstruNO.DUT_1;
                shareArea.InstrumentTable_t = new InstrumentSetting();
                shareArea.InstrumentTable_t.Show();
            }
            else
            {
                shareArea.InstrumentTable_t.Close();
                InstrumentSetting.InsNO = InstruNO.DUT_1;
                shareArea.InstrumentTable_t = new InstrumentSetting();
                shareArea.InstrumentTable_t.Show();
            }
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            string filePath = shareArea.Location_1 + shareArea.projectName;
            string selectPath = "";


            if (!Directory.Exists(filePath))
            {
                AppendMsg(filePath + " is not found.");
                return;
            }

            selectPath = ShowSaveFileDialog_zip();

            if (File.Exists(selectPath))
            {
                if (System.Windows.Forms.MessageBox.Show("檔案已存在, 是否取代檔案?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(selectPath);
                }
                else
                {
                    return;
                }
            }

            using (ZipFile zip = new ZipFile())
            {

                zip.AddDirectory(filePath, System.IO.Path.GetFileName(filePath));

                //zip.Comment = "This is test zip";
                if (selectPath == "") return;
                zip.Save(selectPath);

            }  

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();
            string ProjectFolder = shareArea.Location_1;

            fileDialog.Multiselect = true;
            fileDialog.Title = "請選擇檔案";
            fileDialog.Filter = "壓縮檔(*.zip)|"; //設定要選擇的檔案的型別
            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                string file = fileDialog.FileName;//返回檔案的完整路徑
                if (System.Windows.Forms.MessageBox.Show("Are you sure to reload backup file?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    Ionic.Zip.ZipFile zipFile = new Ionic.Zip.ZipFile(file);
                    zipFile.ExtractAll(ProjectFolder, Ionic.Zip.ExtractExistingFileAction.OverwriteSilently);
                    zipFile.Dispose();
                    AppendMsg("Reload backup file is done.");
                }
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Read File Error!");
                return;
            }
        }




        private void saveSTAFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Agilent_E5071C_NA NA = new Agilent_E5071C_NA();
            if (NA.connect() == MS.Ret_NOK) return;

            if (System.Windows.Forms.MessageBox.Show("Save Calibration data?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                NA.saveSTA();
            }
        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
           // List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14 };
           // List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };

            for (var i = 0; i < 14; i++)
            {
                if (ComboBoxList[i].SelectedIndex == 7)
                {
                    TextBoxList[i].Text = "";
                    TextBoxList[i].Enabled = false;
                }
                else
                {
                    TextBoxList[i].Enabled = true;
                }
            }
        }

        private void SelectDNI(object sender, EventArgs e)
        {
            ComboBox b1 = (ComboBox)sender;//將觸發此事件的對象轉換為該Button對象
            AppendMsg(b1.Name);
            int index = Int16.Parse(b1.Name.Split('_')[1]);

            if (string.Compare(ComboBoxList[index].Text, "DNI") == 0)
            {
                TextBoxList[index].Text = "";
                ComboBoxListMPN[index].Text = "" ;
            }
        }


        private void TChange(object sender, EventArgs e)
        {
            TextBox b1 = (TextBox)sender;//將觸發此事件的對象轉換為該Button對象

            //AppendMsg("" + b1.Name);
            int index = TextBoxList.IndexOf(b1);
            string component = TextBoxList[index].Text + ComboBoxList[index].Text;
            ComboBoxListMPN[index].Items.Clear();
            ComboBoxListMPN[index].Text = "";
            string pnFile = shareArea.Location_2_cfg + @"PN.csv";

            var reader = new StreamReader(File.OpenRead(pnFile));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');

            while (!reader.EndOfStream)
            {
                line0 = reader.ReadLine();
                //Console.WriteLine(line0);
                values0 = line0.Split(',');

                if (string.Compare(component.ToLower(), values0[0].ToLower()) == 0)
                {

                    ComboBoxListMPN[index].Items.Add(String.Join("_", values0));
                }
            }


            GC.Collect();


        }
        private void SectionSelect(object sender, EventArgs e)
        {
            ComboBox b1 = (ComboBox)sender;//將觸發此事件的對象轉換為該Button對象
            List<string> Keys = new List<string> { };
            //AppendMsg("" + b1.Name);
            int index = ComboBoxList.IndexOf(b1);

            ComboBoxListMPN[index].Items.Clear();
            ComboBoxListMPN[index].Text = "";

            if (string.Compare(b1.Text, "DNI") == 0)
            {
                ComboBoxListMPN[index].Items.Clear();
                LabelALLInfo[index].Text = "";
            }
            //Keys = _iniNowProjLC.GetPrivateProfileKeys(b1.Text);
            MPNClass LC = new MPNClass();
            Keys = LC.GetPropertyValues(LC_xml, b1.Text);
            foreach (string item in Keys)
            {
                //Console.WriteLine("item=" + item);
                ComboBoxListMPN[index].Items.Add(item);
            }

        }


        private void allinfoClick(object sender, EventArgs e)
        {
 
            Label b1 = (Label)sender;//將觸發此事件的對象轉換為該Button對象

            MessageBox.Show(b1.Text);

        }
        private void MPN_Filter(object sender, EventArgs e)
        {
            ComboBox b1 = (ComboBox)sender;//將觸發此事件的對象轉換為該Button對象
            //Log.ConsoleOutput("count:" + ComboBoxListMPN.Count);
            int index = ComboBoxListMPN.IndexOf(b1);
           
            string seriesName = ComboBoxList[index].Text;
            MPNClass LC = new MPNClass();
            string allInfo = LC.GetPropertyValueMPN(LC_xml, seriesName, b1.Text);
           
            LabelALLInfo[index].Text = allInfo;

            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            
            int ret = LC.GetLockPropertyALL(lockFile, LabelList[index].Text, LabelALLInfo[index].Text,comboBox6.Text);
            if (ret == 0)
            {
                TextBoxList_L[index].BackColor = Color.Gray;
                TextBoxList_L[index].Text = "0";
            }
            else if (ret == 1)
            {
                TextBoxList_L[index].BackColor = Color.Green;
                TextBoxList_L[index].Text = "1";
            }
            else
            {
                TextBoxList_L[index].BackColor = Color.Red;
                TextBoxList_L[index].Text = "2";
            }
          

        }

        private void deleteSTAFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (shareArea.DeleteSTA_t == null || shareArea.DeleteSTA_t.IsDisposed)
            {

                shareArea.DeleteSTA_t = new DeleteSTA();
                shareArea.DeleteSTA_t.Show();
            }
            else
            {
                shareArea.DeleteSTA_t.Close();
                shareArea.DeleteSTA_t = new DeleteSTA();
                shareArea.DeleteSTA_t.Show();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            //autoSaveLog();
            //disconnect all DUT
            API API = new API();
            API.DisConnectDUT();
        }

        public void autoSaveLog()
        {
            DateTime myDate = DateTime.Now;
            string myDateString = myDate.ToString("yyyyMMddHHmmss");
            string Date = myDate.ToString("yyyy-MM-dd");
            string FileName = shareArea.projectName + "_LOG_" + myDateString + ".log";
            string SavePath = @"D:\AutoRF\log\" + Date;

            if (!Directory.Exists(SavePath))
            {
                Directory.CreateDirectory(SavePath);
            }

            SavePath = SavePath + @"\" + FileName;

            richTextBox1.SaveFile(SavePath, RichTextBoxStreamType.RichNoOleObjs);
            AppendMsg("Log File " + SavePath + " is save.");
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            about about = new about();
            about.Show();
        }

        private void comboBox21_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            if ((string.Compare(comboBox2.Text, "LTE") != 0) && (comboBox21.SelectedIndex < 1) && !comboBox4.Text.Contains("LTE"))
            {
                comboBox21.SelectedIndex = 2;
               
                //MessageBox.Show("Qualcomm command does not support " + comboBox2.Text);
            }
            if (comboBox21.SelectedIndex < 2)
            {
                API rAPI = new API();
                toolStripStatusLabel6.Text = "Wait...";

                //Disconnect all DUT
                rAPI.DisConnectDUT();
                stopDUT = false;
                MS MS = new MS();
                MS.OpenQPST();
                dut.RunWorkerAsync(); ;
            }
            else
            {
                stopDUT = true;
               
            }
            MS.script = comboBox21.SelectedIndex;

        }

        
        public void DUTon(object sender, DoWorkEventArgs e)
        {


            bool find = false;
            Console.WriteLine("Waiting for port start");

            //Log.ConsoleOutput(DUT_port + "?");
            while (!find )
            {

                if (stopDUT) return;
                Console.WriteLine("=========Detect COM Port...===================");
                API API = new API();
                string COMport = API.findComPort();
                if (COMport != "")
                {
                    find = true;
                    this.BeginInvoke(new MethodInvoker(delegate { toolStripStatusLabel6.Text = COMport; }));
                    
                }
            }
            Console.WriteLine("=========COM Port OK===================");

            return ;
        }
        public void setEvent(string log)
        {
            Id rId = new Id(log);
            rId.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
           
            NewProjectForm ControlForm = new NewProjectForm();
            ControlForm.Show();
            comboBox1.Text = null;
            comboBox2.Text = null;
            comboBox3.Text = null;
            comboBox4.Text = null;
            comboBox21.Text = null;
        }

        private void sOPToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Help Help = new Help();
            Help.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            //if (shareArea.DeleteSTA_t == null || shareArea.DeleteSTA_t.IsDisposed)

            {
                if (this.pictureBox1.Image != null)
                {
                    MeasureView MeasureView = new MeasureView();
                    MeasureView.Show();
                }
            }
            //else
            {
                //shareArea.DeleteSTA_t.Close();
                //shareArea.DeleteSTA_t = new DeleteSTA();
                //shareArea.DeleteSTA_t.Show();
            }
        }

        private void debugToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Debug Debug = new Debug();
            Debug.Show();
        }

        private void queryModifyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (shareArea.QRCTConfigModify_t == null || shareArea.QRCTConfigModify_t.IsDisposed)
            {
                shareArea.QRCTConfigModify_t = new QRCTConfigModify();
                shareArea.QRCTConfigModify_t.Show();
            }
            else
            {
                shareArea.QRCTConfigModify_t.Close();
                shareArea.QRCTConfigModify_t = new QRCTConfigModify();
                shareArea.QRCTConfigModify_t.Show();
            }
        }

        private void reportDataSelectedStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ReportData ReportData = new ReportData();
            ReportData.Show();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {

            string filePath = shareArea.Location_2_project + shareArea.projectName;
            string targetPath = shareArea.Location_2_project + @"Target";
            string selectPath = "";
            List<string> dirP;
            if (shareArea.projectName == "")
            {
                System.Windows.Forms.MessageBox.Show("Please select project!");
                AppendMsg("Project is not selected.");
                return;
            }

            if (!Directory.Exists(filePath))
            {
                AppendMsg(filePath + " is not found.");
                return;
            }

            selectPath = ShowSaveFileDialog_zip();
            AppendMsg(selectPath);
            if (File.Exists(selectPath))
            {
                if (System.Windows.Forms.MessageBox.Show("檔案已存在, 是否取代檔案?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                {
                    File.Delete(selectPath);
                }
                else
                {
                    return;
                }
            }
            if (Directory.Exists(targetPath))
            {
                Directory.Delete(targetPath, true);
                //Thread.Sleep(3000);
            }

            Directory.CreateDirectory(targetPath);
            Directory.CreateDirectory(targetPath + @"\blockdiagram");
            Directory.CreateDirectory(targetPath + @"\loadpull");
            Directory.CreateDirectory(targetPath + @"\s2p");
            Directory.CreateDirectory(targetPath + @"\csv");
            Directory.CreateDirectory(targetPath + @"\s2p\1");
            copyFolder(shareArea.Location_3_cfg + "circuit", targetPath + @"\circuit");
            copyFolder(shareArea.Location_3_cfg + "FreqTable", targetPath + @"\FreqTable");
                
            var reader = new StreamReader(File.OpenRead(shareArea.Location_3_cfg + "PathFile.txt"));
            var line = reader.ReadLine();
            copyFolder(@"D:\AutoRF\ServerFile\Simulation\" + line + @"\s2p", targetPath + @"\s2p\0");

            dirP = new List<string>(
                 Directory.GetFiles(filePath, "*.s2p", SearchOption.TopDirectoryOnly));
            foreach (var item in dirP)
            {
                Log.ConsoleOutput(item);
                File.Copy(item, targetPath + @"\s2p\1\" + Path.GetFileName(item));
            }
            dirP = null;
            dirP = new List<string>(
                 Directory.GetFiles(filePath, "*.csv", SearchOption.TopDirectoryOnly));
            foreach (var item in dirP)
            {
                Log.ConsoleOutput(item);
                File.Copy(item, targetPath + @"\csv\" + Path.GetFileName(item));
            }

            
            using (ZipFile zip = new ZipFile())
            {

                zip.AddDirectory(targetPath, "Target");

                //zip.Comment = "This is test zip";
                if (selectPath == "") return;
                zip.Save(selectPath);

            }  
        }


        public void copyFolder(string orgFolder, string newFolder)
        {
            Process cmd = new Process();
            cmd.StartInfo.FileName = "cmd.exe";
            cmd.StartInfo.UseShellExecute = false;
            cmd.StartInfo.RedirectStandardOutput = true;
            cmd.StartInfo.RedirectStandardInput = true;
            //是否顯示視窗
            cmd.StartInfo.CreateNoWindow = true;
            cmd.Start();

            string send = "";


            send = @"xcopy " + orgFolder + " " + newFolder + " /e /i /h";
            cmd.StandardInput.WriteLine(send);

            cmd.WaitForExit(1000);
            cmd.Close();
        }

        private string ShowSaveFileDialog_zip()
        {
            string localFilePath = "";
            //string localFilePath, fileNameExt, newFileName, FilePath; 
            SaveFileDialog sfd = new SaveFileDialog();
            //設定檔案型別 
            sfd.Filter = "壓縮（*.zip）|*.zip";

            //設定預設檔案型別顯示順序 
            sfd.FilterIndex = 1;

            //儲存對話方塊是否記憶上次開啟的目錄 
            sfd.RestoreDirectory = true;

            //點了儲存按鈕進入 
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                localFilePath = sfd.FileName.ToString(); //獲得檔案路徑 
                string fileNameExt = localFilePath.Substring(localFilePath.LastIndexOf("\\") + 1); //獲取檔名，不帶路徑

                //獲取檔案路徑，不帶檔名 
                //FilePath = localFilePath.Substring(0, localFilePath.LastIndexOf("\\")); 

                //給檔名前加上時間 
                //newFileName = DateTime.Now.ToString("yyyyMMdd") + fileNameExt; 

                //在檔名里加字元 
                //saveFileDialog1.FileName.Insert(1,"dameng"); 

                //System.IO.FileStream fs = (System.IO.FileStream)sfd.OpenFile();//輸出檔案 

                ////fs輸出帶文字或圖片的檔案，就看需求了 
            }

            return localFilePath;
        }

        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            QLib QLib = new QLib();
            if (QLib.LTE_FTM_RF_Tx() == true)
            {
                AppendMsg("OK");
            }
            else
            {
                AppendMsg("Fail");
            }
        }
       
        private void toolStripButton5_Click_1(object sender, EventArgs e)
        {
           
            RS_ZNB8 NA = new RS_ZNB8();
            NA.reset();
            NA.setDisplay();
        }

        private void toolStripButton7_Click(object sender, EventArgs e)
        {


            ReportData ReportData = new ReportData();
            ReportData.Show();

            //GetReport GetReport = new GetReport();
            //GetReport.Show();
        }

        private void toolStripButton6_Click(object sender, EventArgs e)
        {
            
            addNote addNote = new addNote();
            addNote.Show();
        }

        private void memoryDetectToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (memoryDetectToolStripMenuItem.CheckState == CheckState.Checked)
            {
                
                panel4.Visible = true;
            }
            else
            {
                
                panel4.Visible = false;
            }
        }

        private void ecalAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Pre_cali Pre_cali = new Pre_cali();
            Pre_cali.Show();
        }

        private void toolStripButton11_Click(object sender, EventArgs e)
        {
            DataList DataList = new DataList();
            DataList.Show();
        }



        private void Form1_CausesValidationChanged(object sender, EventArgs e)
        {
            showMeasurement();
            showUnitModify();
        }

        private void saveSettingStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            shareArea.SS_projectName = comboBox1.Text;
            shareArea.SS_wirelessName = comboBox2.Text;
            shareArea.SS_bandName = comboBox3.Text;
            shareArea.SS_pathName = comboBox4.Text;
            shareArea.SS_stepName = comboBox21.Text;
            SaveStatus SaveStatus_t = new SaveStatus();
            SaveStatus_t.Show();
        }

        private void settingStatusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            List<ToolStripMenuItem> ToolStripMenuItem = new List<ToolStripMenuItem> { status10ToolStripMenuItem, status1ToolStripMenuItem, status2ToolStripMenuItem, status3ToolStripMenuItem, status4ToolStripMenuItem, status5ToolStripMenuItem, status6ToolStripMenuItem, status7ToolStripMenuItem, status8ToolStripMenuItem, status9ToolStripMenuItem };
            string[] regNum = { "Status_0", "Status_1", "Status_2", "Status_3", "Status_4", "Status_5", "Status_6", "Status_7", "Status_8", "Status_9" };
            List<string> dirP;
            
           
            string statusFolder = shareArea.Location_1 + comboBox1.Text + @"\cfg\RegisterSettingStatus\";
            if (Directory.Exists(statusFolder))
            {
                dirP = new List<string>(
                    Directory.EnumerateFiles(statusFolder, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    for (var i = 0; i < regNum.Length; i++)
                    {
                        if (item.Contains(regNum[i]))
                        {
                            ToolStripMenuItem[i].Text = Path.GetFileNameWithoutExtension(item);
                        }
                        
                    }
                }
            }
        }

        private void statusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem b1 = (ToolStripMenuItem)sender;//將觸發此事件的對象轉換為該Button對象
            string statusFolder = shareArea.Location_1 + comboBox1.Text + @"\cfg\RegisterSettingStatus\";
            string statusFile = statusFolder + b1.Text + ".txt";
            string defaultPath = @"D:\AutoRF\Project\cfg\RegisterSettingStatus\Status_0.txt";
            AppendMsg("" + b1.Text);
            if (!File.Exists(statusFile))
            {
                File.Copy(defaultPath, statusFile, true);
            }
            var reader = new StreamReader(File.OpenRead(statusFile));

            var line = reader.ReadLine();
            var values = line.Split(':');
            if (string.Compare(line, "FEDs") != 0)
            {
                System.Windows.Forms.MessageBox.Show("File Format Error!");
                return;
            }
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                values = line.Split(':');


                if (string.Compare(values[0], "Project") == 0)
                {
                    comboBox1.Text = values[1];
                }
                else if (string.Compare(values[0], "Wireless") == 0)
                {
                    comboBox2.Text = values[1];
                }
                else if (string.Compare(values[0], "Band") == 0)
                {
                    comboBox3.Text = values[1];
                }
                else if (string.Compare(values[0], "Path") == 0)
                {
                    comboBox4.Text = values[1];
                }
                else if (string.Compare(values[0], "Step") == 0)
                {
                    comboBox21.Text = values[1];
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            string deleteFile = shareArea.Location_3_cfg + "deleteMeas.csv";
            string deleteItem = comboBox4.Text + "," + shareArea.dataSelectIndex;
            bool exist = false;
            List<string> Data = new List<string>();

            if (File.Exists(deleteFile))
            {

                var reader = new StreamReader(File.Open(deleteFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));


                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    if (string.Compare(deleteItem, line) == 0)
                    {
                        exist = true;
                    }
                    else
                    {
                        Data.Add(line);
                    }

                }
                if (exist == true)
                {
                    File.WriteAllLines(deleteFile, Data);
                }
                else
                {
                    string[] tmp = { deleteItem };
                    File.AppendAllLines(deleteFile, tmp);
                }
            }
            else
            {
                string[] tmp = { deleteItem };
                File.AppendAllLines(deleteFile, tmp);
            }
            showMeasurement();
        }


        private void issueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(@"https://forms.gle/icuUNkQ5w4qmpRqc9");
        }

        private List<string> getPathItem()
        {
            List<string> PathList = new List<string> { };
            string freqF = shareArea.Location_2_project + @"cfg\FreqTable\Customization_Freq.csv";

            var reader = new StreamReader(File.OpenRead(freqF));
            var line = reader.ReadLine();

            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                var freq = line.Split(',');
                PathList.Add(freq[0]);
            }
            return PathList;
        }


        private void toolStripButton11_Click_1(object sender, EventArgs e)
        {
            string selectPath = "";
            if (comboBox1.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Please select project.");
                return;
            }
            selectPath = ShowSaveFileDialog_csv();
            if (selectPath == "") return;

            string num = "";
            List<string> PathList = new List<string> { };
            List<string> writeline = new List<string> { };
            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();
            string csvFilePath = "";

            PathList = getPathItem();
            foreach (string Path in PathList)
            {
                string pIndex = Path.Split('.')[0];
                num = LC.GetLockPropertyPathIndexValue(lockFile, pIndex, comboBox6.Text);
                if (num == "")
                {
                    num = "X";
                }

                writeline.Add(Path + ",Selected:" + num);
                csvFilePath = shareArea.Location_4_InBand + Path + @"\" + Path + @".csv";
                var reader = new StreamReader(File.Open(csvFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                while (!reader.EndOfStream)
                {
                    writeline.Add(reader.ReadLine());
                }
                writeline.Add("");
            }
            File.WriteAllLines(selectPath, writeline);
            if (File.Exists(selectPath))
            {
                System.Windows.Forms.MessageBox.Show(selectPath + " is generated!");
            }
            // genOrgCsv();
        }

        private void genOrgCsv()
        {
            string selectPath = "";
            List<string> dirP;
            List<string> writeline = new List<string> { };
            string str = "";
            string csvFilePath = "";
            if (comboBox1.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Please select project.");
                return;
            }
            selectPath = ShowSaveFileDialog_csv();
            if (selectPath == "") return;
            if (Directory.Exists(shareArea.Location_4_InBand))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_4_InBand, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_4_InBand.Length);
                    if (string.Compare(str, "TX") != 0)
                    {
                        writeline.Add(str + ",Selected:" + findSelectedIndex(str));
                        csvFilePath = shareArea.Location_4_InBand + str + @"\" + str + @".csv";
                        var reader = new StreamReader(File.Open(csvFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                        while (!reader.EndOfStream)
                        {
                            writeline.Add(reader.ReadLine());
                        }
                        writeline.Add("");
                    }
                }
                File.WriteAllLines(selectPath, writeline);
                if (File.Exists(selectPath))
                {
                    System.Windows.Forms.MessageBox.Show(selectPath + " is generated!");
                }
            }
        }

        private string findSelectedIndex(string pathName)
        {
            string uploadPath = shareArea.Location_2_project + shareArea.projectName;
            //AppendMsg("Upload path " + uploadPath);
            List<string> dirP;
            string str;
            string num = "";

            if (Directory.Exists(uploadPath))
            {
                dirP = new List<string>(
                    Directory.EnumerateFiles(uploadPath, "**", SearchOption.TopDirectoryOnly));

                foreach (var item in dirP)
                {

                    if (string.Compare(Path.GetExtension(item), ".s2p") == 0)
                    {
                        string tmp = pathName + "_";
                        str = Path.GetFileNameWithoutExtension(item);
                        if (item.Contains(tmp))
                        {
                            var numall = str.Split('_');
                            num = numall[numall.Length - 1];
                            return num;
                        }
                    }
                }
                return "X";
            }
            else
            {
                AppendMsg(uploadPath + " Folder is not found!");
                return "X";
            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            CircuitImage CircuitImage = new CircuitImage();
            CircuitImage.Show();
        }

        private void reuseCalibrationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Reuse_K Reuse_K = new Reuse_K();
            Reuse_K.Show();
        }



        private void toolStripButton12_Click(object sender, EventArgs e)
        {
            DateTime myDate = DateTime.Now;
            string Time = myDate.ToString("HHmmss");
            string Date = myDate.ToString("yyyy-MM-dd");
            string selectPath = "";
            string detailPath = "";
            
            List<string> dirP;
            List<string> writeline = new List<string> { };
            List<string> Type = new List<string> { "WWANCommon", "WWAN", "LTE", "GSM", "GPS", "UWB", "WIFI", "BT"};
            List<string> writeSelect = new List<string> { };
            List<string> writeDetail = new List<string> { };
            string str = "";
            string csvFilePath = "";
            string GenerateFolder = @"D:\" + comboBox1.Text + "_" + Date + @"\";
            string summaryPath = GenerateFolder + comboBox1.Text + "Matching Summary.csv";
            string lastNum = "";
            int writeSelCount = 0;
            int summaryIndex = 1;
            if (comboBox1.Text == "")
            {
                System.Windows.Forms.MessageBox.Show("Please select project.");
                return;
            }
            if (!Directory.Exists(GenerateFolder))
            {
                Directory.CreateDirectory(GenerateFolder);
            }
            writeline.Add("");
            writeline.Add(@",No,Wireless Type,Path Name,# of Part Change");
            if (Directory.Exists(shareArea.Location_4_InBand))
            {
                foreach (var t in Type)
                {
                    dirP = new List<string>(
                        Directory.EnumerateDirectories(shareArea.Location_4_InBand, "**", SearchOption.TopDirectoryOnly));
                    foreach (var item in dirP)
                    {
                        writeSelCount = 0;
                        str = item.Substring(shareArea.Location_4_InBand.Length);
                        if (string.Compare(str, "TX") == 0) continue;
                        if (str.Contains(t))
                        {
                            string selectIndex = findSelectedIndex(str);
                            writeDetail.Add(str + ",Selected:" + selectIndex);
                            writeSelect.Add(str + ",Selected:" + selectIndex);
                            csvFilePath = shareArea.Location_4_InBand + str + @"\" + str + @".csv";
                            var reader = new StreamReader(File.Open(csvFilePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));
                            while (!reader.EndOfStream)
                            {
                                var line = reader.ReadLine();
                                writeDetail.Add(line);
                                if (line !="")
                                    lastNum = line.Split(',')[0];
                                if (writeSelCount < 3)
                                {
                                    writeSelect.Add(line);
                                }
                                else if (string.Compare(selectIndex, "X") == 0)
                                {
                                    break;
                                }
                                else if (writeSelCount == Int32.Parse(selectIndex) + 1)
                                {
                                    writeSelect.Add(line);
                                }
                                writeSelCount++;
                            }
                            writeDetail.Add("");
                            writeSelect.Add("");
                            if (string.Compare(lastNum, "Simulation") == 0)
                                lastNum = "0";
                            writeline.Add("," + summaryIndex.ToString() + "," + t + "," + str + "," + lastNum);
                            summaryIndex++;
                        }
                    }
                    selectPath = GenerateFolder + t + ".csv";
                    detailPath = GenerateFolder + t + "(Detail).csv";

                    File.WriteAllLines(selectPath, writeSelect);
                    File.WriteAllLines(detailPath, writeDetail);
                    writeSelect.Clear();
                    writeDetail.Clear();
                }
               
            }
            File.WriteAllLines(summaryPath, writeline);
           
        }

        

        private void getKeyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GetKey GetKey = new GetKey();
            GetKey.Show();
        }

        private void licenseToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            License License = new License();
            License.getLiecense();
        }



        private void dataGridView1_MouseClick(object sender, MouseEventArgs e)
        {
            MouseEventArgs Mouse_e = (MouseEventArgs)e;
            if (Mouse_e.Button == MouseButtons.Right)
            {
                try
                {
                    string value = dataGridView2.Rows[dataGridView1.CurrentCell.RowIndex].Cells[dataGridView1.CurrentCell.ColumnIndex].Value.ToString();
                    var values = value.Split('_');
                    System.Windows.Forms.MessageBox.Show("Value : " + values[0] + "\n" + "Vendor : " + values[1] + "\n" + "MPN : " + values[2] + "\n" + "Size : " + values[3] + "\n" + "USI PN : " + values[4], "Detail");
                   
                }
                catch(Exception ex) 
                {
                    System.Windows.Forms.MessageBox.Show("NO Detail Information");
                }

            }
          
        }

        private void toolStripButton13_Click(object sender, EventArgs e)
        {
            Plot Plot = new Plot();
            Plot.Show();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            showMeasurement();
            runTimeSettingSave();
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CreateVersion.newVersion != "")
            {
                loadVersionItem();
                return;
            }
            if (comboBox6.Text == "New")
            {
                CreateVersion rCreateVersion = new CreateVersion();
                rCreateVersion.Show();
                return;
            }
            runTimeSettingSave();
            showMeasurement();
        }

        private void captureWithMarkersToolStripMenuItem_CheckStateChanged(object sender, EventArgs e)
        {
            checkPlot();
        }

       
        private void checkPlot()
        {
            if (captureWithMarkersToolStripMenuItem.Checked)
            {
                captureWithoutMarkersToolStripMenuItem.Checked = false;
                plotToolStripMenuItem.Checked = false;
            }
            else if (captureWithoutMarkersToolStripMenuItem.Checked)
            {
                captureWithMarkersToolStripMenuItem.Checked = false;
                plotToolStripMenuItem.Checked = false;
            }
            else if (plotToolStripMenuItem.Checked)
            {
                captureWithoutMarkersToolStripMenuItem.Checked = false;
                captureWithoutMarkersToolStripMenuItem.Checked = false;
            }
            runTimeSettingSave();
        }

        private void selectClassToolStripMenuItem_Click(object sender, EventArgs e)
        {

            MPNClass MPNClass = new MPNClass();
            MPNClass.Show();
        }

        private void toolStripButton14_Click(object sender, EventArgs e)
        {
            LTE_RF_Debug LTE_RF_Debug = new LTE_RF_Debug();
            LTE_RF_Debug.Show();
        }

        private void toolStripButton15_Click(object sender, EventArgs e)
        {
            checkInstrument();
        }

        private void lTERFDebugHIToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LTE_RF_Debug LTE_RF_Debug = new LTE_RF_Debug();
            LTE_RF_Debug.Show();

        }

        private void logToolStripMenuItem_Click(object sender, EventArgs e)
        {
            logStatus();
        }
        private void logStatus()
        {
            if (logToolStripMenuItem.Checked == true)
            {
                tableLayoutPanel10.RowStyles[1].Height = 50;
                tableLayoutPanel10.RowStyles[3].Height = 50;
            }
            else
            {
                tableLayoutPanel10.RowStyles[1].Height = 99;
                tableLayoutPanel10.RowStyles[3].Height = 1;
            }
        }
        bool move = false;
        int nowX = 0;
        int nowY = 0;
        private void tableLayoutPanel5_MouseDown(object sender, MouseEventArgs e)
        {
            //Log.ConsoleOutput(String.Format("X：{0}, Y：{1}", e.X, e.Y));
            nowX = e.X;
            move = true;
        }

        private void tableLayoutPanel5_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                //Log.ConsoleOutput(String.Format("X：{0}, Y：{1}", e.X, e.Y));
                if (nowX - e.X > 0)
                {
                    if (tableLayoutPanel5.ColumnStyles[0].Width <= 5 || tableLayoutPanel5.ColumnStyles[1].Width >= 95) return;
                    tableLayoutPanel5.ColumnStyles[0].Width -= 5;
                    tableLayoutPanel5.ColumnStyles[1].Width += 5;
                }
                else
                {
                    if (tableLayoutPanel5.ColumnStyles[0].Width >= 95 || tableLayoutPanel5.ColumnStyles[1].Width <= 5 ) return;
                    tableLayoutPanel5.ColumnStyles[0].Width += 5;
                    tableLayoutPanel5.ColumnStyles[1].Width -= 5;
                }
                saveNowLayout("p5_x0", tableLayoutPanel5.ColumnStyles[0].Width, "p5_x1", tableLayoutPanel5.ColumnStyles[1].Width);
                move = false;
            }
        }

        private void tableLayoutPanel8_MouseDown(object sender, MouseEventArgs e)
        {
            nowY = e.Y;
            move = true;
        }

        private void tableLayoutPanel8_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                //Log.ConsoleOutput(String.Format("X：{0}, Y：{1}", e.X, e.Y));
                if (nowY - e.Y > 0)
                {
                    if (tableLayoutPanel8.RowStyles[0].Height <= 5 || tableLayoutPanel8.RowStyles[1].Height >= 95) return;
                    tableLayoutPanel8.RowStyles[0].Height -= 5;
                    tableLayoutPanel8.RowStyles[1].Height += 5;
                }
                else
                {
                    if (tableLayoutPanel8.RowStyles[0].Height >= 95 || tableLayoutPanel8.RowStyles[1].Height <= 5) return;
                    tableLayoutPanel8.RowStyles[0].Height += 5;
                    tableLayoutPanel8.RowStyles[1].Height -= 5;
                }
                saveNowLayout("p8_y0", tableLayoutPanel8.RowStyles[0].Height, "p8_y1", tableLayoutPanel8.RowStyles[1].Height);
                move = false;
            }
        }

        private void tableLayoutPanel13_MouseDown(object sender, MouseEventArgs e)
        {
            nowX = e.X;
            move = true;
        }

        private void tableLayoutPanel13_MouseMove(object sender, MouseEventArgs e)
        {
            if (move)
            {
                //Log.ConsoleOutput(String.Format("X：{0}, Y：{1}", e.X, e.Y));
                if (nowX - e.X > 0)
                {
                    if (tableLayoutPanel13.ColumnStyles[0].Width <= 5 || tableLayoutPanel13.ColumnStyles[1].Width >= 95) return;
                    tableLayoutPanel13.ColumnStyles[0].Width -= 5;
                    tableLayoutPanel13.ColumnStyles[1].Width += 5;
                }
                else
                {
                    if (tableLayoutPanel13.ColumnStyles[0].Width >= 95 || tableLayoutPanel13.ColumnStyles[1].Width <= 5) return;
                    tableLayoutPanel13.ColumnStyles[0].Width += 5;
                    tableLayoutPanel13.ColumnStyles[1].Width -= 5;
                }
                saveNowLayout("p13_x0", tableLayoutPanel13.ColumnStyles[0].Width, "p13_x1", tableLayoutPanel13.ColumnStyles[1].Width);
                move = false;
            }
        }

        private void saveNowLayout(string par1, float val1, string par2, float val2)
        {
            _iniManager.WriteIniFile("Now", par1, val1);
            _iniManager.WriteIniFile("Now", par2, val2);
        }

        private void SaveConfig(string Section)
        {
            List<string> pannelT = new List<string> { "p5_x0", "p5_x1", "p8_y0", "p8_y1", "p13_x0", "p13_x1" };
            List<float> value = new List<float> { tableLayoutPanel5.ColumnStyles[0].Width, tableLayoutPanel5.ColumnStyles[1].Width, tableLayoutPanel8.RowStyles[0].Height, tableLayoutPanel8.RowStyles[1].Height, tableLayoutPanel13.ColumnStyles[0].Width, tableLayoutPanel13.ColumnStyles[1].Width };


            for (int j = 0; j < pannelT.Count; j++)
            {
                _iniManager.WriteIniFile(Section, pannelT[j], value[j]);
            }


        }

        private void readConfig(string Section)
        {
            List<string> pannelT = new List<string> { "p5_x0", "p5_x1", "p8_y0", "p8_y1", "p13_x0", "p13_x1" };
            List<float> value = new List<float> { tableLayoutPanel5.ColumnStyles[0].Width, tableLayoutPanel5.ColumnStyles[1].Width, tableLayoutPanel8.RowStyles[0].Height, tableLayoutPanel8.RowStyles[1].Height, tableLayoutPanel13.ColumnStyles[0].Width, tableLayoutPanel13.ColumnStyles[1].Width };


            tableLayoutPanel5.ColumnStyles[0].Width = float.Parse(_iniManager.ReadIniFile(Section, pannelT[0], "no-match-data"));
            tableLayoutPanel5.ColumnStyles[1].Width = float.Parse(_iniManager.ReadIniFile(Section, pannelT[1], "no-match-data"));
            tableLayoutPanel8.RowStyles[0].Height = float.Parse(_iniManager.ReadIniFile(Section, pannelT[2], "no-match-data"));
            tableLayoutPanel8.RowStyles[1].Height = float.Parse(_iniManager.ReadIniFile(Section, pannelT[3], "no-match-data"));
            tableLayoutPanel13.ColumnStyles[0].Width = float.Parse(_iniManager.ReadIniFile(Section, pannelT[4], "no-match-data"));
            tableLayoutPanel13.ColumnStyles[1].Width = float.Parse(_iniManager.ReadIniFile(Section, pannelT[5], "no-match-data"));


        }
        private void userSetting1ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            readConfig("User_1");
        }


        private void defaultSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            readConfig("Default");
        }

        private void saveConfigToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveConfig("User_1");
        }

        private void userSetting2ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            readConfig("User_2");
        }

        private void saveConfigToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            SaveConfig("User_2");
        }

        private void userSetting3ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            readConfig("User_3");
        }

        private void saveConfigToolStripMenuItem2_Click(object sender, EventArgs e)
        {
            SaveConfig("User_3");
        }

        private void zNBnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ZNBn_Setting ZNBn_Setting = new ZNBn_Setting();
            ZNBn_Setting.Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();
            List<string> refDes = new List<string> { };
            if (!LC.GetLockPropertyPathStatus(lockFile, comboBox4.Text.Split('.')[0], comboBox6.Text))
            {
                return;
            }

            LC.DeleteLockPathProperty(lockFile, comboBox4.Text.Split('.')[0], comboBox6.Text);
            refDes = LC.GetLockDeleteList(lockFile, comboBox4.Text.Split('.')[0], comboBox6.Text);
            foreach (var item in refDes)
            {
                LC.DeleteLockProperty(lockFile, item);
            }
            uploadFile(lockFile);
            showMeasurement();
        }

        private void toolStripButton16_Click(object sender, EventArgs e)
        {

            string lockFile = shareArea.Location_3_cfg + @"lock.xml";
            MPNClass LC = new MPNClass();
            List<string> Keys = new List<string> { };
            for (int i = 0; i < LabelList.Count; i++)
            {
                try
                {
                    if (!LabelList[i].Text.Contains("s1_") && !LabelList[i].Text.Contains("s2_") && !LabelList[i].Text.Contains("s_") && !LabelList[i].Text.Contains("t_"))
                        continue;

                    string sALL = LC.GetLockPropertyALLValue(lockFile, LabelList[i].Text, comboBox6.Text);
                    if (sALL == "") continue;

                    RecordUseCount(comboBox1.Text, "passLock");
                    string series = LC.GetPropertybyALL(LC_xml, sALL);
                    ComboBoxList[i].Text = series;
                    Keys = LC.GetPropertyValues(LC_xml, ComboBoxList[i].Text);
                    if (string.Compare(sALL, "DNI") != 0)
                    {
                        int index = Keys.IndexOf(sALL.Split('_')[0]);
                        ComboBoxListMPN[i].SelectedIndex = index;
                    }
                    else
                    {
                        ComboBoxListMPN[i].Text = "";
                    }
                    LabelALLInfo[i].Text = sALL;
                    int ret = LC.GetLockPropertyALL(lockFile, LabelList[i].Text, LabelALLInfo[i].Text, comboBox6.Text);
                    if (ret == 0)
                    {
                        TextBoxList_L[i].BackColor = Color.Gray;
                        TextBoxList_L[i].Text = "0";
                    }
                    else if (ret == 1)
                    {
                        TextBoxList_L[i].BackColor = Color.Green;
                        TextBoxList_L[i].Text = "1";
                    }
                    else
                    {
                        TextBoxList_L[i].BackColor = Color.Red;
                        TextBoxList_L[i].Text = "2";
                    }
                   
                }
                catch (Exception ex)
                {
                    AppendMsg(ex.ToString());
                }
            }

        }

        private void logToolStripMenuItem_CheckStateChanged(object sender, EventArgs e)
        {
            logStatus();
        }
    }


    /// <summary>
    /// 列舉訊息類型
    /// </summary>
    public enum MsgTypes : uint
    {
        /// <summary>
        /// 測試數據
        /// </summary>
        RESULT = 0x1,
        /// <summary>
        /// 錯誤訊息
        /// </summary>
        ERRORS = 0x2,
        /// <summary>
        /// 除錯訊息
        /// </summary>
        TRACES = 0x4,
        /// <summary>
        /// 例外訊息
        /// </summary>
        EXCEPTIONS = 0x8,
        /// <summary>
        /// 測試時間的訊息
        /// </summary>
        TIME = 0x10,
        /// <summary>
        /// 一般訊息
        /// </summary>
        INFO = 0x20,
        /// <summary>
        /// 警告訊息
        /// </summary>
        WARNNING = 0x40
    }

    public class shareArea
    {
        //--------------------------------------------
        // 以下之shareData宣告為靜態變數，隸屬類別層級，
        // 調用時可直接透過[類別.變數名稱]即可
        //--------------------------------------------
        public static string simulationConfigFile = "";
        public static string projectName = "";
        public static int ProjectSelectIndex = 0;
        public static string pathName = "";
        public static int PathSelectIndex = 0;
        public static string wirelessName = "";
        public static int WirelessSelectIndex = 0;
        public static string bandName = "";
        public static int BandSelectIndex = 0;
        
        public static int dataSelectIndex = 0;
        //D:\
        public static string Location_0 = @"C:\AutoRF\";
        //D:\Project\
        public static string Location_1 = Location_0 + @"Project\";
        //D:\Project\cfg\
        public static string Location_2_cfg = Location_1 + @"cfg\";
        //D:\Project\cfg\QRCT\
        public static string Location_3_QRCT = Location_2_cfg + @"QRCT\";
        //D:\Project\Merlot\
        public static string Location_2_project = "";
        //D:\Project\Merlot\cfg\
        public static string Location_3_cfg = "";
        //D:\Project\Merlot\InBand\LTE_B12_TX_U1900_U2202\LTE_B12_TX_U1900_U2202.csv
        //D:\Project\Merlot\InBand\LTE_B12_TX_U1900_U2202\
        public static string Location_4_InBand = "";
        public static string Location_4_OutOfBand = "";
        public static string Location_4_measure= "";
        public static string Location_4_measurefile = "";
        public static bool licenseEnable = true;

#if commonFreq //append common path 
        public static string commonfreqFile = @"D:\Project\cfg\Common_Freq.csv";
#endif
        public static string newProject = "";
        public static string modify = "";
        public static FreqTable FreqTable_t = null;
        public static InstrumentSetting InstrumentTable_t = null;
        public static DeleteSTA DeleteSTA_t = null;
        public static QRCTConfigModify QRCTConfigModify_t = null;
        public static string systemFolder = @"C:\AutoRF\";
        public static string queryGenerateFile = @"C:\Qualcomm\QDART\QRCT\AT_GetPathInfo.xml";
        public static bool PowerSupplyCheck = true;
        public static string addNotes = "";
        public static string logFile = "";
        public static string eventFile = "";
        public static int NA_instrument = 1;//0:E5071C, 1:R&S

        public static string SS_projectName = "";
        public static string SS_wirelessName = "";
        public static string SS_bandName = "";
        public static string SS_trxName = "";
        public static string SS_pathName = "";
        public static string SS_stepName = "";

        //FrequencyTableRead
        public static string InbandStartFreq = "";
        public static string InbandEndFreq = "";
        public static string OutbandStartFreq = "";
        public static string OutbandEndFreq = "";
        public static List<string> InbandMarker = new List<string> { };
        public static List<string> OutbandMarker = new List<string> { };
        public static List<string> LTE_Band = new List<string> { };
        public static List<string> GSM_Band = new List<string> { };
        public static string pIndex = "";
        public static string NA_Power = "";

        public static string nowPathSelectNum = "";
        public static int secChain = 0;
    }
    public class DoubleBufferedTableLayoutPanel : TableLayoutPanel
    {
        public DoubleBufferedTableLayoutPanel()
        {
            DoubleBuffered = true;
        }
    }
}
