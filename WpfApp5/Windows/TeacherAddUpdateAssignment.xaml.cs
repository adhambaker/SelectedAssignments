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
    /// Interaction logic for TeacherUpdateAssignment.xaml
    /// </summary>
    public partial class TeacherAddUpdateAssignment : Window
    {
        App_DbContext db = new App_DbContext();
        int studentID;
        int? assignmentID;
        Assignment? CheckedAssignment;

        public TeacherAddUpdateAssignment(int studentId,int? assignmentId = null )
        {
            InitializeComponent();
            studentID = studentId;
            assignmentID = assignmentId;
            loadAssignment();
        }

        private void loadAssignment()
        {
            if (assignmentID != null)
            {
                CheckedAssignment = db.Assignments
                    .FirstOrDefault(x => x.AssignmentId == assignmentID);
                TitleTxt.Text = CheckedAssignment.Title;
                DescTxt.Text = CheckedAssignment.Description;
                StatusCmBox.Text = CheckedAssignment.Type;
            }
        }
        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var title = TitleTxt.Text;
            var desc = DescTxt.Text;
            var status = StatusCmBox.Text;

            if (string.IsNullOrWhiteSpace(title) ||
                    string.IsNullOrWhiteSpace(desc) ||
                    string.IsNullOrWhiteSpace(status))
            {
                MessageBox.Show("please enter the data");
                return;
            }
            if (assignmentID == null)
            {
                Assignment assignment = new Assignment()
                {
                    Title = title,
                    Description = desc,
                    Type = status,
                    StudentId = studentID
                };

                db.Assignments.Add(assignment);
                
            }
            else
            {
                CheckedAssignment.Title = title;
                CheckedAssignment.Description= desc;
                CheckedAssignment.Type = status;

                db.Assignments.Update(CheckedAssignment);
                
            }
            db.SaveChanges();
            this.Close();

        }
    }
}
