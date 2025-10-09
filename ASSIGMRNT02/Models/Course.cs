using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    [Table("Courses")]
    internal class Course
    {
        public int CourseId { get; set; }

        public string Name { get; set; }

        public int Duration  { get; set; }

        public string Description { get; set; }

        public int TopicId { get; set; }

        [InverseProperty("Topiccourses")]
        public Topic Topic { get; set; }

        [InverseProperty("Course")]
        public ICollection<Course_Inst> Course_Insts { get; set; }

        [InverseProperty("Studentcourses")]
        public ICollection<Stud_Course> Stud_Courses { get; set; }

    }
}
