using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Auto_RF
{
    public partial class GetReport : Form
    {
        public GetReport()
        {
            InitializeComponent();
            loadProjectItem();
        }
        
        string listFileName = "";
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                radioButton1.Enabled = true;
                radioButton2.Enabled = true;
                textBox1.Enabled = true;
                
            }
            else
            {
                radioButton1.Enabled = false;
                radioButton2.Enabled = false;
                textBox1.Enabled = false;
            }
            listFileName = shareArea.Location_1 + comboBox2.Text + @"\cfg\CompChange\" + comboBox1.Text + @"_list.csv";
        }

        public void loadProjectItem()
        {
            List<string> dirP;
            string str;

            //清除path comboBox
            this.comboBox2.Items.Clear();
            this.comboBox2.Text = null;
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
                        this.comboBox2.Items.Add(str);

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

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton1.Checked == true)
            {
                textBox1.Enabled = false;
            }
            else
            {
                textBox1.Enabled = true;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            if (radioButton2.Checked == true)
            {
                textBox1.Enabled = true;
            }
            else
            {
                textBox1.Enabled =false;
            }
        }

        private void textBox1_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Select file";
            dialog.InitialDirectory = ".\\";
            dialog.Filter = "Excel files (*.*)|*.xlsx";
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                //MessageBox.Show(dialog.FileName);
                textBox1.Text = dialog.FileName;
            }
        }

        private List<string> getPathItem()
        {
            List<string> PathList = new List<string> { };
            string freqF = shareArea.Location_1 + comboBox2.Text + @"\" + @"cfg\FreqTable\Customization_Freq.csv";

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

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkedListBox1.Items.Clear();
            List<string> PathList = new List<string> { };
            string lockFile = shareArea.Location_1 + comboBox2.Text + @"\cfg\lock.xml";
            MPNClass LC = new MPNClass();
            string num = "";
            PathList = getPathItem();
            foreach (string Path in PathList)
            {
                string pIndex = Path.Split('.')[0];
                num = LC.GetLockPropertyPathIndexValue(lockFile, pIndex, comboBox2.Text);
                if (num != "")
                {
                    checkedListBox1.Items.Add(Path);
                }

                
            }
        }
    }
}
