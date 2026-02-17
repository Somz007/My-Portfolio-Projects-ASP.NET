using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace CoffeeShop
{
    public partial class MainWindow : Window
    {

        string late, p1;
        private string alcohol;

        public MainWindow()
        {
            this.InitializeComponent();


        }

        private void TotalOrderSummary(object sender, RoutedEventArgs e)
        {

            if (small.IsChecked == true)
            {
                if (combo1.Text == "Late")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 18 + "              " + 18 + "\n";
                    }
                }
                if (combo1.Text == "Late")
                {
                    if (combo2.Text == "2")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 18 + "              " + 36 + "\n";
                    }
                    if (combo1.Text == "Late")
                    {
                        if (combo2.Text == "3")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 18 + "              " + 54 + "\n";
                        }
                        if (combo1.Text == "Late")
                        {
                            if (combo2.Text == "4")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 18 + "              " + 72 + "\n";
                            }
                            if (combo1.Text == "Late")
                            {
                                if (combo2.Text == "5")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 18 + "              " + 90 + "\n";
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Americano")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 19 + "              " + 19 + "\n";
                    }
                    if (combo1.Text == "Americano")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 19 + "              " + 38 + "\n";
                        }
                        if (combo1.Text == "Americano")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 19 + "              " + 57 + "\n";
                            }
                            if (combo1.Text == "Americano")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 19 + "              " + 76 + "\n";
                                }
                                if (combo1.Text == "Americano")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 19 + "              " + 95 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Cappuccino")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 22 + "             " + 22 + "\n";
                    }
                    if (combo1.Text == "Cappuccino")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 22 + "             " + 44 + "\n";
                        }
                        if (combo1.Text == "Cappuccino")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 22 + "             " + 66 + "\n";
                            }
                            if (combo1.Text == "Cappuccino")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 22 + "             " + 88 + "\n";
                                }
                                if (combo1.Text == "Cappuccino")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 22 + "             " + 110 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Espresso")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 25 + "              " + 25 + "\n";
                    }
                    if (combo1.Text == "Espresso")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 25 + "              " + 50 + "\n";
                        }
                        if (combo1.Text == "Espresso")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 25 + "              " + 75 + "\n";
                            }
                            if (combo1.Text == "Espresso")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 25 + "              " + 100 + "\n";
                                }
                                if (combo1.Text == "Espresso")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 25 + "              " + 125 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Macchiato")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 23 + "              " + 23 + "\n";
                    }
                    if (combo2.Text == "2")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 23 + "              " + 46 + "\n";
                    }
                    if (combo2.Text == "3")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 23 + "              " + 69 + "\n";
                    }
                    if (combo2.Text == "4")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 23 + "              " + 92 + "\n";
                    }
                    if (combo2.Text == "5")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 23 + "              " + 115 + "\n";
                    }
                }

            }
            if (medium.IsChecked == true)
            {
                if (combo1.Text == "Late")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 20 + "              " + 20 + "\n";
                    }
                }
                if (combo1.Text == "Late")
                {
                    if (combo2.Text == "2")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 20 + "              " + 40 + "\n";
                    }
                    if (combo1.Text == "Late")
                    {
                        if (combo2.Text == "3")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 20 + "              " + 60 + "\n";
                        }
                        if (combo1.Text == "Late")
                        {
                            if (combo2.Text == "4")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 20 + "              " + 80 + "\n";
                            }
                            if (combo1.Text == "Late")
                            {
                                if (combo2.Text == "5")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 20 + "              " + 100 + "\n";
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Americano")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 20 + "              " + 20 + "\n";
                    }
                    if (combo1.Text == "Americano")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 20 + "              " + 40 + "\n";
                        }
                        if (combo1.Text == "Americano")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 20 + "              " + 60 + "\n";
                            }
                            if (combo1.Text == "Americano")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 20 + "              " + 80 + "\n";
                                }
                                if (combo1.Text == "Americano")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 20 + "              " + 100 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Cappuccino")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 27 + "             " + 27 + "\n";
                    }
                    if (combo1.Text == "Cappuccino")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 27 + "             " + 54 + "\n";
                        }
                        if (combo1.Text == "Cappuccino")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 27 + "             " + 81 + "\n";
                            }
                            if (combo1.Text == "Cappuccino")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 27 + "             " + 108 + "\n";
                                }
                                if (combo1.Text == "Cappuccino")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 27 + "             " + 135 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Espresso")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 27 + "              " + 27 + "\n";
                    }
                    if (combo1.Text == "Espresso")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 27 + "              " + 54 + "\n";
                        }
                        if (combo1.Text == "Espresso")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 27 + "              " + 81 + "\n";
                            }
                            if (combo1.Text == "Espresso")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 27 + "              " + 108 + "\n";
                                }
                                if (combo1.Text == "Espresso")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 27 + "              " + 135 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Macchiato")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 26 + "              " + 26 + "\n";
                    }
                    if (combo2.Text == "2")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 26 + "              " + 52 + "\n";
                    }
                    if (combo2.Text == "3")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 26 + "              " + 78 + "\n";
                    }
                    if (combo2.Text == "4")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 26 + "              " + 104 + "\n";
                    }
                    if (combo2.Text == "5")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 26 + "              " + 130 + "\n";
                    }
                }

            }

            if (large.IsChecked == true)
            {
                if (combo1.Text == "Late")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 22 + "              " + 22 + "\n";
                    }
                }
                if (combo1.Text == "Late")
                {
                    if (combo2.Text == "2")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 22 + "              " + 44 + "\n";
                    }
                    if (combo1.Text == "Late")
                    {
                        if (combo2.Text == "3")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 22 + "              " + 66 + "\n";
                        }
                        if (combo1.Text == "Late")
                        {
                            if (combo2.Text == "4")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 22 + "              " + 88 + "\n";
                            }
                            if (combo1.Text == "Late")
                            {
                                if (combo2.Text == "5")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "                       " + 22 + "              " + 110 + "\n";
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Americano")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 25 + "              " + 25 + "\n";
                    }
                    if (combo1.Text == "Americano")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 25 + "              " + 50 + "\n";
                        }
                        if (combo1.Text == "Americano")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 25 + "              " + 75 + "\n";
                            }
                            if (combo1.Text == "Americano")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 25 + "              " + 100 + "\n";
                                }
                                if (combo1.Text == "Americano")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "            " + 25 + "              " + 125 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Cappuccino")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 31 + "             " + 31 + "\n";
                    }
                    if (combo1.Text == "Cappuccino")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 31 + "             " + 62 + "\n";
                        }
                        if (combo1.Text == "Cappuccino")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 31 + "             " + 93 + "\n";
                            }
                            if (combo1.Text == "Cappuccino")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 31 + "             " + 124 + "\n";
                                }
                                if (combo1.Text == "Cappuccino")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "           " + 31 + "             " + 155 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Espresso")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 30 + "              " + 30 + "\n";
                    }
                    if (combo1.Text == "Espresso")
                    {
                        if (combo2.Text == "2")
                        {
                            textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 30 + "              " + 60 + "\n";
                        }
                        if (combo1.Text == "Espresso")
                        {
                            if (combo2.Text == "3")
                            {
                                textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 30 + "              " + 90 + "\n";
                            }
                            if (combo1.Text == "Espresso")
                            {
                                if (combo2.Text == "4")
                                {
                                    textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 30 + "              " + 120 + "\n";
                                }
                                if (combo1.Text == "Espresso")
                                {
                                    if (combo2.Text == "5")
                                    {
                                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "                " + 30 + "              " + 150 + "\n";
                                    }
                                }
                            }
                        }
                    }
                }
                if (combo1.Text == "Macchiato")
                {
                    if (combo2.Text == "1")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 35 + "              " + 35 + "\n";
                    }
                    if (combo2.Text == "2")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 35 + "              " + 70 + "\n";
                    }
                    if (combo2.Text == "3")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 35 + "              " + 105 + "\n";
                    }
                    if (combo2.Text == "4")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 35 + "              " + 140 + "\n";
                    }
                    if (combo2.Text == "5")
                    {
                        textbox1.Text += combo2.Text + "                 " + combo1.Text + "             " + 35 + "              " + 175 + "\n";
                    }
                }

            }
        }

        private void addbtn(object sender, RoutedEventArgs e)
        {
            int count = 5;
            count++;
            {
                string connectionString = "Data Source=LAPTOP-E43PJJR7;Initial Catalog=CoffeeShopeDB;Integrated Security=True";
                string query = "INSERT INTO dbo.SalesTable (Id_Sale,Quantity,Description,Price,Total,date) " +
        "VALUES ('" + count + "','" + combo2.Text + "','" + combo1.Text + "', '" + alcohol + "','" + alcohol + "','" + DateTime.Now + "')";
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

        }
private void SaveToTxt(object sender, RoutedEventArgs e)
        {
         
            Login login = new Login();
            login.Show();
           

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            DispatcherTimer timer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Normal, (object s, EventArgs ev) =>
            {
                this.myDateTime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy HH':'mm':'ss ");
            }, this.Dispatcher);
            timer.Start();
        }
        private void Window(object sender, RoutedEventArgs e)
        {
            DispatcherTimer timer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Normal, (object s, EventArgs ev) =>
            {
                this.myDateTimeTest.Text = DateTime.Now.ToString("ddd, dd MMM yyyy HH':'mm':'ss ");
            }, this.Dispatcher);
            timer.Start();
        }

        private void comboload(object sender, RoutedEventArgs e)
        {
            DispatcherTimer timer = new DispatcherTimer(TimeSpan.FromSeconds(1), DispatcherPriority.Normal, (object s, EventArgs ev) =>
            {
                this.myDateTime.Text = DateTime.Now.ToString("ddd, dd MMM yyyy HH':'mm':'ss ");
            }, this.Dispatcher);
            timer.Start();
        }


        private void print(object sender, RoutedEventArgs e)
        {
            if (table.Text.Length == 0)
            {
                MessageBox.Show("Please display information by Pressing b3");
            }
            if (table.Text.Length != 0)
            {
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == true)
                {

                    FlowDocument flowDocument = new FlowDocument();
                    flowDocument.PagePadding = new Thickness(50);
                    flowDocument.Blocks.Add(new Paragraph(new Run(myDateTime.Text)));
                    flowDocument.Blocks.Add(new Paragraph(new Run(table.Text)));


                    printDialog.PrintDocument((((IDocumentPaginatorSource)flowDocument).DocumentPaginator), "Using Paginator");
                }
            }
        }

        private void load(object sender, RoutedEventArgs e)
        {
            heading.Text = "Qtity         |" + "Description         |" + "Price         |" + "Total        |";
        }
        private void DisplayInfos(object sender, RoutedEventArgs e)
        {
       
            Login2 login2 = new Login2();
            login2.Show();

            

            if (daily.IsChecked == true)
            {
                try
                {
                    //Connection string
                    string dbConnection = "Data Source=LAPTOP-E43PJJR7;Initial Catalog=CoffeeShopeDB;Integrated Security=True";

                    SqlConnection connect = new SqlConnection(dbConnection);
                    connect.Open();

                    SqlCommand command = new SqlCommand("SELECT * FROM dbo.SalesTable WHERE date = @date ", connect);
                    command.Parameters.AddWithValue("@date", Caldates.ToString());

                    string dataString ="\nQuantity    |Description     |Price      |Total       |Date\n";

                    SqlDataReader da = command.ExecuteReader();
                    if (da.HasRows)
                    {
                        while (da.Read())
                        {
                            int Quant = da.GetInt32(1);
                            string Disc = da.GetString(2);
                            double Price = da.GetDouble(3);
                            double Tot = da.GetDouble(4);
                            DateTime Date = da.GetDateTime(5);

                            dataString = dataString + "\n" + Quant + "                 " + Disc + "         R" + Price + "       R" + Tot + "          " + Date;
                            table.Text = dataString;
                        }

                    }
                    else
                    {
                        table.Text = "\n\nNo Data Available on this given day";
                    }
                    da.Close();
                    connect.Close();
                }
                catch (Exception )
                {
                    MessageBox.Show("Please select date from calendar");
                }
              
            }
            if (monthly.IsChecked == true)
            {
                try
                {
                    //Connection string
                    string dbConnection = "Data Source=LAPTOP-E43PJJR7;Initial Catalog=CoffeeShopeDB;Integrated Security=True";

                    SqlConnection connect = new SqlConnection(dbConnection);
                    connect.Open();

                    string dateString = Caldates.ToString();
                    string monthString = dateString.Substring(5, 2);

                    int monthInt = int.Parse(monthString);

                    SqlCommand command = new SqlCommand("SELECT * FROM dbo.SalesTable WHERE MONTH(date) = @month", connect);
                    command.Parameters.AddWithValue("@month", monthInt);

                    string dataString = "\nQuantity    |Description     |Price      |Total       |Date\n";

                    SqlDataReader da = command.ExecuteReader();
                    if (da.HasRows)
                    {
                        while (da.Read())
                        {
                            int Quant = da.GetInt32(1);
                            string Disc = da.GetString(2);
                            double Price = da.GetDouble(3);
                            double Tot = da.GetDouble(4);
                            DateTime Date = da.GetDateTime(5);

                            dataString = dataString + "\n" + Quant + "                 " + Disc + "         R" + Price + "       R" + Tot + "          " + Date;
                            table.Text = dataString;
                        }

                    }
                    else
                    {
                        table.Text ="\n\nNo information for this month";
                    }
                    da.Close();
                    connect.Close();
                }
                catch (Exception)
                {
                    MessageBox.Show("Please select date from calendar");
                }
            }
            if (yearly.IsChecked == true)
            {
                try
                {
                    //Connection string
                    string dbConnection = "Data Source=LAPTOP-E43PJJR7;Initial Catalog=CoffeeShopeDB;Integrated Security=True";

                    SqlConnection connect = new SqlConnection(dbConnection);
                    connect.Open();

                    string dateString = Caldates.ToString();
                    string yearString = dateString.Substring(0, 4);

                    int yearInt = int.Parse(yearString);

                    SqlCommand command = new SqlCommand("SELECT * FROM dbo.SalesTable WHERE YEAR(date) = @year", connect);
                    command.Parameters.AddWithValue("@year", yearInt);

                    string dataString = "\nQuantity    |Description     |Price      |Total       |Date\n";

                    SqlDataReader da = command.ExecuteReader();
                    if (da.HasRows)
                    {
                        while (da.Read())
                        {
                            int Quant = da.GetInt32(1);
                            string Disc = da.GetString(2);
                            double Price = da.GetDouble(3);
                            double Tot = da.GetDouble(4);
                            DateTime Date = da.GetDateTime(5);

                            dataString = dataString + "\n" + Quant + "                 " + Disc + "           R" + Price + "        R" + Tot + "          " + Date;
                            table.Text = dataString;
                        }

                    }
                    else
                    {
                        table.Text = "\n\nNo information for this year";
                    }
                    da.Close();
                    connect.Close();
                }
                catch (Exception )
                {
                    MessageBox.Show("Please select date from calendar");
                }
            }
           
        }
    }
}

   
    


            
        
    
    
    
    

