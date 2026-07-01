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

namespace WpfApp5.Windows
{
    
    public partial class AllAssignments : Window
    {
        App_DbContext db=new App_DbContext();
        public AllAssignments()
        {
            InitializeComponent();
            loadData();
        }

        private void loadData()
        {
            DgAllAssignments.ItemsSource = db.Assignments.ToList();
        }

        private void DgAllAssignments_AutoGeneratingColumn(object sender, DataGridAutoGeneratingColumnEventArgs e)
        {
            if (e.PropertyName == "Student")
            {
                e.Cancel = true;
            }
        }
    }
}
