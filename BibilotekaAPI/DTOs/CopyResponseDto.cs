using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class CopyResponseDto
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("book_id")]
        public int BookId { get; set; }
    }
}