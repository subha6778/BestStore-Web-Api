using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using ServiceContracts.DTO;

namespace ServiceContracts
{
    public interface IContactService
    {
        Task<PagedResultDto<ContactResonse>> GetContactsAsync(int page);
        Task<ContactResonse> GetContactByIdAsync(int id);
        Task<ContactResonse> CreateContactAsync(ContactAddRequest request);
        Task<ContactResonse> DeleteContactAsync(int id);
        Task<List<Subject>> GetSubjectsAsync();
    }
}
