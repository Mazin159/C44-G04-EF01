using EFW1_ASSIGMENT.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFW1_ASSIGMENT.Contexts
{
    public class ItiDbContext : DbContext
    {
        public ItiDbContext() : base() { }   

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=.;Database=ItiDb;Trusted_Connection=True;Encrypt=False;");
            }
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet <Instructor> Instructors { get; set; }
        public DbSet <Topic> Topic { get; set; }
        public DbSet <Course_Inst> Course_Insts { get; set; }   
        public DbSet <Stud_Course> Stud_Courses { get; set; }   



    }
}
