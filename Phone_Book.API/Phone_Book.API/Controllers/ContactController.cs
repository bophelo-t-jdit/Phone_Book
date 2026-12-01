using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Phone_Book.API.Data;
using Phone_Book.API.Models;

namespace Phone_Book.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ContactController : ControllerBase
    {
        private readonly PhoneBookDbContext _context;
        private readonly IConfiguration _configuration;

        public ContactController(PhoneBookDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("addContact")]
        public async Task<IActionResult> AddContact([FromBody] Contact contact)
        {
            try
            {
                var firstNames = contact.FirstNames;
                var lastNames = contact.LastNames;
                var cellphoneNumber = contact.CellNumber;
                var telephoneNumber = contact.TelephoneNumber;
                var contactEmail = contact.EmailAddress;
                var ownerId = contact.OwnerId;

                // Check if the owner exists
                var ownerExists = await CheckUser(ownerId);

                if (ownerExists == false)
                {
                    return BadRequest(new { Message = "The specified owner does not exist." });
                }
                else if (firstNames.IsNullOrEmpty())
                {
                    return BadRequest(new { Message = "The first name should not be empty." });
                }
                else if (cellphoneNumber.IsNullOrEmpty())
                {
                    return BadRequest(new { Message = "The cellphone number should not be empty." });
                }
                else
                {
                    // check if data was saved
                    var fetchPhoneNumber = await _context.Contacts
                        .Where(u => u.CellNumber == cellphoneNumber)
                        .FirstOrDefaultAsync();

                    // check if the data exists
                    var fetchCellNumber = await _context.Contacts
                        .Where(u => u.CellNumber == cellphoneNumber && u.OwnerId == ownerId)
                        .Select(u => u.CellNumber)
                        .FirstOrDefaultAsync();

                    var fetchTelephoneNumber = await _context.Contacts
                        .Where(u => u.TelephoneNumber == telephoneNumber && u.OwnerId == ownerId)
                        .Select(u => u.TelephoneNumber)
                        .FirstOrDefaultAsync();

                    var fetchEmailAddress = await _context.Contacts
                        .Where(u => u.EmailAddress.ToLower() == contactEmail.ToLower() && u.OwnerId == ownerId)
                        .Select(u => u.EmailAddress)
                        .FirstOrDefaultAsync();

                    if (fetchPhoneNumber == null)
                    {
                        return StatusCode(500, new { Message = "Something went wrong, data was unable to be saved."});
                    }
                    else
                    {
                        if (fetchCellNumber == cellphoneNumber && fetchEmailAddress == contactEmail ||
                        fetchTelephoneNumber == telephoneNumber)
                        {
                            return Conflict(new { Message = "\nThe data entered already exists." });
                        }
                        else
                        {
                            _context.Contacts.Add(new Contact
                            {
                                FirstNames = firstNames,
                                LastNames = lastNames,
                                CellNumber = cellphoneNumber,
                                TelephoneNumber = telephoneNumber,
                                EmailAddress = contactEmail,
                                OwnerId = ownerId
                            });
                            await _context.SaveChangesAsync();
                            return StatusCode(201, new { Message = "Contact has been added." });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Something went wrong with the server. {ex}" });
            }
        }

        public void fetchContacts()
        { }
        public async Task<bool> CheckUser(int foreignKey)
        {
            try 
            {
                var checkUser = await _context.Users
                    .Where(u => u.UserId == foreignKey)
                    .FirstOrDefaultAsync();

                if (checkUser == null)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nSomething went wrong! {ex}");
                return false;
            }
        }
    }
}
