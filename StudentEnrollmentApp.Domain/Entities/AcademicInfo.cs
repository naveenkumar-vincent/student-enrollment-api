using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Domain.Entities
{
     public class AcademicInfo
    {
        public int AcademicId { get; set; }
        public int StudentId { get; set; }
        public int DepartmentId { get; set; }
        public int CourseId { get; set; }

        public Student? Student { get; set; }
       
    }
}
