using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRG521_GA6_10242
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog
            {
                InitialDirectory = @"C:\",
                Title = "Browse Files",

                CheckFileExists = true,
                CheckPathExists = true,

                RestoreDirectory = true,

                ReadOnlyChecked = true,
                ShowReadOnly = true
            };

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                textBox1.Text = openFileDialog1.FileName;
                textBox1.Enabled = false;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int counter = 0;
            string line;
            string keywordEnt = textBox2.Text;
            string filePath = textBox1.Text;
            if (filePath == "")
            {
                MessageBox.Show("Please Browse or Enter the File Path", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Focus(); // set focus to keyword box
                return;
            }
            else if (keywordEnt == "")
            {
                MessageBox.Show("Please Enter the Keyword", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Focus(); // set focus to keyword box
                return;
            }
            else if ((keywordEnt.Split(" ")).Length > 1)
            {
                MessageBox.Show("Please Enter a single Keyword", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox2.Text = "";
                textBox2.Focus(); // set focus to keyword box
                return;
            }
            // Read the file and count the line containing keyword   
            using (System.IO.StreamReader file = new System.IO.StreamReader(filePath))
            {
                while ((line = file.ReadLine()) != null)
                {
                    if (line.Contains(keywordEnt))
                    {
                        counter++;
                    }
                }
            }
            label3.Text = "Number of lines that contain the keyword: " + keywordEnt + " is " + counter;
        }
    }
}