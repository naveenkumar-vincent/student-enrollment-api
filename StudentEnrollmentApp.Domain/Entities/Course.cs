using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Domain.Entities
{
    public class Course
    {
        public int CourseId { get; set; }
        public int DepartmentId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Duration { get; set; }
        public decimal TotalFee { get; set; }
        public decimal YearlyFee { get; set; }

        public Department? Department { get; set; }
        
    }
}
