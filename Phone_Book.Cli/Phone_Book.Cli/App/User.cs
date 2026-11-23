using Phone_Book.Cli.App.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Phone_Book.Cli.App
{
    public class User
    {
        private LoginRequest loginRequest;

        User(LoginRequest loginReq) 
        {
            this.loginRequest = loginReq;
        }

        public string getUsername()
        {
            return this.loginRequest.UsernameOrEmail;
        }

        public string getEmail()
        {
            return "";
        }
    }
}
