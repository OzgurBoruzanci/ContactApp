using ContactApp.Models;

namespace ContactApp.Services
{
    public interface iContactRepository
    {
        Task<IEnumerable<Contact>> GetAllContactsAsync();
        Task<Contact> GetContactByIdAsync(int id);
        Task AddContactAsync(Contact contact);
        Task<Task> UpdateContactAsync(Contact contact);
        Task<Task> DeleteContactAsync(int id);

        Contact? GetContactById(int id);
        List<Contact> GetAllContacts();
        Contact AddContact(Contact contact);
        bool UpdateContact(Contact contact);
        bool DeleteContact(int id);
    }
}