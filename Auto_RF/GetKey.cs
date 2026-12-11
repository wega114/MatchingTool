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
    public partial class GetKey : Form
    {
        public GetKey()
        {
            InitializeComponent();
            //showID();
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
                Name = values[index_id].Substring(3) + "-" + values[index_fname] + " " + values[index_lname];
                comboBox1.Items.Add(Name);
            }
        }
        private void BtnSubmit_Click(object sender, EventArgs e)
        {
            String username = TxtUserName.Text;

            bool ret = false;

            if ((username == "") )
            {
                String DialogMsg = "請輸入使用者名稱";
                String DialogTitle = "欄位檢查";
                MessageBox.Show(DialogMsg, DialogTitle, MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
            }
            else
            {
                string msg = LicenseTools.mailContent_new(username);
                //MessageBox.Show(msg);
                SocketClient.sendMsg = msg;
                SocketClient rSocketClient = new SocketClient();

                rSocketClient.connect();
                ret = string.Compare(rSocketClient.sendSocketMsg(), "OK!") == 0;
                if (ret)
                    MessageBox.Show("Success! Please Check Status.");
                else
                    MessageBox.Show("FAIL! Please Check internet connection.");
                this.Close();
                this.Dispose();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
    }
}
