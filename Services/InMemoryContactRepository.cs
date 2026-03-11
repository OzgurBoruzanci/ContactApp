using ContactApp.Models;
using System.Xml.Linq;

namespace ContactApp.Services
{
    public class InMemoryContactRepository : iContactRepository
    {
        private readonly List<Contact> _contacts = new List<Contact>();
        private int _nextId = 1;

        public InMemoryContactRepository()
        {
            _contacts = new List<Contact>();

            var seedContacts = new List<Contact>
        {
            new Contact
            {
                FirstName = "John",LastName = "Doe",Email = "john.doe@example.com",Phone = "123-456-7890",Company = "Zgroup",Title = "Software Engineer",Notes = "Met at the tech conference."
            },
            new Contact
            {
                FirstName = "Jane",LastName = "Smith",Email = "jane.smith@example.com",Phone = "098-765-4321",Company = "TechCorp",Title = "Product Manager",Notes = "Met at the tech conference."
            },
            new Contact
            {
                FirstName = "Candy",LastName = "Doe",Email = "candy.doe@example.com",Phone = "123-456-7890",Company = "Zgroup",Title = "Software Engineer",Notes = "Met at the tech conference."
            },
            new Contact
            {
                FirstName = "Tery",LastName = "Doe",Email = "terry.doe@example.com",Phone = "123-456-7890",Company = "Zgroup",Title = "Software Engineer",Notes = "Met at the tech conference."
            },
            new Contact
            {
                FirstName = "Mike",LastName = "Doe",Email = "mike.doe@example.com",Phone = "123-456-7890",Company = "Zgroup",Title = "Software Engineer",Notes = "Met at the tech conference."
            },
            new Contact
            {
                FirstName = "Mary",LastName = "Doe",Email = "mary.doe@example.com",Phone = "123-456-7890",Company = "Zgroup",Title = "Software Engineer",Notes = "Met at the tech conference."
            },
            new Contact
            {
                FirstName = "Emily",LastName = "Doe",Email = "emily.doe@example.com",Phone = "123-456-7890",Company = "Zgroup",Title = "Software Engineer",Notes = "Met at the tech conference."
            }
        };
            foreach (var contact in seedContacts)
            {
                contact.Id = _nextId++;
                _contacts.Add(contact);
            }
        }

        #region Async Methods
        public Task<IEnumerable<Contact>> GetAllContactsAsync()
        {
            return Task.FromResult(_contacts.AsEnumerable());
        }

        public async Task<Contact> GetContactByIdAsync(int id)
        {
            var contact = _contacts.FirstOrDefault(c => c.Id == id);
            return await Task.FromResult(contact);
        }

        public Task AddContactAsync(Contact contact)
        {
            contact.Id = _nextId++;
            _contacts.Add(contact);
            return Task.CompletedTask;
        }

        public async Task<Task> UpdateContactAsync(Contact contact)
        {
            var existingContact = await GetContactByIdAsync(contact.Id);
            if (existingContact != null)
            {
                existingContact.FirstName = contact.FirstName;
                existingContact.LastName = contact.LastName;
                existingContact.Email = contact.Email;
                existingContact.Phone = contact.Phone;
                existingContact.Company = contact.Company;
                existingContact.Title = contact.Title;
                existingContact.Notes = contact.Notes;
            }
            return Task.CompletedTask;
        }

        public async Task<Task> DeleteContactAsync(int id)
        {
            var contact = await GetContactByIdAsync(id);
            if (contact != null)
            {
                _contacts.Remove(contact);
            }
            return Task.CompletedTask;
        }

        #endregion
        public Contact? GetContactById(int id) => _contacts.FirstOrDefault(c => c.Id == id);
        public List<Contact> GetAllContacts()
        {
            return _contacts;
        }
        public Contact AddContact(Contact contact)
        {
            contact.Id = _nextId++;
            _contacts.Add(contact);
            return contact;
        }

        public bool UpdateContact(Contact contact)
        {
            var existingContact = GetContactById(contact.Id);
            if (existingContact != null)
            {
                existingContact.FirstName = contact.FirstName;
                existingContact.LastName = contact.LastName;
                existingContact.Email = contact.Email;
                existingContact.Phone = contact.Phone;
                existingContact.Company = contact.Company;
                existingContact.Title = contact.Title;
                existingContact.Notes = contact.Notes;
                return true;
            }
            return false;
        }

        public bool DeleteContact(int id)
        {
            var contact = GetContactById(id);
            if (contact != null)
            {
                _contacts.Remove(contact);
                return true;
            }
            return false;
        }
    }
}