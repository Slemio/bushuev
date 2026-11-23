using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Question;
using TestingPlatform.API.Responses.Group;
using TestingPlatform.API.Responses.Question;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Repositories;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QuestionsController(IQuestionRepository questionRepository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAllQuestions()
        {
            var questions = await questionRepository.GetAllAsync();

            return Ok(mapper.Map<IEnumerable<QuestionResponse>>(questions));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetQuestionById([FromRoute] int id)
        {
            var group = await questionRepository.GetByIdAsync(id);

            return Ok(mapper.Map<QuestionResponse>(group));
        }

        [HttpGet("by-test/{testId}")]
        public async Task<IActionResult> GetQuestionsByTestId([FromRoute] int testId) 
        {
            var group = await questionRepository.GetByIdAsync(testId);

            return Ok(mapper.Map<QuestionResponse>(group));
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion([FromBody] CreateQuestionRequest request)
        {
            var questionDto = mapper.Map<TestDto>(request);

            var id = await questionRepository.CreateAsync(mapper.Map<QuestionDto>(questionDto));

            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateQuestion([FromBody] UpdateQuestionRequest request)
        {
            var questionDto = mapper.Map<TestDto>(request);

            await questionRepository.UpdateAsync(mapper.Map<QuestionDto>(questionDto));

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteQuestion([FromRoute] int id)
        {
            await questionRepository.DeleteAsync(id);

            return NoContent();
        }
    }
}
