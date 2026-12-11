using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Collections;
using System.Web;
using System.Net;
using System.Threading;
using OfficeOpenXml;
using OfficeOpenXml.Style;

namespace Auto_RF
{
    public partial class NewProjectForm : Form
    {
        public static string L2Folder_name = "";
        public static bool sim = false;
        public static List<string> SupportProject = new List<string> { };
        
        public NewProjectForm()
        {
            InitializeComponent();
            getSupportProjectList();
            loadCsvPath();
            TextboxlistInput();
            loadDefaultBomItem();


        }

        private void getSupportProjectList()
        {
            //NewProjectForm.SupportProject.Clear();
            string rev = "";
            SocketClient.sendMsg = $"G,";
            SocketClient rSocketClient = new SocketClient();

            rSocketClient.connect_server("10.3.0.80", 3008);
            rev = rSocketClient.sendSocketMsg();
            Console.WriteLine("rev:" + rev);
            SupportProject.Clear();
            if (string.Compare(rev, "Empty") != 0)
            {
                var items = rev.Split(',');
                foreach (var it in items)
                {
                    if (string.Compare(it, "OK") != 0)
                    {
                        SupportProject.Add(it);
                        Log.ConsoleOutput("Support Project:" +it);
                    }
                }
            }
            

        }

        

