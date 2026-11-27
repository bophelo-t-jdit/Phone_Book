using System;
using System.Collections.Generic;
using System.Text;

namespace Phone_Book.Cli.App.Services
{
    internal class LoginCredentials
    {
        public int? UserId { get; set; } = null;
        public string? Username { get; set; } = "";
        public string? Email { get; set; } = "";
    }
}
