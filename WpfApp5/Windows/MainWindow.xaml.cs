using Microsoft.IdentityModel.Tokens;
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
using WpfApp5.Data;
using WpfApp5.Windows;

namespace WpfApp5
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        App_DbContext db = new App_DbContext();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string u = UserNameTxt.Text;
            string p = PasswordTxt.Password;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p))
            {
                MessageBox.Show("please enter UserName and password");
                return;
            }

            var user = db.Teachers.FirstOrDefault(x => x.TeacherUserName == u && x.TeacherPassword == p);

            if (user == null)
            {
                MessageBox.Show("user doesn't exist");
                return;
            }

            TeacherWindow teacherWindow = new TeacherWindow();
            teacherWindow.Show();
            this.Close();
            return;
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string u = UserNameTxt.Text;
            string p = PasswordTxt.Password;

            if (string.IsNullOrWhiteSpace(u) || string.IsNullOrWhiteSpace(p)) {
                MessageBox.Show("please enter UserName and password");
                return;
            }

            var user = db.Students.FirstOrDefault(x => x.UserName == u && x.Password == p);

            if (user == null) {
                MessageBox.Show("user doesn't exist");
                return;
            }

            StudentWindow studentWindow = new StudentWindow(user.StudentId);
            studentWindow.Show();
            this.Close();
            return;
        }
    }
}

//  id     username    password
//  1      adham       123              
//  2      ali         ali
//  3      jo          jo123
