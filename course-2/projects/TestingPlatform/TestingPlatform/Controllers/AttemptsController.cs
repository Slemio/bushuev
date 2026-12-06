using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using TestingPlatform.API.Requests.Attempt;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AttemptsController(IAttemptRepository attemptRepository, IMapper mapper) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> CreateAttempt(CreateAttemptRequest attempt)
        {
            var attemptDto = mapper.Map<AttemptDto>(attempt);

            var attemptId = await attemptRepository.CreateAsync(attemptDto);

            return StatusCode(StatusCodes.Status201Created, new { Id = attemptId });
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAttempt(UpdateAttemptRequest attempt)
        {
            var attemptDto = mapper.Map<AttemptDto>(attempt);

            await attemptRepository.UpdateAsync(attemptDto);

            return StatusCode(StatusCodes.Status200OK);
        }

    }
}
