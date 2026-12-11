using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using System.Diagnostics;


namespace Auto_RF
{
    public partial class LTE_RF_Debug : Form
    {
        public LTE_RF_Debug()
        {
            MS MS = new MS();
            InitializeComponent();
            loadProjectItem();
            comboBox3.Text = shareArea.projectName;
            comboBox1.Text = shareArea.pathName;
            comboBox4.SelectedIndex = 0;
            API rAPI = new API();


            //Disconnect all DUT
            rAPI.DisConnectDUT();
            MS.OpenQPST();
            /*
            API rAPI = new API();
            //Disconnect all DUT
            rAPI.DisConnectDUT();

            //Connect DUT
             rAPI.ConnectDUT();
            */
        }

        public void loadProjectItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox3.Items.Clear();
            this.comboBox3.Text = null;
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
                        this.comboBox3.Items.Add(str);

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

        public void loadPathItem()
        {
            List<string> dirP;
            string str;
            string Substr;
            string ProjectDir = shareArea.Location_1 + comboBox3.Text + @"\InBand\";
            //AppendMsg("Update Path");

            //清除path comboBox
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            //this.pictureBox1.

            if (shareArea.wirelessName == "")
                shareArea.wirelessName = "all";

            if (Directory.Exists(ProjectDir))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(ProjectDir, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(ProjectDir.Length);

                    if (!string.Equals(str, "TX"))//filter TX folder
                    {
                        Substr = str.Substring(0, str.IndexOf("_"));
                        if (Substr.Contains("co"))
                        {
                            Substr = str.Substring(4);
                            Substr = Substr.Substring(0, Substr.IndexOf("_"));
                        }
                        this.comboBox1.Items.Add(str);
                    }
                }
            }

            dirP = null;
            GC.Collect();
        }
        private void load4gBandItem()
        {
           
            //清除band comboBox
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;

            for (int i = 1; i < 45; i ++)
            {
                this.comboBox2.Items.Add("B" + i.ToString());
            }
            for (int i = 46; i < 50; i++)
            {
                this.comboBox2.Items.Add("B" + i.ToString());
            }
            this.comboBox2.Items.Add("B53");
            for (int i = 66; i < 69; i++)
            {
                this.comboBox2.Items.Add("B" + i.ToString());
            }
            for (int i = 71; i < 73; i++)
            {
                this.comboBox2.Items.Add("B" + i.ToString());
            }
            this.comboBox2.Items.Add("B74");
            //AppendMsg("Update Band");
            
        }
        List<string> B5g = new List<string> { };
        private void load5gBandItem() 
        {
            string file = @"D:\AutoRF\Project\cfg\QRCT\debug_5g_band.csv";
            if (B5g.Count == 0)
            {
                var reader = new StreamReader(File.OpenRead(file));

                var line = reader.ReadLine();
                var values = line.Split(',');
                foreach(var item in values)
                {
                    B5g.Add("N" + item);
                }
            }
            //清除band comboBox
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;
            foreach (var itemL in B5g)
            {
                this.comboBox2.Items.Add(itemL);
            }
        }

