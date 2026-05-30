using AutoMapper;
using school.Models;
using school.DTOs.Student;
using school.DTOs.Teacher;
using school.DTOs.Incident;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Student
        CreateMap<Student, StudentResponseDto>();

        // Teacher
        CreateMap<Teacher, TeacherResponseDto>();

        // Incident
        CreateMap<Incident, IncidentResponseDto>()
            .ForMember(dest => dest.StudentName,
                opt => opt.MapFrom(src => src.Student.StudentName))
            .ForMember(dest => dest.TeacherName,
                opt => opt.MapFrom(src => src.Teacher.TeacherName))
            .ForMember(dest => dest.Severity,
                opt => opt.MapFrom(src => src.Severity.ToString()));
    }
}