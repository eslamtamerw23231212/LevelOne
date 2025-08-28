using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne
{
    [PrimaryKey (nameof(StudentId),nameof(AddressId))]
    public class StudentAddress
    {
        public int StudentId { get; set; }
        [ForeignKey(nameof(StudentId))]
        public Student student { get; set; }
        public int AddressId { get; set; }
        [ForeignKey(nameof(AddressId))]

        public Address address { get; set; }
    }
}