        public static List<string> queryItem = new List<string> { };
        private void button1_Click(object sender, EventArgs e)
        {
            bool ret = false;
            bool lte = false;
           // KillQPST();
            queryItem.Clear();
            LTE_debug_API LTE_debug_API = new LTE_debug_API();
            if (comboBox4.SelectedIndex == 0)
            {
                lte = true;
            }

            ret = LTE_debug_API.Query(comboBox3.Text, comboBox2.Text, lte);
            if (!ret)
            {
                MessageBox.Show("Connection FAIL!");
            }
           
            showQuery();
        }
        public void KillQPST()
        {

            Process[] processes = Process.GetProcessesByName("QPSTServer");
            //Process[] processes = Process.GetProcesses();
            foreach (Process p in processes)
            {
                Log.ConsoleOutput(p.ToString());
                //bringToFront("N7624C");
                p.Kill();
                //Log.ConsoleOutput("[Instrument License] Keysight Signal Studio Pro for LTE-LTE-Advanced FDD - Untitled is opened.");
                //p.CloseMainWindow();
            }

        }
        private void showQuery()
        {
            List<string> sig_path =  new List<string> { "Sig Path" };
            List<string> rfm = new List<string> { "RFM Device" };
            List<string> antSwitch = new List<string> { "Ant Switch Path" };
            List<string> pa = new List<string> { "PA" };
            List<string> ass = new List<string> { "Assoc. Rx" };

            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            if (queryItem.Count == 0)
            {
                MessageBox.Show("Query nothing.");
                return;
            }
            dataGridView1.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.Font = new Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView1.ColumnCount = queryItem.Count + 1;
            dataGridView1.Columns[0].Name = "PathID";
            dataGridView1.Columns[0].SortMode = DataGridViewColumnSortMode.NotSortable;

            for (var i = 0; i < queryItem.Count; i++)
            {
                dataGridView1.Columns[i + 1].SortMode = DataGridViewColumnSortMode.NotSortable;
                var tmp = queryItem[i].Split(',');
                dataGridView1.Columns[i+1].Name = tmp[0];
                sig_path.Add(tmp[1]);
                rfm.Add(tmp[2]);
                antSwitch.Add(tmp[3]);
                ass.Add(tmp[4].Replace(';', ','));
            }
            if (textBox1.Text != "")
            {
                for (int j = 1; j < sig_path.Count; j++)
                {
                    string paInfo = "";
                    paInfo = RFCparse(sig_path[j]);
                    pa.Add(paInfo);
                }
            }
            dataGridView1.Rows.Add(sig_path.ToArray());
            dataGridView1.Rows.Add(rfm.ToArray());
            dataGridView1.Rows.Add(antSwitch.ToArray());
            dataGridView1.Rows.Add(pa.ToArray());
            dataGridView1.Rows.Add(ass.ToArray());


        }

        private void showSigPath()
        {
            string signalPath = shareArea.Location_1 + comboBox3.Text + @"\cfg\QRCT\LTE_RF_debug\signalPath.csv";
            string tmp = shareArea.Location_1 + comboBox3.Text + @"\cfg\QRCT\LTE_RF_debug\tmp.csv";
            if (!File.Exists(signalPath)) return;
            File.Copy(signalPath, tmp, true);
            dataGridView2.Columns.Clear();
            dataGridView2.DataSource = null;


            dataGridView2.Font = new Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView2.DefaultCellStyle.Font = new Font("Arial", 10);
            dataGridView2.ColumnCount = 35;
            dataGridView2.Columns[0].Name = "Path";
            dataGridView2.Columns[1].Name = "Config";

            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

            while (!reader.EndOfStream)
            {
                var line = reader.ReadLine();
                var values = line.Split(',');
                dataGridView2.Rows.Add(values);
            }
            dataGridView2.CurrentCell = dataGridView2.Rows[dataGridView2.Rows.Count - 2].Cells[0];
        }
        
