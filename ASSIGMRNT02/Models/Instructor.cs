using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    [Table("Instructors")]
    internal class Instructor
    {
        public int InstructorId { get; set; }

        public string Name { get; set; }

        public decimal Salary { get; set; }

        public decimal bounce { get; set; }

        public String? Adress { get; set; }

        public decimal HourRate { get; set; }

        public int DepartmentID { get; set; }

        [InverseProperty("Instructor")]
        public ICollection<Course_Inst> Course_Insts { get; set; }

        [InverseProperty("InstructorsDep")]
        public Department Department { get; set; }

    }
}
