using ASSIGMENT01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Context
{
    internal class Course_InstConfiguration : IEntityTypeConfiguration<Course_Inst>
    {
        public void Configure(EntityTypeBuilder<Course_Inst> builder)
        {
            builder.HasKey(ci => new { ci.InstructorID, ci.CourseId });

            builder.Property(ci => ci.Evaluate)
               .HasMaxLength(100)
               .HasColumnType("nvarchar(100)");
        }
    }
}
