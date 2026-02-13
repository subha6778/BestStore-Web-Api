using System.ComponentModel.DataAnnotations.Schema;
using BestStoreApi.Models;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Reflection;
using System;

namespace ServiceContracts.DTO
{
    public class ContactAddRequest
    {


        [MaxLength(100)]
        public string FirstName { get; set; } = "";
        [MaxLength(100)]
        public string LastName { get; set; } = "";
        [MaxLength(100)]
        public string Email { get; set; } = "";
        [MaxLength(100)]
        public string? Phone { get; set; }
        public int? SubjectId { get; set; }

        public string Message { get; set; } = "";

        public Contact ToContact()
        {
            return new Contact()
            {
                FirstName = FirstName,
                LastName = LastName,
                Email = Email,
                Phone = Phone ?? "",
                SubjectId = SubjectId,
                Message = Message,
                CreatedAt = DateTime.Now
            };
        }




    }
}
