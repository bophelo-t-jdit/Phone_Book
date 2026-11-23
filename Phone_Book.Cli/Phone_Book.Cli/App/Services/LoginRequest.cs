using System;
using System.Collections.Generic;
using System.Text;

namespace Phone_Book.Cli.App.Services
{
    public class LoginRequest
    {
        public string UsernameOrEmail { get; set; } = "";
        public string Password { get; set; } = "";
    }
}
