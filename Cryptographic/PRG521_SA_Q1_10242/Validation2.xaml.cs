using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
    /// Interaction logic for Validation2.xaml
    /// </summary>
    public partial class Validation2 : Window
    {
        SqlConnection gon;
        SqlCommand cmd;
        SqlDataReader reader;
        static String connectionString = @"Data Source=LAPTOP-HI7MUATS;Initial Catalog=CoffeeShopeDB;Integrated Security=True;User ID=sa;Password=1234;";
        public Validation2()
        {
            InitializeComponent();
        }
        private void Confirm2(object sender, RoutedEventArgs e)
        {
            String message = "Invalid Credentials";
            try
            {
                gon = new SqlConnection(connectionString);
                gon.Open();
                cmd = new SqlCommand("Select * from ManagerTable where Username=Username", gon);
                cmd.Parameters.AddWithValue("@Username", txtUserId.Text.ToString());
                reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (reader["Password"].ToString().Equals(txtPassword.Password.ToString(), StringComparison.InvariantCulture))
                    {
                        message = "1";
                    }
                }
                reader.Close();
                reader.Dispose();
                cmd.Dispose();
                gon.Close();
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
            }
            else
                MessageBox.Show(message, "Info");
        }
    }
}