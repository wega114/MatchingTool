using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Collections;//hashtable
using System.Net;

namespace Auto_RF
{
    public partial class ReportData : Form
    {
        public ReportData()
        {
            InitializeComponent();
            loadProjectItem();

            ht.Clear();

        }
        private string getDetail(string pn)
        {
            try
            {
                string url = @"https://usi-si-server:3002/api/part/partdetails/" + pn;
                Log.ConsoleOutput(url);
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "Get";
                request.ContentType = "application/x-www-form-urlencoded";
                //API回傳的字串
                string responseStr = "";

                System.Net.ServicePointManager.ServerCertificateValidationCallback = delegate { return true; };
                System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Ssl3 | SecurityProtocolType.Tls;
                //發出Request
                using (WebResponse response = request.GetResponse())
                {
                    using (StreamReader sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8))
                    {
                        while (!sr.EndOfStream)
                        {
                            responseStr = sr.ReadLine();
                            Console.WriteLine(responseStr);
                            var values = responseStr.Split(':');
                            Console.WriteLine("values[0]=" + values[0]);
                            if (values[0].Contains("Description"))
                            {
                                Console.WriteLine("values[1]=" + values[1]);
                                string tmp = "";
                                tmp = values[1].Replace("\"", "").Replace(",", "");
                                Log.ConsoleOutput("Description:" + tmp);
                                return tmp;
                            }

                        }
                    }//end using  
                }
                return "";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please check internet.");
                return "";
            }
            //MessageBox.Show(responseStr);

        }
        private void GenerateEC()
        {
            string initFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_Init.xlsx";
            string genFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox4.Text + @".xlsx";
            string tmpFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox4.Text + @"_tmp.xlsx";
            string ecFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @".xlsx";
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            if (File.Exists(ecFile))
            {
                File.Delete(ecFile);
            }
            if (File.Exists(tmpFile))
            {
                File.Delete(tmpFile);
            }
            try
            {
                using (ExcelPackage package = new ExcelPackage(new FileInfo(tmpFile)))
                {
                    using (ExcelPackage sourcePackage = new ExcelPackage(new FileInfo(initFile)))
                    {
                        //new sheet form copy为复制到目标Execl的SheetName
                        package.Workbook.Worksheets.Add("Source", sourcePackage.Workbook.Worksheets[0]);
                    }
                    package.Save();
                }
                using (ExcelPackage packageD = new ExcelPackage(new FileInfo(tmpFile)))
                {
                    using (ExcelPackage sourcePackageD = new ExcelPackage(new FileInfo(genFile)))
                    {
                        //new sheet form copy为复制到目标Execl的SheetName
                        packageD.Workbook.Worksheets.Add("Change_List", sourcePackageD.Workbook.Worksheets[0]);
                    }
                    packageD.Save();
                }
                using (FileStream fs = new FileStream(tmpFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    using (ExcelPackage ep = new ExcelPackage(fs))
                    {
                        ExcelWorksheet source = ep.Workbook.Worksheets["Source"];
                        ExcelWorksheet des = ep.Workbook.Worksheets["Change_List"];
                        int startRowNumber = des.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = des.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = des.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = des.Dimension.End.Column;//結束欄編號，從1算起
                        bool isHeader = true;
                        if (isHeader)//有包含標題
                        {
                            startRowNumber += 1;
                        }
                        for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                        {
                            if (comboBox6.SelectedIndex == 0)
                            {
                                if (string.Compare(des.Cells[currentRow, 2].Text, "New") == 0)
                                {

                                    des.Cells[currentRow, 6].Value = @"0->" + des.Cells[currentRow, 6].Text;
                                }
                                else if (des.Cells[currentRow, 12].Text != "")
                                {
                                    if (string.Compare(source.Cells[currentRow, 6].Text, des.Cells[currentRow, 6].Text) != 0)
                                        des.Cells[currentRow, 6].Value = source.Cells[currentRow, 6].Text + @"->" + des.Cells[currentRow, 6].Text;
                                }
                            }
                            else if (comboBox6.SelectedIndex == 1)
                            {
                                des.Cells[currentRow, 6].Value =  des.Cells[currentRow, 6].Text;
                            }


                        }
                        ExcelWorksheet ws = ep.Workbook.Worksheets.Add("Diff_Table");
                        //Log.ConsoleOutput("dataGridView2.Rows.Count=" + dataGridView2.Rows.Count);
                        //Log.ConsoleOutput("dataGridView2.Columns.Count=" + dataGridView2.Columns.Count);
                        ws.Cells["A1"].Value = "Project:" + comboBox1.Text;
                        ws.Cells["A2"].Value = "Source Version:" + comboBox3.Text;
                        ws.Cells["A3"].Value = "Destination Version:" + comboBox4.Text;
                        for (int i = 0; i < dataGridView2.Rows.Count; i++)
                        {
                            for (int j = 0; j < dataGridView2.Columns.Count; j++)
                            {
                                try
                                {
                                    if (dataGridView2[j, i] == null) break;
                                    string value = dataGridView2.Rows[i].Cells[j].Value?.ToString() ?? ""; 
                                   
                                    //Log.ConsoleOutput("value=" + j.ToString() + "," + i.ToString() + "," + value);
                                    if (value != "")
                                    {
                                        ws.Cells[i + 4, j + 1].Value = value;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    // Log.ConsoleOutput(ex.ToString());
                                    break;
                                }
                            }
                        }
                        //ws.Cells["A1"].Value = "1";
                        //ws.Cells["A1"].LoadFromDataTable((System.Data.DataTable)dataGridView2.DataSource, true, OfficeOpenXml.Table.TableStyles.Light1);
                        using (FileStream createStream = new FileStream(ecFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                        {

                            ep.SaveAs(createStream);//存檔

                        }


                    }

                }
                File.Delete(tmpFile);

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
        }
        private void GenerateDesInit(string kRef)
        {
            //string initFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_Init.xlsx";
            string tmpF = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\Default_tmp.xlsx";
            string genFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox4.Text + @".xlsx";
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<string> RefItem = new List<string> { };
            string Level = "";
            string USIPN = "";
            bool done = false;
            string tmp = "";
            Form1 top = new Form1();
            
            //File.Copy(tmpF, genFile, true);
            try
            {
                using (FileStream fs = new FileStream(tmpF, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    string sheetName = "工作表1";
                    //載入Excel檔案
                    using (ExcelPackage ep = new ExcelPackage(fs))
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sheetName];//取得Sheet0
                        int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起
                        //Log.ConsoleOutput("startRowNumber" + startRowNumber);
                        //Log.ConsoleOutput("endRowNumber" + endRowNumber);
                        //Log.ConsoleOutput("startColumn" + startColumn);
                        //Log.ConsoleOutput("endColumn" + endColumn);

                        bool isHeader = true;
                        if (isHeader)//有包含標題
                        {
                            startRowNumber += 1;
                        }
                        //Delete Old
                        for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                        {
                            //由num.Key找Row
                            string RefDes = sheet.Cells[currentRow, 9].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                            RefItem.Clear();

                            if (RefDes != "")
                            {
                                RefItem = RefDes.Split(',').ToList();

                                //紀錄正反面

                                if (RefItem.Contains(kRef))
                                {
                                    //Log.ConsoleOutput("Delete " + kRef + " from " + sheet.Cells[currentRow, 1].Text + "," + sheet.Cells[currentRow, 2].Text + "," + sheet.Cells[currentRow, 3].Text);

                                    Level = sheet.Cells[currentRow, 1].Text;



                                    if (sheet.Cells[currentRow, 8].Text == "")
                                        tmp = sheet.Cells[currentRow, 8].Text + kRef;
                                    else
                                        tmp = sheet.Cells[currentRow, 8].Text + @"," + kRef;
                                    //Log.ConsoleOutput("msg : " + tmp);
                                    sheet.Cells[currentRow, 8].Value = tmp;
                                    //刪除Des


                                    RefItem.Remove(kRef);
                                    RefItem.RemoveAll(string.IsNullOrEmpty);
                                    tmp = String.Join(",", RefItem);
                                    //Log.ConsoleOutput("Delete " + kRef + " --> " + tmp);
                                    sheet.Cells[currentRow, 9].Value = tmp;


                                    //Log.ConsoleOutput("Original : " + sheet.Cells[currentRow, 6].Text);
                                    if (Int16.Parse(sheet.Cells[currentRow, 6].Text) > 0)
                                    {
                                        tmp = (Int16.Parse(sheet.Cells[currentRow, 6].Text) - 1).ToString();
                                        //Log.ConsoleOutput("delete count : " + tmp);
                                        sheet.Cells[currentRow, 6].Value = tmp;
                                    }
                                    /*
                                    tmp = sheet.Cells[currentRow, 12].Text + @" delete " + kRef;
                                    Log.ConsoleOutput("msg : " + tmp);
                                    sheet.Cells[currentRow, 12].Value = tmp;
                                    */

                                    //USIPN = ht[kRef].ToString().Split('_')[4];
                                    break;

                                }
                                else
                                {
                                    continue;
                                }
                            }

                        }
                        if (Level == "")//原DNI
                        {
                            Level = getLevel(kRef);

                            if (string.Compare(Level, "N") == 0)
                            {
                                if (MessageBox.Show(kRef + " Level Confirm:\nOK: Level = 2 " + "\nCancel: Level = 3 ", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                                {
                                    Level = "2";
                                }
                                else
                                {
                                    Level = "3";
                                }
                            }

                        }
                        string checkDNI = ht[kRef].ToString().Split(':')[1];
                        if (string.Compare(checkDNI, "DNI") == 0)
                        {
                            done = true;
                            //top.RecordUseCount(comboBox1.Text, "ECmodify");
                        }
                        else
                        {
                            USIPN = ht[kRef].ToString().Split(':')[1].Split('_')[4];
                            //add selected
                            for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                            {

                                //if (USIPN != "")
                                // MessageBox.Show("USIPN=" + USIPN+ ", kRef="+ kRef);
                                if (string.Compare(sheet.Cells[currentRow, 1].Text, Level) == 0 && string.Compare(sheet.Cells[currentRow, 3].Text, USIPN) == 0)
                                {
                                    //Log.ConsoleOutput("Add " + kRef + " from " + sheet.Cells[currentRow, 1].Text + "," + sheet.Cells[currentRow, 3].Text);
                                    if (sheet.Cells[currentRow, 7].Text == "")
                                        tmp = sheet.Cells[currentRow, 7].Text + kRef;
                                    else
                                        tmp = sheet.Cells[currentRow, 7].Text + @"," + kRef;
                                    //Log.ConsoleOutput("msg : " + tmp);
                                    sheet.Cells[currentRow, 7].Value = tmp;

                                    //Log.ConsoleOutput("Add " + kRef + " to " + sheet.Cells[currentRow, 1].Text + "," + sheet.Cells[currentRow, 2].Text + "," + sheet.Cells[currentRow, 3].Text);
                                    string RefDes = sheet.Cells[currentRow, 9].Text;
                                    RefItem = RefDes.Split(',').ToList();
                                    RefItem.Add(kRef);
                                    RefItem.RemoveAll(string.IsNullOrEmpty);
                                    tmp = String.Join(",", RefItem);
                                    // Log.ConsoleOutput("Add " + kRef + " --> " + tmp);
                                    sheet.Cells[currentRow, 9].Value = tmp;

                                    //Log.ConsoleOutput("Original : " + sheet.Cells[currentRow, 6].Text);
                                    tmp = (Int16.Parse(sheet.Cells[currentRow, 6].Text) + 1).ToString();
                                    // Log.ConsoleOutput("add count : " + tmp);
                                    sheet.Cells[currentRow, 6].Value = tmp;
                                    /*
                                    tmp = sheet.Cells[currentRow, 12].Text + @", add " + kRef;
                                    Log.ConsoleOutput("msg : " + tmp);
                                    sheet.Cells[currentRow, 12].Value = tmp;
                                    */
                                    done = true;
                                    //top.RecordUseCount(comboBox1.Text, "ECmodify");
                                }
                            }
                        }

                        //原本EC裡沒有Ref, 需知道level, information...
                        if (!done)
                        {
                            MPNClass LC = new MPNClass();
                            string file = shareArea.Location_1 + comboBox1.Text + @"\cfg\" + @"RLC.xml";
                            var readHT = ht[kRef].ToString().Split(':')[1].Split('_');
                            string MPN = readHT[1];
                            sheet.Cells[endRowNumber + 1, 1].Value = Level;
                            sheet.Cells[endRowNumber + 1, 2].Value = "new add";
                            sheet.Cells[endRowNumber + 1, 3].Value = readHT[4];
                            sheet.Cells[endRowNumber + 1, 4].Value = "";
                            sheet.Cells[endRowNumber + 1, 5].Value = LC.GetPropertyDescription(file, readHT[4]);//getDetail(readHT[4]);
                            sheet.Cells[endRowNumber + 1, 6].Value = "1";
                            sheet.Cells[endRowNumber + 1, 7].Value = kRef;
                            sheet.Cells[endRowNumber + 1, 9].Value = kRef;
                            sheet.Cells[endRowNumber + 1, 10].Value = readHT[1];
                            sheet.Cells[endRowNumber + 1, 11].Value = readHT[2];
                            //sheet.Cells[endRowNumber + 1, 12].Value = "add " + kRef;
                            //top.RecordUseCount(comboBox1.Text, "ECnewadd");


                        }
                        //新增的料原EC中沒有

                        using (FileStream createStream = new FileStream(genFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                        {

                            ep.SaveAs(createStream);//存檔

                        }
                    }
                }
                File.Copy(genFile, tmpF, true);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return;
            }
        }

        private void GenerateDetailColumn()
        {

            string tmpF = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\tmp.xlsx";
            string genFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox4.Text + @".xlsx";
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            string addString = "";
            string deleteString = "";

            File.Copy(genFile, tmpF, true);
            try
            {
                using (FileStream fs = new FileStream(tmpF, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    string sheetName = "工作表1";
                    //載入Excel檔案
                    using (ExcelPackage ep = new ExcelPackage(fs))
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sheetName];//取得Sheet0
                        int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起
                        //Log.ConsoleOutput("startRowNumber" + startRowNumber);
                        //Log.ConsoleOutput("endRowNumber" + endRowNumber);
                        //Log.ConsoleOutput("startColumn" + startColumn);
                        //Log.ConsoleOutput("endColumn" + endColumn);

                        bool isHeader = true;
                        if (isHeader)//有包含標題
                        {
                            startRowNumber += 1;
                        }
                        //Delete Old
                        for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                        {
                            //由num.Key找Row
                            //add Ref Des Column
                            string addRefDes = sheet.Cells[currentRow, 7].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                            string delRefDes = sheet.Cells[currentRow, 8].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                            addString = "";
                            deleteString = "";
                            if (addRefDes != "")
                            {
                                addString = "Add:" + addRefDes;
                            }
                            if (delRefDes != "")
                            {
                                deleteString = "Delete:" + delRefDes;
                            }
                            if (addString != "" || deleteString != "")
                            {
                                if (addString != "" && deleteString != "")
                                {
                                    sheet.Cells[currentRow, 12].Value = addString + ";\n" + deleteString;
                                }
                                else if (addString != "" && deleteString == "")
                                {
                                    sheet.Cells[currentRow, 12].Value = addString;
                                }
                                else
                                {
                                    sheet.Cells[currentRow, 12].Value = deleteString;
                                }
                            }

                        }


                        using (FileStream createStream = new FileStream(genFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                        {

                            ep.SaveAs(createStream);//存檔

                        }
                    }
                }
                File.Delete(tmpF);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return;
            }
        }

        private void DeleteNoModColumn()
        {

            string tmpF = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\tmp.xlsx";
            string ecFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @".xlsx";
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            List<int> Row = new List<int> { };

            File.Copy(ecFile, tmpF, true);
            try
            {
                using (FileStream fs = new FileStream(tmpF, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite))
                {
                    string sheetName = "Change_List";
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
                        //Delete Old
                        for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                        {
                            //由num.Key找Row
                            //add Ref Des Column
                            string ecText = sheet.Cells[currentRow, 12].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                            Log.ConsoleOutput("ecText=" + ecText);
                            if (ecText == "")
                            {
                                //sheet.DeleteRow(currentRow);
                                Row.Add(currentRow);
                            }


                        }
                        for (int i = Row.Count - 1; i == 0; i--)
                        {
                            sheet.DeleteRow(Row[i]);
                        }

                        using (FileStream createStream = new FileStream(ecFile, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
                        {

                            ep.SaveAs(createStream);//存檔

                        }
                    }
                }
                File.Delete(tmpF);
                return;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return;
            }
        }
        private string getLevel(string kRef)
        {
            string levelFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\level.csv";
            var reader = new StreamReader(File.Open(levelFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                if (string.Compare(values[0], kRef) == 0)
                {
                    return values[1];
                }
            }
            return "N";
        }
        private List<string> checkDoubleSettingRef(List<string> PathList)
        {

            
            //List<string> dirP;
            //dirP = new List<string>(
                   //Directory.EnumerateFiles(shareArea.Location_1 + comboBox1.Text + @"\" + comboBox4.Text, "*_MPN.csv", SearchOption.TopDirectoryOnly));
            List<string> Ref = new List<string> { };
            List<string> Default = new List<string> { };
            List<string> Selected = new List<string> { };
            List<int> Index = new List<int> { };
            List<string> TwoValue = new List<string> { };
            foreach (var str in PathList)
            {
                Console.WriteLine("str:" + str);
                string p = shareArea.Location_1 + comboBox1.Text + @"\InBand\" + str + @"\" + str + "_MPN.csv";
                
                string var = findupload(comboBox4.Text, str);
                Console.WriteLine("var:" + var);
                if (string.Compare(var, "notF") == 0)
                {
                    continue;
                }
                var reader = new StreamReader(File.Open(p, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                Ref.Clear();
                Default.Clear();
                Selected.Clear();
                Index.Clear();
                var line = reader.ReadLine();
                var values = line.Split(',');
                for (int i = 0; i < values.Length; i++)
                {
                    var items = values[i];
                    if (items.Contains("s1_") || items.Contains("s2_") || items.Contains("s_") || items.Contains("t_"))
                    {
                        //Log.ConsoleOutput(items.Split('_')[1]);
                        Ref.Add(items.Split('_')[1]);
                        Index.Add(i);
                    }
                }

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    values = line.Split(',');
                    if (string.Compare(values[0], comboBox3.Text) == 0)
                    {
                        foreach (int ind in Index)
                        {
                            Default.Add(values[ind]);
                        }
                    }
                    else if (string.Compare(values[0], var) == 0)
                    {
                        foreach (int ind in Index)
                        {
                            Selected.Add(values[ind]);
                        }
                        break;
                    }
                }
                Console.WriteLine(Selected.Count + "," + Default.Count + "," + Index.Count);
                for (int k = 0; k < Index.Count; k++)
                {
                    Console.WriteLine("0:" + Default[k]+","+ Selected[k]);
                    
                    //紀錄與Default 不一樣的
                    if (string.Compare(Default[k], Selected[k]) != 0)
                    {
                        if (ht[Ref[k]] == null)
                        {
                            ht.Add(Ref[k], str + ":" + Selected[k]);
                            Console.WriteLine("1:" + Ref[k] + str + ":" + Selected[k]);
                        }
                        else
                        {
                            Console.WriteLine("2:" + ht[Ref[k]].ToString());
                            if (string.Compare(Selected[k], ht[Ref[k]].ToString().Split(':')[1]) != 0)
                            {
                                MessageBox.Show(Ref[k] + " :\n" + str + ":" + Selected[k] + "\n " + ht[Ref[k]].ToString(), "Confirm Message");
                                TwoValue.Add(Ref[k]);
                                ht.Remove(Ref[k]);
                                ht.Add(Ref[k], str + ":" + Selected[k]);
                            }
                        }
                    }
                }
            }
            return TwoValue;
        }

        Hashtable ht = new Hashtable();
        private void getRefValue()
        {

            string str = "";
            List<string> dirP;
            dirP = new List<string>(
                   Directory.EnumerateFiles(shareArea.Location_1 + comboBox1.Text + @"\" + comboBox4.Text, "*_MPN.csv", SearchOption.TopDirectoryOnly));
            List<string> Ref = new List<string> { };
            List<string> Default = new List<string> { };
            List<string> Selected = new List<string> { };
            List<int> Index = new List<int> { };
            foreach (var path in dirP)
            {
                string p = shareArea.Location_1 + comboBox1.Text + @"\InBand\" + path + @"\" + path + "_MPN.csv";
                str = path;
                string var = findupload(comboBox4.Text, str);
                if (string.Compare(var, "notF") == 0)
                {
                    continue;
                }
                var reader = new StreamReader(File.Open(p, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                Ref.Clear();
                Default.Clear();
                Selected.Clear();
                Index.Clear();
                var line = reader.ReadLine();
                var values = line.Split(',');
                //儲存所有 Ref Des
                for (int i = 0; i < values.Length; i++)
                {
                    var items = values[i];
                    if (items.Contains("s1_") || items.Contains("s2_") || items.Contains("s_") || items.Contains("t_"))
                    {
                        //Log.ConsoleOutput(items.Split('_')[1]);
                        Ref.Add(items.Split('_')[1]);
                        //Console.WriteLine(items.Split('_')[1]);
                        Index.Add(i);
                    }
                }

                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    values = line.Split(',');
                    if (string.Compare(values[0], comboBox3.Text) == 0)
                    {
                        foreach (int ind in Index)
                        {
                            Default.Add(values[ind]);
                        }
                    }
                    else if (string.Compare(values[0], var) == 0)
                    {
                        foreach (int ind in Index)
                        {
                            Selected.Add(values[ind]);
                        }
                        break;
                    }
                }
                for (int k = 0; k < Index.Count; k++)
                {
                    if (string.Compare(Default[k], Selected[k]) != 0)
                    {
                        if (ht[Ref[k]] == null)
                        {
                            ht.Add(Ref[k], str + ":" + Selected[k]);

                        }
                        else
                        {
                            if (string.Compare(Selected[k], ht[Ref[k]].ToString().Split(':')[1]) != 0)
                            {
                                if (MessageBox.Show(Ref[k] + " :\nOK: Select " + str + ":" + Selected[k] + "\nCancel: Select " + ht[Ref[k]], "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
                                {
                                    ht.Remove(Ref[k]);
                                    ht.Add(Ref[k], str + ":" + Selected[k]);

                                }
                                Log.ConsoleOutput("Select " + ht[Ref[k]]);
                            }
                        }
                    }
                }
            }
            foreach (DictionaryEntry num in ht)
            {
                Console.Write("num.Key=" + num.Key);
                Console.WriteLine("num.Value=" + num.Value);
                Console.WriteLine();
            }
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
            Log.ConsoleOutput("Top Folder " + shareArea.Location_1);
            if (Directory.Exists(shareArea.Location_1))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_1, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_1.Length);
                    if (!string.Equals(str, "cfg"))
                    {
                        this.comboBox1.Items.Add(str);
                        this.comboBox5.Items.Add(str);
                    }
                    //AppendMsg(dirP.ToString());
                }
            }
            else
            {
                Log.ConsoleOutput("Top Project Folder is not found!");
            }
            //this.comboBox1.Items.Add("New");
            //this.comboBox1.SelectedIndex = shareArea.ProjectSelectIndex;
        }

        public void Result()
        {
            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格
            List<string> dirP;
            string str;
            int index = 0;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dataGridView1.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView1.ColumnCount = 2;
            dataGridView1.Columns[0].Name = "Measurement Items";
            dataGridView1.Columns[1].Name = "Select Index";

            string OutOfBandFolder = shareArea.Location_1 + comboBox5.Text + @"\OutOFBand\";
            if (Directory.Exists(OutOfBandFolder))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(OutOfBandFolder, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(OutOfBandFolder.Length);
                    String[] values = new String[2];
                    values[0] = str;
                    string var = findupload(comboBox2.Text, str);
                    if (string.Compare(var, "notF") != 0 && string.Compare(var, "Error") != 0)
                    {
                        values[1] = var;
                        dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.Green;
                        dataGridView1.Rows[index].DefaultCellStyle.ForeColor = Color.White;
                    }
                    else
                    {
                        values[1] = "X";
                        dataGridView1.Rows[index].DefaultCellStyle.BackColor = Color.White;
                        dataGridView1.Rows[index].DefaultCellStyle.ForeColor = Color.Black;
                    }
                    dataGridView1.Rows.Add(values);
                    foreach (DataGridViewRow r in dataGridView1.Rows)
                    {

                        //string stato = r.Cells[1].Value.ToString();


                        if ("X".Equals(r.Cells[1].Value))
                        {
                            r.DefaultCellStyle.BackColor = Color.White;
                        }
                        else if (r.Cells[1].Value == null)
                        {
                            r.DefaultCellStyle.BackColor = Color.White;
                        }
                        else
                        {
                            r.DefaultCellStyle.BackColor = Color.Green;
                            r.DefaultCellStyle.ForeColor = Color.White;
                        }

                    }

                    index++;
                }
            }
            else
            {
                Log.ConsoleOutput(OutOfBandFolder + " Folder is not found!");
            }



        }

        private string findupload(string vserion, string path)
        {

            if (true)
            {
                string num = ";";
                string lockFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\lock.xml";
                MPNClass LC = new MPNClass();
                string pIndex = path.Split('.')[0];
                num = LC.GetLockPropertyPathIndexValue(lockFile, pIndex, comboBox1.Text);
                if (num == "")
                {
                    return "notF";
                }
                return num;
            }
            else
            {
                string uploadPath = shareArea.Location_1 + comboBox1.Text + @"\" + vserion;
                //Log.ConsoleOutput("Upload path " + uploadPath);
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
                            string tmp = path + "__";
                            str = Path.GetFileNameWithoutExtension(item);
                            if (item.Contains(tmp))
                            {
                                var numall = str.Split('_');
                                num = numall[numall.Length - 1];
                                return num;
                            }
                        }
                    }
                    return "notF";
                }
                else
                {
                    Log.ConsoleOutput(uploadPath + " Folder is not found!");
                    return "Error";
                }
            }
        }

        private List<string> getPathItem()
        {
            List<string> PathList = new List<string> { };
            List<string> WriteItem = new List<string> { };
            List<string> RowList = new List<string> { };
            string tmpStr = "";
            string freqF = shareArea.Location_1 + comboBox1.Text + @"\" + @"cfg\FreqTable\Customization_Freq.csv";
            string selectPath = shareArea.Location_1 + comboBox1.Text + @"\" + @"cfg\ec_report_path_index.csv";
            if (!File.Exists(selectPath))
            {
                RowList.Add("Path Name");
                RowList.Add("EC");
                RowList.Add("Report");
                tmpStr = String.Join(",", RowList);
                WriteItem.Add(tmpStr);
                var reader = new StreamReader(File.OpenRead(freqF));
                var line = reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    RowList.Clear();

                   
                    line = reader.ReadLine();
                    var freq = line.Split(',');
                    PathList.Add(freq[0]);
                    RowList.Add(freq[0]);
                    RowList.Add("V");
                    RowList.Add("V");
                    tmpStr = String.Join(",", RowList);
                    WriteItem.Add(tmpStr);
                }
                File.WriteAllLines(selectPath, WriteItem);
                MessageBox.Show("File: " + selectPath);
            }
            else
            {
                var reader = new StreamReader(File.OpenRead(selectPath));
                var line = reader.ReadLine();

                while (!reader.EndOfStream)
                {
                  
                    line = reader.ReadLine();
                    var item = line.Split(',');
                    if (string.Compare(item[1].ToUpper(), "V") == 0)
                    {
                        PathList.Add(item[0]);
                    }
                }
            }
            return PathList;
        }
        private void showSDtable()
        {
           
            string SourceVersionF = "";
            string DesVersionF = shareArea.Location_1 + comboBox1.Text + @"\" + comboBox4.Text + @"\";
            List<string> dirD;
            int maxCol = 0;
            string str = "";
            List<string> RefItemName = new List<string> { };
            List<string> SourceItemValue = new List<string> { };
            List<string> DesItemValue = new List<string> { };
            string DesIndex = "";
            string SourceIndex = comboBox3.Text;

            int spliteCell = 4;//每 data 數目 + 2 行換一個顏色
            int index = 0;
            int RowNO = 0;
            List<string> TwoValue = new List<string> { };
            List<string> PathList = new List<string> { };
            
            PathList = getPathItem();
            TwoValue = checkDoubleSettingRef(PathList);
            
            try
            {

                dataGridView2.CancelEdit();
                dataGridView2.Columns.Clear();
                dataGridView2.DataSource = null;

                dataGridView2.Font = new Font("Arial", 8, System.Drawing.FontStyle.Bold);
                dataGridView2.DefaultCellStyle.Font = new Font("Arial", 10);
               
                foreach (var path in PathList)
                {
                    string p = shareArea.Location_1 + comboBox1.Text + @"\InBand\" + path + @"\" + path + "_MPN.csv";
                    var reader = new StreamReader(File.Open(p, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    if (maxCol < values.Length)
                        maxCol = values.Length;

                    reader.Close();
                }
                if (maxCol == 0) return;
                dataGridView2.ColumnCount = maxCol;
                dataGridView2.Columns[0].Name = "Version";
                dataGridView2.Columns[1].Name = "Ref. Des.";
                
                for (var i = 2; i < maxCol; i++)
                {
                    dataGridView2.Columns[i].Name = "";
                }

                foreach (var path in PathList)
                {
                    string p = shareArea.Location_1 + comboBox1.Text + @"\InBand\" + path + @"\" + path + "_MPN.csv";

                    RefItemName.Clear();
                    SourceItemValue.Clear();
                    DesItemValue.Clear();
                    var reader = new StreamReader(File.Open(p, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                    var line = reader.ReadLine();
                    var values = line.Split(',');


                    str = path;
                    RefItemName = values.ToList();
                    RefItemName.Insert(0, str);
                    RefItemName.RemoveAt(RefItemName.Count - 1);

                    

                    DesIndex = findupload(comboBox4.Text, str);
                    if (string.Compare(DesIndex, "notF") == 0)
                    {
                        continue;
                    }
                    dataGridView2.Rows.Add(RefItemName.ToArray());
                    bool sourFind = false;
                    bool desFind = false;
                    while (!reader.EndOfStream)
                    {
                        line = reader.ReadLine(); ;
                        values = line.Split(',');
                        if (string.Compare(values[0], SourceIndex) == 0)
                        {
                            SourceItemValue = values.ToList();
                            SourceItemValue.Insert(0, "Source");
                            SourceItemValue.RemoveAt(SourceItemValue.Count - 1);
                            sourFind = true;

                        }
                        else if (string.Compare(values[0], DesIndex) == 0)
                        {
                            DesItemValue = values.ToList();
                            DesItemValue.Insert(0, "Destination");
                            DesItemValue.RemoveAt(DesItemValue.Count - 1);
                            desFind = true;

                        }
                        if (sourFind && desFind)
                        {
                            dataGridView2.Rows.Add(SourceItemValue.ToArray());
                            RowNO++;
                            dataGridView2.Rows.Add(DesItemValue.ToArray());
                            RowNO++;
                            foreach (var c in TwoValue)
                            {
                                for (int r = 0; r < RefItemName.Count; r++)
                                {
                                    if (RefItemName[r].Contains(c))
                                    {
                                        dataGridView2.Rows[RowNO].Cells[r].Style.BackColor = Color.Red;
                                    }
                                }
                            }
                            dataGridView2.Rows.Add();
                            RowNO++;
                            RowNO++;
                            break;
                        }

                    }

                }
                
                if (dataGridView2.RowCount > 2)
                    dataGridView2.Rows.RemoveAt(dataGridView2.RowCount - 2);
                foreach (DataGridViewRow dgv in dataGridView2.Rows)
                {
                    if (index % spliteCell == 0)
                    {
                        dgv.DefaultCellStyle.BackColor = Color.DarkGreen; //改row的顏色
                        dgv.DefaultCellStyle.ForeColor = Color.White;
                    }

                    index++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            comboBox3.Items.Clear();
            comboBox4.Items.Clear();
            comboBox3.Text = "";
            comboBox4.Text = "";

            loadSourceVersionItem();
            comboBox3.SelectedIndex = 0;
            loadVersionItem();
        }
        private void loadSourceVersionItem()
        {
            string ECFoloder = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\";
            List<string> dirP;
            string str = "";
            if (Directory.Exists(ECFoloder))
            {
                dirP = new List<string>(
                   Directory.EnumerateFiles(ECFoloder, "*_Init.xlsx", SearchOption.TopDirectoryOnly));
                foreach (var p in dirP)
                {
                    str = Path.GetFileNameWithoutExtension(p);
                    str = str.Substring(0, str.Length - 5);
                    comboBox3.Items.Add(str);
                }
            }
            else
            {
                Log.ConsoleOutput(ECFoloder + " Folder is not found!");
                return;
            }
        }
        private void loadVersionItem()
        {
            List<string> dirP;
            string str;
            string ProjectFolder = shareArea.Location_1 + comboBox1.Text + @"\";
            this.comboBox4.Items.Clear();
            this.comboBox4.Text = null;

            if (Directory.Exists(ProjectFolder))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(ProjectFolder, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(ProjectFolder.Length);
                    if (string.Equals(str, "New"))
                        Directory.Delete(item, true);
                    if (!string.Equals(str, "cfg") && !string.Equals(str, "New") && !string.Equals(str, "InBand") && !string.Equals(str, "OutOfBand") && !string.Equals(str, comboBox3.Text))
                    {
                        this.comboBox4.Items.Add(str);
                    }
                }
            }
            else
            {
                Log.ConsoleOutput("Project Folder is not found!");
            }



            dirP = null;
            GC.Collect();
        }

        private void viewVersionItem()
        {
            List<string> dirP;
            string str;
            string ProjectFolder = shareArea.Location_1 + comboBox5.Text + @"\";
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;


            if (Directory.Exists(ProjectFolder))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(ProjectFolder, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(ProjectFolder.Length);
                    if (string.Equals(str, "New"))
                        Directory.Delete(item, true);
                    if (!string.Equals(str, "cfg") && !string.Equals(str, "New") && !string.Equals(str, "InBand") && !string.Equals(str, "OutOfBand"))
                    {
                        this.comboBox2.Items.Add(str);
                    }
                }
            }
            else
            {
                Log.ConsoleOutput("Project Folder is not found!");
            }



            dirP = null;
            GC.Collect();
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            Result();
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            showSDtable();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            ht.Clear();
            if (comboBox1.Text == "")
            {
                MessageBox.Show("Please Select Project.");
                return;
            }
            if (comboBox3.Text == "")
            {
                MessageBox.Show("Please Select Source Version.");
                return;
            }
            if (comboBox4.Text == "")
            {
                MessageBox.Show("Please Destination Version.");
                return;
            }
            
            List<string> TwoValue = new List<string> { };
            List<string> PathList = new List<string> { };
            PathList = getPathItem();
            TwoValue = checkDoubleSettingRef(PathList);
            if (TwoValue.Count > 0)
            {
                MessageBox.Show("Please check Ref value.");
                return;
            }

            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Excel File|*.xlsx";
            saveFileDialog1.Title = "Save an Excel File";
            saveFileDialog1.ShowDialog();

            // If the file name is not an empty string open it for saving.
            if (saveFileDialog1.FileName == "")
            {
                MessageBox.Show("Please select directory.");
                return;
            }
            getRefValue();

            string initFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_Init.xlsx";
            string tmp = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\Default_tmp.xlsx";

            string genFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox4.Text + @".xlsx";
            File.Copy(initFile, tmp, true);
            File.Copy(initFile, genFile, true);
            foreach (DictionaryEntry num in ht)
            {
                Console.Write(num.Key + @"\n");
                Console.WriteLine(num.Value);
                Console.WriteLine();

                GenerateDesInit(num.Key.ToString());


            }

            File.Delete(tmp);
            GenerateDetailColumn();
            //DeleteNoModColumn();
            GenerateEC();
            //DeleteNoModColumn();
            string ecFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @".xlsx";

            string onlyEC = "";
            if (comboBox6.SelectedIndex == 0)
            {
                onlyEC = CreateEConly(ecFile);
            }
            else if (comboBox6.SelectedIndex == 1)
            {
                onlyEC = CreateEConly_vms2(ecFile);
            }

            //EC_in_file();

            File.Copy(onlyEC, saveFileDialog1.FileName, true);
            MessageBox.Show("Complete!");
            
        }

        private void EC_in_file()
        {
            string gen = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @"_EConly.xlsx";
            string ecFile = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @".xlsx";
            try
            {
                using (ExcelPackage package = new ExcelPackage(new FileInfo(ecFile)))
                {
                    using (ExcelPackage sourcePackage = new ExcelPackage(new FileInfo(gen)))
                    {
                        //new sheet form copy为复制到目标Execl的SheetName
                        package.Workbook.Worksheets.Add("EC", sourcePackage.Workbook.Worksheets[0]);
                    }
                    package.Save();
                }
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
                return;
            }
        }
    
        private string CreateEConly(string file)
        {
            string temp = shareArea.Location_1 + @"cfg\EC_test\ec_template_clear.xlsx";
            string gen = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @"_EConly.xlsx";
            //string genCSV = shareArea.Location_1 + @"cfg\CompChange\Default.csv";
            if (File.Exists(gen))
            {
                File.Delete(gen);
            }

            List<string> CsvLine = new List<string> { };
            List<string> tmp = new List<string> { };

            File.Copy(temp, gen, true);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // 關閉新許可模式通知
                                                                        // 沒設置的話會跳出 Please set the excelpackage.licensecontext
                                                                        // property

            using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                string sheetName = "Change_List";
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
                    //Delete Old
                    for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                    {
                        //由num.Key找Row
                        //add Ref Des Column
                        string ecText = sheet.Cells[currentRow, 12].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                        
                        if (ecText != "")
                        {
                            Console.WriteLine("ecText=" + ecText);
                            tmp.Clear();
                            //sheet.DeleteRow(currentRow);
                            for (int k = 1; k < 13; k++)
                            {
                                tmp.Add(sheet.Cells[currentRow, k].Text);

                            }
                            string line = String.Join("!", tmp);
                            CsvLine.Add(line);
                        }

                    }
                    var excelFile = new FileInfo(gen);
                    using (var ep_new = new ExcelPackage(excelFile))
                    {

                        string sheetName_new = "工作表1";
                        //載入Excel檔案
                        //MessageBox.Show(startRowNumber.ToString());
                        ExcelWorksheet sheet_new = ep_new.Workbook.Worksheets[sheetName_new];//取得工作表1
                        for (int currentRow = startRowNumber; currentRow < CsvLine.Count + startRowNumber; currentRow++)
                        {
                           
                            var values = CsvLine[currentRow- startRowNumber].Split('!');
                            for (int r = 0; r < values.Length; r++)
                            {

                                sheet_new.Cells[currentRow, r+1].Value = values[r];
                            }



                        }
                        ep_new.Save();//存檔
                    }

                }
            }
            return gen;

        }

        private string CreateEConly_vms2(string file)
        {
            string temp = shareArea.Location_1 + @"cfg\EC_test\ec_template_vms.xlsx";
            string gen = shareArea.Location_1 + comboBox1.Text + @"\cfg\CompChange\" + comboBox3.Text + @"_to_" + comboBox4.Text + @"_EConly.xlsx";
            //string genCSV = shareArea.Location_1 + @"cfg\CompChange\Default.csv";
            if (File.Exists(gen))
            {
                File.Delete(gen);
            }

            List<string> CsvLine = new List<string> { };
            List<string> tmp = new List<string> { };

            File.Copy(temp, gen, true);
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial; // 關閉新許可模式通知
                                                                        // 沒設置的話會跳出 Please set the excelpackage.licensecontext
                                                                        // property

            using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                string sheetName = "Change_List";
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
                    //Delete Old
                    for (int currentRow = startRowNumber; currentRow <= endRowNumber; currentRow++)
                    {
                        //由num.Key找Row
                        //add Ref Des Column
                        string ecText = sheet.Cells[currentRow, 12].Text;//讀取格式化過後的文字(讀取使用者看到的文字)

                        if (ecText != "")
                        {
                            Console.WriteLine("ecText=" + ecText);
                            tmp.Clear();
                            //sheet.DeleteRow(currentRow);

                            for (int k = 1; k < 7; k++)
                            {
                                tmp.Add(sheet.Cells[currentRow, k].Text);

                            }
                            for (int k = 9; k < 12; k++)
                            {
                                tmp.Add(sheet.Cells[currentRow, k].Text);
                            }
                            string ec = sheet.Cells[currentRow, 12].Text.Replace("Delete", "Del");
                            if (sheet.Cells[currentRow, 9].Text == "")
                            {
                                ec = "Del all\n" + ec;
                            }
                            tmp.Add(ec);
                            string line = String.Join("!", tmp);
                            CsvLine.Add(line);
                        }

                    }
                    var excelFile = new FileInfo(gen);
                    using (var ep_new = new ExcelPackage(excelFile))
                    {

                        string sheetName_new = "工作表1";
                        //載入Excel檔案
                        //MessageBox.Show(startRowNumber.ToString());
                        ExcelWorksheet sheet_new = ep_new.Workbook.Worksheets[sheetName_new];//取得工作表1

                        for (int currentRow = startRowNumber; currentRow < CsvLine.Count + startRowNumber; currentRow++)
                        {
                            
                            var values = CsvLine[currentRow - startRowNumber].Split('!');
                            for (int r = 0; r < values.Length; r++)
                            {

                                sheet_new.Cells[currentRow, r + 1].Value = values[r];
                            }



                        }
                        ep_new.Save();//存檔
                    }

                }
            }
            return gen;

        }
        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            viewVersionItem();
            comboBox2.SelectedIndex = 0;
        }


    }
}
