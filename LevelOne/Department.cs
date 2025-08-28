using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne
{
    public class Department
    {
        [Key]
        public int Id { get; set; }
        [Column("Name02",TypeName ="varchar")]
        public string DeptName { get; set; }
        public DateOnly DateofCreation { get; set; }
        public int ? Serial { get; set; }
        //
        public int EmployeeId { get; set; }
        [ForeignKey(nameof(EmployeeId))]
        public Employee Employee { get; set; }
        //
        [InverseProperty(nameof(Employee.Department))]
        public ICollection<Employee> Employees { get; set; } = new HashSet<Employee>();
    }
}
