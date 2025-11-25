using AppointmentSaaS.Core.Entities;
using AppointmentSaaS.Infrastructure.Data;
using AppointmentSaaS.Infrastructure.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AppointmentSaaS.Web.Controllers
{
    public class BusinessController : Controller
    {
        private readonly AppDbContext _context;

        public BusinessController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Business
        public async Task<IActionResult> Index()
        {
            var businesses = await _context.Businesses.ToListAsync();
            return View(businesses);
        }

        // GET: Business/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Business/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Business business)
        {
            // Debug: Log the received model
            Console.WriteLine($"Received Business Model:");
            Console.WriteLine($"Name: {business?.Name}");
            Console.WriteLine($"Sector: {business?.Sector}");
            Console.WriteLine($"Phone: {business?.Phone}");
            Console.WriteLine($"Email: {business?.Email}");
            Console.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
            
            // Log ModelState errors
            if (!ModelState.IsValid)
            {
                Console.WriteLine("ModelState Errors:");
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine($"- {error.ErrorMessage}");
                }
            }

            if (ModelState.IsValid && business != null)
            {
                business.Id = Guid.NewGuid();
                _context.Add(business);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(business);
        }

        // GET: Business/Edit/{id}
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var business = await _context.Businesses.FindAsync(id);
            if (business == null) return NotFound();

            return View(business);
        }

        // POST: Business/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Business business)
        {
            if (id != business.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(business);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(business);
        }

        // GET: Business/Delete/{id}
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var business = await _context.Businesses.FirstOrDefaultAsync(m => m.Id == id);
            if (business == null) return NotFound();

            return View(business);
        }

        // POST: Business/DeleteConfirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            var business = await _context.Businesses.FindAsync(id);
            if (business != null)
            {
                _context.Businesses.Remove(business);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
