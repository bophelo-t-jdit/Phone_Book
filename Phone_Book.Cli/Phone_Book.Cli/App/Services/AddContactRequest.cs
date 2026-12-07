using System;
using System.Collections.Generic;
using System.Text;

namespace Phone_Book.Cli.App.Services
{
    public class AddContactRequest
    {
        public string FirstNames { get; set; }

        public string? LastNames { get; set; }

        public string CellNumber { get; set; }

        public string? TelephoneNumber { get; set; }

        public string? EmailAddress { get; set; }

        public int OwnerId { get; set; }
    }
}
