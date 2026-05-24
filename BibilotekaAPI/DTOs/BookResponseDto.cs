using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class BookResponseDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; } = string.Empty;

        [JsonPropertyName("year")]
        public int Year { get; set; }

        [JsonPropertyName("author")]
        public AuthorResponseDto Author { get; set; } = null!;
    }
}