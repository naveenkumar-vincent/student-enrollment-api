using StudentEnrollmentApp.Domain.Entities;

namespace StudentEnrollmentApp.Infrastructure.Persistence
{
    public static class DatabaseSeeder
    {
        public static void Seed(AppDbContext context)
        {
            // Make sure database exists
            context.Database.EnsureCreated();

            if (!context.Students.Any())
            {

                var student = new Student
                {
                    FullName = "Test Student",
                    Email = "student1@example.com",
                    Mobile = "9998887776",
                    Dob = new DateTime(2001, 5, 12),
                    Gender = "Male",
                    Nationality = "Indian",
                    GovtIdType = "Aadhar",
                    GovtIdNumber = "1234-5678-9012",
                    Parent = new Parent
                    {
                        FatherName = "Rajesh Kumar",
                        MotherName = "Sita Devi",
                        Caste = "General",
                        ParentEmail = "parents@example.com",
                        ParentMobile = "9876543210"
                    },
                    Address = new Address
                    {
                        Line1 = "123 Main Street",
                        Line2 = "Apt 4B",
                        Line3 = "Hyderabad, Telangana"
                    },
                    AcademicInfo = new AcademicInfo
                    {
                        DepartmentId = 1,
                        CourseId = 2
                    },
                    BankInfo = new BankInfo
                    {
                        AccountHolder = "Test Student",
                        BankName = "State Bank of India",
                        IfscCode = "SBIN0001234",
                        PreBookingFee = 5000
                    }
                };

                context.Students.Add(student);
                context.SaveChanges();
            }
        }
    }
}
