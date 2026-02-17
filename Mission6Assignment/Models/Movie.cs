using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Mission6_McCauley.Models
{
    public class Movie
    {
        [Key]
        [Required]
        public int MovieId { get; set; }
        [ForeignKey("CategoryId")]
        public int? CategoryId { get; set; }
        public Category? Category { get; set; }

        [Required(ErrorMessage = "Please enter a Title")]
        public string title { get; set; }
        [Required(ErrorMessage = "Please enter a year")]
        [Range(1888, 2100)]

        public int year { get; set; }
        
        public string? director { get; set; }
        
        public string? rating { get; set; }
        [Required(ErrorMessage = "Please enter an edited status")]
        public bool edited { get; set; }
        public string? lentTo {  get; set; }
        [Required(ErrorMessage = "Please enter a Copied To Plex Status")]
        public bool copiedToPlex { get; set; }
        [MaxLength(250)]
        public string? notes { get; set; }
    }
}
