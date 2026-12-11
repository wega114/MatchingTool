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
    public partial class ModifyData : Form
    {
        public ModifyData()
        {
            InitializeComponent();
            showUnitModify();
        }


        public static int datagridColCount = 0;
        public static List<string> comName_Modify = new List<string> { };
        public static List<string> comValue_Modify = new List<string> { };
        public static List<string> comMPN_Modify = new List<string> { };
        public static string TimeNoteBand = "";
        //public static string 
        public void showUnitModify()
        {
            try
            {
                #region 清除所有欄位且隱藏
                CheckBoxList.Clear();
                TextBoxList.Clear();
                ComboBoxList.Clear();
                ComboBoxListMPN.Clear();
                table.Controls.Clear();
                table.RowStyles.Clear();
                table.RowCount = 0;
                textBox15.Text = "";
                #endregion 清除所有欄位且隱藏


                TableGenerate(comName_Modify, comValue_Modify, comMPN_Modify);
                for (var k = 1; k < datagridColCount - 3; k++)
                {
                    if (!CheckBoxList[k - 1].Text.Contains("s1_") && !CheckBoxList[k - 1].Text.Contains("s2_") && !CheckBoxList[k - 1].Text.Contains("s_") && !CheckBoxList[k - 1].Text.Contains("t_"))
                    {
                        CheckBoxList[k - 1].CheckState = CheckState.Unchecked;
                    }
                    else
                    {
                        CheckBoxList[k - 1].CheckState = CheckState.Checked;
                    }
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
                return;
            }
            var values = TimeNoteBand.Split(',');
            textBox15.Text = values[1];
            label2.Text = values[0];
            label1.Text = values[2];
            //Thread.Sleep(2000);
            panel1.Visible = true;


            comName_Modify.Clear();
            comValue_Modify.Clear();
            comMPN_Modify.Clear();
            System.GC.Collect();
        }
        TableLayoutPanel table = new TableLayoutPanel();
        List<CheckBox> CheckBoxList = new List<CheckBox> { };
        List<TextBox> TextBoxList = new List<TextBox> { };
        List<ComboBox> ComboBoxList = new List<ComboBox> { };
        List<ComboBox> ComboBoxListMPN = new List<ComboBox> { };
        public void TableGenerate(List<string> comName, List<string> comValue, List<string> MPN)
        {
            // 默认添加一行数据
            table.Dock = DockStyle.Top;     //顶部填充
            panel1.Controls.Add(table);
            table.ColumnCount = 4;          //5行
            table.Height = table.RowCount * 20; //table的整体高度，每行40

            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.4f));    //利用百分比计算，0.2f表示占用本行长度的20%
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.2f));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.2f));
            table.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, table.Width * 0.4f));

            table.RowCount++;
            table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40));
            Label label1 = new Label();
            label1.Text = "Component Modify";
            label1.Width = 200;
            label1.Height = 40;
            label1.Font = new Font("Arial", 8, FontStyle.Bold);
            label1.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label1, 0, 0);

            Label label2 = new Label();
            label2.Text = "Value";
            label2.Width = 200;
            label2.Height = 40;
            label2.Font = new Font("Arial", 8, FontStyle.Bold);
            label2.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label2, 1, 0);

            Label label3 = new Label();
            label3.Text = "Unit";
            label3.Width = 200;
            label3.Height = 40;
            label3.Font = new Font("Arial", 8, FontStyle.Bold);
            label3.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label3, 2, 0);

            Label label4 = new Label();
            label4.Text = "MPN";
            label4.Width = 200;
            label4.Height = 40;
            label4.Font = new Font("Arial", 8, FontStyle.Bold);
            label4.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label4, 3, 0);

            table.RowCount++;

            Label label5 = new Label();
            label5.Text = "Port 1";
            label5.Width = 200;
            label5.Height = 40;
            label5.Font = new Font("Arial", 8, FontStyle.Bold);
            label5.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label5, 0, 1);
            for (int i = 0; i < comName.Count; i++)
            {
                //AppendMsg("comName[i]=" + comName[i]);
                //AppendMsg("comValue[i]=" + comValue[i]);
                AddRow(comName[i], comValue[i], MPN[i]);
            }
            Label label6 = new Label();
            label6.Text = "Port 2";
            label6.Width = 200;
            label6.Height = 20;
            label6.Font = new Font("Arial", 8, FontStyle.Bold);
            label6.TextAlign = ContentAlignment.MiddleCenter;
            table.Controls.Add(label6, 0, table.RowCount);
            GC.Collect();
        }

        private void AddRow(string compName, string comValue, string MPN)
        {
            string[] unitSelect = { "nF", "uF", "pF", "nH", "uH", "pH", "R", "DNI" };
            char[] charsToTrim = { 'p', 'F', 'u', 'H', 'R', 'n', 'D', 'N', 'I' };
            try
            {
                // 动态添加一行
                table.RowCount++;
                //设置高度,边框线也算高度，所以将40修改大一点
                table.Height = table.RowCount * 25 + 45;
                // 行高
                table.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24));
                // 设置cell样式，增加线条
                table.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

                int i = table.RowCount - 1;

                CheckBox checkbox = new CheckBox();
                checkbox.Text = compName;
                checkbox.Width = 100;
                checkbox.Height = 20;
                checkbox.Font = new Font("Arial", 8, FontStyle.Regular);
                checkbox.TextAlign = ContentAlignment.MiddleCenter;
                table.Controls.Add(checkbox, 0, i);
                CheckBoxList.Add(checkbox);


                TextBox textbox = new TextBox();

                textbox.Text = comValue.TrimEnd(charsToTrim);
                //textbox.Width = 100;
                //textbox.Height = 20;
                textbox.TextAlign = HorizontalAlignment.Right;
                textbox.Font = new Font("Arial", 8, FontStyle.Regular);
                table.Controls.Add(textbox, 1, i);

                TextBoxList.Add(textbox);
                if (!compName.Contains("s1_") && !compName.Contains("s2_") && !compName.Contains("s_") && !compName.Contains("t_"))
                    textbox.Visible = false;
                ComboBox combobox = new ComboBox();

                combobox.Width = 100;
                combobox.Height = 20;
                combobox.Items.AddRange(new object[] {
                "nF",
                "uF",
                "pF",
                "nH",
                "uH",
                "pH",
                "R",
                "DNI"});
                combobox.Font = new Font("Arial", 8, FontStyle.Regular);
                combobox.Name = "Com_" + ComboBoxListMPN.Count.ToString();
                combobox.SelectedIndexChanged += new System.EventHandler(this.USelect);
                table.Controls.Add(combobox, 2, i);

                
                ComboBoxList.Add(combobox);
                //combobox.SelectedIndexChanged += new System.EventHandler(this.SelectDNI);
                if (!compName.Contains("s1_") && !compName.Contains("s2_") && !compName.Contains("s_") && !compName.Contains("t_"))
                    combobox.Visible = false;

                ComboBox comboboxMPN = new ComboBox();

                comboboxMPN.Width = 100;
                comboboxMPN.Height = 20;
                comboboxMPN.DropDownWidth = 300;
                comboboxMPN.Font = new Font("Arial", 8, FontStyle.Regular);
                comboboxMPN.Enabled = true;
                comboboxMPN.Name = "MPNCom_" + ComboBoxListMPN.Count.ToString();
                table.Controls.Add(comboboxMPN, 3, i);
                comboboxMPN.Click += new System.EventHandler(this.MPN_Filter);
                loadMPN(comboboxMPN, comValue);
                ComboBoxListMPN.Add(comboboxMPN);
                if (!compName.Contains("s1_") && !compName.Contains("s2_") && !compName.Contains("s_") && !compName.Contains("t_"))
                    comboboxMPN.Visible = false;
                for (int index = 0; index < comboboxMPN.Items.Count; index++)
                {
                    if (comboboxMPN.Items[index].ToString().Contains(MPN))
                    {
                        comboboxMPN.SelectedIndex = index;
                        break;
                    }
                }
                for (var k = 0; k < unitSelect.Length; k++)
                {
                    if (comValue.Contains(unitSelect[k]))
                    {
                        combobox.SelectedIndex = k;
                        break;
                    }
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.PadRight(30, ' '), "提示", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            GC.Collect();
        }

        private void USelect(object sender, EventArgs e)
        {
            ComboBox b1 = (ComboBox)sender;//將觸發此事件的對象轉換為該Button對象

            //AppendMsg("" + b1.Name);
            int index = Int16.Parse(b1.Name.Split('_')[1]);

            if (string.Compare(b1.Text, "DNI") == 0)
            {
                TextBoxList[index].Text = "";
                ComboBoxListMPN[index].Text = "";
            }

        }
        private void loadMPN(ComboBox MPN, string component)
        {
            MPN.Items.Clear();
            string pnFile = shareArea.Location_2_cfg + @"PN.csv";
            var reader = new StreamReader(File.OpenRead(pnFile));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');
            //AppendMsg("component=" +component);
            while (!reader.EndOfStream)
            {
                line0 = reader.ReadLine();
                //Console.WriteLine(line0);
                values0 = line0.Split(',');

                if (string.Compare(component.ToLower(), values0[0].ToLower()) == 0)
                {
                    //AppendMsg("componentadd=" + component);
                    MPN.Items.Add(String.Join("_", values0));

                }
            }

            GC.Collect();
        }
        private void MPN_Filter(object sender, EventArgs e)
        {
            ComboBox b1 = (ComboBox)sender;//將觸發此事件的對象轉換為該Button對象

            //AppendMsg("" + b1.Name);
            int index = Int16.Parse(b1.Name.Split('_')[1]);
            string component = TextBoxList[index].Text + ComboBoxList[index].Text;
            ComboBoxListMPN[index].Items.Clear();

            var reader = new StreamReader(File.OpenRead(shareArea.Location_2_cfg + @"PN.csv"));
            var line0 = reader.ReadLine();
            var values0 = line0.Split(',');

            while (!reader.EndOfStream)
            {
                line0 = reader.ReadLine();
                //Console.WriteLine(line0);
                values0 = line0.Split(',');

                if (string.Compare(component.ToLower(), values0[0].ToLower()) == 0)
                {

                    ComboBoxListMPN[index].Items.Add(String.Join("_", values0));
                }
            }
            GC.Collect();

        }
        private void button1_Click(object sender, EventArgs e)
        {
            //List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14 };
            // List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };
            try
            {
                shareArea.modify = "Y";
                string tmpFileName = Path.GetFileNameWithoutExtension(shareArea.Location_4_measurefile) + "_1.csv";
                string path = Path.GetDirectoryName(shareArea.Location_4_measurefile);
                string tmpFile = path + @"\" + tmpFileName;

                string data = shareArea.dataSelectIndex.ToString();
                string mdata = shareArea.dataSelectIndex.ToString();
                string modStr = "";
                int measureIndex = 0;


                File.Move(shareArea.Location_4_measurefile, tmpFile);
                var reader = new StreamReader(File.OpenRead(tmpFile));

                //title
                var line = reader.ReadLine();
                //title
                var values = line.Split(',');
                File.AppendAllText(shareArea.Location_4_measurefile, line + "\r\n");

                //Modify 組合
                for (var j = 1; j < values.Length - 3; j++)
                {
                    modStr = TextBoxList[j - 1].Text + ComboBoxList[j - 1].Text;
                    data = data + "," + modStr;
                    Console.WriteLine(data);
                }
                data = data + "," + label2.Text + "," + textBox15.Text + "," + label1.Text;

                while (!reader.EndOfStream)
                {
                    var line_1 = reader.ReadLine();
                    if (shareArea.dataSelectIndex == measureIndex)
                    {
                        File.AppendAllText(shareArea.Location_4_measurefile, data + "\r\n");
                    }
                    else
                    {
                        File.AppendAllText(shareArea.Location_4_measurefile, line_1 + "\r\n");
                    }
                    measureIndex++;
                }
                reader.Close();
                File.Delete(tmpFile);

                measureIndex = 0;
                string DetailMeasFile = shareArea.Location_4_measure + shareArea.pathName + @"_MPN.csv"; ;
                File.Move(DetailMeasFile, tmpFile);
                reader = new StreamReader(File.OpenRead(tmpFile));

                //title
                line = reader.ReadLine();
                //title
                values = line.Split(',');
                File.AppendAllText(DetailMeasFile, line + "\r\n");

                //Modify 組合
                for (var j = 1; j < values.Length - 3; j++)
                {
                    modStr = ComboBoxListMPN[j - 1].Text;
                    mdata = mdata + "," + modStr;
                    Console.WriteLine(data);
                }
                mdata = mdata + "," + label2.Text + "," + textBox15.Text + "," + label1.Text;

                while (!reader.EndOfStream)
                {
                    var line_1 = reader.ReadLine();
                    if (shareArea.dataSelectIndex == measureIndex)
                    {
                        File.AppendAllText(DetailMeasFile, mdata + "\r\n");
                    }
                    else
                    {
                        File.AppendAllText(DetailMeasFile, line_1 + "\r\n");
                    }
                    measureIndex++;
                }
                reader.Close();
                File.Delete(tmpFile);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


            this.Close();
            this.Dispose();
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
           // List<TextBox> TextBoxList = new List<TextBox> { textBox1, textBox2, textBox3, textBox4, textBox5, textBox6, textBox7, textBox8, textBox9, textBox10, textBox11, textBox12, textBox13, textBox14 };
            //List<ComboBox> ComboBoxList = new List<ComboBox> { comboBox6, comboBox7, comboBox8, comboBox9, comboBox10, comboBox11, comboBox12, comboBox13, comboBox14, comboBox15, comboBox16, comboBox17, comboBox18, comboBox19 };

            for (var i = 0; i < 14; i++)
            {
                if (ComboBoxList[i].SelectedIndex == 7)
                {
                    TextBoxList[i].Text = "";
                    TextBoxList[i].Enabled = false;
                }
                else
                {
                    TextBoxList[i].Enabled = true;
                }
            }
        }

        private void ModifyData_Load(object sender, EventArgs e)
        {

        }
    }
}
