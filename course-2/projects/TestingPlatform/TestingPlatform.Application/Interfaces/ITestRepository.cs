using System;
using System.Collections.Generic;
using System.Text;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Models;

namespace TestingPlatform.Application.Interfaces
{
    namespace TestingPlatform.Application.Interfaces
    {
        public interface ITestRepository
        {
            Task<IEnumerable<TestDto>> GetAllAsync(bool? isPublic, List<int> groupIds, List<int> studentIds);
            Task<IEnumerable<TestDto>> GetAllForStudent(int studentId);
            Task<IEnumerable<TestDto>> GetTopRecentAsync(int count = 5);
            Task<TestDto> GetByIdAsync(int id);
            Task<int> CreateAsync(TestDto test);
            Task UpdateAsync(TestDto test);
            Task DeleteAsync(int id);

            Task<IEnumerable<object>> GetTestCountByTypeAsync();
            Task<IEnumerable<object>> GetCourseStatsAsync();
            Task<IEnumerable<object>> GetDirectionAveragesAsync();
            Task<IEnumerable<object>> GetTestTimelineByPublicAsync();
            Task<IEnumerable<object>> GetTopGroupsByTestCountAsync(int top = 10);
        }
    }
}
