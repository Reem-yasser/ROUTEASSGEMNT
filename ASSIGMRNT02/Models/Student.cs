using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    [Table("Students")]
    internal class Student
    {
        public int StudentId { get; set; }

        public string FName { get; set; }

        public string LName { get; set; }

        public string? Address { get; set; }

        public int Age { get; set; }

        public int DepartmentId { get; set; }

        [InverseProperty("Student")]
        public ICollection<Stud_Course> Stud_Courses { get; set; }

        public Department Department { get; set; }

    }
}
