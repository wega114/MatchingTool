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

namespace Auto_RF
{
    public partial class SaveStatus : Form
    {
        string statusFolder = "";
        public SaveStatus()
        {
            InitializeComponent();
             loadProjectItem();
             comboBox1.Text = shareArea.projectName;
        }
        public void loadStatusRegister()
        {
           
          

            //清除path comboBox
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;
            for (var i = 0; i < 10; i++)
            {
                comboBox2.Items.Add("Status_" + i.ToString());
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
                        this.comboBox1.Items.Add(str);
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            statusFolder = shareArea.Location_1 + comboBox1.Text + @"\cfg\RegisterSettingStatus\";
            if (!Directory.Exists(statusFolder))
            {
                copyStatusFolder();
                Thread.Sleep(2000);
            }
            
            loadStatusRegister();
        }

        public void copyStatusFolder()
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


            send = @"xcopy " + shareArea.Location_1 + @"cfg\RegisterSettingStatus " + shareArea.Location_1 + comboBox1.Text + @"\cfg\RegisterSettingStatus /e /i /h";
            cmd.StandardInput.WriteLine(send);

            cmd.WaitForExit(1000);
            cmd.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("Project and Status Register need be selected.");
                return;
            }
            if (textBox1.Text.Contains(' ') || textBox1.Text.Contains('.') )
            {
                MessageBox.Show("Name does not include blank and dot");
                return;
            }

            //File.Delete(readFilepath);
            string newFilepath = "";
            if (textBox1.Text == "")
            {
                newFilepath = statusFolder + comboBox2.Text + ".txt";
            }
            else
            {
                newFilepath = statusFolder + comboBox2.Text + "_" + textBox1.Text + ".txt";
            }
            Log.ConsoleOutput("Status new file name : " + newFilepath);
            saveConfig(newFilepath);
            MessageBox.Show("Status Register is updated.");
            showTable(newFilepath);
            File.Delete(readFilepath);
            //this.Close();
            //this.Dispose();
        }
        

        private void saveConfig(string strFile)
        {
            string[] tmp = new string[7];
            //if (File.Exists(strFile))
           // {
               // File.Delete(strFile);
            //}
            tmp[0] ="FEDs";
            tmp[1] ="Project:" + shareArea.SS_projectName;
            tmp[2] ="Wireless:" + shareArea.SS_wirelessName;
            tmp[3] ="Band:" + shareArea.SS_bandName;
            tmp[4] ="TRX:" + shareArea.SS_trxName;
            tmp[5] ="Path:" + shareArea.SS_pathName;
            tmp[6] ="Step:" + shareArea.SS_stepName;

            //File.AppendAllText(strFile, );
            //File.AppendAllText(strFile, "Project:" + shareArea.SS_projectName + "\r\n");
           // File.AppendAllText(strFile, "Wireless:" + shareArea.SS_wirelessName + "\r\n");
            //File.AppendAllText(strFile, "Band:" + shareArea.SS_bandName + "\r\n");
            //File.AppendAllText(strFile, "TRX:" + shareArea.SS_trxName + "\r\n");
            //File.AppendAllText(strFile, "Path:" + shareArea.SS_pathName + "\r\n");
            //File.AppendAllText(strFile, "Step:" + shareArea.SS_stepName + "\r\n");
            //File.AppendAllText(strFile, "NAPoint:" + Agilent_E5071C_NA.pointValue + "\r\n");
            //File.AppendAllText(strFile, "PSIndex:" + InstrumentSetting.PS_1_index + "\r\n");
            //File.AppendAllText(strFile, "PSVol:" + Agilent_66319B_PS.voltage + "\r\n");
            //File.AppendAllText(strFile, "PSCurr:" + Agilent_66319B_PS.current + "\r\n");
            //File.AppendAllText(strFile, "DUTIndex:" + InstrumentSetting.DUT_1_index + "\r\n");
            File.WriteAllLines(strFile, tmp);
            Log.ConsoleOutput("Save Log " + strFile);

        }

        public void showTable(string readFilepath)
        {
            #region 清除record表格
            dataGridView1.CancelEdit();
            dataGridView1.Columns.Clear();
            dataGridView1.DataSource = null;
            #endregion 清除record表格
            dataGridView1.Font = new Font("Arial", 10, FontStyle.Bold);
            dataGridView1.DefaultCellStyle.Font = new Font("Arial", 10);
            var reader = new StreamReader(File.Open(readFilepath, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite));
            
            var line0 = reader.ReadLine();
            
            dataGridView1.ColumnCount = 2;
            //dataGridView1.Columns[2].Width = 500;

            while (!reader.EndOfStream)
            {
                line0 = reader.ReadLine();
                var values0 = line0.Split(':');
                dataGridView1.Rows.Add(values0);
            }
            GC.Collect();
        }
        public static string readFilepath = "";
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            List<string> dirP;
            string fileName = "";
           
            if (Directory.Exists(statusFolder))
            {
                dirP = new List<string>(
                    Directory.EnumerateFiles(statusFolder, "**", SearchOption.TopDirectoryOnly));
                foreach (var item in dirP)
                {
                    //Log.ConsoleOutput(item);
                    fileName = Path.GetFileNameWithoutExtension(item);
                    if (fileName.Contains(comboBox2.Text))
                    {
                        var value = fileName.Split('_');
                        if (value.Length == 3)
                        {
                            textBox1.Text = fileName.Split('_')[2];
                        }
                        else
                        {
                            textBox1.Text = "";
                        }
                        readFilepath = item;
                        break;
                    }
                }
                showTable(readFilepath);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

    }
}
