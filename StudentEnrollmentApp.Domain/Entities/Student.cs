using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Domain.Entities
{
    public class Student
    {
        public int StudentId { get; set; }
        public string AckId { get; set; } = $"ACK-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}";
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public DateTime Dob { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string? Photo { get; set; }
        public string? Nationality { get; set; }
        public string? GovtIdType { get; set; }
        public string? GovtIdNumber { get; set; }
        public string? Mark { get; set; }
        public string? Marksheet { get; set; }
        public DateTime SubmissionDate { get; set; } = DateTime.UtcNow;

        
        public AcademicInfo? AcademicInfo { get; set; }
        public BankInfo? BankInfo { get; set; }
        public Parent? Parent { get; set; }
        public Address? Address { get; set; }
    }
}
