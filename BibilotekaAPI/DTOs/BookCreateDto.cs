using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class BookCreateDto
    {
        [JsonPropertyName("title")]
        [Required]
        [MinLength(1)]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        [Range(0, int.MaxValue)]
        public int Year { get; set; }

        [JsonPropertyName("authorId")]
        [Range(1, int.MaxValue)]
        public int AuthorId { get; set; }
    }
}