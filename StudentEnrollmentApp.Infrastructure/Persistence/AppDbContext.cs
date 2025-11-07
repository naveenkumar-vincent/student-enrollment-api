using Microsoft.EntityFrameworkCore;
using StudentEnrollmentApp.Domain.Entities;

namespace StudentEnrollmentApp.Infrastructure.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Parent> Parents => Set<Parent>();
        public DbSet<Address> Addresses => Set<Address>();
        public DbSet<AcademicInfo> AcademicInfos => Set<AcademicInfo>();
        public DbSet<BankInfo> BankInfos => Set<BankInfo>();
        public DbSet<Course> Courses => Set<Course>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Convert DateTime to UTC
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(DateTime) || property.ClrType == typeof(DateTime?))
                    {
                        property.SetValueConverter(
                            new Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter<DateTime, DateTime>(
                                v => v.ToUniversalTime(),
                                v => DateTime.SpecifyKind(v, DateTimeKind.Utc)
                            )
                        );
                    }
                }
            }

            modelBuilder.Entity<Student>(b =>
            {
                b.HasKey(s => s.StudentId);
                b.Property(s => s.FullName).IsRequired().HasMaxLength(100);

                b.HasOne(s => s.AcademicInfo)
                 .WithOne(ai => ai.Student)
                 .HasForeignKey<AcademicInfo>(ai => ai.StudentId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(s => s.BankInfo)
                 .WithOne(bi => bi.Student)
                 .HasForeignKey<BankInfo>(bi => bi.StudentId)
                 .OnDelete(DeleteBehavior.Cascade);

                b.HasOne(s => s.Parent)
                 .WithOne(p => p.Student)
                 .HasForeignKey<Parent>(p => p.StudentId)   
                 .OnDelete(DeleteBehavior.Restrict);

                b.HasOne(s => s.Address)
                 .WithOne(a => a.Student)
                 .HasForeignKey<Address>(a => a.StudentId)  
                 .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Course>(b =>
            {
                b.HasKey(c => c.CourseId);
                b.Property(c => c.Name).IsRequired().HasMaxLength(100);
                b.Property(c => c.Duration).HasMaxLength(50);
                b.Property(c => c.TotalFee).HasColumnType("decimal(10,2)");
                b.Property(c => c.YearlyFee).HasColumnType("decimal(10,2)");

                b.HasOne(c => c.Department)
                    .WithMany(d => d.Courses)
                    .HasForeignKey(c => c.DepartmentId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            //    departmentCourses = {
            //    Science: ["Biology", "Physics", "Chemistry"],
            //    Commerce: ["Accounting", "Economics", "Business"],
            //    Arts: ["History", "Psychology", "Sociology"],
            //    Engineering: ["Civil", "CSE", "EEE", "ECE", "Mechanical"]
            //    coursesFee = {
            //    Science: { Duration: "3 years", Fee: "₹ 75,000", YearFee: "₹ 25,000" },
            //    Commerce: { Duration: "2 years", Fee: "₹ 50,000", YearFee: "₹ 25,000" },
            //    Arts: { Duration: "3 years", Fee: "₹ 90,000", YearFee: "₹ 30,000" },
            //    Engineering: { Duration: "4 years", Fee: "₹ 1,60,000", YearFee: "₹ 40,000" }

            // === Seed Departments ===
            modelBuilder.Entity<Department>().HasData(
                new Department { DepartmentId = 1, Name = "Science" },
                new Department { DepartmentId = 2, Name = "Commerce" },
                new Department { DepartmentId = 3, Name = "Arts" },
                new Department { DepartmentId = 4, Name = "Engineering" }
            );

            //  Seed Courses 
            modelBuilder.Entity<Course>().HasData(
                // Science
                new Course { CourseId = 1, Name = "Biology", Duration = "3 years", TotalFee = 75000.00m, YearlyFee = 25000.00m, DepartmentId = 1 },
                new Course { CourseId = 2, Name = "Physics", Duration = "3 years", TotalFee = 75000.00m, YearlyFee = 25000.00m, DepartmentId = 1 },
                new Course { CourseId = 3, Name = "Chemistry", Duration = "3 years", TotalFee = 75000.00m, YearlyFee = 25000.00m, DepartmentId = 1 },

                // Commerce
                new Course { CourseId = 4, Name = "Accounting", Duration = "2 years", TotalFee = 50000.00m, YearlyFee = 25000.00m, DepartmentId = 2 },
                new Course { CourseId = 5, Name = "Economics", Duration = "2 years", TotalFee = 50000.00m, YearlyFee = 25000.00m, DepartmentId = 2 },
                new Course { CourseId = 6, Name = "Business", Duration = "2 years", TotalFee = 50000.00m, YearlyFee = 25000.00m, DepartmentId = 2 },

                // Arts
                new Course { CourseId = 7, Name = "History", Duration = "3 years", TotalFee = 90000.00m, YearlyFee = 30000.00m, DepartmentId = 3 },
                new Course { CourseId = 8, Name = "Psychology", Duration = "3 years", TotalFee = 90000.00m, YearlyFee = 30000.00m, DepartmentId = 3 },
                new Course { CourseId = 9, Name = "Sociology", Duration = "3 years", TotalFee = 90000.00m, YearlyFee = 30000.00m, DepartmentId = 3 },

                // Engineering
                new Course { CourseId = 10, Name = "Civil", Duration = "4 years", TotalFee = 160000.00m, YearlyFee = 40000.00m, DepartmentId = 4 },
                new Course { CourseId = 11, Name = "CSE", Duration = "4 years", TotalFee = 160000.00m, YearlyFee = 40000.00m, DepartmentId = 4 },
                new Course { CourseId = 12, Name = "EEE", Duration = "4 years", TotalFee = 160000.00m, YearlyFee = 40000.00m, DepartmentId = 4 },
                new Course { CourseId = 13, Name = "ECE", Duration = "4 years", TotalFee = 160000.00m, YearlyFee = 40000.00m, DepartmentId = 4 },
                new Course { CourseId = 14, Name = "Mechanical", Duration = "4 years", TotalFee = 160000.00m, YearlyFee = 40000.00m, DepartmentId = 4 }

        );

            // Keys
            modelBuilder.Entity<Parent>(b => b.HasKey(p => p.ParentId));
            modelBuilder.Entity<Address>(b => b.HasKey(a => a.AddressId));
            modelBuilder.Entity<AcademicInfo>(b => b.HasKey(ai => ai.AcademicId));
            modelBuilder.Entity<BankInfo>(b => b.HasKey(bi => bi.BankId));
        }

    }
}
