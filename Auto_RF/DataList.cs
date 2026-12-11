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
    public partial class DataList : Form
    {
        public DataList()
        {
            InitializeComponent();
            loadProjectItem();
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

        private string ShowSaveFileDialog()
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

        private void textBox1_Click(object sender, EventArgs e)
        {
            textBox1.Text = ShowSaveFileDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "")
            {
                MessageBox.Show("Please select project.");
                return;
            }
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please input file name.");
                return;
            }


        }
    }
}
