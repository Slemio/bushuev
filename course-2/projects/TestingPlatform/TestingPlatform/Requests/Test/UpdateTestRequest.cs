using System.ComponentModel.DataAnnotations;
using TestingPlatform.Enums;

namespace TestingPlatform.API.Requests.Test
{
    public class UpdateTestRequest
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsRepeatable { get; set; }
        public TestType Type { get; set; }
        public DateTimeOffset PublishedAt { get; set; }
        public DateTimeOffset Deadline { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsPublic { get; set; }
        public int PassingScore { get; set; }
        public int MaxAttempts { get; set; }

        public List<int> StudentIds { get; set; } = new();
        public List<int> GroupIds { get; set; } = new();
        public List<int> CourseIds { get; set; } = new();
        public List<int> DirectionIds { get; set; } = new();
        public List<int> ProjectIds { get; set; } = new();
    }
}
