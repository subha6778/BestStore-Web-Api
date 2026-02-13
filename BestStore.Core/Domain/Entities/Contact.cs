using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace BestStoreApi.Models
{
    public class Contact
    {
        [Key] 
        public int ContactId { get; set; }

        [MaxLength(100)] 
        public string FirstName { get; set; } = "";
        [MaxLength(100)]
        public string LastName { get; set; } = ""; 
        [MaxLength(100)] 
        public string Email { get; set; } = ""; 
        [MaxLength(100)] 
        public string Phone { get; set; } = "";
        public int? SubjectId { get; set; }


        [ForeignKey("SubjectId")] 
        public virtual Subject? Subject { get; set; }
        public string Message { get; set; } = ""; 
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
