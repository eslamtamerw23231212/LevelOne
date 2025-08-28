using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne
{
    public class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public ICollection<StudentCourse> studentCourses { get; set; } = new HashSet<StudentCourse>();
        //
        public ICollection<StudentAddress> studentAddresses { get; set; } = new HashSet<StudentAddress>();
    }
}
