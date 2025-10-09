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
    internal class StudentConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.Property(s => s.FName)
            .HasMaxLength(50)
            .IsRequired();

            builder.Property(s => s.LName)
                   .HasMaxLength(50)
                   .IsRequired();

            builder.Property(s => s.Address)
                   .HasMaxLength(100);
        }
    }


}