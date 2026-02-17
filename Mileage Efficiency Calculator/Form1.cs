using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PRG521_FA3_10242
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void claculateButton_Click(object sender, EventArgs e)
        {
            double efficiency;
            string strExeFilePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
            string strWorkPath = System.IO.Path.GetDirectoryName(strExeFilePath);
            try
            {
                double milesDrivenVal = Convert.ToDouble(milesDriven.Text);
                double gallonsOfGasUsed = Convert.ToDouble(gallonsUsed.Text);
                efficiency = Math.Round((milesDrivenVal / gallonsOfGasUsed), 2);
                milesPerGallon.Text = efficiency.ToString();
                System.IO.Directory.CreateDirectory("Exceptions");
                System.IO.Directory.CreateDirectory("MileageOutput");
                string outputpathString = System.IO.Path.Combine(strWorkPath, "MileageOutput\\MilesPerGallon.txt");
                string writrLine = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss") + "\n";
                writrLine = writrLine + "Mileage Per Gallon: " + efficiency.ToString() + " Mileage: " + milesDriven.Text + " Fuel Used: " + gallonsUsed.Text + "\n";
                File.AppendAllText(outputpathString, writrLine);

            }
            catch (Exception ex)
            {
                string exceptionpathString = System.IO.Path.Combine(strWorkPath, "Exceptions\\Exception.txt");
                string writrLine = DateTime.Now.ToString("dddd, dd MMMM yyyy HH:mm:ss") + "\n" + ex.Message + "\n";
                File.AppendAllText(exceptionpathString, writrLine);
                MessageBox.Show(ex.Message, "Mileage Calculator");
            }
        }

        private void milesDriven_Validating(object sender, CancelEventArgs e)
        {
            double validValue;
            bool isDoubleMiles = Double.TryParse(milesDriven.Text, out validValue);
            double milesDrivenVal;
            Double.TryParse(milesDriven.Text, out milesDrivenVal);
            if (milesDriven.Text == string.Empty)
            {
                milesDrivenError.SetError(milesDriven, "Please Enter a value for Miles Driven");
            }
            else if (isDoubleMiles != true)
            {
                milesDrivenError.SetError(milesDriven, "Please Enter a numeric value for Miles Driven");
            }
            else if (milesDrivenVal <= 0)
            {
                milesDrivenError.SetError(milesDriven, "Please Enter a value > 0");
            }
            else
            {
                milesDrivenError.Clear();
            }
        }

        private void gallonsUsed_Validating(object sender, CancelEventArgs e)
        {
            double validValue;
            bool isDoubleGallonsUsed = Double.TryParse(gallonsUsed.Text, out validValue);
            double gallonsOfGasUsed;
            Double.TryParse(gallonsUsed.Text, out gallonsOfGasUsed);
            if (gallonsUsed.Text == string.Empty)
            {
                gallonsOfGasUsedError.SetError(gallonsUsed, "Please Enter a value for Gallons Used");
            }
            else if (isDoubleGallonsUsed != true)
            {
                gallonsOfGasUsedError.SetError(gallonsUsed, "Please Enter a numeric value for Gallons Used");
            }
            else if (gallonsOfGasUsed <= 0)
            {
                gallonsOfGasUsedError.SetError(gallonsUsed, "Please Enter a value > 0");
            }
            else
            {
                gallonsOfGasUsedError.Clear();
            }
        }
    }
}
