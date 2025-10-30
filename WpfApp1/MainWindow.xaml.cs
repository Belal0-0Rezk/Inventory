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
using WpfApp1.Data;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MyDbcontext db = new MyDbcontext();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = txtEmail.Text;
            int password = int.Parse(txtPassword.Password);

            var newuser = db.User.FirstOrDefault(u => u.Email == email && u.Password == password);
            if (newuser == null)
            {
                lblMessage.Text = "Please Enter Valid Entries";
            }
            else
            {
                if (newuser.Role == "Administrator")
                {
                    AdministratorWindow adminDashboard = new AdministratorWindow();
                    adminDashboard.Show();
                    this.Close();
                }
                else if (newuser.Role == "Stock Clerk")
                {
                    Stock__ClerkWindow userDashboard = new Stock__ClerkWindow();
                    userDashboard.Show();
                    this.Close();
                }
            }
        }
    }
}