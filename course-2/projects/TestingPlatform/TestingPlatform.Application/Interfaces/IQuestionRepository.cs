using System;
using System.Collections.Generic;
using System.Text;
using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Interfaces
{
    public interface IQuestionRepository
    {
        Task<IEnumerable<QuestionDto>> GetAllAsync();
        Task<QuestionDto> GetByIdAsync(int Id);
        Task<int> CreateAsync(QuestionDto questionDto);
        Task UpdateAsync(QuestionDto questionDto);
        Task DeleteAsync(int Id);
    }
}
