using System.ComponentModel.DataAnnotations;

namespace DTSTechTest.Models.DTOs
{
    public class CreateTaskDto
    {
        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        [Required]
        [Range(0, 2, ErrorMessage = "Status must be 0, 1, or 2.")]
        public int Status { get; set; }

        [Required]
        public DateTime DueDateTime { get; set; }
    }
}
