using ASSIGMENT01.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASSIGMENT01.Context
{
    internal class ITDbContext :DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=DESKTOP-485EPI7\SQLEXPRESS;Database=ITICodeFirst;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Topic>(builder =>
            {
                builder.ToTable("Topics");                
                builder.Property(t => t.TopicName)           
                       .HasMaxLength(100)
                       .IsRequired();
            });

            modelBuilder.Entity<Department>(builder =>
            {

                builder.Property(d => d.Name)
                       .HasMaxLength(70)
                       .IsRequired();

                builder.Property(d => d.HiringDate)
                       .HasColumnType("date");
            });

            modelBuilder.Entity<Instructor>(builder =>
            {

                builder.Property(i => i.Name)
                       .HasMaxLength(50)
                       .IsRequired();

                builder.Property(i => i.HourRate)
                        .HasColumnType("decimal(10,2)");

                builder.Property(i => i.bounce)
                      .HasColumnType("decimal(10,2)");

                builder.Property(i => i.Salary)
                      .HasColumnType("decimal(10,2)");
            });



            modelBuilder.ApplyConfiguration(new StudentConfiguration());
            modelBuilder.ApplyConfiguration(new CourseConfiguration());
            modelBuilder.ApplyConfiguration(new Stud_CourseConfiguration());
            modelBuilder.ApplyConfiguration(new Course_InstConfiguration());
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Student> Course { get; set; }
        public DbSet<Student> Course_Insr { get; set; }
        public DbSet<Student> Department { get; set; }
        public DbSet<Student> Instructor { get; set; }
        public DbSet<Student> Stud_Course { get; set; }
        public DbSet<Student> Topic { get; set; }




    }
}
