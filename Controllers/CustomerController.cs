using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TP3.Data;
using TP3.Models;

namespace TP3.Controllers
{
    public class CustomerController : Controller
    {
        public readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var customers = _context.Customers.Include(c => c.MembershipType).ToList();
            return View(customers);
        }

        public IActionResult Create()
        {
            var members = _context.MembershipTypes.ToList();
            ViewBag.Member = new SelectList(members, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("CustomerId, Name, MembershiptypeID")] Customer customer)
        {

            if (ModelState.IsValid)
            {
                customer.CustomerId = Guid.NewGuid();
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            // If validation fails, we just return the customer object back to the form
            return View(customer);
        }

        public IActionResult Details(Guid? id)
        {
            if (id == null) return NotFound();

            var customer = _context.Customers.Include(c => c.MembershipType).FirstOrDefault(m => m.CustomerId == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        public IActionResult Edit(Guid? id)
        {
            if (id == null) return NotFound();

            var customer = _context.Customers.Find(id);
            if (customer == null) return NotFound();

            ViewBag.MembershipTypes = _context.MembershipTypes.ToList();
            return View(customer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Guid id, Customer customer)
        {
            if (id != customer.CustomerId) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(customer);
                _context.SaveChanges(); // Synchronous save
                return RedirectToAction(nameof(Index));
            }

            ViewBag.MembershipTypes = _context.MembershipTypes.ToList();
            return View(customer);
        }

        public IActionResult Delete(Guid? id)
        {
            if (id == null) return NotFound();

            var customer = _context.Customers.Include(c => c.MembershipType).FirstOrDefault(m => m.CustomerId == id);

            if (customer == null) return NotFound();

            return View(customer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(Guid id)
        {
            var customer = _context.Customers.Find(id);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
