using System;
using System.Collections.Generic;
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
using System.Data.SqlClient;
namespace WpfApp3
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SqlConnection conn = null;
        public MainWindow()
        {
            InitializeComponent();
            SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder();
            builder.DataSource = @"WIZARD\SQLEXPRESS";
            builder.InitialCatalog = "Storage";
            builder.IntegratedSecurity = true;
            SqlDataReader reader = null;
            conn = new SqlConnection(builder.ConnectionString);
            SqlCommand command = null;
            // 1 задание
            //command = new SqlCommand("insert into Storage1 values('door','awdaw','dwwad');",conn);
            // 2 задание
            //command = new SqlCommand("update Storage1 set name = 'window',type = '1',provider = 'ty';", conn);
            // 3 задание
            //command = new SqlCommand("delete from Storage1 where name = 'window' and type = '1' and provider = 'ty';", conn);
            // 4 задание
            //command = new SqlCommand("select top 1 Provider, sum(Amount) as Total from Storage1 group by provider order by Total DESC;", conn);
            //command = new SqlCommand("select top 1 Provider, sum(Amount) as Total from Storage1 group by provider order by Total ASC;", conn);
            command = new SqlCommand("select top 1 Type, sum(Amount) as Total from Storage1 group by Type order by Total ASC;", conn);

            try
            {
                conn.Open();
                //command.ExecuteNonQuery();
                reader = command.ExecuteReader();
                int a = 0;
                while (reader.Read()) 
                {
                    t.Text += reader[a].ToString();
                    
                    a++;
                }
            }  
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (conn == null) 
                {
                    conn.Close();
                }
            }
        }
    }
}
