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
    internal class DepartmentConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.HasKey(D => D.Id);
            builder.Property(D => D.DeptName);
            builder.Property(D => D.DateofCreation);
            builder.Property(D => D.Serial)
                .IsRequired(false);
            //
            builder.HasOne(D => D.Employee)
                .WithOne(D => D.Department)
                .HasForeignKey<Department>(D => D.EmployeeId)
                .OnDelete(DeleteBehavior.NoAction);
            //
            //builder.HasMany(D => D.Employees)
            //    .WithOne(D => D.Department)
            //    .HasForeignKey(D => D.DepartmentId)
            //    .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
