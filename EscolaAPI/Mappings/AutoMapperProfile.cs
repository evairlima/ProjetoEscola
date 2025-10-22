using AutoMapper;
using EscolaAPI.DTOs;
using EscolaAPI.Models;

namespace EscolaAPI.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<StudentCreateDto, Student>();
        CreateMap<Student, StudentReadDto>()
            .ForMember(dst => dst.FullName, opt => opt.MapFrom(src => $"{src.FirstName} {src.LastName}"));

        CreateMap<TuitionCreateDto, Tuition>();
        CreateMap<Tuition, TuitionReadDto>();

        CreateMap<GradeCreateDto, Grade>();
        CreateMap<Grade, GradeReadDto>();
    }
}
