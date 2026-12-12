using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Exam12._12.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("Msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("StoryId")]
        public string? StoryId { get; set; }
    }
}
