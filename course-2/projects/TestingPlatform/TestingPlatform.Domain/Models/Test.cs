using TestingPlatform.Enums;

namespace TestingPlatform.Models
{
    public class Test
    {
        /// <summary>
        /// Идентификатор
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название теста
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// Описание теста
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// Можно ли тест пройти повторно или есть только одна попытка
        /// </summary>
        public bool IsRepeatable { get; set; }

        /// <summary>
        /// Тип теста - образовательный, дополнительные активности, другое
        /// </summary>
        public TestType Type { get; set; }


        /// <summary>
        /// Когда создан
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Когда опубликован (стал доступен студентам)
        /// </summary>
        public DateTime PublishedAt { get; set; }

        /// <summary>
        /// Срок выполнения теста
        /// </summary>
        public DateTime? Deadline { get; set; }

        /// <summary>
        /// Время на выполнение теста
        /// </summary>
        public int? DurationMinutes { get; set; }

        /// <summary>
        /// Опубликован ли (доступен студнтам для прохождения)
        /// </summary>
        public bool IsPublic { get; set; }

        /// <summary>
        /// Проходной балл (достигнув которого тест больше нельзя пройти)
        /// </summary>
        public int PassingScore { get; set; }

        /// <summary>
        /// Максимальное количество попыток прохождения теста
        /// </summary>
        public int? MaxAttempts { get; set; }

        /// <summary>
        /// Список вопросов в тесте
        /// </summary>
        public List<Question> Questions { get; set; }

        /// <summary>
        /// Список студентов, для которых доступен тест
        /// </summary>
        public List<Student> Students { get; set; }

        /// <summary>
        /// Список проектов, для которых доступен тест
        /// </summary>
        public List<Project> Projects { get; set; }

        /// <summary>
        /// Список курсов, для которых доступен тест
        /// </summary>
        public List<Course> Courses { get; set; }

        /// <summary>
        /// Список групп, для которых доступен тест
        /// </summary>
        public List<Group> Groups { get; set; }

        /// <summary>
        /// Список направлений, для которых доступен тест
        /// </summary>
        public List<Direction> Directions { get; set; }

        public List<Attempt> Attempts { get; set; }

        public List<TestResult> TestResults { get; set; }
    }
}
