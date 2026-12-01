using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http.Json;
using Phone_Book.Cli.App.Services;
using System.Text.RegularExpressions;
using Phone_Book.Cli.App.Utils;
using System.ComponentModel.DataAnnotations;

namespace Phone_Book.Cli.App
{
    internal class App
    {
        private bool _authenticated = false;
        private HttpClient _client;
        public async Task Start()
        {
            _client = new HttpClient
            {
                BaseAddress = new Uri("https://localhost:7056/")
            };

            InputHelper input = new InputHelper();
            string option = "";
           
            Console.WriteLine(
                "\n===========================" +
                "\nPhone Book CLI Application!" +
                "\n==========================="
             );

            Console.Write(
                "\n1. Register/Login\n0. Exit\nPlease select an option: "
             );

            option = Console.ReadLine() ?? "";

            if (option == null || option == "")
            {
                Console.WriteLine("\nInvalid option. Please try again.");
                return;
            }

            try
            {
                int getOption = Convert.ToInt32(option);

                switch (getOption)
                {
                    case 1:
                        if (_authenticated == false)
                        {
                            await LoginUser(_client, input);
                        }
                        else
                        {
                            Console.WriteLine("\nYou are already logged in.");
                        }
                        break;
                    case 0:
                        Console.WriteLine("\nExiting the application. Goodbye!");
                        Environment.Exit(0);
                        break;

                    default:
                        Console.WriteLine("\nInvalid option. Please try again.");
                        break;
                }
            }
            catch (FormatException e)
            {
                Console.WriteLine($"\nInvalid input. Ensure your input is a number and a valid option. {e.Message}");
                return;
            }
            catch (Exception e)
            {
                Console.WriteLine($"\nAn error occurred: {e.Message}");
                return;
            }

        }

        void Application(int id, string username, string email, bool _authenticated)
        {
            string option = "";

            Console.WriteLine(
                    "\n===========================" +
                    "\nPhone Book CLI Application!" +
                    "\n==========================="
             );

            if (id != null && id != 0 && username != null && email != null && _authenticated == true)
            {
                Console.WriteLine($"\nHello {username}\n");

                Console.Write(
                    "\n1. Logout\n2. View Contacts\n3. Add Contact" +
                    "\n4. Update Contact\n5. Delete Contact\n0. Exit\nPlease select an option: "
                 );

                option = Console.ReadLine() ?? "";

                try
                {
                    int appOption = Convert.ToInt32(option);

                    switch (appOption)
                    {
                        case 1:
                            LogoutUser(id, username, email);
                            break;
                        default:
                            Console.WriteLine("\nINCORRECT OPTION!\n");
                            break;
                    }
                }
                catch (FormatException e)
                {
                    Console.WriteLine($"\nYour option must be a number! {e}\n");
                }
                catch (Exception e)
                {
                    Console.WriteLine($"\nSomething went wrong! {e}\n");
                }
            }
            else if (username == "Guest")
            {
                Console.WriteLine("\nHello Guest\n");

                Console.Write(
                    "\n1. Logout\n2. View Contacts\n3. Add Contact" +
                    "\n4. Update Contact\n5. Delete Contact\n0. Exit\nPlease select an option: "
                 );
            }
            else
            {
                Console.WriteLine("\nUser not logged in. Returning to Start.\n");
            }
        }

