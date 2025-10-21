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
using TaskManagement.Data;

namespace TaskManagement
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>    
    public partial class MainWindow : Window
        {
            EMPContext context = new EMPContext();
            public MainWindow()
            {
                InitializeComponent();
            }

            private void Button_Click(object sender, RoutedEventArgs e)
            {
                string username = usernamebox.Text;
                string password = Passwordbox.Text;

                if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                {
                    myTextBlock_Copy.Text = "Please enter both username and password!";
                    return;
                }
                var user = context.Users
                    .FirstOrDefault(u => u.UName == username && u.UPassword == password);

                if (user != null)
                {
                    myTextBlock_Copy.Text = "Login successful!";
                    myTextBlock_Copy.Foreground = System.Windows.Media.Brushes.Green;

                    if (user.URole == "Manager")
                    {
                        UserManagement managerPage = new UserManagement();
                        managerPage.Show();
                    }
                    else if (user.URole == "Employee")
                    {
                        ViewTasks employeePage = new ViewTasks();
                        employeePage.Show();
                    }

                    this.Close();
                }
                else
                {
                    myTextBlock_Copy.Text = "Invalid username or password!";
                    myTextBlock_Copy.Foreground = System.Windows.Media.Brushes.Red;
                }
            }
        }
    }