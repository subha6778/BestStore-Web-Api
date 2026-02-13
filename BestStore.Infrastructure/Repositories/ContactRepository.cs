using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.EntityFrameworkCore;
using RepositoryContracts;

namespace Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> CountAsync() =>
            await _context.Contacts.CountAsync();

        public async Task<List<Contact>> GetPagedAsync(int page, int pageSize) =>
            await _context.Contacts
                .Include(x => x.Subject)
                .OrderBy(x => x.ContactId)
                .Skip((int)(page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

        public async Task<Contact?> GetByIdAsync(int id) =>
            await _context.Contacts
                .Include(x => x.Subject)
                .FirstOrDefaultAsync(x => x.ContactId == id);

        public async Task AddAsync(Contact contact)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Contact contact)
        {
            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> SubjectExistsAsync(int subjectId) =>
            await _context.Subjects.AnyAsync(x => x.SubjectId == subjectId);

        public async Task<List<Subject>> GetSubjectsAsync() =>
            await _context.Subjects.ToListAsync();
    }
}
