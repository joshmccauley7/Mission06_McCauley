using System.ComponentModel.DataAnnotations;

namespace Mission6_McCauley.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }
        [Required]
        public string category { get; set; }
        [Required]
        public string title { get; set; }
        [Required]
        [Range(1900, 2100)]
        public int year { get; set; }
        [Required]
        public string director { get; set; }
        [Required]
        public string rating { get; set; }
        public bool? edit { get; set; }
        public string? lentTo {  get; set; }
        [MaxLength(250)]
        public string? notes { get; set; }
    }
}
