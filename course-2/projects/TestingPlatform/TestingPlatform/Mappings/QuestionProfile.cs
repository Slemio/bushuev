using AutoMapper;
using TestingPlatform.API.Responses.Project;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Models;

namespace TestingPlatform.API.Mappings
{
    public class QuestionProfile : Profile
    {
       public QuestionProfile()
        {
            CreateMap<Question, QuestionDto>().ReverseMap();
            
        }
    }
}
