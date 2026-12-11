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
    public partial class Id : Form
    {
        public static string User = "";
        public static string elog = "";
        public Id(string log)
        {
            InitializeComponent();
            showID();
            comboBox1.SelectedItem = User;
            elog = log;
        }

        private void showID()
        {
            string idTable = shareArea.Location_2_cfg + @"id.csv";
            int index_id = 0;
            int index_fname = 0;
            int index_lname = 0;
            string Name = "";

            var reader = new StreamReader(File.Open(idTable, FileMode.Open, FileAccess.Read, FileShare.ReadWrite));

            var line = reader.ReadLine();
            
            var values = line.Split(',');
            for (int i = 0; i < values.Length; i++)
            {
                if (string.Compare(values[i], "職稱") == 0)
                {
                    index_id = i;
                }
                if (string.Compare(values[i], "姓氏") == 0)
                {
                    index_fname = i;
                }
                if (string.Compare(values[i], "名字") == 0)
                {
                    index_lname = i;
                }
            }
            while (!reader.EndOfStream)
            {
                line = reader.ReadLine();
                values = line.Split(',');
                Name = values[index_id].Substring(3) + " - " + values[index_fname] +" " +  values[index_lname];
                comboBox1.Items.Add(Name);
            }
        }
        private void Write_Event_FILE()
        {

            shareArea.eventFile = shareArea.Location_3_cfg + @"history.log";
            DateTime myDate = DateTime.Now;
            string myDateString = myDate.ToString("yyyyMMddHHmmss");
            //sendText = myDate.ToString("yyyy-MM-dd HH:mm:ss ") + " [Log] : " + szText + "\r\n";
            string log = myDate.ToString("yyyy-MM-dd HH:mm:ss ") + " [" + User + "] - " + elog + "\n";
            //Console.WriteLine(shareArea.logFile + @"\" + FileName);
            File.AppendAllText(shareArea.eventFile, log);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            User = comboBox1.Text;
            Write_Event_FILE();
            this.Close();
        }
    }
}
