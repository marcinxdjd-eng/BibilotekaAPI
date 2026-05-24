using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class CopyCreateDto
    {
        [JsonPropertyName("book_id")]
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }
    }
}