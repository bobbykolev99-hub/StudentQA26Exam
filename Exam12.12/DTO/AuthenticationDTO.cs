using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Exam12._12.DTO
{
    internal class AuthenticationDTO
    {
        [JsonPropertyName("accessToken")]
        public string? AccessToken { get; set; }
    }
}
