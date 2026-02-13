using System.ComponentModel.DataAnnotations;

namespace BestStoreApi.Models
{
    public class Subject
    {
        [Key]
        public int SubjectId { get; set; }
        public string? SubjectName { get; set; }
        public virtual ICollection<Contact>? Contacts { get; set; }
    }
}
