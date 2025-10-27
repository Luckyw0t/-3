using System.ComponentModel.DataAnnotations;

namespace CollegeJournal.API.Models
{
    public abstract class BaseEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

    public class User : BaseEntity
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        public UserRole Role { get; set; }
    }

    public enum UserRole { Student, Teacher }

    public class Student : User
    {
        [Required]
        public string Group { get; set; } = string.Empty;

        public List<Grade> Grades { get; set; } = new();
    }

    public class Grade : BaseEntity
    {
        public Guid StudentId { get; set; }
        public Guid SubjectId { get; set; }

        [Range(2, 5)]
        public int Score { get; set; }

        public DateTime Date { get; set; }
        public string Comment { get; set; } = string.Empty;
    }

    public class Subject : BaseEntity
    {
        [Required]
        public string Name { get; set; } = string.Empty;

        public Guid TeacherId { get; set; }
    }
}