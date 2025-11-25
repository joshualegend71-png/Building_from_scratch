namespace Building_from_scratch.Models
{
    public class CourseDto
    {
        public int Id { get; set; }
        public required string CourseCode { get; set; }

        public required string CourseTitle { get; set; }

        public required int CourseUnit { get; set; }
    }

        public class CreateCourseDto
        {
            public required string CourseCode { get; set; }

            public required string CourseTitle { get; set; }

            public required int CourseUnit { get; set; }

        }
        public class UpdateCourseDto
        {
            public required string CourseCode { get; set; }

            public required string CourseTitle { get; set; }

            public required int CourseUnit { get; set; }

        }
}