        public void loadCsvPath()
        { 
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            foreach (var item in SupportProject)
            {
                this.comboBox1.Items.Add(item);
            }
            
        }
        private bool checkCol()
        {
            List<string> titledefine = new List<string> { "", textBox1.Text, textBox6.Text, textBox8.Text, "", textBox10.Text, textBox5.Text, "", "", textBox7.Text, textBox9.Text, textBox11.Text };
            List<int> index = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            List<bool> find = new List<bool> { true, false, false, false, true, false, false, true, true, false, false, false };
            try
            {
                using (FileStream fs = new FileStream(textBox4.Text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    string sheetName = comboBox2.Text;
                    //載入Excel檔案
                    using (ExcelPackage ep = new ExcelPackage(fs))
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sheetName];//取得Sheet0
                        int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起
                        Log.ConsoleOutput("startRowNumber" + startRowNumber);
                        Log.ConsoleOutput("endRowNumber" + endRowNumber);
                        Log.ConsoleOutput("startColumn" + startColumn);
                        Log.ConsoleOutput("endColumn" + endColumn);

                        bool isHeader = true;
                        if (isHeader)//有包含標題
                        {
                            startRowNumber += 1;
                        }

                        string readCell = "";
                        //找標題 index
                        for (int index_t = 1; index_t < endColumn + 1; index_t++)
                        {
                            readCell = sheet.Cells[1, index_t].Text;
                            //Log.ConsoleOutput("找 " + readCell);
                            for (int r = 1; r < titledefine.Count; r++)
                            {

                                if (string.Compare(readCell.ToLower(), titledefine[r].ToLower()) == 0)
                                {
                                    index[r] = index_t;
                                    find[r] = true;

                                    //Log.ConsoleOutput("找到 " + titledefine[r] + " 在第 " + index_t.ToString() + " 行");
                                }
                            }
                        }
                        for (int j = 0; j < find.Count; j++)
                        {
                            if (find[j] == false)
                            {
                                MessageBox.Show("\"" + titledefine[j] + "\"" + " can't be found!\nPlease Check file.");
                                return false;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return false;
            }
            return true;
        }

        private bool importXls()
        {
            string temp = shareArea.Location_1 + @"cfg\EC_test\ec_template_clear.xlsx";
            string gen = shareArea.Location_1 + @"cfg\CompChange\" + textBox3.Text + @"_Init.xlsx";
            //string genCSV = shareArea.Location_1 + @"cfg\CompChange\Default.csv";
            List<string> dirC;
            dirC = new List<string>(
                     Directory.GetFiles(shareArea.Location_1 + @"cfg\CompChange\", "*.*", SearchOption.TopDirectoryOnly));
            // 取得資料夾內所有檔案
            foreach (var item in dirC)
            {
                File.Delete(item);
            }
           
            //if (File.Exists(genCSV))
            //{
               // File.Delete(genCSV);
            //}

            List<string> titledefine = new List<string> { "", textBox1.Text, textBox6.Text, textBox8.Text, "", textBox10.Text, textBox5.Text,"","", textBox7.Text, textBox9.Text, textBox11.Text };
            List<int> index = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 ,0,0};
            List<bool> find = new List<bool> { true, false, false, false, true, false, false, true, true, false, false, false };

            List<string> CsvLine = new List<string> { };

            File.Copy(temp, gen, true);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // 關閉新許可模式通知
                                                                        // 沒設置的話會跳出 Please set the excelpackage.licensecontext
                                                                        // property
            try
            {
                using (FileStream fs = new FileStream(textBox4.Text, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                {
                    string sheetName = comboBox2.Text;
                    //載入Excel檔案
                    using (ExcelPackage ep = new ExcelPackage(fs))
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sheetName];//取得Sheet0
                        int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起
                        Log.ConsoleOutput("startRowNumber" + startRowNumber);
                        Log.ConsoleOutput("endRowNumber" + endRowNumber);
                        Log.ConsoleOutput("startColumn" + startColumn);
                        Log.ConsoleOutput("endColumn" + endColumn);

                        bool isHeader = true;
                        if (isHeader)//有包含標題
                        {
                            startRowNumber += 1;
                        }

                        string readCell = "";
                        //找標題 index
                        for (int index_t = 1; index_t < endColumn + 1; index_t++)
                        {
                            readCell = sheet.Cells[1, index_t].Text;
                            //Log.ConsoleOutput("找 " + readCell);
                            for (int r = 1; r < titledefine.Count; r++)
                            {
                              
                                if (string.Compare(readCell.ToLower(), titledefine[r].ToLower()) == 0)
                                {
                                    index[r] = index_t;
                                    find[r] = true;

                                    //Log.ConsoleOutput("找到 " + titledefine[r] + " 在第 " + index_t.ToString() + " 行");
                                }
                            }
                        }
                        for (int j = 0; j < find.Count; j++)
                        {
                            if (find[j] == false)
                            {
                                MessageBox.Show("\"" + titledefine[j] + "\"" + " can't be found!\nPlease Check file.");
                                return false;
                            }
                        }

                        ////寫入標題文字
                        //sheet.Cells[1, 1].Value = "第1欄";
                        //sheet.Cells[1, 2].Value = "第2欄";
                        string RefDes = "";
                        int newFileRowindex = 2;//row start
                        var excelFile = new FileInfo(gen);
                        using (var ep_new = new ExcelPackage(excelFile))
                        {

                            string sheetName_new = "工作表1";
                            //載入Excel檔案


                            ExcelWorksheet sheet_new = ep_new.Workbook.Worksheets[sheetName_new];//取得工作表1
                            for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                            {
                                
                                //讀值
                                RefDes = sheet.Cells[currentRow, index[9]].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                                //Log.ConsoleOutput("RefDes=" + RefDes);
                                if (RefDes != "")
                                {
                                    //將Ref and MPN 存入CSV
                                    // CsvLine.Add(sheet.Cells[currentRow, index[9]].Text + "_" + sheet.Cells[currentRow, index[7]].Text);
                                    try
                                    {
                                        //var sheetIem = sheet.Cells[currentRow, index[7]].Text.Split(',');
                                        var sheetIem = RefDes.Split(',');
                                        for (int k = 0; k < sheetIem.Length; k++)
                                        {
                                            file_ht.Add(sheetIem[k], sheet.Cells[currentRow, index[11]].Text);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        MessageBox.Show(ex.ToString());

                                    }
                                    //Log.ConsoleOutput("RefDes=" + RefDes);
                                    for (int k = 1; k < index.Count; k++)
                                    {
                                        if (k == 4 || k == 7 || k == 8) continue;
                                        //Log.ConsoleOutput(sheet.Cells[currentRow, index[k]].Text);
                                        //Log.ConsoleOutput("[" + newFileRowindex.ToString() + "," + k.ToString() + "] = " + sheet.Cells[currentRow, index[k]].Text);
                                        sheet_new.Cells[newFileRowindex, k].Value = sheet.Cells[currentRow, index[k]].Text;

                                    }
                                    newFileRowindex++;
                                }
                                //寫值
                                //sheet.Cells[currentRow, 1].Value = cellValue + "test";

                            }
                            ep_new.Save();//存檔
                            //File.WriteAllLines(genCSV, CsvLine);
                           

                        }

                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return false;
            }
        }

      

        private bool createInitEC(string bomFile)
        {
            List<int> index = new List<int> { 0, 0, 0, 0, 0, 0, 0, 0 };
            List<bool> find = new List<bool> { false, false, false, false, false, false, false, false };
            List<TextBox> title = new List<TextBox> { textBox1, textBox6, textBox8, textBox10, textBox5, textBox7, textBox9, textBox11 };
            var reader = new StreamReader(File.Open(bomFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

            var line = reader.ReadLine();
            Log.ConsoleOutput(line);
            var values = line.Split(',');
            Log.ConsoleOutput(line);
            try
            {
                for (int i = 0; i < values.Length; i++)
                {
                    for (int j = 0; j < title.Count; j++)
                    {
                        if (string.Compare(values[i], title[j].Text) == 0)
                        {
                            Log.ConsoleOutput(title[j].Text + " index = " + i.ToString());
                            index[j] = i;
                            find[j] = true;
                            continue;
                        }
                    }

                }
                for (int j = 0; j < find.Count; j++)
                {
                    if (find[j] == false)
                    {
                        MessageBox.Show("\"" + title + "\"" + " can't be found!\nPlease Check file.");
                        return false;
                    }
                }
            }
            catch(Exception ex)
            {
                Log.ConsoleOutput(ex.Message);
            }
            string EC_csv = @"D:\ec.csv";
            List<string> aline = new List<string> { };
            List<string> citem = new List<string> { };
            string str = "";
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                values = line.Split(',');
                if (values[index[5]] != "")
                {
                    //Log.ConsoleOutput(line);
                    Log.ConsoleOutput(values[index[5]]);
                    citem.Add(values[index[0]]);
                    citem.Add(values[index[1]]);
                    citem.Add(values[index[2]]);
                    citem.Add("");
                    citem.Add(values[index[3]]);
                    citem.Add(values[index[4]]);
                    citem.Add(values[index[5]]);
                    citem.Add(values[index[6]]);
                    citem.Add(values[index[7]]);
                    str = String.Join(",", citem);
                    citem.Clear();
                    aline.Add(str);
                }
            }
            File.WriteAllLines(EC_csv, aline);
            return true;
        }
        private bool createAllPNtable()
        {
            //string gen = "";
            string unit = "";
            string tmp = "";

            List<string> Line = new List<string> { };
            int[] index = new int[5] { 0, 0, 0, 0, 0 };
            tmp = @"Value,Vendor,MPN,Size,USI PN";
            //string folderName = shareArea.Location_0 + @"ServerFile\LC\";
            string folderName = @"D:\AutoRF\pathcfg\RLC.xlsx";
            //Console.WriteLine(folderName);

            //MessageBox.Show(gen);
            var excelFile = new FileInfo(folderName);
            using (ExcelPackage ep = new ExcelPackage(excelFile))
            {
                ExcelWorkbook excelWorkbook = ep.Workbook;

                foreach (var sel in excelWorkbook.Worksheets)
                {
                    try
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sel.Name];//取得Sheet0
                        int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起
                        string[] values = new string[5];

                        //Log.ConsoleOutput("endColumn="+ endColumn);
                        for (int i = 1; i < endColumn + 1; i++)
                        {

                            if (sheet.Cells[1, i].Text.ToLower().Contains("value("))
                            {
                                index[0] = i;
                            }
                            if (string.Compare(sheet.Cells[1, i].Text.ToLower(), "vendor") == 0)
                            {
                                index[1] = i;
                            }
                            if (string.Compare(sheet.Cells[1, i].Text.ToLower(), "manufactures part number") == 0)
                            {
                                index[2] = i;
                            }
                            if (string.Compare(sheet.Cells[1, i].Text.ToLower(), "size") == 0)
                            {
                                index[3] = i;
                            }
                            if (string.Compare(sheet.Cells[1, i].Text.ToUpper(), "USI P/N ") == 0)
                            {
                                index[4] = i;
                            }
                        }
                        for (int j = 0; j < 5; j++)
                        {
                            if (j == 1) continue;
                            if (index[j] == 0)
                            {
                                string vTmp = tmp.Split(',')[j];
                                MessageBox.Show("Column " + vTmp + " is not be found!", "FAIL");
                                return false;
                            }
                        }
                        string valueCol = sheet.Cells[1, index[0]].Text;
                        var u = valueCol.Substring(valueCol.IndexOf("(") + 1);
                        unit = u.Substring(0, u.IndexOf(")"));

                        for (int currentRow = startRowNumber + 1; currentRow <= endRowNumber; currentRow++)
                        {
                            if (sheet.Cells[currentRow, 1].Text != "" && sheet.Cells[currentRow, index[4]].Text != "")
                            {
                                values[0] = sheet.Cells[currentRow, index[0]].Text + unit;
                                values[1] = "Murata";
                                values[2] = sheet.Cells[currentRow, index[2]].Text;
                                values[3] = sheet.Cells[currentRow, index[3]].Text;
                                if (sheet.Cells[currentRow, index[4]].Text.Contains(" ") == true)
                                {
                                    values[4] = sheet.Cells[currentRow, index[4]].Text.Replace(" ", "").Substring(0, 12);
                                }
                                else
                                {
                                    values[4] = sheet.Cells[currentRow, index[4]].Text;
                                }
                                tmp = String.Join(",", values);
                                Line.Add(tmp);
                            }
                        }


                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                        return false;
                    }
                }

            }


            string PN_File = shareArea.Location_2_cfg + @"PN_all.csv";
            File.WriteAllLines(PN_File, Line);
            //MessageBox.Show("MPN table is created.\n" + PN_File, "DONE");
            return true;
        }
        //OK
        private void button1_Click(object sender, EventArgs e)
        {
           
            
            if (textBox2.Text.Contains(' ') || textBox2.Text.Contains('.'))
            {
                MessageBox.Show("Project Name does not include blank and dot");
                return;
            }

            if (textBox4.Text == "")
            {
                if (MessageBox.Show("我忘了, 按 Cancel 不繼續 \n 我就是沒有檔案, 按 OK 繼續產生 Project ", "沒有 Component 檔案", MessageBoxButtons.OKCancel) == DialogResult.Cancel)
                {
                    return;
                }
            }
            else
            {
                if (textBox3.Text == "")
                {
                    MessageBox.Show("Please input version Name.");
                    return;
                }
                if (comboBox2.Text == "")
                {
                    MessageBox.Show("Please select sheet.");
                    return;
                }

            }
            createAllPNtable();

            Log.ConsoleOutput("Start to generate project \"" + label19.Text + textBox2.Text + " \"");
            Log.ConsoleOutput("Project config select : \"" + comboBox1.Text + " \"");
            shareArea.simulationConfigFile = @"D:\AutoRF\pathcfg\Paths.csv"; 
            
            addPNtable();
            if (textBox4.Text != "")
            {
                if (!importXls()) return ;
            }
            else
            {
                textBox3.Text = "Default Value";
            }

            genrateFileSystem();

            //genDatabase();
           


            ht.Clear();
            file_ht.Clear();
            this.Close();
            this.Dispose();
            MessageBox.Show("Complete!");
        }
        


        public void getDatabase(string pn, string fileName)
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

            //Console.WriteLine(responseStr);//印出回傳字串
            File.AppendAllLines(@"D:\AutoRF\ServerFile\dataJson\" + fileName + @".json", text);
          
        }

        public void simDetect(string[] a)
        {
            //string str = comboBox1.Text.Substring(0, comboBox1.Text.IndexOf("."));
            //string str = "CT30_WWAN";
            //string simDataFolder = shareArea.Location_0 + @"ServerFile\Simulation\" + str + @"\";

            //Log.ConsoleOutput("Simulation floder:" + simDataFolder);
            string[] pathName = { a[0], a[1], a[a.Length - 1] };
            string FileName = string.Join("__", pathName);

            
            string newProjectPath_in = shareArea.Location_1 + shareArea.newProject + @"\InBand\" + FileName + @"\";
            string newProjectPath_out = shareArea.Location_1 + shareArea.newProject + @"\OutOfBand\" + FileName + @"\";
            string newProjectPath_tx = shareArea.Location_1 + shareArea.newProject + @"\InBand\TX\" + FileName + @"\";

            string EmptyPng = @"D:\AutoRF\ServerFile\0.png";
            string Emptys2p = @"D:\AutoRF\ServerFile\0.s2p";
            //string EmptyTime = @"D:\AutoRF\ServerFile\time.csv";
            /*
            string findCFg = "*.s2p";
            if (!Directory.Exists(simDataFolder))
            {
                Directory.CreateDirectory(simDataFolder);
            }
            List<string> dir;
            dir = new List<string>(
                     Directory.GetFiles(simDataFolder, findCFg, SearchOption.TopDirectoryOnly));
           */
            //if (dir.Count == 0)
            {
                File.Copy(EmptyPng, newProjectPath_in + "0.png", true);
                File.Copy(EmptyPng, newProjectPath_out + "0.png", true);
                File.Copy(EmptyPng, newProjectPath_tx + "0.png", true);
                File.Copy(Emptys2p, newProjectPath_in + "0.s2p", true);
                File.Copy(Emptys2p, newProjectPath_out + "0.s2p", true);
                File.Copy(Emptys2p, newProjectPath_tx + "0.s2p", true);
               // File.Copy(EmptyTime, newProjectPath_in + "time.csv", true);
               
            }

            File.Copy(EmptyPng, newProjectPath_in + "1.png", true);
            File.Copy(EmptyPng, newProjectPath_out + "1.png", true);
            File.Copy(EmptyPng, newProjectPath_tx + "1.png", true);
            File.Copy(Emptys2p, newProjectPath_in + "1.s2p", true);
            File.Copy(Emptys2p, newProjectPath_out + "1.s2p", true);
            File.Copy(Emptys2p, newProjectPath_tx + "1.s2p", true);
            return;
            #region gen plot

            #endregion gen plot
        }
        public void genrateFileSystem()
        {
            
            //取得檔名當作project name
           // L2Folder_name = Path.GetFileNameWithoutExtension(shareArea.simulationConfigFile);
            L2Folder_name = label19.Text + textBox2.Text;
            shareArea.newProject = L2Folder_name;
            if (!File.Exists(shareArea.simulationConfigFile))
            {
                Console.WriteLine(shareArea.simulationConfigFile + " not found!");
                return;
            }
            //Read Mark's File
            var reader = new StreamReader(File.OpenRead(shareArea.simulationConfigFile));
            var line1 = reader.ReadLine();
            var values1 = line1.Split(',');
            //檢查檔案是否正確
            if (string.Compare(values1[0], "FEDs") != 0)
            {
                shareArea.newProject = "";
                shareArea.simulationConfigFile = "";
                MessageBox.Show("File format Error!");
                return;
            }
            //Check project folder exist
            if (Directory.Exists(shareArea.Location_1 + L2Folder_name))
            {
                shareArea.newProject = "";
                shareArea.simulationConfigFile = "";
                MessageBox.Show("Project Name is existed!");
                return;
            }
            //Create project folder
            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name);
            Console.WriteLine(shareArea.Location_1 + L2Folder_name);
            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name + @"\InBand");
            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name + @"\InBand\TX");
            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name + @"\OutOfBand");
            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name + @"\" + textBox3.Text);
            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name + @"\Simulation" );
            //Generate path folder and matching file
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');               
                createMeasurementFolder(values);
                createMeasurementFile(values);
                addDefaultValueline(values);
                simDetect(values);
            }
            string uploadFolder = shareArea.Location_1 + shareArea.newProject + @"\" + shareArea.newProject;
            Directory.CreateDirectory(uploadFolder);
           
            File.Copy(@"D:\AutoRF\pathcfg\Customization_Freq.csv", shareArea.Location_1 + @"cfg\FreqTable\Customization_Freq.csv", true);
           
            File.Delete(shareArea.Location_1 + @"cfg\level.csv");
            File.Copy(@"D:\AutoRF\pathcfg\level.csv", shareArea.Location_1 + @"cfg\level.csv", true);


            Directory.CreateDirectory(shareArea.Location_1 + L2Folder_name + @"\cfg");
            File.Copy(shareArea.Location_1 + @"cfg\level.csv", shareArea.Location_1 + L2Folder_name + @"\cfg\level.csv", true);
            createCfgFolder();
            
        }

