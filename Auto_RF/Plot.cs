using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Runtime.InteropServices;
using Microsoft.Office.Interop.PowerPoint;

namespace Auto_RF
{
    public partial class Plot : Form
    {
        //string ReportFolder = shareArea.Location_0 + @"Report\";
        string ReportFolder = @"C:\Users\wegaw\OneDrive - Universal Global Scientific Industrial Corporation\old_D\AutoRF\Report\";
        List<TextBox> inMarker = new List<TextBox> { };
        List<TextBox> outMarker = new List<TextBox> { };
        public static int datag2count = 0;
        int datagridSelectIndex = 0;
        public Plot()
        {
            InitializeComponent();

            comboBox2.SelectedIndex = 1;
            comboBox1.SelectedIndex = 0;
            showDeptName();
            FreqText();
            showDetail();
            showDetail_full();
            InitControl();
            dataGridView1.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            dataGridView5.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView5.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            dataGridView6.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView6.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            dataGridView2.Columns[1].ReadOnly = true;
            dataGridView2.Columns[3].ReadOnly = true;
            dataGridView2.Columns[4].ReadOnly = true;
            dataGridView2.Columns[5].ReadOnly = true;

        }

        private void showDeptName()
        {
            string NameFile = ReportFolder + @"FullResult\Name.csv";

            if (File.Exists(NameFile))
            {
                var reader = new StreamReader(File.Open(NameFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                var line = reader.ReadLine();
                var values = line.Split(',');
                textBox23.Text = values[0];
                textBox24.Text = values[1];
            }
        }

        private void writeDeptName()
        {
            string NameFile = ReportFolder + @"FullResult\Name.csv";
            string[] name = new string[1];
            string tmp = textBox23.Text+","+ textBox24.Text; ;
            name[0] = tmp;
            File.WriteAllLines(NameFile, name);
            
        }
        private void showDetail_full()
        {
            string DetailFile = ReportFolder + @"FullResult\PlotDetail.csv";
            string tmp = ReportFolder + @"FullResult\tmp.csv";
            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int spliteCell = 2;//每二行換一個顏色
            int index = 0;
            string[] column = { "Topic,Author,Note,Time" };
           // Log.ConsoleOutput("Read detail file " + DetailFile);
            if (!File.Exists(DetailFile))
            {
                File.WriteAllLines(DetailFile, column);
            }
            File.Copy(DetailFile, tmp, true);
            #region 清除record表格
            dataGridView7.CancelEdit();
            dataGridView7.Columns.Clear();
            dataGridView7.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView7.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView7.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView7.ColumnCount = values0.Length;
            //dataGridView3.Columns[0].Width = 500;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView7.Columns[i].Name = values0[i];
            }

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                //AppendMsg(line);
                var values = line.Split(',');
                dataGridView7.Rows.Add(values);
            }

            foreach (DataGridViewRow dgv in dataGridView7.Rows)
            {
                if (index % spliteCell == 0)
                    dgv.DefaultCellStyle.BackColor = Color.LightGray; //改row的顏色

                index++;
            }
            reader.Close();

            GC.Collect();
        }

        private void showDetail()
        {
            string DetailFile = ReportFolder + @"PlotResult\PlotDetail.csv";
            string tmp = ReportFolder + @"PlotResult\tmp.csv";
            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int spliteCell = 2;//每二行換一個顏色
            int index = 0;
            string[] column = { "Title Name,Data_1 Name,Data_1 Note,Data_2 Name,Data_2 Note,Data_3 Name,Data_3 Note,Data_4 Name,Data_4 Note,Data_5 Name,Data_5 Note,Data Count,Time" };
            //Log.ConsoleOutput("Read detail file " + DetailFile);
            if (!File.Exists(DetailFile))
            {
                File.WriteAllLines(DetailFile, column);
            }
            File.Copy(DetailFile, tmp, true);
            #region 清除record表格
            dataGridView3.CancelEdit();
            dataGridView3.Columns.Clear();
            dataGridView3.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView3.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView3.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView3.ColumnCount = values0.Length;
            //dataGridView3.Columns[0].Width = 500;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView3.Columns[i].Name = values0[i];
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
                    dgv.DefaultCellStyle.BackColor = Color.LightGray; //改row的顏色

                index++;
            }
            reader.Close();

            GC.Collect();
        }


