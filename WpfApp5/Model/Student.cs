using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp5.Model
{
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public string UserName { get; set; } = "";
        public int StudentAge { get; set; }
        public string Password { get; set; } = "";
        public List<Assignment> assignments { get; set; } = new();
    }
}