        public void createMeasurementFolder(string[] a)
        {
            string[] pathName = { a[0], a[1], a[a.Length - 1] };
            //Log.ConsoleOutput("a[0]:" + a[0]);
            //Log.ConsoleOutput("a[1]:" + a[1]);
            //Log.ConsoleOutput("a[a.Length - 1]:" + a[a.Length - 1]);
            if (a[a.Length - 1] == "")
            {
                Log.ConsoleOutput("Notice:Project config need be check.");
            }
            string FolderName = string.Join("__", pathName);
            //Console.WriteLine(FolderName);

            string newProjectPath = shareArea.Location_1 + shareArea.newProject + @"\InBand\";
            Directory.CreateDirectory(newProjectPath + FolderName);
            newProjectPath = shareArea.Location_1 + shareArea.newProject + @"\OutOfBand\";
            Directory.CreateDirectory(newProjectPath + FolderName);
            newProjectPath = shareArea.Location_1 + shareArea.newProject + @"\InBand\TX\";
            Directory.CreateDirectory(newProjectPath + FolderName);
            GC.Collect();
        }
        Hashtable ht = new Hashtable();
        Hashtable file_ht = new Hashtable();
        public void addPNtable()
        {
            var reader = new StreamReader(File.OpenRead(shareArea.Location_2_cfg + @"PN_all.csv"));
           

            while (!reader.EndOfStream)
            {
                var line0 = reader.ReadLine();
                var values0 = line0.Split(',');
                if (ht[values0[2]] == null)
                    ht.Add(values0[2], values0[0] + "," + values0[1] + "," + values0[2] + "," + values0[3]+ "," + values0[4]);
            }
            GC.Collect();
           //Console.WriteLine("Test" + ht["GJM0225C1ER90WB01D"]);
        }

