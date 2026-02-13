using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTO;

namespace BestStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : ControllerBase
    {
        private readonly IContactService _contactService;

        public ContactsController(IContactService contactService)
        {
            _contactService = contactService;
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> GetContacts(int page = 1)
        {
            var result = await _contactService.GetContactsAsync(page);

            return Ok(new
            {
                Contacts = result.Items,
                result.TotalPages,
                result.PageSize,
                result.Page
            });
        }
        [Authorize(Roles = "admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetContact(int id)
        {
            var contact = await _contactService.GetContactByIdAsync(id);
            return Ok(contact);
        }


        [HttpGet("subjects")]
        public async Task<IActionResult> GetSubjects()
        {
            var subjects = await _contactService.GetSubjectsAsync();
            return Ok(subjects);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact(ContactAddRequest request)
        {
            var result = await _contactService.CreateContactAsync(request);
            return Ok(result);
        }
        [Authorize(Roles = "admin")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteContact(int id)
        {
            var result = await _contactService.DeleteContactAsync(id);
            return Ok(result);
        }









        /*
        private readonly ApplicationDbContext _context;
        private readonly EmailSender emailSender;
        public ContactsController(ApplicationDbContext context, EmailSender emailSender)
        {
            _context = context;
            this.emailSender = emailSender;
        }

        [Authorize(Roles = "admin")]
        [HttpGet]
        public async Task<IActionResult> GetContacts(int? page)
        {

            if (page == null || page<0)
            {
                page = 1;
            }
            int pageSize = 5;
            int totalPages = 0;

            decimal count = await  _context.Contacts.CountAsync();
            totalPages = (int)Math.Ceiling(count / pageSize);



            var contacts =  await _context.Contacts.
                     Include(x=>x.Subject)
                     .OrderBy(x=>x.ContactId)
                    .Skip((int)(page - 1) * pageSize)
                    .Take(pageSize)
                     .ToListAsync();
            var contactrespose = contacts.Select(e => e.ToContactResponse()).ToList();

            var resonse = new 
            {
                Contacts = contactrespose,
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page
            };
            return Ok(resonse);
        }

        [Authorize(Roles = "admin")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetContacts(int id)
        {
            var contact=await _context.Contacts.Include(x => x.Subject).FirstOrDefaultAsync(x=>x.ContactId==id);
            
            if (contact == null)
                return NotFound();

            var contactrespose = contact.ToContactResponse();
            return Ok(contactrespose); 
        }


        [HttpGet("subjects")]
        public IActionResult GetSubjects()
        {
            var listSubjects = _context.Subjects.ToList();
            return Ok(listSubjects);
        }

        [HttpPost]
        public async Task<IActionResult> CreateContact(ContactAddRequest contactDto)
        {
            var subjects = await _context.Subjects.FindAsync(contactDto.SubjectId);
            if(subjects==null)
            {
                ModelState.AddModelError("subject", "Please select a valid subject");
                return BadRequest(ModelState);
            }

            Contact contact = contactDto.ToContact();
            _context.Contacts.Add(contact);
           await _context.SaveChangesAsync();


            string emailSubject = "Contact Confirmation";
            string username = contactDto.FirstName + " " + contactDto.LastName;
            string emailMessage = "Dear " + username + "\n" +
                "We received you message. Thank you for contacting us.\n" +
                "Our team will contact you very soon.\n" +
                "Best Regards\n\n" +
                "Your Message:\n" + contact.Message;


            await emailSender.SendEmail(emailSubject, contact.Email, username, emailMessage);
            return Ok(contact.ToContactResponse());
          
        }


        ------------no need alredy comment
        
     /*   [HttpPut("{id}")]
        public async Task<IActionResult> UpdateContact(int id, ContactAddRequest ContactAddRequest)
        {

            var subjects = await _context.Subjects.FindAsync(ContactAddRequest.SubjectId);
            if (subjects == null)
            {
                ModelState.AddModelError("subject", "Please select a valid subject");
                return BadRequest(ModelState);
            }


            var contact = await _context.Contacts.FindAsync(id);
            if(contact==null)
                return NotFound();
            contact.FirstName= ContactAddRequest.FirstName;
            contact.LastName= ContactAddRequest.LastName;
            contact.Email= ContactAddRequest.Email;
            contact.Message= ContactAddRequest.Message;
            contact.Phone = ContactAddRequest.Phone ??"";
            contact.SubjectId = ContactAddRequest.SubjectId;
            await _context.SaveChangesAsync();
            return Ok(contact.ToContactResponse());
        }
     */


        /*

                [Authorize(Roles = "admin")]
                [HttpDelete("{id}")]
                public async Task<IActionResult> DeleteContact(int id)
                {
                    // Method 1

                    var contact = await _context.Contacts.FindAsync(id);
                    if (contact == null)
                    {
                        return NotFound();
                    }
                    var  contactresponse = contact.ToContactResponse();

                    _context.Contacts.Remove(contact);
                   await _context.SaveChangesAsync();

                    return Ok(contactresponse);

                }
        */



    }
}
