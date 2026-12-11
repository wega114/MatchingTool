using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace Auto_RF
{
    public partial class SelectData : Form
    {
        string dProject_in = "";
        string dProject_out = "";
        string nPath = "";
        public static string MeasDir = "";
        public static string project = "";
        public static string band = "";
        public SelectData()
        {
            InitializeComponent();
            loadProjectItem();
            dataGridView2.Columns[1].ReadOnly = true;
            dataGridView2.Columns[3].ReadOnly = true;
            dataGridView2.Columns[4].ReadOnly = true;
            dataGridView2.Columns[5].ReadOnly = true;
        }

        private void loadProjectItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox4.Items.Clear();
            this.comboBox4.Text = null;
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
                        this.comboBox4.Items.Add(str);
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

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {
            loadPath();
        }

        private void loadPath()
        {
            List<string> dirP;
            string str;
            string Substr;
            //清除path comboBox
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            //this.pictureBox1.
            dProject_in = shareArea.Location_1 + comboBox4.Text + @"\InBand\";
            dProject_out = shareArea.Location_1 + comboBox4.Text + @"\OutOfBand\";

            if (Directory.Exists(dProject_out))
            {
                dirP = new List<string>(
                    Directory.EnumerateDirectories(dProject_out, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    str = item.Substring(dProject_out.Length);

                    this.comboBox1.Items.Add(str);
                }
            }

            dirP = null;
            GC.Collect();

        }

        private void showMeasurement()
        {
            string csvFile = dProject_in + comboBox1.Text + @"\" + comboBox1.Text + @".csv";

            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int fileIndex = 0;
            int spliteCell = 2;//每二行換一個顏色
            int index = 0;
            Log.ConsoleOutput("Read measuremet file " + csvFile);

            if (!File.Exists(csvFile))
            {
                Log.ConsoleOutput(csvFile + " not found!");
                return;
            }


            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;

            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView1.Font = new Font("Arial", 10, System.Drawing.FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 9);
            var reader = new StreamReader(File.Open(csvFile, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView1.ColumnCount = values0.Length;
            dataGridView1.Columns[0].Width = 60;
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0[i];
            }



            while (!reader.EndOfStream)
            {
                string simFile = dProject_in + nPath + @"\" + fileIndex.ToString() + ".png";
                var line = reader.ReadLine();
                //Log.ConsoleOutput(line);
                var values = line.Split(',');
                if (File.Exists(simFile))
                {
                    dataGridView1.Rows.Add(values);

                }
                fileIndex++;
            }

            #region 標示已select
            string uploadPath = shareArea.Location_1 + comboBox4.Text + @"\" + comboBox4.Text + @"\";
            Log.ConsoleOutput("Upload path " + uploadPath);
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
                        string tmp = comboBox1.Text + "_";
                        str = Path.GetFileNameWithoutExtension(item);
                        if (item.Contains(tmp))
                        {
                            var numall = str.Split('_');
                            num = numall[numall.Length - 1];
                            shareArea.nowPathSelectNum = num;
                            Log.ConsoleOutput(shareArea.pathName + " is already selected NO. " + num);
                        }
                    }
                }
            }
            else
            {
                Log.ConsoleOutput(uploadPath + " Folder is not found!");
            }


            #endregion 標示已select
            #region 標示已delete

            string deleteFile = shareArea.Location_1 + comboBox4.Text + @"\cfg\" + "deleteMeas.csv";
            string deleteItem = comboBox4.Text + "," + shareArea.dataSelectIndex;

            List<string> listDelete = new List<string>();

            if (File.Exists(deleteFile))
            {
                var reader_delete = new StreamReader(File.Open(deleteFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));


                while (!reader_delete.EndOfStream)
                {
                    var line = reader_delete.ReadLine();
                    var value = line.Split(',');
                    if (string.Compare(value[0], comboBox1.Text) == 0)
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


            dirP = null;
            GC.Collect();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            nPath = comboBox1.Text;
            showMeasurement();
            comboBox2.SelectedIndex = 0;
        }

        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {

            changeImage();
        }

        private void changeImage()
        {
            string picFile = "";
            string picFile_noM = "";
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
            if (comboBox2.SelectedIndex == 0)
            {
                picFile = dProject_in + @"TX\" + nPath + @"\" + MeasName + @".png";
                picFile_noM = dProject_in + @"TX\" + nPath + @"\" + MeasName + @"_noMarker.png";
            }
            else if (comboBox2.SelectedIndex == 1)
            {
                picFile = dProject_in + nPath + @"\" + MeasName + @".png";
                picFile_noM = dProject_in + nPath + @"\" + MeasName + @"_noMarker.png";
            }
            else if (comboBox2.SelectedIndex == 2)
            {
                picFile = dProject_out + nPath + @"\" + MeasName + ".png";
                picFile_noM = dProject_out + nPath + @"\" + MeasName + @"_noMarker.png";
            }
            shareArea.dataSelectIndex = dataGridView1.CurrentCell.RowIndex;
            try
            {
                if (!File.Exists(picFile))
                {
                    Log.ConsoleOutput(picFile + "png File not found!");
                    this.pictureBox1.Image = null;

                    return;
                }
                this.pictureBox1.Image = Image.FromFile(picFile);
                this.pictureBox2.Image = Image.FromFile(picFile_noM);
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message + "\n" + ex.ToString());
            }

        }


        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
        public static List<string> SelectItem = new List<string> { };
        private void button1_Click(object sender, EventArgs e)
        {
            List<string> item = new List<string> { };
            //List<string> tmp = new List<string> { };
            string tmp = "";
            SelectItem.Clear();
            for (int j = 0; j < dataGridView2.RowCount - 1; j++)
            {
                item.Clear();
                for (int i = 0; i < 6; i++)
                {
                    item.Add(dataGridView2.Rows[j].Cells[i].Value.ToString());
                    Console.WriteLine(dataGridView2.Rows[j].Cells[i].Value.ToString());
                }
                tmp = String.Join(",", item);
                Console.WriteLine("tmp=" + tmp);
                SelectItem.Add(tmp);
            }
            band = nPath;
            project = comboBox4.Text;
            this.Close();
            //MeasDir = dProject_out + nPath + @"\" + dataGridView1.CurrentCell.RowIndex.ToString() + @".s2p";
           // band = nPath;
            //project = comboBox4.Text;
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            changeImage(); 
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                string selectFile = dProject_out + nPath + @"\" + dataGridView1.CurrentCell.RowIndex.ToString() + @".s2p";
                if (dataGridView2.RowCount + Plot.datag2count > 5)
                {
                    MessageBox.Show("Maximum support 5 items.");
                    return;
                }
                string[] row = new string[] { "", "", "", "", "", "" };
                row[0] = "Data - " + Path.GetFileNameWithoutExtension(selectFile);
                row[1] = selectFile;
                row[2] = "";
                var values = Plot.gets2pinfo(selectFile).Split(',');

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
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }


        }
        int datagridSelectIndex = 0;

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridView2.Rows.RemoveAt(this.dataGridView2.SelectedRows[0].Index);
            }
            catch
            {

            }
        }

        private void dataGridView2_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                datagridSelectIndex = dataGridView2.CurrentCell.RowIndex;
                Point p = MousePosition;
                contextMenuStrip1.Show(p);
            }
        }
    }


}
