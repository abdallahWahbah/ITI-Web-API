using System.ComponentModel.DataAnnotations;

namespace _2_Lab_v9.Models
{
    public class Course
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string? CrsName { get; set; }

        [Required]
        public string? CrsDescription { get; set; }

        [Required]
        public int? Duration { get; set; }
    }
}
