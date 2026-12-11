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
    public partial class MeasureView : Form
    {
        public MeasureView()
        {
            InitializeComponent();
            showMeasurement();
            loadVersionItem();
            toolStripComboBox2.Text = shareArea.projectName;
            toolStripComboBox1.SelectedIndex = 0;
            dataGridView1.CurrentCell = dataGridView1.Rows[shareArea.dataSelectIndex].Cells[0];
            firstIn = true;
        }

        public void showMeasurement()
        {

            //shareArea.Location_4_measurefile = shareArea.Location_2_project + @"\cfg\" + shareArea.pathName + @".csv";
            //D:\Project\Merlot\cfg\LTE_B12_TX_U1900_U2202.csv
            int fileIndex = 0;
            int spliteCell = 2;//每二行換一個顏色
            int index = 0;
            Log.ConsoleOutput("Read measuremet file " + shareArea.Location_4_measurefile);
            if (!File.Exists(shareArea.Location_4_measurefile))
            {
                Log.ConsoleOutput(shareArea.Location_4_measurefile + " not found!");
                return;
            }


            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格

            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



            dataGridView1.Font = new Font("Arial", 8, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            var reader = new StreamReader(File.OpenRead(shareArea.Location_4_measurefile));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //dataGridView1.ColumnCount = values0.Length; //add time column
            dataGridView1.ColumnCount = values0.Length;
            
            for (var i = 0; i < values0.Length; i++)
            {
                dataGridView1.Columns[i].Name = values0[i];
            }

            while (!reader.EndOfStream)
            {
                string simFile = shareArea.Location_4_measure + fileIndex.ToString() + ".png";
                var line = reader.ReadLine();
                var values = line.Split(',');
                if (File.Exists(simFile))
                {
                    dataGridView1.Rows.Add(values);

                }
                fileIndex++;
            }

            #region 標示已select
            string uploadPath = shareArea.Location_2_project + toolStripComboBox2.Text;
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
                        str = Path.GetFileNameWithoutExtension(item);
                        if (item.Contains(shareArea.pathName))
                        {
                            var numall = str.Split('_');
                            num = numall[numall.Length - 1];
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

            string deleteFile = shareArea.Location_3_cfg + "deleteMeas.csv";
            string deleteItem = shareArea.pathName + "," + shareArea.dataSelectIndex;

            List<string> listDelete = new List<string>();

            if (File.Exists(deleteFile))
            {
                var reader_delete = new StreamReader(File.Open(deleteFile, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));


                while (!reader_delete.EndOfStream)
                {
                    var line = reader_delete.ReadLine();
                    var value = line.Split(',');
                    if (string.Compare(value[0], shareArea.pathName) == 0)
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
                //Log.ConsoleOutput(dgv.ToString());
                index++;
            }
            reader.Close();


        }

       

        public static string picFile = "";
        public static string picFile_noM = "";
        private void dataGridView1_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            //shareArea.Location_4_measure = shareArea.Location_2_project + shareArea.pathName + @"\";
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
            string tmp = "";
            if (toolStripComboBox1.SelectedIndex == 0)
            {
                tmp = "TX";
                picFile = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + MeasName + @".png";
                picFile_noM = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + MeasName + @"_noMarker.png";
            }
            else if (toolStripComboBox1.SelectedIndex == 1)
            {
                tmp = "TX + RX";
                picFile = shareArea.Location_4_measure + MeasName + @".png";
                picFile_noM = shareArea.Location_4_measure + MeasName + @"_noMarker.png";
            }
            else if (toolStripComboBox1.SelectedIndex == 2)
            {
                tmp = "Out-Of Band";
                picFile = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + MeasName + ".png";
                picFile_noM = shareArea.Location_4_measure + MeasName + @"_noMarker.png";
            }
            shareArea.dataSelectIndex = dataGridView1.CurrentCell.RowIndex;
            try
            {
                if (!File.Exists(picFile))
                {
                    Log.ConsoleOutput(picFile + "png File not found!");
                    this.pictureBox1.Image = null;
                    label25.Text = " Capture Image       < " + tmp + " : " + MeasName + " >";
                    return;
                }
                label25.Text = " Capture Image       < " + tmp + " : " + MeasName + " >";
                this.pictureBox1.Image = Image.FromFile(picFile);
                this.pictureBox2.Image = Image.FromFile(picFile_noM);
            }
            catch(Exception ex)
            {
                Log.ConsoleOutput(ex.Message + "\n" + ex.ToString());
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            List<string> dir;
            string local_data = shareArea.Location_4_measure + shareArea.dataSelectIndex + @".s2p";
            string upload_data = shareArea.Location_2_project + shareArea.projectName + @"\" + shareArea.pathName + "__" + shareArea.dataSelectIndex + @".s2p";
            string local_matching = shareArea.Location_4_measure + shareArea.pathName + @".csv";
            string upload_matching = shareArea.Location_2_project + shareArea.projectName + @"\" + shareArea.pathName + @".csv";
            string local_out_data = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + @".s2p";
            string upload_out_data = shareArea.Location_2_project + shareArea.projectName + @"\" + shareArea.pathName + @".s2p";

            string modi = shareArea.pathName + "*";
            try
            {
                dir = new List<string>(
                         Directory.GetFiles(shareArea.Location_2_project + shareArea.projectName, modi, SearchOption.TopDirectoryOnly));
                //曾經存過就把舊的刪掉
                foreach (var item in dir)
                {
                    File.Delete(item);
                }
                File.Copy(local_data, upload_data, true);
                File.Copy(local_matching, upload_matching, true);
                File.Copy(local_out_data, upload_out_data, true);
                Log.ConsoleOutput(upload_data + " file is selected!");
            }
            catch 
            {
                Log.ConsoleOutput("Selected is canceled.");
            }
            showMeasurement();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form ControlForm;
            ControlForm = new ModifyData();
            ControlForm.Show();
        }
        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                showMeasurement();
            }


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tmp = "";
            if (comboBox1.SelectedIndex == 0)
            {
                tmp = "TX";
                picFile = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + ".png";
                Log.ConsoleOutput(picFile);
            }
            else if (comboBox1.SelectedIndex == 1)
            {
                tmp = "TX + RX";
                picFile = shareArea.Location_4_measure + shareArea.dataSelectIndex + @".png";
            }
            else if (comboBox1.SelectedIndex == 2)
            {
                tmp = "Out-Of Band";
                picFile = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + ".png";
            }
            if (!File.Exists(picFile))
            {
                Log.ConsoleOutput(picFile + " png File not found!");
                this.pictureBox1.Image = null;
                return;
            }
            label25.Text = " Capture Image       < " + tmp + " : " + shareArea.dataSelectIndex + " >";
            this.pictureBox1.Image = Image.FromFile(picFile);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            Form ControlForm;
            ControlForm = new ModifyData();
            ControlForm.Show();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            if (toolStripComboBox2.Text == "")
            {
                MessageBox.Show("Please select version.");
                return;
            }
            List<string> dir;
            List<string> dirD;
            string defulatDir = dataGridView1.Rows[1].Cells[0].Value.ToString();
            string default_data_in = shareArea.Location_4_measure + @"1.s2p";
            string default_data_out = shareArea.Location_4_OutOfBand + shareArea.pathName + @"\1.s2p";
            string default_matching = shareArea.Location_4_measure + shareArea.pathName + @".csv";
            string default_matching_MPN = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";

            string default_upload_data_in = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @"__1.s2p";
            string default_upload_data_out = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @".s2p";
            string default_upload_matching = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @".csv";
            string default_upload_matching_MPN = shareArea.Location_2_project + defulatDir + @"\" + shareArea.pathName + @"_MPN.csv";

            string local_data_in = shareArea.Location_4_measure + dataGridView1.CurrentCell.RowIndex + @".s2p";
            string local_data_out = shareArea.Location_4_OutOfBand + shareArea.pathName + @"\" + dataGridView1.CurrentCell.RowIndex + @".s2p";
            string local_matching = shareArea.Location_4_measure + shareArea.pathName + @".csv";
            string local_matching_MPN = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv";

            string upload_data_in = shareArea.Location_2_project + toolStripComboBox2.Text + @"\" + shareArea.pathName + "__" + dataGridView1.CurrentCell.RowIndex + @".s2p";
            string upload_data_out = shareArea.Location_2_project + toolStripComboBox2.Text + @"\" + shareArea.pathName + @".s2p";
            string upload_matching = shareArea.Location_2_project + toolStripComboBox2.Text + @"\" + shareArea.pathName + @".csv";
            string upload_matching_MPN = shareArea.Location_2_project + toolStripComboBox2.Text + @"\" + shareArea.pathName + @"_MPN.csv";

            string modi = shareArea.pathName + "*";
            //default
            try
            {
                if (!Directory.Exists(shareArea.Location_2_project + defulatDir))
                {
                    Directory.CreateDirectory(shareArea.Location_2_project + defulatDir);
                }
                dirD = new List<string>(
                         Directory.GetFiles(shareArea.Location_2_project + defulatDir, modi, SearchOption.TopDirectoryOnly));
                //曾經存過就把舊的刪掉
                if (dirD.Count == 0)
                {
                    File.Copy(default_data_in, default_upload_data_in, true);
                    File.Copy(default_data_out, default_upload_data_out, true);
                    File.Copy(default_matching, default_upload_matching, true);
                    File.Copy(default_matching_MPN, default_upload_matching_MPN, true);
                    Log.ConsoleOutput(defulatDir + " file is selected!");
                }
            }
            catch
            {
                Log.ConsoleOutput("Selected is canceled.");
            }
            if (dataGridView1.CurrentCell.RowIndex < 2)
            {
                MessageBox.Show(dataGridView1.Rows[shareArea.dataSelectIndex].Cells[0].Value.ToString() + " can't selecte.");
                return;
            }
            try
            {
                dir = new List<string>(
                         Directory.GetFiles(shareArea.Location_2_project + toolStripComboBox2.Text, modi, SearchOption.TopDirectoryOnly));
                //曾經存過就把舊的刪掉
                foreach (var item in dir)
                {
                    File.Delete(item);
                }
                File.Copy(local_data_in, upload_data_in, true);
                File.Copy(local_data_out, upload_data_out, true);
                File.Copy(local_matching, upload_matching, true);
                File.Copy(local_matching_MPN, upload_matching_MPN, true);
                Log.ConsoleOutput(upload_data_in + " file is selected!");
            }
            catch
            {
                Log.ConsoleOutput("Selected is canceled.");
            }

            showMeasurement();
            dataGridView1.CurrentCell = dataGridView1.Rows[dataGridView1.CurrentCell.RowIndex].Cells[0];
            dir = null;
            GC.Collect();
        }

        private void toolStripComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tmp = "";
            if (toolStripComboBox1.SelectedIndex == 0)
            {
                tmp = "TX";
                picFile = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + ".png";
                picFile_noM = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + "_noMarker.png";
                Log.ConsoleOutput(picFile);
            }
            else if (toolStripComboBox1.SelectedIndex == 1)
            {
                tmp = "TX + RX";
                picFile = shareArea.Location_4_measure + shareArea.dataSelectIndex + @".png";
                picFile_noM = shareArea.Location_4_measure + shareArea.dataSelectIndex + @"_noMarker.png";
            }
            else if (toolStripComboBox1.SelectedIndex == 2)
            {
                tmp = "Out-Of Band";
                picFile = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + ".png";
                picFile_noM = shareArea.Location_2_project + @"OutOFBand\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + "_noMarker.png";
            }
            try
            {
                if (!File.Exists(picFile))
                {
                    Log.ConsoleOutput(picFile + " png File not found!");
                    this.pictureBox1.Image = null;
                    return;
                }
                label25.Text = " Capture Image       < " + tmp + " : " + shareArea.dataSelectIndex + " >";
                this.pictureBox1.Image = Image.FromFile(picFile);
                this.pictureBox2.Image = Image.FromFile(picFile_noM);
            }
            catch (Exception ex)
            {
                Log.ConsoleOutput(ex.Message + "\n" + ex.ToString());
            }
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void MeasureView_Load(object sender, EventArgs e)
        {

        }

        private void loadVersionItem()
        {
            List<string> dirP;
            string str;

            this.toolStripComboBox2.Items.Clear();
            this.toolStripComboBox2.Text = null;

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
                        this.toolStripComboBox2.Items.Add(str);
                }
            }
            else
            {
                Log.ConsoleOutput("Project Folder is not found!");
            }
            this.toolStripComboBox2.Items.Add("New");


            dirP = null;
            GC.Collect();
        }

        private void pictureBox1_DoubleClick(object sender, EventArgs e)
        {

        }
        public static bool firstIn = true;
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (firstIn)
            {
                //shareArea.Location_4_measure = shareArea.Location_2_project + shareArea.pathName + @"\";
                string tmp = "";
                
                
                if (string.Compare(shareArea.wirelessName, "WWAN") == 0
                || string.Compare(shareArea.wirelessName, "WIFI") == 0
                || string.Compare(shareArea.wirelessName, "GPS") == 0
                || string.Compare(shareArea.wirelessName, "BT") == 0
                || string.Compare(shareArea.wirelessName, "UWB") == 0
                || shareArea.pathName.Contains("WWAN")
                || shareArea.pathName.Contains("WIFI")
                || shareArea.pathName.Contains("GPS")
                || shareArea.pathName.Contains("BT")
                || shareArea.pathName.Contains("UWB")
                || shareArea.pathName.Contains("PAIN")
                || shareArea.InbandMarker.Count != 6)
                {
                    toolStripComboBox1.SelectedIndex = 1;
                    tmp = "TX + RX";
                    picFile = shareArea.Location_4_measure + shareArea.dataSelectIndex + @".png";
                    picFile_noM = shareArea.Location_4_measure + shareArea.dataSelectIndex + @"_noMarker.png";
                }
                else
                {
                    tmp = "TX";
                    picFile = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + @".png";
                    picFile_noM = shareArea.Location_2_project + @"InBand\TX\" + shareArea.pathName + @"\" + shareArea.dataSelectIndex + @"_noMarker.png";
                }
                try
                {
                    if (!File.Exists(picFile))
                    {
                        Log.ConsoleOutput(picFile + "png File not found!");
                        this.pictureBox1.Image = null;
                        label25.Text = " Capture Image       < " + tmp + " : " + shareArea.dataSelectIndex + " >";
                        return;
                    }
                    label25.Text = " Capture Image       < " + tmp + " : " + shareArea.dataSelectIndex + " >";
                    this.pictureBox1.Image = Image.FromFile(picFile);
                    this.pictureBox2.Image = Image.FromFile(picFile_noM);
                    firstIn = false;
                }
                catch (Exception ex)
                {
                    Log.ConsoleOutput(ex.Message + "\n" + ex.ToString());
                }
            }
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            string deleteFile = shareArea.Location_3_cfg + "deleteMeas.csv";
            string deleteItem = shareArea.pathName + "," + shareArea.dataSelectIndex;
            bool exist = false;
            List<string> Data = new List<string>();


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
            showMeasurement();
        }


    }
}
