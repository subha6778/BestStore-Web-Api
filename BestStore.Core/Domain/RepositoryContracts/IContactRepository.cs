using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
namespace RepositoryContracts
{
    public interface IContactRepository
    {
        Task<int> CountAsync();
        Task<List<Contact>> GetPagedAsync(int page, int pageSize);
        Task<Contact?> GetByIdAsync(int id);
        Task AddAsync(Contact contact);
        Task DeleteAsync(Contact contact);
        Task<bool> SubjectExistsAsync(int subjectId);
        Task<List<Subject>> GetSubjectsAsync();
    }
}
