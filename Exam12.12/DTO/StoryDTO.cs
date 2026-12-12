using System.Text.Json.Serialization;

namespace Exam12._12.DTO
{
    internal class StoryDTO
    {
        internal string description;

        [JsonPropertyName("Title")]
        public string? Title { get; set; }

        [JsonPropertyName("Description")]
        public string? Description { get; set; }

        [JsonPropertyName("Url")]
        public string? Url { get; set; }
    }
}
