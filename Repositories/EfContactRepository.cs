using ContactApp.Models;
using ContactApp.Services;
using Microsoft.EntityFrameworkCore;

namespace ContactApp.Repositories
{
    public class EfContactRepository : iContactRepository
    {
        private readonly ContactDbContext _db;

        public EfContactRepository(ContactDbContext db)
        {
            _db = db;
        }

        public Contact AddContact(Contact contact)
        {
            _db.Contacts.Add(contact);
            _db.SaveChanges();
            return contact;
        }

        public bool DeleteContact(int id)
        {
            var existing = _db.Contacts.Find(id);
            if(existing is null)
                return false;
            _db.Contacts.Remove(existing);
            _db.SaveChanges();
            return true;
        }
        List<Contact> iContactRepository.GetAllContacts()
        {
            return (List<Contact>)GetAllContacts();
        }
        public IEnumerable<Contact> GetAllContacts() => 
            _db.Contacts
                .AsNoTracking()
                .OrderBy(c => c.LastName)    
                .ThenBy(c => c.FirstName)
                .ToList();

        public Contact? GetContactById(int id) =>
            _db.Contacts
                .AsNoTracking()
                .FirstOrDefault(c => c.Id.Equals(id));

        public bool UpdateContact(Contact contact)
        {
            var existing = _db.Contacts.FirstOrDefault(c => c.Id.Equals(contact.Id));
            if(existing is null)
                return false;
            
            existing.FirstName = contact.FirstName;
            existing.LastName = contact.LastName;
            existing.Email = contact.Email;
            existing.Phone = contact.Phone;
            existing.Company = contact.Company;
            existing.Title = contact.Title;
            existing.Notes = contact.Notes;
            
            _db.SaveChanges();
            return true;
        }

        #region Async Methods

        public async Task<IEnumerable<Contact>> GetAllContactsAsync()
        {
            return await _db.Contacts
                .AsNoTracking()
                .OrderBy(c => c.LastName)
                .ToListAsync();
        }

        public async Task<Contact?> GetContactByIdAsync(int id)
        {
            return await _db.Contacts
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddContactAsync(Contact contact)
        {
            await _db.Contacts.AddAsync(contact);
            await _db.SaveChangesAsync();
        }

        public async Task<Task> UpdateContactAsync(Contact contact)
        {
            var existing = await _db.Contacts.FindAsync(contact.Id);
            if (existing != null)
            {
                _db.Entry(existing).CurrentValues.SetValues(contact);
                await _db.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

        public async Task<Task> DeleteContactAsync(int id)
        {
            var contact = await _db.Contacts.FindAsync(id);
            if (contact != null)
            {
                _db.Contacts.Remove(contact);
                await _db.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

        #endregion
    }
}
