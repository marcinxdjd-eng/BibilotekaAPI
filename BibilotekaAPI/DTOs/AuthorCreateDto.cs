using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class AuthorCreateDto
    {
        [JsonPropertyName("first_name")]
        [Required]
        [MinLength(1)]
        public string FirstName { get; set; } = string.Empty;

        [JsonPropertyName("last_name")]
        [Required]
        [MinLength(1)]
        public string LastName { get; set; } = string.Empty;
    }
}