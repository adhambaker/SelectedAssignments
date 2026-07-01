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
using System.Windows.Shapes;
using WpfApp5.Data;
using WpfApp5.Model;

namespace WpfApp5.Windows
{
    /// <summary>
    /// Interaction logic for TeacherWindow.xaml
    /// </summary>
    public partial class TeacherWindow : Window
    {
        App_DbContext db = new App_DbContext();
        Student? SelectedStudent;
        public TeacherWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            DgStudents.ItemsSource = db.Students.ToList();
        }

        private void ClearInputs()
        {
            StudentNameTxt.Text = "";
            StudentAgeTxt.Text = "";
            UserNameTxt.Text = "";
            PasswordTxt.Text = "";
            SelectedStudent = null;
            DgStudents.SelectedItem = null;
        }

        private void DgStudents_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedStudent = DgStudents.SelectedItem as Student;
            if (SelectedStudent != null) {
                StudentNameTxt.Text = SelectedStudent.StudentName;
                StudentAgeTxt.Text = SelectedStudent.StudentAge.ToString();
                UserNameTxt.Text = SelectedStudent.UserName;
                PasswordTxt.Text= SelectedStudent.Password;
            }
        }

        private void DgStudents_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if(e.PropertyName== "assignments")
            {
                e.Cancel= true;
            }
        }

        private void AddStudentBtn_Click(object sender, RoutedEventArgs e)
        {
            var name = StudentNameTxt.Text;
            var age = StudentAgeTxt.Text;
            var username = UserNameTxt.Text;
            var password = PasswordTxt.Text;


            
            if (string.IsNullOrWhiteSpace(name)
                || string.IsNullOrWhiteSpace(age)
                || string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("you have to insert all boxes");
                return;
            }

            var user = db.Students.Any(x => x.UserName == username);

            if (user)
            {
                MessageBox.Show("username already exist");
                return;
            }

            Student student = new Student()
            {
                StudentName = name,
                StudentAge = int.TryParse(age, out int a) ? a : 0,
                UserName= username,
                Password= password
            };

            db.Students.Add(student);
            db.SaveChanges();
            LoadData();
            ClearInputs();
        }

        private void UpdateStudentBtn_Click(object sender, RoutedEventArgs e)
        {
            if(SelectedStudent is null)
            {
                MessageBox.Show("you have to select student first");
                return;
            }

            var name = StudentNameTxt.Text;
            var age = StudentAgeTxt.Text;
            var username = UserNameTxt.Text;
            var password = PasswordTxt.Text;



            if (string.IsNullOrWhiteSpace(name)
                || string.IsNullOrWhiteSpace(age)
                || string.IsNullOrWhiteSpace(username)
                || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("you have to insert all boxes");
                return;
            }

            var user = db.Students.Any(x => x.UserName == username);

            if (user)
            {
                MessageBox.Show("username already exist");
                return;
            }


            SelectedStudent.StudentName = name;
            SelectedStudent.StudentAge = int.TryParse(age, out int a) ? a : 0;
            SelectedStudent.UserName = username;
            SelectedStudent.Password = password;
            

            db.SaveChanges();
            LoadData();
            ClearInputs();

        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStudent is null)
            {
                MessageBox.Show("you have to select student first");
                return;
            }

            db.Students.Remove(SelectedStudent);
            db.SaveChanges();
            LoadData() ;
            ClearInputs();
        }

        private void showSelectedAssignmetBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedStudent is null)
            {
                MessageBox.Show("you have to select student first");
                return;
            }

            SelectedAssignment selectedAssignment = new SelectedAssignment(SelectedStudent.StudentId);
            selectedAssignment.Owner = this;
            selectedAssignment.ShowDialog();
            LoadData();



        }

        private void showAllAssignmentBtn_Click(object sender, RoutedEventArgs e)
        {
            AllAssignments allAssignments = new AllAssignments();
            allAssignments.Owner = this;
            allAssignments.ShowDialog();
            LoadData();
        }

        private void logOutBtn_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
}


