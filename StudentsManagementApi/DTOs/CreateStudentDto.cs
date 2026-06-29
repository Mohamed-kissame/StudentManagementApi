using System.ComponentModel.DataAnnotations;

namespace StudentsManagementApi.DTOs
{
    public class CreateStudentDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Range(5, 100)]
        public int Age { get; set; }

        [Range(0, 20)]
        public decimal Grade { get; set; }
    }
}