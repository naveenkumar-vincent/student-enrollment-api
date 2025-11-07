using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Domain.Entities
{
    public class Parent
    {
        public int ParentId { get; set; }
        public int StudentId { get; set; }
        public string FatherName { get; set; } = string.Empty;
        public string MotherName { get; set; } = string.Empty;
        public string? Caste { get; set; }
        public string? ParentEmail { get; set; }
        public string? ParentMobile { get; set; }

        public Student? Student { get; set; }
    }
}
