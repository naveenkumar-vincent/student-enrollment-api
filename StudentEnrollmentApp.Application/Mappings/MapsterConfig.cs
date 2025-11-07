using Mapster;
using StudentEnrollmentApp.Application.DTOs;
using StudentEnrollmentApp.Domain.Entities;

namespace StudentEnrollmentApp.Application.Mappings
{
    public class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Student, StudentDto>.NewConfig();
            TypeAdapterConfig<Parent, ParentDto>.NewConfig();
            TypeAdapterConfig<Address, AddressDto>.NewConfig();
            TypeAdapterConfig<AcademicInfo, AcademicDto>.NewConfig();
            TypeAdapterConfig<BankInfo, BankDto>.NewConfig();

            TypeAdapterConfig<StudentDto, Student>.NewConfig()
                .TwoWays(); 
            TypeAdapterConfig<ParentDto, Parent>.NewConfig().TwoWays();
            TypeAdapterConfig<AddressDto, Address>.NewConfig().TwoWays();
            TypeAdapterConfig<AcademicDto, AcademicInfo>.NewConfig().TwoWays();
            TypeAdapterConfig<BankDto, BankInfo>.NewConfig().TwoWays();
        }
    }
}