        private string findPNTable(string BomMpn)
        {
            var reader = new StreamReader(File.OpenRead(shareArea.Location_2_cfg + @"PN_all.csv"));
            

            while (!reader.EndOfStream)
            {
                var line0 = reader.ReadLine();
                var values0 = line0.Split(',');
                if (BomMpn.Contains(values0[2]))
                    return values0[0] + "," + values0[1] + "," + values0[2] + "," + values0[3] + "," + values0[4];
            }
            
            GC.Collect();
            return "";
            //Console.WriteLine("Test" + ht["GJM0225C1ER90WB01D"]);
        }

        public void addDefaultValueline(string[] a)
        {
            string[] pathName = { a[0], a[1], a[a.Length - 1] };
            string FileName = string.Join("__", pathName);

            string defaultValue = textBox3.Text;
            string defaultValue_MPN = textBox3.Text;

            string newProjectCfgPath = shareArea.Location_1 + shareArea.newProject + @"\InBand\" + FileName + @"\";
            string FilePath = newProjectCfgPath + FileName + ".csv";
            
            for (var i = 1; i < a.Length - 1; i++)
            {
                var items = a[i];
                if (items.Contains("s1_") || items.Contains("s2_") || items.Contains("s_") || items.Contains("t_"))
                {
                    try
                    {
                        //Console.WriteLine(items);
                        var item = items.Substring(0, items.IndexOf("["));

                        Console.WriteLine("item=" + item);
                        var gMPN = file_ht[item.Split('_')[1]];
                        if (gMPN != null)
                        {
                            Console.WriteLine("gMPN=" + gMPN);
                            // Console.WriteLine("4" + items.Split('_')[1]);
                            // Console.WriteLine(ht[items.Split('_')[3]]);
                            string readHash = "";
                            string readSize = "";
                            string readVendor = "";
                            string readvalue = "";
                            //var readht = ht[gMPN];
                            string readht = findPNTable(gMPN.ToString());
                            if (readht != "")
                            {
                                Console.WriteLine("readht=" + readht);
                                readHash = readht.Split(',')[4];
                                readSize = readht.Split(',')[3];
                                readVendor = readht.Split(',')[1];
                                readvalue = readht.Split(',')[0];
                                defaultValue_MPN = defaultValue_MPN + "," + readvalue + "_" + readVendor + "_" + gMPN + "_" + readSize + "_" + readHash;
                                defaultValue = defaultValue + "," + readvalue;
                                Console.WriteLine("defaultValue_MPN =  " + defaultValue_MPN);
                            }
                            else
                            {
                                defaultValue_MPN = defaultValue_MPN + ",DNI";
                                defaultValue = defaultValue + ",DNI";
                            }
                        }
                        else
                        {
                            defaultValue_MPN = defaultValue_MPN + ",DNI";
                            defaultValue = defaultValue + ",DNI";
                        }

                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                        return;
                    }
                    
                   
                    /*
                    if (!All_Nodes.Contains(item.Split('_')[1]))
                    {
                        All_Nodes.Add(item.Split('_')[1]);
                        if (items.Split('_').Length == 4)
                            All_MPN.Add(items.Split('_')[3]);
                        else
                            All_MPN.Add("");
                        All_Values.Add(value);
                    }*/

                }
                else
                {
                    //Console.WriteLine("Else" + items);
                    defaultValue = defaultValue + ",";
                    defaultValue_MPN = defaultValue_MPN + ",";
                }

            }


            defaultValue = defaultValue + ",,,";
            defaultValue_MPN = defaultValue_MPN + ",,,";
            string[] text = { defaultValue };
            File.AppendAllLines(FilePath, text);
            //File.AppendAllLines(FilePath_o, text);

            FilePath = newProjectCfgPath + FileName + "_MPN.csv";
            string[] text_MPN = { defaultValue_MPN };
            File.AppendAllLines(FilePath, text_MPN);
            //FilePath = newProjectCfgPath + "smt.csv";
            //string[] text_SMT = { SMT_default };
            //File.AppendAllLines(FilePath, text_SMT);
            GC.Collect();
        }

