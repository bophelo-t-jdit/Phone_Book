using System;
using System.Collections.Generic;
using System.Text;

namespace Phone_Book.Cli.App
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }

        public User(int id, string username, string email)
        {
            Id = id;
            Username = username;
            Email = email;
        }
    }
}
