using AutoMapper;
using CrudUsingInterfaceAndServicesWithMediatr.Models;
using CrudUsingInterfaceAndServicesWithMediatr.Features.Students.Commands;

namespace CrudUsingInterfaceAndServicesWithMediatr.Mappings
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            // CreateStudentCommand → Student
            CreateMap<CreateStudentCommand, Student>();

            // UpdateStudentCommand → Student
            CreateMap<UpdateStudentCommand, Student>();
        }
    }
}
