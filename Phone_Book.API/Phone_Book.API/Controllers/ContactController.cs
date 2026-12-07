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

        [HttpPost("contacts")]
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

        [HttpGet("contacts/{ownerId:int}")]
        public async Task<IActionResult> FetchContacts(int ownerId, [FromQuery] int offset = 0)
        {
            try
            {
                var contacts = await _context.Contacts
                    .Where(c => c.OwnerId == ownerId)
                    .OrderBy(c => c.OwnerId) // Limit - Implement pagination later
                    .Skip(offset)
                    .Select(c => new { c.FirstNames, c.LastNames, c.CellNumber, c.TelephoneNumber, c.EmailAddress })
                    .ToListAsync();

                /*List<string> firstNames = await _context.Contacts
                    .Where(c => c.OwnerId == ownerId)
                    .Select(c => c.FirstNames)
                    .ToListAsync();*/

                //return Ok(firstNames);
                return Ok(contacts);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Something went wrong with the server. {ex}" });
            }
        }

        [HttpGet("contacts")]
        public async Task<IActionResult> Search([FromQuery] int ownerId, [FromQuery] string field, [FromQuery] string? value, [FromQuery] bool isEmpty = true)
        {

            var query = _context.Contacts
                .Where(c => c.OwnerId == ownerId);

            switch (field)
            {
                case "firstNames":
                    query = query.Where(c => c.FirstNames.Contains(value));
                    break;
                case "lastNames":
                    query = query.Where(c => c.LastNames.Contains(value));
                    break;
                case "cellNumber":
                    query = query.Where(c => c.CellNumber.Contains(value));
                    break;
                case "telephoneNumber":
                    query = isEmpty
                        ? query.Where(c => c.TelephoneNumber == null)
                        : query.Where(c => c.TelephoneNumber == value);
                    break;
                case "emailAddress":
                    query = query.Where(c => c.EmailAddress.Contains(value));
                    break;
                default:
                    return BadRequest(new { Message = "\nUnknown attribute!" });
            }

            var results = await query.ToListAsync();
            return Ok(results);
        }
        
        [HttpPut("contacts/{ownerId:int}")]
        public async Task<IActionResult> UpdateContact([FromBody] Contact contact)
        {
            try
            {
                var contactId = contact.ContactId;
                var firstNames = contact.FirstNames;
                var lastNames = contact.LastNames;
                var cellphoneNumber = contact.CellNumber;
                var telephoneNumber = contact.TelephoneNumber;
                var contactEmail = contact.EmailAddress;
                var ownerId = contact.OwnerId;


            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Message = $"Something went wrong with the server. {ex}" });
            }
            return Ok(new { Message = "WIP" });
        }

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