        private async Task RegisterUser(HttpClient _client, InputHelper input)
        {
            var passwordRegex = new Regex(@"^(?=.*[A-Z])(?=.*[^a-zA-Z0-9])(?=.*\d).+$");

            List<string> emailProviders = new List<string> { "gmail.com", "yahoo.com", "outlook.com", "hotmail.com" };

            Console.WriteLine(
                "\n===========================" +
                "\nRegister" +
                "\n==========================="
             );

            Console.Write("\nPlease enter your email: ");

            string email = Console.ReadLine() ?? "";

            Console.Write("\nPlease enter your password: ");

            string password = input.ReadPassword() ?? "";

            if (email == "" || email == null)
            {
                Console.WriteLine("\nEmail cannot be empty.");
                return;
            }
            else if (!email.Contains("@") || !email.Contains("."))
            {
                Console.WriteLine("\nEmail must be a valid email address.");
                return;
            }
            else if (!emailProviders.Exists(provider => email.EndsWith("@" + provider)))
            {
                Console.WriteLine("\nEmail must be from a valid provider (gmail.com, yahoo.com, outlook.com, hotmail.com).");
                return;
            }

            if (password == "" || password == null)
            {
                Console.WriteLine("\nPassword cannot be empty.");
                return;
            }
            else if (password.Length < 8)
            {
                Console.WriteLine("\nPassword must be at least 8 characters long.");
                return;
            }
            else if (password.Length > 100)
            {
                Console.WriteLine("\nPassword cannot exceed 100 characters.");
                return;
            }
            else if (!passwordRegex.IsMatch(password))
            {
                Console.WriteLine("\nPassword must contain at least one uppercase letter, one special character, and one digit.");
                return;
            }

            Console.Write("\nPlease enter a username you want: ");
            string username = Console.ReadLine() ?? "";

            if (username == "" || username == null)
            {
                Console.WriteLine("\nUsername cannot be empty.");
                return;
            }
            else if (username.Length < 3)
            {
                Console.WriteLine("\nUsername must be at least 3 characters long.");
                return;
            }
            else if (username.Length > 50)
            {
                Console.WriteLine("\nUsername cannot exceed 50 characters.");
                return;
            }

            RegisterRequest registerRequest = new RegisterRequest
            {
                Username = username,
                Email = email,
                Password = password
            };

            // Send request to the API endpoint for user registration
            var response = await _client.PostAsJsonAsync("api/v1/user/register", registerRequest);

            // Check if the request and response succeeded
            if (response.IsSuccessStatusCode)
            {
                Console.WriteLine("\nRegistration successful!\n\nStatus: OK");
            }
            else
            {
                Console.WriteLine($"\nRegistration failed. Status: {response.StatusCode}");
            }
        }

        private async Task LoginUser(HttpClient _client, InputHelper input)
        {
            Console.WriteLine(
                "\nYou can either" + 
                "\nType 'Register' if you do not have an account or leave it empty if you are logging in or " + 
                "\nType 'Guest' to use the application as a guest.\n"
             );

            Console.Write("\nEnter: ");
            string option = Console.ReadLine() ?? "";

            if (option == "Register")
            {
                await RegisterUser(_client, input);
            }
            else if (option == "")
            {
                Console.WriteLine(
                    "\n===========================" +
                    "\nLogin" +
                    "\n==========================="
                );

                Console.Write("\nPlease enter your username or email: ");
                string usernameOrEmail = Console.ReadLine() ?? "";

                Console.Write("\nPlease enter your password: ");
                string password = input.ReadPassword() ?? "";

                LoginRequest loginRequest = new LoginRequest
                {
                    UsernameOrEmail = usernameOrEmail,
                    Password = password
                };

                // Send request to the API endpoint for user registration
                var response = await _client.PostAsJsonAsync("api/v1/user/login", loginRequest);

                // Check if the request and response succeeded
                if (response.IsSuccessStatusCode)
                {
                    // Create response object to hold the login credentials
                    var userCredentials = await response.Content.ReadFromJsonAsync<LoginCredentials>();

                    // Access the data from the response object
                    int? userId = userCredentials?.UserId;
                    string? username = userCredentials?.Username;
                    string? email = userCredentials?.Email;

                    if (userId != null && username != null && email != null)
                    {
                        _authenticated = true;
                    }
                    else
                    {
                        Console.WriteLine("\nYour details are empty, something went wrong!");
                    }

                    // Data is accessed
                    Console.WriteLine($"\nLogin successful!\n\nWelcome, {userId}: {username} - {email}\nStatus: OK");

                    if (_authenticated == true)
                    {
                        // This function is the last hope to display Hello User and not Hello Guest
                        Application(Convert.ToInt32(userId), username, email, _authenticated);
                    }
                }
                else
                {
                    Console.WriteLine($"\nRegistration failed. Status: {response.StatusCode}");
                }
            }
            else if (option == "Guest")
            {
                Application(0, "Guest", "", false);
            }
            else
            {
                Console.WriteLine(
                    "\nEnter 'Register' to create an account or " + 
                    "Enter 'Guest' or leave the option blank to login."
                 );
            }
        }

        void LogoutUser(int id, string username, string email)
        {
            id = 0;
            username = "";
            email = "";
            _authenticated = false;

            Application(id, username, email, _authenticated);
        }
    }
}
