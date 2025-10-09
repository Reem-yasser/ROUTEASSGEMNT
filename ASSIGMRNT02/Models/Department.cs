using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    [Table("Departments")]
    internal class Department
    {
        public int DepartmentId { get; set; }

        public string Name { get; set; }

        public int InstructorId { get; set; }

        public DateTime HiringDate { get; set; }

        // One Department → Many Students
        public ICollection<Student> StudentsDep { get; set; }

        // One Department → Many Instructors
        public ICollection<Instructor> InstructorsDep { get; set; }
    }
}
