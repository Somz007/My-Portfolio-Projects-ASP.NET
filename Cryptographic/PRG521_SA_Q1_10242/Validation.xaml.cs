using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace PRG521_SA_Q1_10242
{
    /// <summary>
    /// Interaction logic for Validation.xaml
    /// </summary>
    public partial class Validation : Window
    {
        SqlConnection Gon;
        SqlCommand cmd;
        SqlDataReader reader;
        static String ConnectionString = @"Data Source=LAPTOP-HI7MUATS;Initial Catalog=CoffeeShopeDB;Integrated Security=True;User ID=sa;Password=1234;";

        public Validation()
        {
            InitializeComponent();
        }

        private void Confirm(object sender, RoutedEventArgs e)
        {
            String message = "Invalid Credentials";
            try
            {
                Gon = new SqlConnection(ConnectionString);
                Gon.Open();
                cmd = new SqlCommand("Select * from ManagerTable where Username=Username", Gon);
                cmd.Parameters.AddWithValue("@Username", UserName.Text.ToString());
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (reader["Password"].ToString().Equals(UserPassword.Password.ToString(), StringComparison.InvariantCulture))
                    {
                        message = "1";
                        UserInfo.CustomerEmail = UserName.Text.ToString();
                        UserInfo.CustomerName = reader["Username"].ToString();
                    }
                }
                reader.Close();
                reader.Dispose();
                cmd.Dispose();
                Gon.Close();
            }
            catch (Exception ex)
            {
                message = ex.Message.ToString();
            }
            if (message == "1")
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
                string query = "SELECT [Id_Sale],[Quantity],[Description],[Price],[Total],[date] FROM dbo.SalesTable";
                string connectionSql = @"Data Source=LAPTOP-HI7MUATS;Initial Catalog=CoffeeShopeDB;Integrated Security=True;";
                StreamWriter myFile = new StreamWriter("C:\\Users\\Semeshan\\Desktop\\BackUpSale.txt");
                using (SqlConnection connection = new SqlConnection(connectionSql))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();
                    try
                    {
                        while (reader.Read())
                        {
                            myFile.WriteLine(String.Format("{0}, {1}, {2}, {3}, {4}, {5}",
                            reader["Id_Sale"], reader["Quantity"], reader["Description"], reader["Price"], reader["Total"], reader["date"]));
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                    finally
                    {
                        reader.Close();
                        myFile.Close();
                    }
                }
            }
            else
                MessageBox.Show(message, "Info");
        }
    }
}
