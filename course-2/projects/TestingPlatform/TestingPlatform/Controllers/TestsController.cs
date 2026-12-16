using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Extensions;
using TestingPlatform.API.Requests.Test;
using TestingPlatform.API.Responses.Test;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
namespace TestingPlatform.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
{
    [HttpGet("manage")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> GetTests(
        [FromQuery] bool? isPublic,
        [FromQuery] List<int>? groupIds,
        [FromQuery] List<int>? studentIds)
    {
        var tests = await testRepository.GetAllAsync(
            isPublic,
            groupIds ?? new List<int>(),
            studentIds ?? new List<int>());

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("available/{id:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestsForStudent()
    {
        var studentId = HttpContext.TryGetUserId();

        var tests = await testRepository.GetAllForStudent(studentId);

        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("available/{id:int}")]
    [Authorize(Roles = "Student")]
    public async Task<IActionResult> GetTestForStudentById(int id)
    {
        var studentId = HttpContext.TryGetUserId();
        var test = await testRepository.GetTestForStudentById(id, studentId);

        if (test == null)
            return NotFound();

        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpGet("recent")]
    public async Task<IActionResult> GetTopRecent([FromQuery] int count = 5)
    {
        var tests = await testRepository.GetTopRecentAsync(count);
        return Ok(mapper.Map<IEnumerable<TestResponse>>(tests));
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTestById(int id)
    {
        var test = await testRepository.GetByIdAsync(id);
        return Ok(mapper.Map<TestResponse>(test));
    }

    [HttpPost]
    public async Task<IActionResult> CreateTest([FromBody] CreateTestRequest request)
    {
        var testDto = mapper.Map<TestDto>(request);
        var testId = await testRepository.CreateAsync(testDto);

        return CreatedAtAction(nameof(GetTestById), new { id = testId }, new { Id = testId });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateTest([FromBody] UpdateTestRequest request)
    {
        var testDto = mapper.Map<TestDto>(request);
        await testRepository.UpdateAsync(testDto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTest(int id)
    {
        await testRepository.DeleteAsync(id);
        return NoContent();
    }

    [HttpGet("stats/by-type")]
    public async Task<IActionResult> GetTestCountByType()
        => Ok(await testRepository.GetTestCountByTypeAsync());

    [HttpGet("stats/courses")]
    public async Task<IActionResult> GetCourseStats()
        => Ok(await testRepository.GetCourseStatsAsync());

    [HttpGet("stats/directions")]
    public async Task<IActionResult> GetDirectionAverages()
        => Ok(await testRepository.GetDirectionAveragesAsync());

    [HttpGet("stats/timeline")]
    public async Task<IActionResult> GetTestTimeline()
        => Ok(await testRepository.GetTestTimelineByPublicAsync());

    [HttpGet("stats/top-groups")]
    public async Task<IActionResult> GetTopGroups([FromQuery] int top = 10)
        => Ok(await testRepository.GetTopGroupsByTestCountAsync(top));
}
