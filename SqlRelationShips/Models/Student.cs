using System.ComponentModel.DataAnnotations;

namespace SqlRelationShips.Models
{
  
        public class Student
        {
            [Key]
            public int StudentId { get; set; }

            [Required]
            public string Name { get; set; }

            public string Email { get; set; }

            // Navigation Property
            public ICollection<StudentCourse> StudentCourses { get; set; }
        }
    
}
