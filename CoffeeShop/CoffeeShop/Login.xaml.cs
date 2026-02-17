using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace CoffeeShop
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataReader reader;
        static String connectionString = @"Data Source=LAPTOP-E43PJJR7;Initial Catalog=CoffeeShopeDB;Integrated Security=True;User ID=sa;Password=1234;";

        public Login()
        {
            InitializeComponent();
        }

        private void btnLogin_Click_1(object sender, RoutedEventArgs e)
        {
            String message = "Invalid Credentials";
            try
            {

                con = new SqlConnection(connectionString);
                con.Open();
                cmd = new SqlCommand("Select * from ManagerTable where Username=Username", con);
                cmd.Parameters.AddWithValue("@Username", txtUserId.Text.ToString());
                reader = cmd.ExecuteReader();
               
                if (reader.Read())
                {
                    if (reader["Username"].ToString().Equals(txtUserId.Text.ToString(), StringComparison.InvariantCulture))
                        if (reader["Password"].ToString().Equals(txtPassword.Password.ToString(), StringComparison.InvariantCulture))
                    {
                        message = "1";
                        UserInfo.CustomerEmail = txtUserId.Text.ToString();
                        UserInfo.CustomerName = reader["Username"].ToString();
                    }
                }

                reader.Close();
                reader.Dispose();
                cmd.Dispose();
                con.Close();

            }
            catch (Exception ex)
            {
                message = ex.Message.ToString();
            }
            if (message == "1")
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Hide();
                this.Close();
                string query = "SELECT [Id_Sale],[Quantity],[Description],[Price],[Total],[date] FROM dbo.SalesTable";
                string connectionSql = @"Data Source=LAPTOP-E43PJJR7;Initial Catalog=CoffeeShopeDB;Integrated Security=True;";
                StreamWriter myFile = new StreamWriter("C:\\Users\\user\\OneDrive\\Desktop\\BackUpSale.txt");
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
                            "ID: "+reader["Id_Sale"], "Qtity: " + reader["Quantity"], "Description: " + reader["Description"], "Price: " + reader["Price"], "Total: " + reader["Total"], "Date: " + reader["date"]));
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


        private void btnClose_Click_1(object sender, RoutedEventArgs e)
        {
            
        }
    }
}
