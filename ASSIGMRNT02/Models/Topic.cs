using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Models
{
    
    internal class Topic
    {
        public int TopicId { get; set; }

        public string TopicName { get; set; }

        //topic has many courses
        public ICollection<Course> Topiccourses { get; set; }
    }
}