        private string RFCparse(string sigPath)
        {
            string file = textBox1.Text;
            string getPA = "";
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(file);
            XmlNodeList elemList = xmlDoc.GetElementsByTagName("sig_paths");
            //Log.ConsoleOutput(elemList[0].ChildNodes.Count.ToString());
            for (int i = 0; i < elemList[0].ChildNodes.Count; i++)
            {
                //Log.ConsoleOutput(elemList[0].ChildNodes[i].Attributes["path_id"].Value);
                if (string.Compare(elemList[0].ChildNodes[i].Attributes["path_id"].Value, sigPath) == 0)
                {
                    //String genre = elemList[i].GetElementsByTagName("Value");
                    //XmlAttribute attr = GetAttributeNode("Value");
                    
                    for (int j =0; j < elemList[0].ChildNodes[i].ChildNodes.Count; j++ )
                    {
                        
                        if (string.Compare(elemList[0].ChildNodes[i].ChildNodes[j].Name, "module_list" ) == 0)
                        {
                            for(int r = 0; r < elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes.Count; r++)
                            {
                                if (string.Compare(elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].Name, "pa") == 0)
                                {
                                    //Log.ConsoleOutput(elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].Attributes["module_id"].Value);
                                    getPA = elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].Attributes["module_id"].Value + "\n";
                                    //Log.ConsoleOutput(elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].ChildNodes.Count.ToString());
                                    for (int k = 0; k < elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].ChildNodes.Count; k++)
                                    {
                                        // Log.ConsoleOutput(elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].ChildNodes[k].InnerText);
                                        getPA = getPA + elemList[0].ChildNodes[i].ChildNodes[j].ChildNodes[r].ChildNodes[k].InnerText + " ";
                                        break;
                                    }
                                    

                                }
                            }
                        }
                    }
                    
                    
                }
            }
            return getPA;
        }

        private bool checkSignalPath(string selP)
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
                    Log.ConsoleOutput("selP=" + selP);
                    Log.ConsoleOutput("values[0]=" + values[0]);
                    Console.WriteLine("line=" + line);
                    if (string.Compare(selP, values[0]) == 0)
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
        private void button2_Click(object sender, EventArgs e)
        {
            bool ret = false;
            //MessageBox.Show(dataGridView2.CurrentRow.ToString());


            try
            {
                checkSignalPath(dataGridView2.CurrentRow.Cells[0].Value.ToString());
                LTE_debug_API rLTE_debug_API = new LTE_debug_API();
                ret = rLTE_debug_API.RadioConfig(Cmds);
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
                return;
            }
            if (!ret)
            {
                MessageBox.Show("Set Radio Config Fail!");
                return;
            }
            MessageBox.Show("Set Radio Config OK!");
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show(dataGridView1.CurrentCell.ColumnIndex.ToString());
            
        }

        private void dataGridView1_ColumnHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            string queryB = shareArea.Location_1 + comboBox3.Text + @"\cfg\QRCT\LTE_RF_debug\" + comboBox2.Text + @".csv";
            string tmp = shareArea.Location_1 + comboBox3.Text + @"\cfg\QRCT\LTE_RF_debug\tmp.csv";
          
            string selectSigPath = dataGridView1.Rows[0].Cells[e.ColumnIndex].Value.ToString();
            //MessageBox.Show(dataGridView1.Rows[0].Cells[e.ColumnIndex].Value.ToString());
            //MessageBox.Show(dataGridView1.Rows[4].Cells[e.ColumnIndex].Value.ToString());
            var RxAss = dataGridView1.Rows[4].Cells[e.ColumnIndex].Value.ToString().Split(',');
            List<string> Trans = new List<string> { };
            List<string> Line = new List<string> { };
            File.Copy(queryB, tmp, true);
            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                var values = line.Split(',');
                //TX
                if (string.Compare(dataGridView1.Rows[0].Cells[e.ColumnIndex].Value.ToString(),values[2]) == 0)
                {
                    //values.ToList().RemoveAt(0);
                    values = values.Skip(1).ToArray();
                    Trans.Add(String.Join(",", values));
                    continue;
                }
                for (int i = 0; i < RxAss.Length; i++)
                {
                    if (string.Compare(RxAss[i], values[0]) == 0)
                    {

                        values = values.Skip(1).ToArray();
                        Trans.Add(String.Join(",", values));
                        break; 
                    }
                }
            }
            string sigP = "";
            if (comboBox4.SelectedIndex == 0)
            {
                sigP = comboBox1.Text + @",3," + String.Join(",", Trans);
            }
            else
            {
                sigP = comboBox1.Text + @",7," + String.Join(",", Trans);
            }
            writeToSignalPathCfg(sigP);
            showSigPath();
        }
        private void writeToSignalPathCfg(string sigP)
        {
            string signalPath = shareArea.Location_1 + comboBox3.Text + @"\cfg\QRCT\LTE_RF_debug\signalPath.csv";
            string tmp = shareArea.Location_1 + comboBox3.Text + @"\cfg\QRCT\LTE_RF_debug\tmp.csv";
            List<string> Line = new List<string> { };
            if (File.Exists(signalPath))
            {
                File.Copy(signalPath, tmp, true);
               
                var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');
                    if (string.Compare(comboBox1.Text, values[0]) != 0)
                    {
                        Line.Add(line);
                    }
                }
            }
            Line.Add(sigP);
            File.WriteAllLines(signalPath, Line);


        }
        
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadPathItem();
            showSigPath();
        }



        private void button3_Click(object sender, EventArgs e)
        {
            bool lte = false;
            if (comboBox4.SelectedIndex == 0)
            {
                lte = true;
            }
            LTE_debug_API LTE_debug_API = new LTE_debug_API();
            LTE_debug_API.TearDown(lte);
            MessageBox.Show("Tear Down!");
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "RFC files (*.*)|*.xml";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                //MessageBox.Show(dialog.FileName);
                textBox1.Text = dialog.FileName;
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            try
            {
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.Load(textBox1.Text);
                XmlNodeList elemList = xmlDoc.GetElementsByTagName("sig_paths");
                if (elemList[0].ChildNodes.Count == 0)
                {
                    MessageBox.Show("File format error!");
                    textBox1.Text = "";
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("File format error!");
                textBox1.Text = "";
            }
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox4.SelectedIndex == 0)
            {
                load4gBandItem();
            }
            else
            {
                load5gBandItem();
            }
        }
    }
}
