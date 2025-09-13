using AutoMapper;
using MyWebApi.Application.DTOs;
using MyWebApi.Application.Features.Students.Commands;
using MyWebApi.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyWebApi.Application.Mappings
{
    public class StudentProfile : Profile
    {
        public StudentProfile()
        {
            // CreateStudentCommand → Student
            CreateMap<CreateStudentCommand, Student>();

            // UpdateStudentCommand → Student
            CreateMap<UpdateStudentCommand, Student>();


            CreateMap<Student, StudentResponseDto>();


        }
    }
}