        private void FreqText()
        {
            inMarker = new List<TextBox> { textBox8, textBox9, textBox16, textBox14, textBox11, textBox10, textBox12 };
            outMarker = new List<TextBox> { textBox21, textBox18, textBox20, textBox15, textBox13, textBox19, textBox17 };
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                this.tabPage2.Parent = null;//隱藏
                this.tabPage1.Parent = this.tabControl1;//顯示
                this.tabPage3.Parent = this.tabControl1;//顯示
                loadProjectItem();

            }
            else
            {
                this.tabPage1.Parent = null;//隱藏
                this.tabPage3.Parent = null;//隱藏
                this.tabPage2.Parent = this.tabControl1;//顯示
            }
        }
        private void loadProjectItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox3.Items.Clear();
            this.comboBox3.Text = null;
            this.comboBox6.Items.Clear();
            this.comboBox6.Text = null;
            //Log.ConsoleOutput("Update Project");
            //搜尋 Project 下的非 cfg 資料夾

            if (Directory.Exists(shareArea.Location_1))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(shareArea.Location_1, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(shareArea.Location_1.Length);
                    if (!string.Equals(str, "cfg"))
                    {
                        this.comboBox3.Items.Add(str);
                        this.comboBox6.Items.Add(str);
                    }
                    //Log.ConsoleOutput(dirP.ToString());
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
                textBox1.Enabled = false;
                textBox2.Enabled = false;
                textBox22.Enabled = false;
                button2.Enabled = false;
            }
            else
            {
                textBox1.Enabled = true;
                textBox2.Enabled = true;
                textBox22.Enabled = true;
                button2.Enabled = true;
            }
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.RowCount > 5)
            {
                MessageBox.Show("Maximum support 5 items.");
                return;
            }
            string[] row = new string[] { "", "", "", "", "", "" };
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            if (textBox2.Text == "")
            {
                MessageBox.Show("Please input Line Name.");
                return;
            }

            if (textBox1.Text == "")
            {
                MessageBox.Show("Please select s2p file.");
                return;
            }
            row[0] = textBox2.Text;
            row[1] = textBox1.Text;
            row[2] = textBox22.Text;
            var values = gets2pinfo(textBox1.Text).Split(',');
            if (string.Compare(values[0], "DB") != 0)
            {
                MessageBox.Show(values[0] + " format is not supported.");
                return;
            }
            for (int i = 0; i < 3; i++)
            {
                row[i + 3] = values[i];
            }
            dataGridView2.Rows.Add(row);
            datag2count = dataGridView2.RowCount - 1;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView2.Rows.RemoveAt(this.dataGridView2.SelectedRows[0].Index);
            }
            catch
            {

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                SelectData rSelectData = new SelectData();
                rSelectData.Show();
            }
            else
            {
                OpenFileDialog dialog = new OpenFileDialog();
                dialog.Title = "Select file";
                dialog.InitialDirectory = ".\\";
                dialog.Filter = "S2P files (*.*)|*.s2p";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    //MessageBox.Show(dialog.FileName);
                    textBox1.Text = dialog.FileName;
                }
            }
        }

        private void Plot_Activated(object sender, EventArgs e)
        {
            Console.WriteLine("SelectData.SelectItem.Count=" + SelectData.SelectItem.Count);
            try
            {
                if (SelectData.SelectItem.Count != 0)
                {
                    if (dataGridView2.RowCount == 1)
                    {
                        textBox3.Text = SelectData.band;
                        readProjFre(SelectData.project, SelectData.band);
                        loadFreqTable();
                    }
                    SelectData.band = "";
                    SelectData.project = "";


                    for (int i = 0; i < SelectData.SelectItem.Count; i++)
                    {
                        var row = SelectData.SelectItem[i].Split(',');
                        dataGridView2.Rows.Add(row);
                    }
                    SelectData.SelectItem.Clear();

                    this.BringToFront();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            /*
        if (SelectData.MeasDir != "")
        {
            textBox1.Text = SelectData.MeasDir;
            if (MessageBox.Show("Import frequency? \nProkect: " + SelectData.project+"\nBand:  " + SelectData.band, "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                readProjFre(SelectData.project, SelectData.band);
                loadFreqTable();

            }
            if (dataGridView2.RowCount == 1)
            {
                textBox3.Text = SelectData.band;
            }
            textBox2.Text = "Data - " + Path.GetFileNameWithoutExtension(SelectData.MeasDir);
            SelectData.band = "";
            SelectData.project = "";
            SelectData.MeasDir = "";
            this.BringToFront();
        }*/
        }

        private void readProjFre(string project, string band)
        {
            string freqF = "";

            if (File.Exists(shareArea.Location_1 + project + @"\cfg\FreqTable\Project_Freq.csv"))
            {
                freqF = shareArea.Location_1 + project + @"\cfg\FreqTable\Project_Freq.csv";
            }
            else
            {
                freqF = shareArea.Location_1 + project + @"\cfg\FreqTable\Customization_Freq.csv";
            }
            var reader = new StreamReader(File.OpenRead(freqF));
            var line = reader.ReadLine();
            shareArea.InbandMarker.Clear();
            shareArea.OutbandMarker.Clear();
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                var freq = line.Split(',');
                if (band.Contains(freq[0]))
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
        }

        private void loadFreqTable()
        {
            textBox4.Text = shareArea.InbandStartFreq;
            textBox5.Text = shareArea.InbandEndFreq;
            textBox6.Text = shareArea.OutbandStartFreq;
            textBox7.Text = shareArea.OutbandEndFreq;
            for (int i = 0; i < shareArea.InbandMarker.Count; i++)
            {
                inMarker[i].Text = shareArea.InbandMarker[i];
            }
            for (int i = 0; i < shareArea.OutbandMarker.Count; i++)
            {
                outMarker[i].Text = shareArea.OutbandMarker[i];
            }
        }

        private void dataGridView3_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            string picFile = ReportFolder + @"PlotResult\" + dataGridView3.CurrentCell.RowIndex + @"\image.jpg";
            string tableFile = ReportFolder + @"PlotResult\" + dataGridView3.CurrentCell.RowIndex + @"\MarkerValue.csv";
            //Log.ConsoleOutput(@"Image File: " + picFile);
            try
            {
                this.pictureBox1.Image = Image.FromFile(picFile);
                //picFile = dProject_in + @"TX\" + nPath + @"\" + dataGridView1.CurrentCell.RowIndex + @".png";
                showMarkerTable(tableFile);
            }
            catch
            {

            }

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
                Log.ConsoleOutput(DetailFile + " not found!");
                return;
            }

            #region 清除record表格
            dataGridView4.CancelEdit();
            dataGridView4.Columns.Clear();
            dataGridView4.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView4.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView4.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            var reader = new StreamReader(File.Open(DetailFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView4.ColumnCount = 8;
            //dataGridView3.Columns[0].Width = 500;
            dataGridView4.Columns[0].Name = "";
            for (int i = 1; i < dataGridView4.ColumnCount; i++)
            {
                dataGridView4.Columns[i].Name = "M" + i.ToString();
            }

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                //AppendMsg(line);
                var values = line.Split(',');
                dataGridView4.Rows.Add(values);
            }

            foreach (DataGridViewRow dgv in dataGridView4.Rows)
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

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {
            if (dataGridView3.CurrentCell.RowIndex > dataGridView3.RowCount - 2)
            {
                BigPlot.index = dataGridView3.RowCount - 2;
            }
            else
            {
                BigPlot.index = dataGridView3.CurrentCell.RowIndex;
            }
            if (dataGridView3.RowCount - 2 > 0)
            {
                BigPlot.max = dataGridView3.RowCount - 2;
            }
            else
            {
                BigPlot.max = 0;
            }
            BigPlot rBigPlot = new BigPlot();
            rBigPlot.Show();
        }

        private void dataGridView3_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                datagridSelectIndex = dataGridView3.CurrentCell.RowIndex;
                System.Drawing.Point p = MousePosition;
                contextMenuStrip1.Show(p);
            }
        }

        private void loadFrequencyToolStripMenuItem_Click(object sender, EventArgs e)
        {
            loadsFreq();
        }
        private void loadsFreq()
        {
            try
            {
                string MarkerTable = ReportFolder + @"PlotResult\" + datagridSelectIndex.ToString() + @"\Input\marker.csv";
                var reader = new StreamReader(File.Open(MarkerTable, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                //title
                var line = reader.ReadLine();
                //inband
                line = reader.ReadLine();
                var freq = line.Split(',');

                shareArea.InbandMarker.Clear();
                shareArea.OutbandMarker.Clear();
                shareArea.InbandStartFreq = freq[0];
                shareArea.InbandEndFreq = freq[1];
                for (int k = 2; k < 9; k++)
                {
                    shareArea.InbandMarker.Add(freq[k]);
                }
                line = reader.ReadLine();
                freq = line.Split(',');
                shareArea.OutbandStartFreq = freq[0];
                shareArea.OutbandEndFreq = freq[1];
                for (int r = 2; r < 9; r++)
                {
                    shareArea.OutbandMarker.Add(freq[r]);
                }
                loadFreqTable();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void loadsS2plist()
        {
            try
            {
                #region 清除record表格
                //MessageBox.Show(dataGridView2.RowCount.ToString());
                if (dataGridView2.RowCount > 1)
                {
                    dataGridView2.Rows.Clear();
                    //MessageBox.Show(dataGridView2.RowCount.ToString());
                }
                #endregion 清除record表格
                string[] row = new string[] { "", "", "", "", "", "" };
                string s2pTable = ReportFolder + @"PlotResult\" + datagridSelectIndex.ToString() + @"\Input\s2pList.csv";
                var reader = new StreamReader(File.Open(s2pTable, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                while (!reader.EndOfStream)
                {
                    var line = reader.ReadLine();
                    var values = line.Split(',');

                    for (int i = 0; i < values.Length; i++)
                    {
                        row[i] = values[i];
                    }
                    for (int j = values.Length; j < 6; j++)
                    {
                        row[j] = "";
                    }
                    dataGridView2.Rows.Add(row);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void loadsPlot()
        {
            try
            {
                string plotTable = ReportFolder + @"PlotResult\" + datagridSelectIndex.ToString() + @"\Input\plot.csv";
                var reader = new StreamReader(File.Open(plotTable, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
                //title
                var line = reader.ReadLine();

                line = reader.ReadLine();
                var values = line.Split(',');
                textBox3.Text = values[0];
                if (values[1] == "1")
                {
                    checkBox1.Checked = true;
                }
                else
                {
                    checkBox1.Checked = false;
                }
                if (values[2] == "1")
                {
                    checkBox2.Checked = true;
                }
                else
                {
                    checkBox2.Checked = false;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void loadAllSettingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            loadsS2plist();
            loadsPlot();
            loadsFreq();


        }
        private bool checkFreqValid_full()
        {
            string datagridb_start = "";//DataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Value.ToString();
            string datagridb_end = "";
            string datagridg_start = "";//DataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Value.ToString();
            string datagridg_end = "";
            Double s2p_start = 0;//範圍要比較大
            Double s2p_end = 0;
            Double in_start = 0;
            Double in_end =0;
            Double user_start = 0;
            Double user_end = 0;

            for (int i = 0; i < dataGridView1.RowCount - 1; i++)
            {
                datagridb_start = dataGridView1.Rows[i].Cells[5].Value.ToString();
                datagridb_end = dataGridView1.Rows[i].Cells[6].Value.ToString();
                datagridg_start = dataGridView1.Rows[i].Cells[11].Value.ToString();
                datagridg_end = dataGridView1.Rows[i].Cells[12].Value.ToString();
                in_start = Double.Parse(dataGridView5.Rows[i].Cells[7].Value.ToString());
                in_end = Double.Parse(dataGridView5.Rows[i].Cells[8].Value.ToString());
                user_start = Double.Parse(dataGridView5.Rows[i].Cells[16].Value.ToString());
                user_end = Double.Parse(dataGridView5.Rows[i].Cells[17].Value.ToString());
                s2p_start = Double.Parse(datagridb_start);
                s2p_end = Double.Parse(datagridb_end);
                if (s2p_start > user_start || s2p_end < user_end)
                {
                    MessageBox.Show("[" + dataGridView1.Rows[i].Cells[0].Value.ToString() + "] item frequency not support.\nS2P Support : [" + datagridb_start + ", " + datagridb_end + "]\nOut band : [" + dataGridView5.Rows[i].Cells[16].Value.ToString() + ", " + dataGridView5.Rows[i].Cells[17].Value.ToString() + "]");
                    return false;
                }
                s2p_start = Double.Parse(datagridg_start);
                s2p_end = Double.Parse(datagridg_end);
                if (s2p_start > user_start || s2p_end < user_end)
                {
                    MessageBox.Show("[" + dataGridView1.Rows[i].Cells[0].Value.ToString() + "] item frequency not support.\nS2P Support : [" + datagridg_start + ", " + datagridg_end + "]\nOut band : [" + dataGridView5.Rows[i].Cells[16].Value.ToString() + ", " + dataGridView5.Rows[i].Cells[17].Value.ToString() + "]");
                    return false;
                }
            }
            for (int i = 0; i < dataGridView5.RowCount - 1; i++)
            {
                for (int j = 0; j < 6; j++)
                {
                    string marker = dataGridView5.Rows[i].Cells[1 + j].Value.ToString();
                    if (marker != "")
                    {
                        if (Double.Parse(marker) < Double.Parse(dataGridView5.Rows[i].Cells[7].Value.ToString()) || Double.Parse(inMarker[j].Text) > Double.Parse(dataGridView5.Rows[i].Cells[8].Value.ToString()))
                        {
                            MessageBox.Show("In band marker out of range. [" + marker + "]\nIn band : [" + dataGridView5.Rows[i].Cells[7].Value.ToString() + ", " + dataGridView5.Rows[i].Cells[8].Value.ToString() + "]");
                            return false;
                        }
                    }
                }
                for (int j = 0; j < 7; j++)
                {
                    string marker = dataGridView5.Rows[i].Cells[9 + j].Value.ToString();
                    if (marker != "")
                    {
                        if (Double.Parse(marker) < Double.Parse(dataGridView5.Rows[i].Cells[16].Value.ToString()) || Double.Parse(marker) > Double.Parse(dataGridView5.Rows[i].Cells[17].Value.ToString()))
                        {
                            MessageBox.Show("Out band marker out of range. [" + marker + "]\nOut band : [" + dataGridView5.Rows[i].Cells[16].Value.ToString() + ", " + dataGridView5.Rows[i].Cells[17].Value.ToString() + "]");
                            return false;
                        }
                    }
                }
            }
            return true;
        }
        private bool checkFreqValid()
        {
            string datagrid_start = "";//DataGridView1.Rows[e.RowIndex].Cells[e.ColumnIndex + 1].Value.ToString();
            string datagrid_end = "";
            Double s2p_start = 0;//範圍要比較大
            Double s2p_end = 0;
            Double in_start = Double.Parse(textBox4.Text);
            Double in_end = Double.Parse(textBox5.Text);
            Double user_start = Double.Parse(textBox6.Text);
            Double user_end = Double.Parse(textBox7.Text);
            try
            {
                for (int i = 0; i < dataGridView2.RowCount - 1; i++)
                {
                    datagrid_start = dataGridView2.Rows[i].Cells[4].Value.ToString();
                    datagrid_end = dataGridView2.Rows[i].Cells[5].Value.ToString();
                    s2p_start = Double.Parse(datagrid_start);
                    s2p_end = Double.Parse(datagrid_end);
                    if (s2p_start > user_start || s2p_end < user_end)
                    {
                        MessageBox.Show("[" + dataGridView2.Rows[i].Cells[0].Value.ToString() + "] item frequency not support.\nS2P Support : [" + datagrid_start + ", " + datagrid_end + "]\nOut band : [" + textBox6.Text + ", " + textBox7.Text + "]");
                        return false;
                    }
                }
                for (int j = 0; j < inMarker.Count; j++)
                {
                    if (inMarker[j].Text != "")
                    {
                        if (Double.Parse(inMarker[j].Text) < in_start || Double.Parse(inMarker[j].Text) > in_end)
                        {
                            MessageBox.Show("In band marker out of range. [" + inMarker[j].Text + "]\nIn band : [" + textBox4.Text + ", " + textBox5.Text + "]");
                            return false;
                        }
                    }
                }
                for (int j = 0; j < outMarker.Count; j++)
                {
                    if (outMarker[j].Text != "")
                    {
                        if (Double.Parse(outMarker[j].Text) < user_start || Double.Parse(outMarker[j].Text) > user_end)
                        {
                            MessageBox.Show("Out band marker out of range. [" + outMarker[j].Text + "]\nOut band : [" + textBox6.Text + ", " + textBox7.Text + "]");
                            return false;
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return false;
            }
            return true;
        }
        BackgroundWorker backgroundWorker1 = new BackgroundWorker();
        BackgroundWorker FullReportWorker1 = new BackgroundWorker();
        BackgroundWorker PptxWorker1 = new BackgroundWorker();
        private void InitControl()
        {
            try
            {
                backgroundWorker1.WorkerReportsProgress = true;
                backgroundWorker1.WorkerSupportsCancellation = true;
                backgroundWorker1.DoWork += BackgroundWorker1_DoWork;
                backgroundWorker1.RunWorkerCompleted += BackgroundWorker1_RunWorkerCompleted;
                backgroundWorker1.ProgressChanged += BackgroundWorker1_ProgressChanged;

                FullReportWorker1.WorkerReportsProgress = true;
                FullReportWorker1.WorkerSupportsCancellation = true;
                FullReportWorker1.DoWork += FullReportWorker1_DoWork;
                FullReportWorker1.RunWorkerCompleted += FullReportWorker1_RunWorkerCompleted;
                FullReportWorker1.ProgressChanged += FullReportWorker1_ProgressChanged;

                PptxWorker1.WorkerReportsProgress = true;
                PptxWorker1.WorkerSupportsCancellation = true;
                PptxWorker1.DoWork += PptxWorker1_DoWork;
                PptxWorker1.RunWorkerCompleted += PptxWorker1_RunWorkerCompleted;
                PptxWorker1.ProgressChanged += PptxWorker1_ProgressChanged;

            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message + " : " + ex.ToString());
            }
        }

        private void PptxWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                UpdateUI(true);
                
                BackgroundWorker worker = sender as BackgroundWorker;
                runEXE_full("genPPT.exe", "Root__Matching " + textBox25.Text);
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message + " : " + ex.ToString());
                UpdateUI(false);
            }

        }

        private void PptxWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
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
                
                writeResultDetail_full();
                showDetail_full();
                dataGridView7.CurrentCell = dataGridView7.Rows[dataGridView7.RowCount - 2].Cells[0];
                //建立 PowerPoint application instance
                

                
                //關閉 PowerPoint 檔
                //pptSlide.Close();
                //結束 PowerPoint
                //appPPT.Quit();

                //MessageBox.Show("Done");
                
               //while(true)
               //{
               //    if (File.Exists(textBox25.Text))
               //    {
               //        Microsoft.Office.Interop.PowerPoint.Application appPPT = new Microsoft.Office.Interop.PowerPoint.Application();
               //        //開啟 PowerPoint 檔案
               //        var pptSlide = appPPT.Presentations.Open(textBox25.Text);
               //
               //        //匯出為 pdf
               //        string targetpdf = @"D:\AutoRF\Report\FullResult\" + (dataGridView7.RowCount - 1).ToString() + @".pdf";
               //        pptSlide.ExportAsFixedFormat(targetpdf, PpFixedFormatType.ppFixedFormatTypePDF);
               //        //MessageBox.Show(textBox25.Text);
               //        toolStripProgressBar1.Value = 10;
               //        Form1 top = new Form1();
               //        top.RecordUseCount(comboBox3.Text, "fullreport-" + (dataGridView1.RowCount - 1).ToString());
               //        return;
               //    }
               //}
               
            }

            UpdateUI(false);
        }

        private void PptxWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //MessageBox.Show(e.ProgressPercentage.ToString());

            //worker.ReportProgress(percentComplete);
            this.Invoke((MethodInvoker)delegate
            {
                for (int i = 0; i < 10; i++)
               {
                    toolStripProgressBar1.Value = i;
                    Thread.Sleep(500);
                    Console.WriteLine("P:" + toolStripProgressBar1.Value);
                }
                //toolStripProgressBar1.Value = e.ProgressPercentage;
                
            });

            //toolStripProgressBar2.Value = e.ProgressPercentage;
            //AppendMsg(__Function() + " - Processing...");
        }
        private void FullReportWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                UpdateUI(true);

                //BackgroundWorker worker = sender as BackgroundWorker;
                runEXE_full("report.exe", "");
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message + " : " + ex.ToString());
                UpdateUI(false);
            }

        }

        private void FullReportWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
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
                Log.ConsoleOutput("PPT is generating...");

                toolStripProgressBar1.Value = 10;

                toolStripProgressBar1.Step = 1;
                toolStripProgressBar1.Value = 0;
                toolStripProgressBar1.Maximum = 10;
                PptxWorker1.RunWorkerAsync();

                PptxWorker1.ReportProgress(1);
            }

            UpdateUI(false);
        }

        private void FullReportWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //MessageBox.Show(e.ProgressPercentage.ToString());

            //worker.ReportProgress(percentComplete);
            this.Invoke((MethodInvoker)delegate
            {
                for (int i = 0; i < 10; i++)
                {
                    toolStripProgressBar1.Value = i;
                    Thread.Sleep(1000);
                    Console.WriteLine(toolStripProgressBar1.Value);
                }
                //toolStripProgressBar1.Value = e.ProgressPercentage;
                
            });

            //toolStripProgressBar2.Value = e.ProgressPercentage;
            //AppendMsg(__Function() + " - Processing...");
        }
        public void runEXE_full(string filename, string tmp)
        {
            Process p = new Process();
            string runFile = "";
            //Global.EXEworkingPath = @"D:\AutoRF\Report\Generator\MultiPlot\multiPlot.exe";
            runFile = @"D:\AutoRF\Report\Generator\MatchingReport\" + filename;
            Console.WriteLine("run " + runFile + " " + tmp);
            p.StartInfo.WorkingDirectory = @"D:\AutoRF\Report\Generator\MatchingReport\";

            p.StartInfo.FileName = runFile;

            p.StartInfo.Arguments = tmp;

            p.Start();

            p.WaitForExit();
        }
        private void BackgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                UpdateUI(true);

                //BackgroundWorker worker = sender as BackgroundWorker;
                runEXE("", "");
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message + " : " + ex.ToString());
                UpdateUI(false);
            }

        }

        private void BackgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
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
                MessageBox.Show("Done");
                writeResultDetail();
                MoveImageInput();
                showDetail();
                dataGridView3.CurrentCell = dataGridView3.Rows[dataGridView3.RowCount - 2].Cells[0];
                Form1 top = new Form1();
                top.RecordUseCount("", "plot");
            }

            UpdateUI(false);
        }

        private void MoveImageInput()
        {
            string newFolder = @"D:\AutoRF\Report\PlotResult\" + (dataGridView3.RowCount - 1).ToString() + @"\";
            string genInput = @"D:\AutoRF\Report\Generator\MultiPlot\Input\";
            string genOutput = @"D:\AutoRF\Report\Generator\MultiPlot\Output\";
            string newInput = newFolder + @"\Input\";
            if (Directory.Exists(newFolder))
            {
                Directory.Delete(newFolder, true);
            }
            Directory.CreateDirectory(newFolder);
            Directory.CreateDirectory(newInput);
            File.Copy(genInput + @"color.csv", newInput + @"color.csv");
            File.Copy(genInput + @"marker.csv", newInput + @"marker.csv");
            File.Copy(genInput + @"plot.csv", newInput + @"plot.csv");
            File.Copy(genInput + @"s2pList.csv", newInput + @"s2pList.csv");
            File.Copy(genOutput + @"image.jpg", newFolder + @"image.jpg");
            File.Copy(genOutput + @"MarkerValue.csv", newFolder + @"MarkerValue.csv");
            File.Delete(genOutput + @"image.jpg");
            File.Delete(genOutput + @"MarkerValue.csv");
        }
        private void writeResultDetail_full()
        {
            string DetailFile = ReportFolder + @"FullResult\PlotDetail.csv";
            List<string> tmp = new List<string> { };
            List<string> item = new List<string> { };
            string newline = "";
            var reader = new StreamReader(File.Open(DetailFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                tmp.Add(line);
            }
            reader.Close();
            item.Add(textBox28.Text);
            item.Add(textBox23.Text + @"/" + textBox24.Text);
            item.Add(textBox27.Text);
            DateTime myDate = DateTime.Now;
            item.Add(myDate.ToString("yyyy-MM-dd HH:mm:ss "));
            newline = String.Join(",", item);
            tmp.Add(newline);
            File.WriteAllLines(DetailFile, tmp);
        }
        private void writeResultDetail()
        {
            string DetailFile = ReportFolder + @"PlotResult\PlotDetail.csv";
            List<string> tmp = new List<string> { };
            List<string> item = new List<string> { };
            string newline = "";
            var reader = new StreamReader(File.Open(DetailFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                tmp.Add(line);
            }
            reader.Close();
            item.Add(textBox3.Text);
            for (int i = 0; i < dataGridView2.RowCount - 1; i++)
            {
                item.Add(dataGridView2.Rows[i].Cells[0].Value.ToString());
                item.Add(dataGridView2.Rows[i].Cells[2].Value.ToString());
            }
            //空格要補滿
            for (int j = dataGridView2.RowCount - 1; j < 5; j++)
            {
                item.Add("");
                item.Add("");
            }
            item.Add((dataGridView2.RowCount - 1).ToString());
            DateTime myDate = DateTime.Now;
            item.Add(myDate.ToString("yyyy-MM-dd HH:mm:ss "));
            newline = String.Join(",", item);
            tmp.Add(newline);
            File.WriteAllLines(DetailFile, tmp);
        }
        private void UpdateUI(bool treeRunning)
        {

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new MethodInvoker(delegate { UpdateUI(treeRunning); }));
                return;
            }


            toolStripButton1.Enabled = !treeRunning;



        }
        private void BackgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //MessageBox.Show(e.ProgressPercentage.ToString());

            //worker.ReportProgress(percentComplete);
            this.Invoke((MethodInvoker)delegate
            {
                for (int i = 0; i < 10; i++)
                {
                    toolStripProgressBar1.Value = i;
                    Thread.Sleep(1000);
                }
                toolStripProgressBar1.Value = e.ProgressPercentage;
            });

            //toolStripProgressBar2.Value = e.ProgressPercentage;
            //AppendMsg(__Function() + " - Processing...");
        }
        public void runEXE(string filename, string tmp)
        {
            Process p = new Process();
            string runFile = "";
            //Global.EXEworkingPath = @"D:\AutoRF\Report\Generator\MultiPlot\multiPlot.exe";
            runFile = @"D:\AutoRF\Report\Generator\MultiPlot\multiPlot.exe";
            p.StartInfo.WorkingDirectory = @"D:\AutoRF\Report\Generator\MultiPlot\";

            p.StartInfo.FileName = runFile;

            p.StartInfo.Arguments = tmp;

            p.Start();

            p.WaitForExit();
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (comboBox2.SelectedIndex == 0)
            {
                if (dataGridView1.RowCount < 2)
                {
                    MessageBox.Show("Please Add Path Info.");
                    return;

                }
                //if (!checkFreqValid_full()) return;
                writeDeptName();
                try
                {
                    writeInputCfg_full();
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                    return;
                }
                
                toolStripProgressBar1.Step = 1;
                toolStripProgressBar1.Value = 0;
                toolStripProgressBar1.Maximum = 10;

                FullReportWorker1.RunWorkerAsync();

                FullReportWorker1.ReportProgress(1);
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                if (textBox3.Text == "")
                {
                    MessageBox.Show("Title Name need input.");
                    return;
                }
                if (textBox4.Text == "" || textBox5.Text == "" || textBox6.Text == "" || textBox7.Text == "")
                {
                    MessageBox.Show("Frequency Range need input.");
                    return;
                }
                if (dataGridView2.RowCount < 2)
                {
                    MessageBox.Show("Please Add Data.");
                    return;

                }
                if (!checkFreqValid()) return;
                writeInputCfg();
                toolStripProgressBar1.Step = 1;
                toolStripProgressBar1.Value = 0;
                toolStripProgressBar1.Maximum = 10;

                backgroundWorker1.RunWorkerAsync();

                backgroundWorker1.ReportProgress(10);
                //UpdateUI(true);
            }
        }

        private void writeInputCfg_full()
        {
            string inputFolder = @"D:\AutoRF\Report\Generator\MatchingReport\Input\";
            string Marker = inputFolder + @"freq.csv";
            string S2pList = inputFolder + @"PathInfo.csv";
            string Diagram = inputFolder + @"diagram.csv";
            string Topic = inputFolder + @"Info.txt";
            string[] tItem = new string[5];
            tItem[0] = "Project:" + textBox28.Text;
            tItem[1] = "UserName:" + textBox24.Text;
            tItem[2] = "UserDepartment:" + textBox23.Text;
            DateTime myDate = DateTime.Now;
            tItem[3] = "Date:" + myDate.ToString("yyyy/MM/dd ");
            tItem[4] = "Format:PPT";
            File.WriteAllLines(Topic, tItem);
            List <DataGridView> Table = new List<DataGridView> { dataGridView1, dataGridView5, dataGridView6 };
            List<string> files = new List<string> { S2pList, Marker, Diagram };
            List<string> sw = new List<string> { };
            string strLine = "";
            try
            {
                for (int i = 0; i < Table.Count; i++)
                {
                    sw.Clear();
                    if (File.Exists(files[i]))
                    {
                        File.Delete(files[i]);
                    }

                    for (int j = 0; j < Table[i].Rows.Count; j++)
                    {
                        strLine = "";
                        int colCount = Table[i].Columns.Count;
                        for (int k = 0; k < colCount; k++)
                        {
                            if (k > 0 && k < colCount)
                                strLine += ",";
                            if (Table[i].Rows[j].Cells[k].Value == null)
                                strLine += "";
                            else
                            {
                                string cell = Table[i].Rows[j].Cells[k].Value.ToString().Trim();
                                //防止裡面含有特殊符號
                                cell = cell.Replace("\"", "\"\"");
                                cell = "\"" + cell + "\"";
                                strLine += cell;
                            }
                        }
                        sw.Add(strLine);
                    }
                    File.WriteAllLines(files[i], sw);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }

        }

        private void writeInputCfg()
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
            item.Add(textBox3.Text);
            if (checkBox1.Checked)
                item.Add("1");
            else
                item.Add("0");
            if (checkBox2.Checked)
                item.Add("1");
            else
                item.Add("0");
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
            item.Add(textBox4.Text);
            item.Add(textBox5.Text);
            for (int i = 0; i < inMarker.Count; i++)
            {
                item.Add(inMarker[i].Text);
            }
            item.Add("");
            item.Add("");
            item.Add("");
            line = String.Join(",", item);
            tmp.Add(line);
            //out band
            item.Clear();
            item.Add(textBox6.Text);
            item.Add(textBox7.Text);
            for (int i = 0; i < outMarker.Count; i++)
            {
                item.Add(outMarker[i].Text);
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
            for (int j = 0; j < dataGridView2.RowCount - 1; j++)
            {
                item.Clear();
                for (int i = 0; i < 6; i++)
                {
                    item.Add(dataGridView2.Rows[j].Cells[i].Value.ToString());
                }
                line = String.Join(",", item);
                tmp.Add(line);
            }
            File.WriteAllLines(S2pList, tmp);
        }

        public static string gets2pinfo(string plotTable)
        {
            Double unit = 0;
            string tmp = "";
            var reader = new StreamReader(File.Open(plotTable, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            //title
            bool firstFind = false;
            string firstFreq = "";
            string lastFreq = "";
            var line = "";
            try
            {
                while (!reader.EndOfStream)
                {
                    line = reader.ReadLine();
                    if (line == "") continue;
                    if (line.Contains('!') || line.Contains('#'))
                    {
                        if (line.ToLower().Contains("kHz".ToLower()))
                        {
                            unit = 1000;
                        }
                        else if (line.ToLower().Contains("MHz".ToLower()))
                        {
                            unit = 1;
                        }
                        else if (line.ToLower().Contains("GHz".ToLower()))
                        {
                            unit = 0.001;
                        }
                        else
                        {
                            unit = 1000000;
                        }
                        if (line.ToLower().Contains("DB".ToLower()))
                        {
                            tmp = @"DB,";
                        }
                        else if (line.ToLower().Contains("MA".ToLower()))
                        {
                            tmp = @"MA,";
                        }
                        else if (line.ToLower().Contains("RI".ToLower()))
                        {
                            tmp = @"RI,";
                        }
                    }
                    else
                    {
                        
                        if (firstFind == false)
                        {
                            line = line.Replace("\t", "  ");
                            Console.WriteLine("line" + line);
                            Console.WriteLine("firstFreq_null index" + line.IndexOf("  "));
                            firstFreq = line.Substring(0, line.IndexOf("  "));

                            Console.WriteLine("firstFreq" + firstFreq);
                            firstFind = true;
                        }
                        if (line != "")
                        {
                            line = line.Replace("\t", "  ");
                            Console.WriteLine("line" + line);
                            Console.WriteLine("lastFreq_null index" + line.IndexOf("  "));
                            lastFreq = line.Substring(0, line.IndexOf("  "));
                        }
                    }

                }

                //Console.WriteLine("line" + line);
                Console.WriteLine("lastFreq" + lastFreq);
                firstFreq = (float.Parse(firstFreq) / unit).ToString();
                lastFreq = (float.Parse(lastFreq) / unit).ToString();
                tmp = tmp + firstFreq + @"," + lastFreq;
                return tmp;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return ",,";
            }
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadVersionItem(comboBox3, comboBox4);
            textBox28.Text = comboBox3.Text + @" R.L./I.L./Smith Analysis";
        }
        private void loadVersionItem(ComboBox Project, ComboBox Version)
        {
            try
            {
                List<string> dirP;
                string str;
                string ProjectDir = shareArea.Location_1 + Project.Text + @"\";
                Version.Items.Clear();
                Version.Text = null;

                //Version.Items.Add(initialVersionName(Project.Text));

                if (Directory.Exists(ProjectDir))
                {
                    dirP = new List<string>(
                        Directory.EnumerateDirectories(ProjectDir, "**", SearchOption.TopDirectoryOnly));
                    foreach (var item in dirP)
                    {
                        str = item.Substring(ProjectDir.Length);
                        if (string.Equals(str, "New"))
                            Directory.Delete(item, true);
                        if (!string.Equals(str, "cfg") && !string.Equals(str, "New") && !string.Equals(str, "InBand") && !string.Equals(str, "OutOfBand"))
                            Version.Items.Add(str);
                    }
                }
                else
                {
                    Log.ConsoleOutput("Project Folder is not found!");
                }

                dirP = null;
                GC.Collect();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
        }


        private string initialVersionName(string project)
        {
            List<string> dirP;
            string ProjectDir = shareArea.Location_1 + project + @"\InBand\";
            string str;
            string csvFile = "";
            string tmp = "";
            dirP = new List<string>(
                    Directory.EnumerateDirectories(ProjectDir, "**", SearchOption.TopDirectoryOnly));
            foreach (var item in dirP)
            {
                str = item.Substring(ProjectDir.Length);

                if (!string.Equals(str, "TX"))//filter TX folder
                {
                    csvFile = item + @"\" + str + @".csv";
                    tmp = item + @"\tmp.csv";
                    break;
                }
            }
            File.Copy(csvFile, tmp, true);
            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.Delete));
            var line = reader.ReadLine();
            line = reader.ReadLine();
            line = reader.ReadLine();
            string InitialVersion = line.Split(',')[0];
            File.Delete(tmp);
            return InitialVersion;
        }

        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadVersionItem(comboBox6, comboBox5);
        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {
            showPathChecklist();
           
        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            showPathChecklist();
            
        }

        private void showPathChecklist()
        {
            if (comboBox4.Text == "") return;
            if (comboBox5.Text == "") return;
            string blueDir = shareArea.Location_1 + comboBox3.Text + @"\" + comboBox4.Text + @"\";
            string greenDir = shareArea.Location_1 + comboBox6.Text + @"\" + comboBox5.Text + @"\";
            Log.ConsoleOutput("blueDir=" + blueDir);
            Log.ConsoleOutput("greenDir=" + greenDir);
            if (!Directory.Exists(blueDir)) return;
            if (!Directory.Exists(greenDir)) return;
            List<string> dirB;
            List<string> dirG;
            checkedListBox1.Items.Clear();
            try
            {
                dirB = new List<string>(
                        Directory.EnumerateFiles(blueDir, "**_MPN.csv", SearchOption.AllDirectories));
                dirG = new List<string>(
                        Directory.EnumerateFiles(greenDir, "**_MPN.csv", SearchOption.AllDirectories));
                for (int i = 0; i < dirB.Count; i++)
                {
                    dirB[i] = Path.GetFileName(dirB[i]).Replace("_MPN", "");
                    Log.ConsoleOutput("dirB[i]=" + dirB[i]);
                }
                foreach (var item in dirG)
                {
                    string fileName = Path.GetFileName(item).Replace("_MPN", "");
                    Log.ConsoleOutput("fileName=" + fileName);
                    if (dirB.Contains(fileName))
                    {
                        fileName = fileName.Substring(0, fileName.Length - 4);
                        checkedListBox1.Items.Add(fileName.Replace('_', '-'));
                    }
                }
                for (int i = 0; i < checkedListBox1.Items.Count; i++)
                {
                    checkedListBox1.SetItemChecked(i, true);
                }
                checkBox3.Checked = true;
                dirB.Clear();
                dirB = null;
                dirG.Clear();
                dirG = null;
                GC.Collect();
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.ToString());
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.CheckState == CheckState.Checked)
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

        private void button4_Click(object sender, EventArgs e)
        {
            addPathInfo();

            //showFullInfoTable();
        }
        private void getFreq()
        {

        }
        private void addPathInfo()
        {
            string blueDir = shareArea.Location_1 + comboBox3.Text + @"\" + comboBox4.Text + @"\";
            string greenDir = shareArea.Location_1 + comboBox6.Text + @"\" + comboBox5.Text + @"\";
            string[] row = new string[] { "", "", "", "", "", "", "", "", "", "", "", "", "" };
            string[] Imagerow = new string[] { "", "", ""};
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;

            for (int i = 0; i <= (checkedListBox1.Items.Count - 1); i++)
            {
                if (checkedListBox1.GetItemChecked(i))
                {
                    //add s2p, csv
                    row[0] = checkedListBox1.Items[i].ToString().Replace('-', '_');
                    row[1] = "Default Value";
                    row[2] = getIndex(blueDir, checkedListBox1.Items[i].ToString().Replace('-', '_'));
                    row[3] = blueDir + checkedListBox1.Items[i].ToString().Replace('-', '_') + @".s2p";
                    row[4] = blueDir + checkedListBox1.Items[i].ToString().Replace('-', '_') + @".csv";
                    Log.ConsoleOutput("row[3]:" + row[3]);
                    var values = gets2pinfo(row[3]).Split(',');
                    if (string.Compare(values[0], "DB") != 0)
                    {
                        MessageBox.Show(row[3] + " -->" + values[0] + " format is not supported.");
                        return;
                    }
                    row[5] = values[1];
                    row[6] = values[2];
                    row[7] = "Measurement";
                    row[8] = getIndex(greenDir, checkedListBox1.Items[i].ToString().Replace('-', '_'));
                    row[9] = greenDir + checkedListBox1.Items[i].ToString().Replace('-', '_') + @".s2p";
                    row[10] = greenDir + checkedListBox1.Items[i].ToString().Replace('-', '_') + @".csv";
                    Log.ConsoleOutput("row[9]:" + row[9]);
                    values = gets2pinfo(row[9]).Split(',');
                    if (string.Compare(values[0], "DB") != 0)
                    {
                        MessageBox.Show(row[9] + " -->" +values[0] + " format is not supported.");
                        return;
                    }
                    row[11] = values[1];
                    row[12] = values[2];
                    dataGridView1.Rows.Add(row);
                    //add freq
                    dataGridView5.Rows.Add(addFreq(comboBox3.Text, checkedListBox1.Items[i].ToString().Replace('-', '_')));

                    //add image
                    Imagerow[0] = addSche(0, checkedListBox1.Items[i].ToString().Replace('-', '_'));
                    Imagerow[1] = addSche(1, checkedListBox1.Items[i].ToString().Replace('-', '_'));
                    Imagerow[2] = addSche(2, checkedListBox1.Items[i].ToString().Replace('-', '_'));
                    dataGridView6.Rows.Add(Imagerow);
                }
            }
            
        }
        //0, schematic
        //1, block diagram
        //2, load pull
        private string addSche(int type, string path)
        {
            string images = "";
            if (type == 0)
            {
                images = shareArea.Location_1 + comboBox3.Text + @"\cfg\circuit\";
            }
            else if (type == 1)
            {
                images = shareArea.Location_1 + comboBox3.Text + @"\cfg\blockdiagram\";
            }
            else
            {
                images = shareArea.Location_1 + comboBox3.Text + @"\cfg\loadpull\";
            }
            if (!Directory.Exists(images))
            {
                return "";
            }

            int index = 0;
            string str = "";
            List<string> dirP;
            dirP = new List<string>(
                        Directory.EnumerateFiles(images, "*.*", SearchOption.AllDirectories));
            string fileName = Path.GetFileNameWithoutExtension(dirP[0]);
            if (fileName.Split('.').Length == 2)
                index = 1;
            for (int i = 0; i < dirP.Count; i++)
            {
                fileName = Path.GetFileNameWithoutExtension(dirP[i]);
                str = fileName.Split('.')[index];
                if (path.Contains(str))
                {
                    return dirP[i];
                }
            }
            return "";
        }

        private string[] addFreq(string uploadPath, string path)
        {
            string Freq = shareArea.Location_1 + comboBox3.Text + @"\cfg\FreqTable\Customization_Freq.csv";
            Log.ConsoleOutput("Freq=" + Freq);
            Log.ConsoleOutput("path=" + path);
            var reader = new StreamReader(File.Open(Freq, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line = reader.ReadLine();
            string[] row = new string[18];
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                var values = line.Split(',');
                Log.ConsoleOutput("values[0]=" + values[0]);
                if (string.Compare(values[0], path) == 0)
                {
                    return values;
                }
            }
            return row;

        }
        private string getIndex(string uploadPath, string path)
        {
            List<string> dirP;
            string str;
            string num = "";
            dirP = new List<string>(
                    Directory.EnumerateFiles(uploadPath, "**", SearchOption.TopDirectoryOnly));

            foreach (var item in dirP)
            {

                if (string.Compare(Path.GetExtension(item), ".s2p") == 0)
                {
                    string tmp = path + "_";
                    str = Path.GetFileNameWithoutExtension(item);
                    if (item.Contains(tmp))
                    {
                        var numall = str.Split('_');
                        num = numall[numall.Length - 1];
                        
                        Log.ConsoleOutput(path + " is already selected NO. " + num);
                        return num;
                    }
                }
            }
            return "";
        }
        private void showFullInfoTable()
        {
            string DetailFile = ReportFolder + @"FullResult\PathInfo.csv"; 
            string tmp = ReportFolder + @"FullResult\tmp.csv";
            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int spliteCell = 2;//每二行換一個顏色
            int index = 0;
            Log.ConsoleOutput("Read detail file " + DetailFile);
            if (!File.Exists(DetailFile))
            {
                Log.ConsoleOutput(DetailFile + " not found!");
                return;
            }
            File.Copy(DetailFile, tmp, true);
            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView1.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new System.Drawing.Font("Arial", 10);
            var reader = new StreamReader(File.Open(tmp, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView1.ColumnCount = values0.Length;
            //dataGridView3.Columns[0].Width = 500;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0[i];
            }

            while (!reader.EndOfStream)
            {

                var line = reader.ReadLine();
                //AppendMsg(line);
                var values = line.Split(',');
                dataGridView1.Rows.Add(values);
            }

            foreach (DataGridViewRow dgv in dataGridView1.Rows)
            {
                if (index % spliteCell == 0)
                    dgv.DefaultCellStyle.BackColor = Color.LightGray; //改row的顏色

                index++;
            }
            reader.Close();

            GC.Collect();
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {
                dataGridView5.Rows.RemoveAt(dataGridView1.SelectedRows[0].Index);
            }
        }

        private void dataGridView5_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete)
            {

                dataGridView5.Rows.RemoveAt(dataGridView5.SelectedRows[0].Index);
            }
        }

        private void dataGridView6_DoubleClick(object sender, EventArgs e)
        {
            string title = "";
            int col = dataGridView6.CurrentCell.ColumnIndex;
            int row = dataGridView6.CurrentCell.RowIndex;
            if (col == 0)
            {
                title = "Select Schematic Diagram";
            }
            else if (col == 1)
            {
                title = "Select Block Diagram";
            }
            else if (col == 2)
            {
                title = "Select Load Pull Diagram";
            }

            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = title;
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "image files (*.*)|*.jpg;*.png" ;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                dataGridView6.Rows[row].Cells[col].Value = dialog.FileName;
                dataGridView6.Update();
                
                
            }
            //MessageBox.Show(dataGridView6.CurrentCell.RowIndex.ToString()+","+ dataGridView6.CurrentCell.ColumnIndex.ToString());
        }

        private void textBox1_DoubleClick(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "S2P files (*.*)|*.s2p";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                //MessageBox.Show(dialog.FileName);
                textBox1.Text = dialog.FileName;
            }
        }

        private void dataGridView7_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                string file = @"D:\AutoRF\Report\FullResult\" + (dataGridView7.CurrentCell.RowIndex + 1).ToString() + @".pdf";
                axAcroPDF1.LoadFile(file);
            }
            catch(Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            //建立 PowerPoint application instance
            Microsoft.Office.Interop.PowerPoint.Application appPPT = new Microsoft.Office.Interop.PowerPoint.Application();

            //開啟 PowerPoint 檔案
            var pptSlide = appPPT.Presentations.Open(@"D:\Wega\13.ReportGenerator\LoadPull_new\Hibiki_LG_SimMeas_WiFi_UWB_20220609_(2).pptx");

            //匯出為 pdf
            string targetpdf = @"D:\AutoRF\Report\FullResult\1.pdf";
            pptSlide.ExportAsFixedFormat(targetpdf, PpFixedFormatType.ppFixedFormatTypePDF);
            //關閉 PowerPoint 檔
            //pptSlide.Close();
            //結束 PowerPoint
           // appPPT.Quit();

        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            cleanTable();
        }

        private void cleanTable()
        {
            dataGridView1.Columns.Clear();
            dataGridView5.Columns.Clear();
            dataGridView6.Columns.Clear();
        }

        private void textBox25_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "PPT File|*.pptx";
            saveFileDialog1.Title = "Save an Power Point File";
            saveFileDialog1.ShowDialog();

            // If the file name is not an empty string open it for saving.
            if (saveFileDialog1.FileName == "")
            {
                MessageBox.Show("Please select directory.");
                return;
            }
            textBox25.Text = saveFileDialog1.FileName;
        }


    }
} 
