using System;
using System.Collections.Generic;
using System.Data;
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
    /// Interaction logic for ListProduct.xaml
    /// </summary>
    public partial class ListProduct : Page
    {
        string category, barcode;
        public ListProduct()
        {
            InitializeComponent();

            FillDataGrid();
        }

        private void FillDataGrid()
        {

        }

        private void btnADD_Click(object sender, RoutedEventArgs e)
        {
            string connectionString = "Data Source=LAPTOP-HI7MUATS;Initial Catalog=StockSystemdb;Integrated Security=True";
            SqlConnection sqliteCon = new SqlConnection(connectionString);
            try
            {
                sqliteCon.Open();
                string Query = "insert into dbo.Products (ProductName,Category,SellingPrice,CostPrice,Quantity,Barcode) values('" + this.name.Text + "','" + this.Cat.Text + "','" + this.sell.Text + "','" + this.Costs.Text + "','" + this.Quant.Text + "','" + this.bar.Text + "')";
                SqlCommand createCommand = new SqlCommand(Query, sqliteCon);
                createCommand.ExecuteNonQuery();
                MessageBox.Show("Saved");
                sqliteCon.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void upd_Click(object sender, RoutedEventArgs e)
        {
            string connectionString = "Data Source=LAPTOP-HI7MUATS;Initial Catalog=StockSystemdb;Integrated Security=True";
            SqlConnection sqliteCon = new SqlConnection(connectionString);
            try
            {
                sqliteCon.Open();
                string Query = "update dbo.Products set ProductName= '" + this.name.Text + "',Category='" + this.Cat.Text + "',SellingPrice='" + this.sell.Text + "',CostPrice='" + this.Costs.Text + "',Quantity='" + this.Quant.Text + "' where Barcode='" + this.bar.Text + "'";
                SqlCommand createCommand = new SqlCommand(Query, sqliteCon);
                createCommand.ExecuteNonQuery();
                MessageBox.Show("Update Successful");
                sqliteCon.Close();
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void barcoPL_Click(object sender, RoutedEventArgs e)
        {
            BarCode update = new BarCode();
            update.ShowDialog();
            this.Visibility = Visibility.Hidden;

        }
        private void LoadBtn_Click(object sender, RoutedEventArgs e)
        {
            //Assigning input data to a variable
            category = Cat_Copy.Text;

            //Connection string
            string connectionString = "Data Source=LAPTOP-HI7MUATS;Initial Catalog=StockSystemdb;Integrated Security=True";
            //Connecting to database and querying
            SqlConnection connection = new SqlConnection(connectionString);
            try
            {

                connection.Open();
                //Query statement changes based on the condtions
                if (category == "All Products")
                {
                    string Query = "select * from dbo.Products";
                    SqlCommand createCommand = new SqlCommand(Query, connection);
                    createCommand.ExecuteNonQuery();

                    SqlDataAdapter dataAdp = new SqlDataAdapter(createCommand);
                    DataTable dt = new DataTable("from dbo.Products");

                    //Populates the datagrid with the data from the databsase
                    dataAdp.Fill(dt);
                    table.ItemsSource = dt.DefaultView;
                    dataAdp.Update(dt);
                    connection.Close();
                }
                else
                {
                    string Query = "select * from dbo.Products where Category = '" + category + "'";
                    SqlCommand createCommand = new SqlCommand(Query, connection);
                    createCommand.ExecuteNonQuery();

                    SqlDataAdapter dataAdp = new SqlDataAdapter(createCommand);
                    DataTable dt = new DataTable("from dbo.Products");

                    //Populates the datagrid with the data from the databsase
                    dataAdp.Fill(dt);
                    table.ItemsSource = dt.DefaultView;
                    dataAdp.Update(dt);
                    connection.Close();
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void deleteBtn_Click(object sender, RoutedEventArgs e)
        {
            //Assigning input data to a variable
            barcode = bar.Text;

            //Connection string
            string connectionString = "Data Source=LAPTOP-HI7MUATS;Initial Catalog=StockSystemdb;Integrated Security=True";
            //Database query statement
            string query = "DELETE FROM dbo.Products WHERE Barcode = '" + barcode + "'";

            //Db connection and query
            SqlConnection connection = new SqlConnection(connectionString);
            SqlCommand command = new SqlCommand(query, connection);
            connection.Open();

            //If delete successful, print message to user
            int result = command.ExecuteNonQuery();
            if (result > 0)
            {
                MessageBox.Show("Product deleted successfuly");
            }
            connection.Close();
        }
    }
}
