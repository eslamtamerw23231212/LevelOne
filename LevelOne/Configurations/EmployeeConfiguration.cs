using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne.Configurations
{
    internal class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.HasKey(E => E.Id);
            builder.Property(E => E.Name);
            builder.Property(E => E.Age);
            builder.Property(E => E.Salary);
            builder.Property(E => E.EmailAddress);
            builder.Property(E => E.PhoneNumber)
                .HasColumnName("Name01")
                .IsRequired(false);
            //
            builder.HasOne(E => E.Department)
                .WithOne(E => E.Employee)
                .HasForeignKey<Department>(E => E.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);
            //
            //builder.HasOne(E => E.Department)
            //     .WithMany(E => E.Employees)
            //     .HasForeignKey(E => E.DepartmentId)
            //     .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
