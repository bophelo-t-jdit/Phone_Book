using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Phone_Book.Cli.App
{
    public class Contact
    {
        /*[JsonPropertyName("contactId")]
        public int Id { get; set; }*/

        [JsonPropertyName("firstNames")]
        public string FirstNames { get; set; }

        [JsonPropertyName("lastNames")]
        public string? LastNames { get; set; }

        [JsonPropertyName("cellNumber")]
        public string CellNumber { get; set; }

        [JsonPropertyName("telephoneNumber")]
        public string? TelephoneNumber { get; set; }

        [JsonPropertyName("emailAddress")]
        public string? EmailAddress { get; set; }

        [JsonPropertyName("ownerId")]
        public int OwnerId { get; set; }
    }
}
