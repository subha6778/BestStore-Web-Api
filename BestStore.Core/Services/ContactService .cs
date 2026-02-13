using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BestStoreApi.Models;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;
using ServiceContracts;
using ServiceContracts.DTO;
using ServicesException;
using Services;

namespace Services
{
    public class ContactService : IContactService
    {
        private readonly IContactRepository _repo;
        private readonly IEmailRepository _email;

        public ContactService(IContactRepository repo, IEmailRepository email)
        {
            _repo = repo;
            _email = email;
        }
        public async  Task<ContactResonse> CreateContactAsync(ContactAddRequest request)
        {


            if (request.SubjectId is null)
            {
                throw new ArgumentException("Subject is required");
            }

            bool exists = await _repo.SubjectExistsAsync(request.SubjectId.Value);
            if (!exists)
            {
                throw new ArgumentException("Subject does not exist");
            }
            

            Contact contact = request.ToContact();
            await _repo.AddAsync(contact);


            string emailSubject = "Contact Confirmation";
            string username = request.FirstName + " " + request.LastName;
            string emailMessage = "Dear " + username + "\n" +
                "We received you message. Thank you for contacting us.\n" +
                "Our team will contact you very soon.\n" +
                "Best Regards\n\n" +
                "Your Message:\n" + contact.Message;


            await _email.SendEmail(emailSubject, contact.Email, username, emailMessage);


          

            return contact.ToContactResponse();
        }

        public async Task<ContactResonse> DeleteContactAsync(int id)
        {
            var contact = await _repo.GetByIdAsync(id);
            if (contact == null)
                throw new NotFoundException("Contact not found");

            await _repo.DeleteAsync(contact);
            var contactresponse = contact.ToContactResponse();
            return contactresponse;
        }

        public  async Task<ContactResonse> GetContactByIdAsync(int id)
        {
            var contact = await _repo.GetByIdAsync(id);
            if (contact == null)
                throw new NotFoundException("Contact not found");

            return contact.ToContactResponse();
        }

        public async Task<PagedResultDto<ContactResonse>> GetContactsAsync(int page)
        {
            if (page <= 0) page = 1;

            int pageSize = 5;
            int count = await _repo.CountAsync();
            int totalPages = (int)Math.Ceiling(count / (decimal)pageSize);

            var contacts = await _repo.GetPagedAsync(page, pageSize);

            return new PagedResultDto<ContactResonse>
            {
                Items = contacts.Select(x => x.ToContactResponse()).ToList(),
                Page = page,
                PageSize = pageSize,
                TotalPages = totalPages
            };
        }

        public async Task<List<Subject>> GetSubjectsAsync()
        {
            return await _repo.GetSubjectsAsync();
        }
    }
}
