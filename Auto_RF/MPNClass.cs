using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System.Xml.Linq;
using System.Xml;

namespace Auto_RF
{
    public partial class MPNClass : Form
    {
        string L_3_cfg = "";
        
        List<string> Vendor = new List<string> { };
        public MPNClass()
        {
            InitializeComponent();
            L_3_cfg = shareArea.Location_3_cfg;
            //Log.ConsoleOutput("L_3_cfg=" + L_3_cfg);
            label3.Text = "Project : " + shareArea.projectName;
            label3.Update();
            //LCrule();
            //MPNrule();
            checkSelected();
            
        }
        private void checkSelected()
        {
         
            string cfgFile = L_3_cfg + @"mClass.csv";
            string tmp = L_3_cfg + @"mClasstmp.csv";
            
            if (!File.Exists(cfgFile))
            {
               
                return;
            }
            File.Copy(cfgFile, tmp, true);
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                checkedListBox1.SetItemChecked(i, false);
            }
            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line = reader.ReadLine();
            comboBox2.Text = line.Split(',')[0];
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (string.Compare(checkedListBox1.Items[i].ToString(), line.Split(',')[1]) == 0)
                {
                    checkedListBox1.SetItemChecked(i, true);
                }
            }
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    if (string.Compare(checkedListBox1.Items[i].ToString(), line.Split(',')[1]) == 0)
                    {
                        checkedListBox1.SetItemChecked(i, true);
                    }
                }
            }
        }

        private void LCrule()
        {

            // 執行檔路徑下的 MyDir 資料夾
            string folderName = shareArea.Location_0 + @"ServerFile\LC\";
            //Console.WriteLine(folderName);
            List<string> dir;
            string findCFg = "*.xlsx";
            string str;
            dir = new List<string>(
                     Directory.GetFiles(folderName, findCFg, SearchOption.TopDirectoryOnly));
            // 取得資料夾內所有檔案
           
            //comboBox7.Items.Add("ALL");
            foreach (var item in dir)
            {
                //Console.WriteLine(item);
                //摘除路徑前面
                str = Path.GetFileNameWithoutExtension(item);
                comboBox2.Items.Add(str);
            }


        }
        private void MPNrule()
        {

            // 執行檔路徑下的 MyDir 資料夾
            string folderName = shareArea.Location_0 + @"ServerFile\LC\";
            //Console.WriteLine(folderName);
            List<string> dir;
            string findCFg = "*.xlsx";
            string str;
            dir = new List<string>(
                     Directory.GetFiles(folderName, findCFg, SearchOption.TopDirectoryOnly));
            // 取得資料夾內所有檔案
            checkedListBox1.Items.Clear();
            comboBox1.Items.Clear();

            str = folderName + comboBox2.Text + ".xlsx";
          
            //string LC = shareArea.Location_2_cfg + @"Murata_LC_List.xlsx";
            FileInfo file = new FileInfo(str);
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            try
            {
                using (ExcelPackage excelPackage = new ExcelPackage(file))
                {
                    //得到ExcelWorkbook,所有sheet就在這個裏面         
                    ExcelWorkbook excelWorkbook = excelPackage.Workbook;

                    foreach (var worksheet in excelWorkbook.Worksheets)
                    {
                        //將所有sheet名字添加進去
                        checkedListBox1.Items.Add( worksheet.Name);
                        comboBox1.Items.Add(worksheet.Name);
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return;
            }



        }

        private void button1_Click(object sender, EventArgs e)
        {
            string cfgFile = L_3_cfg + @"mClass.csv";
            List<string> tmp = new List<string> { };
            List<string> wtmp = new List<string> { };
            for (int i = 0; i < checkedListBox1.Items.Count; i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    tmp.Add(checkedListBox1.Items[i].ToString());
                    wtmp.Add(comboBox2.Text + "," + checkedListBox1.Items[i].ToString());
                }
            }
            if (!createPNtable(tmp)) return; 
            File.WriteAllLines(cfgFile, wtmp);
            this.Close();
        }

        public string GetLockPropertyALLValue(string fileName, string RefDes, string sVersion)
        {
            if (!File.Exists(fileName)) return "";

            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName("lockComp");
            XElement property = xml.Root.Element(encodedName);
            List<string> values = new List<string>();

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        if (string.Compare(obj.Element("RefDes").Value, RefDes) == 0 && string.Compare(obj.Element("sVersion").Value, sVersion) == 0)
                        {
                            return obj.Element("ALL").Value;
                        }
                        
                    }
                }
            }

            return "";
        }

        //0, 找不到, 1, 找到相同, 2 找到不同
        public int GetLockPropertyALL(string fileName, string RefDes, string ALL, string sVersion)
        {
            if (!File.Exists(fileName)) return 0;

            
            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName("lockComp");
            XElement property = xml.Root.Element(encodedName);
            List<string> values = new List<string>();

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        
                        if (string.Compare(obj.Element("RefDes").Value, RefDes) == 0 && string.Compare(obj.Element("sVersion").Value, sVersion) == 0)
                        {

                            if (string.Compare(obj.Element("ALL").Value, ALL) == 0)
                            {
                                return 1;
                            }
                            else
                            {
                                return 2;
                            }
                        }
                        
                    }
                 
                }
            }

            return 0;
        }
        public bool GetLockPropertyPathStatus(string fileName, string sPath, string sVersion)
        {
            if (!File.Exists(fileName)) return false;

            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName("lockPath");
            XElement property = xml.Root.Element(encodedName);
            List<string> values = new List<string>();

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        if (string.Compare(obj.Element("sPath").Value, sPath) == 0 && string.Compare(obj.Element("sVersion").Value, sVersion) == 0)
                        {
                            Log.ConsoleOutput(obj.Element("sPath").Value);
                            return true;
                        }
                    }
                }
            }

            return false;
        }
        public string GetLockPropertyPathIndexValue(string fileName, string sPath, string sVersion)
        {
            if (!File.Exists(fileName)) return "";

            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName("lockPath");
            XElement property = xml.Root.Element(encodedName);
            List<string> values = new List<string>();

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        if (string.Compare(obj.Element("sPath").Value, sPath) == 0 && string.Compare(obj.Element("sVersion").Value, sVersion) == 0)
                        {
                            return obj.Element("sIndex").Value;
                        }
                    }
                }
            }

            return "";
        }

        public List<string> GetLockDeleteList (string xmlFileName, string sPath, string sVersion)
        {
            XDocument xml;
            List<string> Ref = new List<string> { };
            xml = XDocument.Load(xmlFileName);
            string encodedName = XmlConvert.EncodeName("lockComp");
            XElement root = xml.Root;
            XElement property = root.Element(encodedName);
            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        Log.ConsoleOutput("DeleteLockProperty1:" + obj.Element("sPath").Value);
                        if (string.Compare(obj.Element("sPath").Value, sPath) == 0 && string.Compare(obj.Element("sVersion").Value, sVersion) == 0)
                        {
                            Ref.Add(obj.Element("RefDes").Value);
                        }


                    }
                }
            }
            return Ref;

        }

        public void DeleteLockProperty(string xmlFileName, string RefDes)
        {
            XDocument xml;
            xml = XDocument.Load(xmlFileName);
            string encodedName = XmlConvert.EncodeName("lockComp");
            XElement root = xml.Root;
            XElement property = root.Element(encodedName);
            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        
                        if (string.Compare(obj.Element("RefDes").Value, RefDes) == 0 )
                        {
                            obj.Remove();
                        }


                    }
                }
            }
            xml.Save(xmlFileName);
        }

        public void AddLockProperty(string fileName, string RefDes, string sPath, string ALL, string sValue, string sVersion, string sTime)
        {
            XDocument xml;
            if (File.Exists(fileName))
            {
                xml = XDocument.Load(fileName);
            }
            else
            {
                xml = new XDocument(new XElement("root"));
            }

            string encodedName = XmlConvert.EncodeName("lockComp");
            XElement root = xml.Root;
            XElement property = root.Element(encodedName);
            if (property == null)
            {
                property = new XElement(encodedName);
                property.Add(new XElement("Array"));
                root.Add(property);
            }


            XElement newObject = new XElement("Object",
                new XElement("RefDes", RefDes),
                new XElement("sPath", sPath),
                new XElement("ALL", ALL),
                new XElement("sValue", sValue),
                new XElement("sVersion", sVersion),
                new XElement("sTime", sTime)
            );
            property.Element("Array").Add(newObject);

            xml.Save(fileName);
        }

        public void DeleteLockPathProperty(string xmlFileName, string sPath, string sVersion)
        {
            XDocument xml;
            xml = XDocument.Load(xmlFileName);
            string encodedName = XmlConvert.EncodeName("lockPath");
            XElement root = xml.Root;
            XElement property = root.Element(encodedName);
            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        if (string.Compare(obj.Element("sPath").Value, sPath) == 0 && string.Compare(obj.Element("sVersion").Value, sVersion) == 0)
                        {
                            obj.Remove();
                        }


                    }
                }
            }
            xml.Save(xmlFileName);
        }
        public void AddLockPathProperty(string fileName, string sPath, string sIndex, string sVersion, string sTime)
        {
            XDocument xml;
            if (File.Exists(fileName))
            {
                xml = XDocument.Load(fileName);
            }
            else
            {
                xml = new XDocument(new XElement("root"));
            }

            string encodedName = XmlConvert.EncodeName("lockPath");
            XElement root = xml.Root;
            XElement property = root.Element(encodedName);
            if (property == null)
            {
                property = new XElement(encodedName);
                property.Add(new XElement("Array"));
                root.Add(property);
            }


            XElement newObject = new XElement("Object",
                new XElement("sPath", sPath),
                new XElement("sIndex", sIndex),
                new XElement("sVersion", sVersion),
                new XElement("sTime", sTime)
            );
            property.Element("Array").Add(newObject);

            xml.Save(fileName);
        }
        public  void AddProperty(string fileName, string propertyName, string value, string mpn, string usiPN, string all, string description)
        {
            XDocument xml;
            if (File.Exists(fileName))
            {
                xml = XDocument.Load(fileName);
            }
            else
            {
                xml = new XDocument(new XElement("root"));
            }

            string encodedName = XmlConvert.EncodeName(propertyName);
            XElement root = xml.Root;
            XElement property = root.Element(encodedName);
            if (property == null)
            {
                property = new XElement(encodedName);
                property.Add(new XElement("Array"));
                root.Add(property);
            }


            XElement newObject = new XElement("Object",
                new XElement("value", value),
                new XElement("MPN", mpn),
                new XElement("USI_P", usiPN),
                new XElement("Description", description),
                new XElement("ALL", all)
            );
            property.Element("Array").Add(newObject);

            xml.Save(fileName);
        }

        public  List<string> GetPropertyNames(string fileName)
        {
            XDocument xml = XDocument.Load(fileName);
            List<string> propertyNames = new List<string>();

            foreach (XElement element in xml.Root.Elements())
            {
                propertyNames.Add(XmlConvert.DecodeName(element.Name.LocalName));
            }

            return propertyNames;
        }

        public string GetPropertybyALL(string fileName, string ALL)
        {
            if (string.Compare(ALL, "DNI") == 0) return "DNI";
            XDocument xml = XDocument.Load(fileName);
           

            foreach (XElement property in xml.Root.Elements())
            {
                if (property != null)
                {
                    foreach (XElement array in property.Elements("Array"))
                    {
                        foreach (XElement obj in array.Elements("Object"))
                        {
                            string MPN = ALL.Split('_')[2];
                            if (string.Compare(obj.Element("MPN").Value, MPN) == 0)
                            {
                                return XmlConvert.DecodeName(property.Name.LocalName);
                            }
                        }
                    }
                }
                
            }

            return "DNI";
        }

        public List<string> GetALLValues(string fileName, string propertyName)
        {
            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName(propertyName);
            XElement property = xml.Root.Element(encodedName);
            List<string> values = new List<string>();

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        XElement valueElement = propertyName == "0R" ? obj.Element("MPN") : obj.Element("value");
                        if (valueElement != null && !string.IsNullOrEmpty(valueElement.Value))
                        {
                            values.Add(valueElement.Value);
                        }
                    }
                }
            }

            return values;
        }



        public  List<string> GetPropertyValues(string fileName, string propertyName)
        {
            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName(propertyName);
            XElement property = xml.Root.Element(encodedName);
            List<string> values = new List<string>();

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        XElement valueElement = propertyName == "0R" ? obj.Element("MPN") : obj.Element("value");
                        if (valueElement != null && !string.IsNullOrEmpty(valueElement.Value))
                        {
                            values.Add(valueElement.Value);
                        }
                    }
                }
            }

            return values;
        }

        public string GetPropertyDescription(string fileName, string USI_PN)
        {
            XDocument xml = XDocument.Load(fileName);


            foreach (XElement property in xml.Root.Elements())
            {
                if (property != null)
                {
                    foreach (XElement array in property.Elements("Array"))
                    {
                        foreach (XElement obj in array.Elements("Object"))
                        {
                            
                            if (string.Compare(obj.Element("USI_P").Value, USI_PN) == 0)
                            {
                                return obj.Element("Description").Value;
                            }
                        }
                    }
                }

            }

            return "";
        }
        public string GetPropertyValueMPN(string fileName, string propertyName, string value)
        {
            XDocument xml = XDocument.Load(fileName);
            string encodedName = XmlConvert.EncodeName(propertyName);
            XElement property = xml.Root.Element(encodedName);

            if (property != null)
            {
                foreach (XElement array in property.Elements("Array"))
                {
                    foreach (XElement obj in array.Elements("Object"))
                    {
                        XElement valueElement = propertyName == "0R" ? obj.Element("MPN") : obj.Element("value");
                        Console.WriteLine(valueElement.Value);
                        if (string.Compare(valueElement.Value, value) == 0)
                        {
                            Console.WriteLine("value:" + value);
                            Console.WriteLine("ALL:" + obj.Element("ALL").Value);
                            return obj.Element("ALL").Value;
                        }
                    }
                }
            }
            return "";
        }

        public bool CreateLCxml(string simLC, string iniFile)
        {
            _iniManager = new IniManager(iniFile);
            //string LC = shareArea.Location_2_cfg + @"Murata_LC_List.xlsx";
            List<string> selected = new List<string> { };
            FileInfo file = new FileInfo(simLC);
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            try
            {
                using (ExcelPackage excelPackage = new ExcelPackage(file))
                {
                    //得到ExcelWorkbook,所有sheet就在這個裏面         
                    ExcelWorkbook excelWorkbook = excelPackage.Workbook;

                    foreach (var worksheet in excelWorkbook.Worksheets)
                    {
                        //將所有sheet名字添加進去
                        selected.Add(worksheet.Name);
                        Log.ConsoleOutput("worksheet.Name:" + worksheet.Name);
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return false;
            }

            string unit = "";
            string tmp = "";

            List<string> Line = new List<string> { };
            int[] index = new int[6] { 0, 0, 0, 0, 0,0 };
            tmp = @"Value,Vendor,MPN,Size,USI PN,Description";
            using (var ep = new ExcelPackage(file))
            {
                foreach (var sel in selected)
                {
                    try
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sel];//取得Sheet0
                        int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                        int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                        int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                        int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起
                        string[] values = new string[6];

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
                            if (string.Compare(sheet.Cells[1, i].Text.ToUpper(), "Description".ToUpper()) == 0)
                            {
                                index[5] = i;
                            }
                        }
                        for (int j = 0; j < 6; j++)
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
                            if (sheet.Cells[currentRow, 1].Text != "")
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
                                //values[5] = sheet.Cells[currentRow, index[5]].Text;
                                tmp = String.Join("_", values);
                               
                                AddProperty(iniFile, sel, values[0], values[2], values[4], tmp, sheet.Cells[currentRow, index[5]].Text);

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
            Log.ConsoleOutput(iniFile + @" is created.");
            return true;
        }

        IniManager _iniManager;
        public bool CreateLCini(string simLC, string iniFile)
        {
            _iniManager = new IniManager(iniFile);
            //string LC = shareArea.Location_2_cfg + @"Murata_LC_List.xlsx";
            List<string> selected = new List<string> { };
            FileInfo file = new FileInfo(simLC);
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            try
            {
                using (ExcelPackage excelPackage = new ExcelPackage(file))
                {
                    //得到ExcelWorkbook,所有sheet就在這個裏面         
                    ExcelWorkbook excelWorkbook = excelPackage.Workbook;

                    foreach (var worksheet in excelWorkbook.Worksheets)
                    {
                        //將所有sheet名字添加進去
                        selected.Add(worksheet.Name);
                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message + "\n" + ex.ToString());
                return false;
            }

            string unit = "";
            string tmp = "";

            List<string> Line = new List<string> { };
            int[] index = new int[5] { 0, 0, 0, 0, 0 };
            tmp = @"Value,Vendor,MPN,Size,USI PN";
            using (var ep = new ExcelPackage(file))
            {
                foreach (var sel in selected)
                {
                    try
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sel];//取得Sheet0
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
                            if (sheet.Cells[currentRow, 1].Text != "")
                            {
                                values[0] = sheet.Cells[currentRow, index[0]].Text + unit;
                                values[1] = sheet.Cells[currentRow, index[1]].Text;
                                values[2] = sheet.Cells[currentRow, index[2]].Text;
                                values[3] = sheet.Cells[currentRow, index[3]].Text;
                                values[4] = sheet.Cells[currentRow, index[4]].Text.Replace(" ", "").Substring(0, 12);
                                tmp = String.Join("_", values);
                                _iniManager.WriteIniFile(sel, sel + ":" + values[0] , tmp);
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
            Log.ConsoleOutput(iniFile + @" is created.");
            return true;
        }

        private bool createPNtable(List<string> selected)
        { 
            string gen = "";
            string unit = "";
            string tmp = "";

            List<string> Line = new List<string> { };
            int[] index = new int[5] { 0, 0, 0, 0, 0 };
            tmp = @"Value,Vendor,MPN,Size,USI PN";
            
            gen = @"D:\AutoRF\pathcfg\RLC.xlsx";
            var excelFile = new FileInfo(gen);
            using (var ep = new ExcelPackage(excelFile))
            {
                foreach (var sel in selected)
                {
                    try
                    {

                        ExcelWorksheet sheet = ep.Workbook.Worksheets[sel];//取得Sheet0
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
                            if(string.Compare(sheet.Cells[1, i].Text.ToLower(), "vendor") == 0)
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
                        for(int j =0; j<5;j++)
                        {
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
                            if (sheet.Cells[currentRow, 1].Text != "")
                            {
                                values[0] = sheet.Cells[currentRow, index[0]].Text + unit;
                                values[1] = sheet.Cells[currentRow, index[1]].Text;
                                values[2] = sheet.Cells[currentRow, index[2]].Text;
                                values[3] = sheet.Cells[currentRow, index[3]].Text;
                                values[4] = sheet.Cells[currentRow, index[4]].Text.Replace(" ", "").Substring(0, 12);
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

            string PN_File = shareArea.Location_2_cfg + @"PN.csv";
            File.WriteAllLines(PN_File, Line);
            MessageBox.Show("MPN table is created.\n" + PN_File, "DONE");
            return true;
        }
        private void button2_Click(object sender, EventArgs e)
        {
            this.Dispose();
            this.Close();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            string sheetName = comboBox1.Text;
           
            if (comboBox1.Text == "")
            {
                return;
            }
            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格
            try
            {
                string gen = @"D:\AutoRF\pathcfg\RLC.xlsx";
                var excelFile = new FileInfo(gen);
                Log.ConsoleOutput("LC list file=" + excelFile);
                using (var ep = new ExcelPackage(excelFile))
                {
                    ExcelWorksheet sheet = ep.Workbook.Worksheets[sheetName];//取得Sheet0
                    int startRowNumber = sheet.Dimension.Start.Row;//起始列編號，從1算起
                    int endRowNumber = sheet.Dimension.End.Row;//結束列編號，從1算起
                    int startColumn = sheet.Dimension.Start.Column;//開始欄編號，從1算起
                    int endColumn = sheet.Dimension.End.Column;//結束欄編號，從1算起

                    dataGridView1.Font = new Font("Arial", 10, System.Drawing.FontStyle.Bold);
                    dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
                    dataGridView1.ColumnCount = endColumn;
                    for (var i = 0; i < endColumn; i++)
                    {
                        dataGridView1.Columns[i].Name = sheet.Cells[1, i + 1].Text;
                    }
                    string[] values = new string[endColumn];
                    ExcelWorksheet sheet_new = ep.Workbook.Worksheets[sheetName];//取得工作表1
                    for (int currentRow = startRowNumber + 1; currentRow <= endRowNumber; currentRow++)
                    {
                        for (var i = 0; i < endColumn; i++)
                        {
                            values[i] = sheet.Cells[currentRow, i + 1].Text;
                        }
                        dataGridView1.Rows.Add(values);
                        /*
                        //讀值
                        RefDes = sheet.Cells[currentRow, index[7]].Text;//讀取格式化過後的文字(讀取使用者看到的文字)
                        if (RefDes != "")
                        {
                            //Log.ConsoleOutput("RefDes=" + RefDes);
                            for (int k = 1; k < index.Count; k++)
                            {
                                //Log.ConsoleOutput("[" + newFileRowindex.ToString() + "," + k.ToString() + "] = " + sheet.Cells[currentRow, index[k]].Text);
                                sheet_new.Cells[newFileRowindex, k].Value = sheet.Cells[currentRow, index[k]].Text;
                            }
                            newFileRowindex++;
                        }
                        //寫值
                        //sheet.Cells[currentRow, 1].Value = cellValue + "test";
                        */
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
        }
        private void showMPNlist()
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, true);
                }
            }
            else
            {
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, false);
                }
            }
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            //MPNrule();
        }
    }
}
