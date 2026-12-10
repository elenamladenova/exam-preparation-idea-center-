using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace IdeaCenter10.DTO
{
    internal class ApiResponseDTO
    {
        [JsonPropertyName("msg")]
        public string? Msg { get; set; }

        [JsonPropertyName("ideaId")]
        public string? IdeaId { get; set; }
    }
}
