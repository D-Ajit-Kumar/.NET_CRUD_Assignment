using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using Test_WebApplication.Models;
using Test_WebApplication.Models.DataBaseLayer;
using Test_WebApplication.Models.Entites;

namespace Test_WebApplication.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Contact contact)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", contact);
            }
            contact.Timestamp = DateTime.UtcNow;
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Message Sent Successfully.";

            return RedirectToAction("Index");
        }
    }
}
