using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PRG521_FA2_10242
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string category, product, selling, cost, quantity, barcode;
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            category = ProdCat.Text;
            product = ProdName.Text;
            selling = SellingP.Text;
            cost = CostP.Text;
            quantity = Quantity.Text;
            barcode = Barcode.Text;

            string connectionString = "Data Source=LAPTOP-HI7MUATS;Initial Catalog=StockSystemdb;Integrated Security=True";

            string query = "INSERT INTO dbo.Products (Category,ProductName,SellingPrice,CostPrice,Quantity,Barcode) " + "VALUES ('" + category + "','" + product + "','" + selling + "', '" + cost + "','" + quantity + "','" + barcode + "')";
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            int result = command.ExecuteNonQuery();

            if (result > 0)
            {
                MessageBox.Show("Product successfully save!");
            }

            connection.Close();
        }

        private void btnView_Click(object sender, RoutedEventArgs e)
        {
            NavigationWindow window = new NavigationWindow();
            window.Source = new Uri("ListProducts.xaml", UriKind.Relative);
            window.Show();
            this.Visibility = Visibility.Hidden;
        }
    }
}