        List<string> All_Nodes = new List<string> { };
        List<string> All_MPN = new List<string> { };
        List<string> All_Values = new List<string> { };
        public void createMeasurementFile(string[] a)
        {
            string[] pathName = { a[0], a[1], a[a.Length - 1] };
            string FileName = string.Join("__", pathName);
            string unitItem = "Fine Tuning No.";
            string defaultValue = "Simulation";
            string defaultValue_MPN = "Simulation";
            
            string newProjectCfgPath = shareArea.Location_1 + shareArea.newProject + @"\InBand\" + FileName + @"\"; 
            string FilePath = newProjectCfgPath + FileName + ".csv";
           
            //string newProjectCfgPath_o = shareArea.Location_1 + shareArea.newProject + @"\OutOfBand\" + FileName + @"\"; ;
            //string FilePath_o = newProjectCfgPath_o + FileName + ".csv";
            
            //File.Create(FilePath);
            //Console.WriteLine(FilePath);
            //foreach (var items in a)

            for (var i = 1; i < a.Length-1; i++)
            {
                var items = a[i];
                if (items.Contains("s1_") || items.Contains("s2_") || items.Contains("s_") || items.Contains("t_"))
                {

                    //Console.WriteLine(items);
                    var item = items.Substring(0, items.IndexOf("["));

                    unitItem = unitItem + "," + item;



                    var value = items.Substring(items.IndexOf("[") + 1);
                    value = value.Substring(0, value.IndexOf("]"));
                    if (string.Compare(value, "NA") == 0)
                        defaultValue = defaultValue + ",DNI";
                    else
                        defaultValue = defaultValue + "," + value;
                    if (string.Compare(value, "DNI") == 0 || string.Compare(value, "NA") == 0)
                    {
                        // Console.WriteLine(items.Split('_')[1] + ":" + value);
                        defaultValue_MPN = defaultValue_MPN + ",DNI";
                    }
                    else if (items.Split('_').Length == 4)
                    {
                        // Console.WriteLine("4" + items.Split('_')[1]);
                        // Console.WriteLine(ht[items.Split('_')[3]]);
                        string readHash = "";
                        string readSize = "";
                        string readVendor = "";
                        string readht= findPNTable(items.Split('_')[3]);
                        if (readht != "")
                        {
                            readHash = readht.Split(',')[4];
                            readSize = readht.Split(',')[3];
                            readVendor = readht.Split(',')[1];
                        }

                        defaultValue_MPN = defaultValue_MPN + "," + value + "_" + readVendor + "_" + items.Split('_')[3] + "_" + readSize + "_" + readHash;
                        Console.WriteLine("defaultValue_MPN =  " + defaultValue_MPN);

                    }
                    else//no MPN
                    {
                        // Console.WriteLine("no" + items.Split('_')[1]);
                        defaultValue_MPN = defaultValue_MPN + ",";
                    }

                    if (!All_Nodes.Contains(item.Split('_')[1]))
                    {
                        All_Nodes.Add(item.Split('_')[1]);
                        if (items.Split('_').Length == 4)
                            All_MPN.Add(items.Split('_')[3]);
                        else
                            All_MPN.Add("");
                        All_Values.Add(value);
                    }

                }
                else
                {
                    //Console.WriteLine("Else" + items);
                    unitItem = unitItem + "," + items;
                    defaultValue = defaultValue + ",";
                    defaultValue_MPN = defaultValue_MPN + ",";
                }
                
            }

            unitItem = unitItem + ",Time,Notes,Band";
            defaultValue = defaultValue + ",,,";
            defaultValue_MPN = defaultValue_MPN + ",,,";
            string[] text = { unitItem, defaultValue };
            File.AppendAllLines(FilePath, text);
            //File.AppendAllLines(FilePath_o, text);
            FilePath = newProjectCfgPath + FileName + "_MPN.csv";
            string[] text_MPN = { unitItem, defaultValue_MPN };
            File.AppendAllLines(FilePath, text_MPN);
            //FilePath = newProjectCfgPath + "smt.csv";
            //string[] text_SMT = { SMT_default };
            //File.AppendAllLines(FilePath, text_SMT);
            GC.Collect();
        }

