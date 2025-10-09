using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    [Table("CourseInstructors")]
    internal class Course_Inst
    {
        public int InstructorID { get; set; }

        public int CourseId { get; set; }

        public string Evaluate { get; set; }

        //navigation
        public Instructor Instructor { get; set; }

        public Course Course { get; set; }
    }
}
