using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    [Table("StudentCourses")]
    internal class Stud_Course
    {
        public int StudentID { get; set; }

        public int CourseID { get; set; }
        
        public int Grade {  get; set; }

        //navigation
        public Student Student { get; set; }
        public Course Studentcourses { get; set; }

    }
}