        public string readDatabase(string comName)
        {
            string bomFile = textBox4.Text;
            string pn = "";
            //int Name_index = 0;
            int PN_index = 0;

            var reader = new StreamReader(File.OpenRead(bomFile));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            for (var i = 0; i < values0.Length; i++)
            {
                if (string.Compare(values0[i], "Item Number") == 0)
                {
                    PN_index = i;
                }
            }
            Console.WriteLine("find " + comName);
            while (!reader.EndOfStream)
            {
                line0 = reader.ReadLine();
                //Console.WriteLine(line0);
                values0 = line0.Split(',');
                
                if (line0.Contains(comName))
                {
                    pn = values0[PN_index];
                    break;
                }
            }
            Console.WriteLine("find result " + pn);
            if (pn == "") return "";

            getDatabase(pn, comName);
            while (!File.Exists(@"D:\AutoRF\ServerFile\dataJson\" + comName + "json"))
            {
                Thread.Sleep(1000);
            }
            runEXE(@"D:\AutoRF\ServerFile\dataJson", "ReadDatabase.exe", comName + "json");
            string resultFile = @"D:\AutoRF\ServerFile\dataJson\" + comName + "csv";
            while (!File.Exists(resultFile))
            {
                Thread.Sleep(1000);
            }
            return readResultDB(resultFile);
        }

        public string readResultDB(string resultFile)
        {
            
            var reader_re = new StreamReader(File.OpenRead(resultFile));
            var line_re = reader_re.ReadLine();
            var values_re = line_re.Split(',');
            if (string.Compare(values_re[0], "OK") == 0)
            {
                return values_re[1];
            }
            else
            {
                return "";
            }
        }

        List<TextBox> BomItem = new List<TextBox> { };
        private void TextboxlistInput()
        {
            BomItem.Add(textBox1);
            BomItem.Add(textBox6);
            BomItem.Add(textBox8);
            BomItem.Add(textBox10);
            BomItem.Add(textBox5);
            BomItem.Add(textBox7);
            BomItem.Add(textBox9);
            BomItem.Add(textBox11);
        }
        private void loadDefaultBomItem()
        {
            string FileName = @"D:\AutoRF\Project\cfg\defaultbomItem.csv";
            var reader_re = new StreamReader(File.OpenRead(FileName));
            var line = reader_re.ReadLine();
            var values = line.Split(',');

            for (int i = 0; i < BomItem.Count; i++)
            {
                BomItem[i].Text = values[i];
            }

        }

        public void runEXE(string path, string filename, string tmp)
        {
            Process p = new Process();
            

            p.StartInfo.FileName = filename;

            p.StartInfo.Arguments = tmp;
            p.StartInfo.WorkingDirectory = path;
            
            p.Start();

            p.WaitForExit();
        }
        

        public void genDatabase()
        {
            string FilePath = shareArea.Location_1 + shareArea.newProject + @"\cfg\" + shareArea.newProject + @"_Database_MPN.csv";
            string line = "";
            List<string> All_Lines = new List<string> { };
            if (File.Exists(FilePath))
            {
                File.Delete(FilePath);
            }
            line = "Comp., SI-MPN, SI-USI PN, SI-Value, SI-Vendor, Meas.-MPN, Meas.-USI PN, Meas.-Value, Meas.-Vendor";

            All_Lines.Add(line);

            for (int j = 0; j < All_Nodes.Count; j++)
            {
                if (All_MPN[j] == "")
                {
                    line = All_Nodes[j] + ",,," + All_Values[j] + ",,,";
                }
                else if (ht[All_MPN[j]] != null)
                {
                    line = All_Nodes[j] + "," + All_MPN[j] + "," + ht[All_MPN[j]] + ",,,";
                }
                else
                {
                    line = All_Nodes[j] + ",,," + All_Values[j] + ",,,";
                }
                All_Lines.Add(line);
            }
            
            File.AppendAllLines(FilePath, All_Lines);
            All_Lines.Clear();
            All_Lines = null;
            GC.Collect();
        }
        public void createCfgFolder()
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

           

            //Component Change
            send = @"xcopy " + shareArea.Location_1 + @"cfg\CompChange " + shareArea.Location_1 + L2Folder_name + @"\cfg\CompChange /e /i /h";
            cmd.StandardInput.WriteLine(send);
            cmd.WaitForExit(100);

            //Freq. Table
            send = @"xcopy " + shareArea.Location_1 + @"cfg\FreqTable " + shareArea.Location_1 + L2Folder_name + @"\cfg\FreqTable /e /i /h";
            cmd.StandardInput.WriteLine(send);
            cmd.WaitForExit(100);

            //Instruments
            send = @"xcopy " + shareArea.Location_1 + @"cfg\Instruments " + shareArea.Location_1 + L2Folder_name + @"\cfg\Instruments /e /i /h";
            cmd.StandardInput.WriteLine(send);
            cmd.WaitForExit(100);

            //RegisterSettingStatus
            send = @"xcopy " + shareArea.Location_1 + @"cfg\RegisterSettingStatus " + shareArea.Location_1 + L2Folder_name + @"\cfg\RegisterSettingStatus /e /i /h";
            cmd.StandardInput.WriteLine(send);
            cmd.WaitForExit(1000);

            cmd.Close();
           

           
        }
        private void SendSelectedProject()
        {
            //NewProjectForm.SupportProject.Clear();
            string rev = "";
            SocketClient.sendMsg = $"S," + comboBox1.Text;
            SocketClient rSocketClient = new SocketClient();

            rSocketClient.connect_server("10.3.0.80", 3008);
            rev = rSocketClient.sendSocketMsg();
            //rev = rSocketClient.sendSocketMsg();
            Console.WriteLine("rev:" + rev);
            if (string.Compare(rev, "OK") == 0)
            {
                downloadCfg();
                toolStripButton1.Enabled = true;
            }
            else
            {
                MessageBox.Show("Config download fail, please check network connection.");
                toolStripButton1.Enabled = false;
            }

        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            label19.Text = comboBox1.Text.Split('.')[0] + "-";
            label19.Update();
            SendSelectedProject();
           
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            comboBox2.Items.Clear();
            FileInfo file = new FileInfo(textBox4.Text);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // 關閉新許可模式通知
                                                                        // 沒設置的話會跳出 Please set the excelpackage.licensecontext
                                                                        // property
                                                                        //存放所有sheet名的list
            try
            {
                using (ExcelPackage excelPackage = new ExcelPackage(file))
                {
                    //得到ExcelWorkbook,所有sheet就在這個裏面         
                    ExcelWorkbook excelWorkbook = excelPackage.Workbook;

                    foreach (var worksheet in excelWorkbook.Worksheets)
                    {
                        //將所有sheet名字添加進去
                        comboBox2.Items.Add(worksheet.Name);
                    }
                }
                textBox3.Enabled = true;
                comboBox2.Enabled = true;
            }
            catch(Exception ex)
            {

                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "Excel files (*.*)|*.xlsx";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                //MessageBox.Show(dialog.FileName);
                textBox4.Text = dialog.FileName;
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool ret = false;
            ret = checkCol();
            if (ret)
            {
                toolStripLabel1.Text = "BOM file is OK!";
                toolStripLabel1.ForeColor = System.Drawing.Color.Green;
            }
            else
            {
                toolStripLabel1.Text = "Format Error!";
                toolStripLabel1.ForeColor = System.Drawing.Color.Red;
            }
        }

        private void downloadCfg()
        {
            string configFolder = @"D:\AutoRF\pathcfg\";
            if (Directory.Exists(configFolder))
            {
                Directory.Delete(configFolder, true);
            }
            Directory.CreateDirectory(configFolder);

            SocketClient rSocketClient = new SocketClient();
            rSocketClient.connect_server("10.3.0.80", 3008);
            SocketClient.sendMsg = $"D," + comboBox1.Text + ",R";
            rSocketClient.getFile(configFolder + @"RLC.xlsx");
            rSocketClient.stop();

            rSocketClient.connect_server("10.3.0.80", 3008);
            SocketClient.sendMsg = $"D," + comboBox1.Text + ",P";
            rSocketClient.getFile(configFolder + @"Paths.csv");
            rSocketClient.stop();

            rSocketClient.connect_server("10.3.0.80", 3008);
            SocketClient.sendMsg = $"D," + comboBox1.Text + ",L";
            rSocketClient.getFile(configFolder + @"level.csv");
            rSocketClient.stop();

            rSocketClient.connect_server("10.3.0.80", 3008);
            SocketClient.sendMsg = $"D," + comboBox1.Text + ",F";
            rSocketClient.getFile(configFolder + @"Customization_Freq.csv");
            rSocketClient.stop();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            //Console.WriteLine(filename);
            SocketClient rSocketClient = new SocketClient();
            rSocketClient.connect_server("10.3.0.80", 3008);
            rSocketClient.sendSocketFile("LUCA__1_1_1_1-0816", "1", @"D:\AutoRF\Project\LUCA__1_1_1_1-0816\InBand\1.WWAN_LB_TRX_ANT0__WU4501__WJ4302\2.s2p");
        }
    }
    
}
