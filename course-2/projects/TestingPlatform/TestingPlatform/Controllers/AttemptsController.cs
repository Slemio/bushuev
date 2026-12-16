using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Constants;
using TestingPlatform.API.Extensions;
using TestingPlatform.API.Requests.Attempt;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student")]
    public class AttemptsController(IAttemptRepository attemptRepository, IMapper mapper) : ControllerBase
    {
        public async Task<IActionResult> CreateAttempt(CreateAttemptRequest attempt)
        {

            var studentId = HttpContext.TryGetUserId();

            var attemptDto = mapper.Map<AttemptDto>(attempt);
            attemptDto.StudentId = studentId;

            var attemptId = await attemptRepository.CreateAsync(attemptDto);

            return StatusCode(StatusCodes.Status201Created, new { Id = attemptId });
        }
        public async Task<IActionResult> UpdateAttempt(UpdateAttemptRequest attempt)
        {

            var studentId = HttpContext.TryGetUserId();

            var attemptDto = mapper.Map<AttemptDto>(attempt);
            attemptDto.StudentId = studentId;

            await attemptRepository.UpdateAsync(attemptDto);

            return StatusCode(StatusCodes.Status200OK);
        }
    }

}
