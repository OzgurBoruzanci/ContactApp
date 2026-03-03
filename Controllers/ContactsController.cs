using Microsoft.AspNetCore.Mvc;
using ContactApp.Services;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using ContactApp.Models;

namespace ContactApp.Controllers
{
    public class ContactsController : Controller
    {
        private readonly iContactRepository _contactRepository;
        private readonly ILogger<ContactsController> _logger;
        public ContactsController(iContactRepository contactRepository, ILogger<ContactsController> logger)
        {
            _contactRepository = contactRepository;
            _logger = logger;
        }
        [HttpGet("")]
        public IActionResult Index(string q)
        {
            var contacts = _contactRepository.GetAllContacts();
            if(!string.IsNullOrEmpty(q))
            {
                var term = q.Trim();
                contacts = contacts.Where(c =>
                    c.FirstName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    c.LastName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (c.Email != null && c.Email.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (c.Phone != null && c.Phone.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (c.Company != null && c.Company.Contains(term, StringComparison.OrdinalIgnoreCase)) ||
                    (c.Title != null && c.Title.Contains(term, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }
            ViewData["Title"] = "Contact List";
            ViewBag.Query = q;
            return View(contacts);
        }
        [HttpGet("create")]
        public IActionResult Create()
        {
            ViewData["Title"] = "Create New Contact";
            return View(new Contact());
        }

        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Create New Contact";
                return View(contact);
            }
            _contactRepository.AddContact(contact);
            _logger.LogInformation("Created new contact: {FirstName} {LastName}", contact.FirstName, contact.LastName);
            TempData["SuccessMessage"] = "Contact created successfully!";
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Details(int id)
        {
            var contact = _contactRepository.GetContactById(id);
            if (contact is null)
                return NotFoundView();
            ViewData["Title"] = "Contact Update";
            return View(contact);
        }

        private IActionResult NotFoundView()
        {
            Response.StatusCode = 404;
            ViewData["Title"] = "Contact Not Found";
            ViewBag.ErrorMessage = "The contact you are looking for does not exist.";
            return View("NotFound");
        }

        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var contact = _contactRepository.GetContactById(id);
            if (contact is null)
                return NotFoundView();
            ViewData["Title"] = "Edit Contact";
            return View(contact);
        }

        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Contact contact)
        {
            if (id != contact.Id)
                ModelState.AddModelError(string.Empty, "Contact ID mismatch.");
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Contact";
                return View(contact);
            }

            var ok = _contactRepository.UpdateContact(contact);
            if (!ok)
                return NotFoundView();
            _logger.LogInformation("Updated contact: {FirstName} {LastName}", contact.FirstName, contact.LastName);
            TempData["Success"] = "Contact updated successfully!";
            return RedirectToAction("Index");
        }

        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var contact = _contactRepository.GetContactById(id);
            if (contact is null)
                return NotFoundView();
            ViewData["Title"] = "Delete Contact";
            return View(contact);
        }

        [HttpPost("delete/{id}")]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var ok = _contactRepository.DeleteContact(id);
            if (!ok)
                return NotFoundView();
            _logger.LogInformation("Deleted contact with ID: {Id}", id);
            TempData["Success"] = "Contact deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
