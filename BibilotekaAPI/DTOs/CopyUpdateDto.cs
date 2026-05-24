using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace BibliotekaAPI.DTOs
{
    public class CopyUpdateDto
    {
        [JsonPropertyName("book_id")]
        [Range(1, int.MaxValue)]
        public int BookId { get; set; }
    }
}