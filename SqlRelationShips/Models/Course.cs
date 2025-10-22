using System.ComponentModel.DataAnnotations;

namespace SqlRelationShips.Models
{
    public class Course
    {
        [Key]
        public int CourseId { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        // Navigation Property
        public ICollection<StudentCourse> StudentCourses { get; set; }
    }
}
