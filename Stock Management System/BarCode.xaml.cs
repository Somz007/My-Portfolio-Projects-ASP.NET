using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using BarcodeLib;
using Color = System.Drawing.Color;
using Image = System.Drawing.Image;

namespace PRG521_FA2_10242
{
    /// <summary>
    /// Interaction logic for BarCode.xaml
    /// </summary>
    public partial class BarCode : Window
    {
        public BarCode()
        {
            InitializeComponent();
        }

        private void PrintBarCode_Click(object sender, RoutedEventArgs e)
        {
            //BarCode bar = new BarCode();

            //int imageWidth = 290;
            //int imageHeight = 120;
            //Color foreColor = Color.Black;
            //Color backColor = Color.Transparent;
            //string data = barCodetbx.Text;

            //Image barcodeImage = bar.Encode(TYPE.CODE128, data, foreColor, backColor, imageWidth, imageHeight);

            //barcodeImage.Save(@"C: \Users\Semeshan\Desktop\CTU\PRG521\FA\FA2.png", ImageFormat.Png);
        }
    }
}