using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Auto_RF
{
    public partial class InstrumentSetting : Form
    {
        public static InstruNO InsNO = InstruNO.PS_1;
        public static int NA_1_index = 0;
        public static int PS_1_index = 6;
        public static int DUT_1_index = 7;

        public InstrumentSetting()
        {
            InitializeComponent();
            show();
        }

        public void show()
        {
            label2.Visible = false;
            label3.Visible = false;
            textBox2.Visible = false;
            textBox3.Visible = false;
            button3.Visible = false;
            this.comboBox1.Items.Clear();
            this.comboBox1.Text = null;
            checkBox2.Visible = false;
            comboBox1.Enabled = true;
            if (InsNO == InstruNO.PS_1)
            {
                this.Text = "Agilent 66319B";
                label4.Text = "Power Supply - Agilent 66319B";
                for (var i = 0; i < 16; i++)
                {
                    var tmp = "GPIB0::" + i.ToString() + "::INSTR";
                    this.comboBox1.Items.Add(tmp);
                }
                comboBox1.SelectedIndex = PS_1_index;
                button3.Visible = true;
                label2.Visible = true;
                label3.Visible = true;
                textBox2.Visible = true;
                textBox3.Visible = true;
                textBox2.Text = Agilent_66319B_PS.voltage;
                textBox3.Text = Agilent_66319B_PS.current;
            }
            else if (InsNO == InstruNO.NA_1)
            {
                this.Text = "Agilent E5071C";
                label4.Text = "Network Analyzer - Agilent E5071C";

                label2.Visible = true;
                textBox2.Visible = true;
                this.comboBox1.Items.Add(Agilent_E5071C_NA.resourceName);
                comboBox1.SelectedIndex = NA_1_index;
                label2.Text = "Sample point : ";
                textBox2.Text = Agilent_E5071C_NA.pointValue;
            }
            else if (InsNO == InstruNO.DUT_1)
            {
                comboBox1.Enabled = false;
                this.Text = "DUT";
                label4.Text = "DUT - Qualcomm";
                for (var i = 0; i < 256; i++)
                {
                    var tmp = "COM" + i.ToString();
                    this.comboBox1.Items.Add(tmp);
                }
                comboBox1.SelectedIndex = DUT_1_index;
                checkBox2.Visible = true;
            }
        }
        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (InsNO == InstruNO.PS_1)
            {
                
                Agilent_66319B_PS.resourceName = comboBox1.Text;
                Agilent_66319B_PS.voltage = textBox2.Text;
                Agilent_66319B_PS.current = textBox3.Text;
                PS_1_index = comboBox1.SelectedIndex;
            }
            else if (InsNO == InstruNO.NA_1)
            {

                 Agilent_E5071C_NA.resourceName = comboBox1.Text;
                 Agilent_E5071C_NA.pointValue = textBox2.Text;
                 NA_1_index = comboBox1.SelectedIndex;
            }
            else if (InsNO == InstruNO.DUT_1)
            {
                DUT_1_index = comboBox1.SelectedIndex;
                MS.DUT_port = comboBox1.Text;
                if (checkBox2.CheckState == CheckState.Checked)
                {
                    MS.DUT_Timeout = 1;
                }
                else
                {
                    MS.DUT_Timeout = 0;
                }
            }
            this.Close();
            this.Dispose();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Agilent_66319B_PS PS = new Agilent_66319B_PS();
            if (PS.connect() == Agilent_66319B_PS.Ret_NOK) return;

            PS.outputOff();
        }
    }

    public enum InstruNO : uint
    {
        /// <summary>
        /// Agilent 66319B
        /// </summary>
        PS_1 = 0x1,
        /// <summary>
        /// Agilent E5071C
        /// </summary>
        NA_1 = 0x2,
        /// <summary>
        /// 
        /// </summary>
        DUT_1 = 0x3,
    
    }
}
