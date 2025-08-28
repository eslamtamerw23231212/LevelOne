using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne
{
    [Table("Employee")]
    [Owned]
    public class Employee
    {

        [Key]
        //[Owned]
        [StringLength(3,ErrorMessage ="Name is must be more than 3")]
        [MaxLength(50,ErrorMessage ="Max must be more than 50")]
        [Required]
        //[Length(3,50)]
        public int Id { get; set; }
        //[Required]
        //[Column("Name",TypeName ="varchar")]
        //[Length(5,60)]
        public string? Name { get; set; }
        [Range(25,40)]
        [AllowedValues(20,21,22,23,24)]
        [DeniedValues(30,31,32,33,34)]
        public decimal Salary { get; set; }
        public int Age { get; set; }
        [Phone]
        [DataType(DataType.PhoneNumber)]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        [DataType(DataType.EmailAddress)] //DATA Annotation
        public string? EmailAddress { get; set; }
        public int DepartmentId { get; set; }
        [ForeignKey(nameof(DepartmentId))]
        //RelationShip
        public Department Department { get; set; }
        //
        public Address EmpAddress { get; set; }
        //
       
    }
}
