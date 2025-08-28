using LevelOne.Configurations;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne
{
    internal class EslamFrontDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-IAKU8TK;Database=TamerDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder) //fluent api
        {
            //     modelBuilder.Entity<Employee>()
            //.HasOne(e => e.Department)       
            //.WithMany(d => d.Employees)     
            //.HasForeignKey(e => e.DepartmentId) 
            //.OnDelete(DeleteBehavior.NoAction);

            //     base.OnModelCreating(modelBuilder);
            //     //
            //     modelBuilder.Entity<Department>()
            //         .HasMany(D => D.Employees)
            //         .WithOne(D => D.Department)
            //         .HasForeignKey(D => D.DepartmentId)
            //         .OnDelete(DeleteBehavior.NoAction);

             




            //
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EslamFrontDbContext).Assembly);
            modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
            //
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EslamFrontDbContext).Assembly);
            modelBuilder.ApplyConfiguration(new DepartmentConfiguration());

        }
       public DbSet<Employee> Employees { get; set; }
       public DbSet<Department> Departments { get; set; }
        //DbSet<EmployeeConfiguration> EmployeeConfigurations { get; set; }
        //DbSet<DepartmentConfiguration> DepartmentConfigurations { get; set; }Add
       public DbSet<Address> Addresses { get; set; }
      public  DbSet<Student> Students { get; set; }
      public  DbSet<Course> Courses { get; set; }
     public   DbSet<StudentCourse> StudentCourses { get; set; }
     public   DbSet<StudentAddress> studentAddresses { get; set; }
    }
}
