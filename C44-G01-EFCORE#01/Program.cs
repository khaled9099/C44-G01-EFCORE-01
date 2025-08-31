using C44_G01_EFCORE_01.ITISchema;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace ITISchema
{
    public class ITIDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Topic> Topics { get; set; }
        public DbSet<Stud_Course> Stud_Courses { get; set; }
        public DbSet<Course_Inst> Course_Insts { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Change connection string according to your SQL Server
            optionsBuilder.UseSqlServer(@"Server=.;Database=ITIDb;Trusted_Connection=True;");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ITI Schema with EF Core - Code First (No Relations)");
        }
    }
}
