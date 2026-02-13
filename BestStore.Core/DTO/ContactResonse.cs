using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System;
using BestStoreApi.Models;

namespace ServiceContracts.DTO
{
    public class ContactResonse
    {

        public int ContactId { get; set; }

        public string FirstName { get; set; } = "";

        public string LastName { get; set; } = "";

        public string Email { get; set; } = "";

        public string Phone { get; set; } = "";
        public int? SubjectId { get; set; }
        public string? SubjectName { get; set; }


        public string Message { get; set; } = "";
        public DateTime CreatedAt { get; set; }



    }
    public static class ContactExtensions
    {
        public static ContactResonse ToContactResponse(this Contact contact)
        {
            //person => convert => PersonResponse
            return new ContactResonse()
            {
                ContactId = contact.ContactId,
                FirstName = contact.FirstName,
                LastName = contact.LastName,
                Email = contact.Email,
                Phone = contact.Phone ?? "",
                SubjectId = contact.SubjectId,
                Message = contact.Message,
                CreatedAt = contact.CreatedAt,
                SubjectName = contact.Subject?.SubjectName
            };
        }
    }
}