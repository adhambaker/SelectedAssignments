using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp5.Model
{
    public class Assignment
    {
        public int AssignmentId { get; set; }

        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Type { get; set; } = "";

        
        public int StudentId { get; set; }
        public Student? Student { get; set; }
    }
}
