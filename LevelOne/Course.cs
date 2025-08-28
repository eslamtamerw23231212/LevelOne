using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LevelOne
{
    public class Course
    {
        public int Id { get; set; }
        public string Tiltle { get; set; }
        public ICollection<StudentCourse> studentCourses { get; set; } = new HashSet<StudentCourse>();
    }
}
