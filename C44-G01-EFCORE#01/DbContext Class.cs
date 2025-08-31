using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C44_G01_EFCORE_01
{
    using global::ITISchema;
    using Microsoft.EntityFrameworkCore;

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
                optionsBuilder.UseSqlServer(@"Server=.;Database=ITIDb;Trusted_Connection=True;");
            }
        }
    }

}
