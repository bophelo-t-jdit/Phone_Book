using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Phone_Book.Cli.App.Services
{
    internal class LoginCredentials
    {
        [JsonPropertyName("UserId")]
        public int? UserId { get; set; } = null;

        [JsonPropertyName("Username")]
        public string? Username { get; set; } = "";
        
        [JsonPropertyName("Email")]
        public string? Email { get; set; } = "";
    }
}
