using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentEnrollmentApp.Application.DTOs
{
    public class StudentDto
    {
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? Mobile { get; set; }
        public DateTime Dob { get; set; }
        public string? Gender { get; set; }
        public string? Nationality { get; set; }
        public string? GovtIdType { get; set; }
        public string? GovtIdNumber { get; set; }

        public ParentDto? Parent { get; set; }
        public AddressDto? Address { get; set; }
        public AcademicDto? Academic { get; set; }
        public BankDto? Bank { get; set; }
    }

    public class ParentDto
    {
        public string? FatherName { get; set; }
        public string? MotherName { get; set; }
        public string? Caste { get; set; }
        public string? ParentEmail { get; set; }
        public string? ParentMobile { get; set; }
    }

    public class AddressDto
    {
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? Line3 { get; set; }
    }

    public class AcademicDto
    {
        public int DepartmentId { get; set; }
        public int CourseId { get; set; }
    }

    public class BankDto
    {
        public string? AccountHolder { get; set; }
        public string? BankName { get; set; }
        public string? IfscCode { get; set; }
        public decimal PreBookingFee { get; set; }
    }
}
