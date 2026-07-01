using Microsoft.EntityFrameworkCore;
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
    /// Interaction logic for SelectedAssignment.xaml
    /// </summary>
    public partial class SelectedAssignment : Window
    {
        App_DbContext db =new App_DbContext();
        Assignment? SelectedAssign;
        int studentId;
        public SelectedAssignment(int selectedID)
        {
            InitializeComponent();
            studentId = selectedID;
            LoadSelectedAssignments();
        }

        private void LoadSelectedAssignments()
        {
            DgSelectedAssignments.ItemsSource = null;
            DgSelectedAssignments.ItemsSource = db.Assignments
                .Where(s => s.StudentId == studentId)
                .AsNoTracking()
                .ToList();

            studentDataTxt.Text = $"Student ID ({studentId})";

        }

        private void DgSelectedAssignments_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            SelectedAssign = DgSelectedAssignments.SelectedItem as Assignment;
        }

        private void DgSelectedAssignments_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if(e.PropertyName== "StudentId" || e.PropertyName== "Student")
            {
                e.Cancel = true;
            }
        }

        private void AddAssignmentBtn_Click(object sender, RoutedEventArgs e)
        {
            TeacherAddUpdateAssignment teacherAddUpdateAssignment = new TeacherAddUpdateAssignment(studentId);
            teacherAddUpdateAssignment.Owner = this;
            teacherAddUpdateAssignment.ShowDialog();
            LoadSelectedAssignments();
        }

        private void UpdateAssignmentBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAssign==null)
            {
                MessageBox.Show("select the assignment first");
                return;
            }

            TeacherAddUpdateAssignment teacherAddUpdateAssignment = new TeacherAddUpdateAssignment(studentId,SelectedAssign.AssignmentId);
            teacherAddUpdateAssignment.Owner = this;
            teacherAddUpdateAssignment.ShowDialog();
            LoadSelectedAssignments();

        }

        private void DeleteAssignmentBtn_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAssign == null) {
                MessageBox.Show("select the assignment first");
                return;
            }

            db.Assignments.Remove(SelectedAssign);
            db.SaveChanges();
            SelectedAssign = null;
            DgSelectedAssignments.SelectedItem = null;
            LoadSelectedAssignments();
        }
    }
}
