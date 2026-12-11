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
    public partial class BigPlot : Form
    {
        public static int index = 0;
        public static int max = 0;
        public BigPlot()
        {
            InitializeComponent();
            string picFile = shareArea.Location_0 + @"Report\PlotResult\" + index + @"\image.jpg";
            this.pictureBox1.Image = Image.FromFile(picFile);
            toolStripStatusLabel1.Text = picFile;
        }

        private void BigPlot_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                    if (index < max)
                        index++;
                    break;
                case Keys.Down:
                    if (index > 0)
                        index--;
                    break;
                case Keys.Left:
                    if (index > 0) 
                        index--;
                    break;
                case Keys.Right:
                    if (index < max)
                        index++;
                    break;
            }
            try
            {
                string picFile = shareArea.Location_0 + @"Report\PlotResult\" + index + @"\image.jpg";
                this.pictureBox1.Image = Image.FromFile(picFile);
                toolStripStatusLabel1.Text = picFile;
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "JPeg Image|*.jpg";
            saveFileDialog1.Title = "Save an Image File";
            saveFileDialog1.ShowDialog();

            // If the file name is not an empty string open it for saving.
            if (saveFileDialog1.FileName != "")
            {
                try
                {
                    // Saves the Image via a FileStream created by the OpenFile method.
                    File.Copy(toolStripStatusLabel1.Text, saveFileDialog1.FileName, true);
                    MessageBox.Show("Save!");
                }
                catch(Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            if (MessageBox.Show("Save as marker table?", "Confirm Message", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                saveFileDialog1 = new SaveFileDialog();
                saveFileDialog1.Filter = "CSV File|*.csv";
                saveFileDialog1.Title = "Save an CSV File";
                saveFileDialog1.ShowDialog();

                // If the file name is not an empty string open it for saving.
                if (saveFileDialog1.FileName != "")
                {
                    try
                    {
                        // Saves the Image via a FileStream created by the OpenFile method.
                        string tableDir = Path.GetDirectoryName(toolStripStatusLabel1.Text) + @"\MarkerValue.csv";
                        File.Copy(tableDir, saveFileDialog1.FileName, true);
                        MessageBox.Show("Save!");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }
            }
        }
    }
}
