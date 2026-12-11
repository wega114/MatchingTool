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
    public partial class addNote : Form
    {
        public addNote()
        {
            InitializeComponent();
            showStatus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "")
            {
                shareArea.addNotes = textBox1.Text;
            }
            this.Close();
            this.Dispose();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
            this.Dispose();
        }
        public void showStatus()
        {
            textBox1.Text = shareArea.addNotes;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            shareArea.addNotes = "";
            showStatus();
        }
    }
}
