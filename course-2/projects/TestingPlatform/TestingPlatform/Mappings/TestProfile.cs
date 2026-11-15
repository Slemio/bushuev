using AutoMapper;
using TestingPlatform.API.Requests.Test;
using TestingPlatform.API.Responses.Test;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Models;

namespace TestingPlatform.API.Mappings
{
    public class TestProfile : Profile
    {
       public TestProfile()
        {
            CreateMap<CreateTestRequest, TestDto>()
                .ForMember(dest => dest.Students, opt => opt.MapFrom(src =>
                    src.StudentIds.Select(id => new StudentDto { Id = id }).ToList()))
                .ForMember(dest => dest.Groups, opt => opt.MapFrom(src =>
                    src.GroupIds.Select(id => new GroupDto { Id = id }).ToList()))
                .ForMember(dest => dest.Courses, opt => opt.MapFrom(src =>
                    src.CourseIds.Select(id => new CourseDto { Id = id }).ToList()))
                .ForMember(dest => dest.Directions, opt => opt.MapFrom(src =>
                    src.DirectionIds.Select(id => new DirectionDto { Id = id }).ToList()))
                .ForMember(dest => dest.Projects, opt => opt.MapFrom(src =>
                    src.ProjectIds.Select(id => new ProjectDto { Id = id }).ToList()));

            CreateMap<UpdateTestRequest, TestDto>()
                .ForMember(dest => dest.Students, opt => opt.MapFrom(src =>
                    src.StudentIds.Select(id => new StudentDto { Id = id }).ToList()))
                .ForMember(dest => dest.Groups, opt => opt.MapFrom(src =>
                    src.GroupIds.Select(id => new GroupDto { Id = id }).ToList()))
                .ForMember(dest => dest.Courses, opt => opt.MapFrom(src =>
                    src.CourseIds.Select(id => new CourseDto { Id = id }).ToList()))
                .ForMember(dest => dest.Directions, opt => opt.MapFrom(src =>
                    src.DirectionIds.Select(id => new DirectionDto { Id = id }).ToList()))
                .ForMember(dest => dest.Projects, opt => opt.MapFrom(src =>
                    src.ProjectIds.Select(id => new ProjectDto { Id = id }).ToList()));

            CreateMap<TestDto, Test>()
                .ForMember(dest => dest.Students, opt => opt.Ignore())
                .ForMember(dest => dest.Groups, opt => opt.Ignore())
                .ForMember(dest => dest.Courses, opt => opt.Ignore())
                .ForMember(dest => dest.Directions, opt => opt.Ignore())
                .ForMember(dest => dest.Projects, opt => opt.Ignore());

            CreateMap<Test, TestDto>();

            CreateMap<TestDto, TestResponse>();
        }
    }
}
