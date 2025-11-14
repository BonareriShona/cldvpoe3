using Microsoft.AspNetCore.Mvc;
using ABCRetailers.Models;
using ABCRetailers.Data;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CustomerController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var customers = await _context.Users
                    .Where(u => u.Role == "Customer")
                    .Select(u => new Customer
                    {
                        Id = u.UserId.ToString(),
                        Username = u.UserName,
                        Email = u.Email ?? u.UserName, // Use username as email if null
                        Name = u.Name ?? "Not Set",
                        Surname = u.Surname ?? "Not Set",
                        ShippingAddress = u.ShippingAddress ?? "Not Set"
                    })
                    .ToListAsync();

                return View(customers);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading customers: {ex.Message}";
                return View(new List<Customer>());
            }
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Customer customer)
        {
            if (!ModelState.IsValid)
                return View(customer);

            try
            {
                // Check if username already exists
                if (await _context.Users.AnyAsync(u => u.UserName == customer.Username))
                {
                    ModelState.AddModelError("Username", "Username already exists.");
                    return View(customer);
                }

                // Create user as customer
                var user = new User
                {
                    UserName = customer.Username,
                    Password = "Default123!", // Set a default password
                    Role = "Customer",
                    Email = customer.Email,
                    Name = customer.Name,
                    Surname = customer.Surname,
                    ShippingAddress = customer.ShippingAddress
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Customer '{customer.Username}' created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating customer: {ex.Message}");
                return View(customer);
            }
        }

        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out int userId))
                return NotFound();

            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || user.Role != "Customer")
                    return NotFound();

                var customer = new Customer
                {
                    Id = user.UserId.ToString(),
                    Username = user.UserName,
                    Email = user.Email ?? "",
                    Name = user.Name ?? "",
                    Surname = user.Surname ?? "",
                    ShippingAddress = user.ShippingAddress ?? ""
                };

                return View(customer);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading customer: {ex.Message}";
                return RedirectToAction(nameof(Index));
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, Customer customer)
        {
            if (id != customer.Id || !int.TryParse(id, out int userId))
                return NotFound();

            if (!ModelState.IsValid)
                return View(customer);

            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null || user.Role != "Customer")
                    return NotFound();

                // Check if username is taken by another user
                if (await _context.Users.AnyAsync(u => u.UserName == customer.Username && u.UserId != userId))
                {
                    ModelState.AddModelError("Username", "Username already taken by another user.");
                    return View(customer);
                }

                user.UserName = customer.Username;
                user.Email = customer.Email;
                user.Name = customer.Name;
                user.Surname = customer.Surname;
                user.ShippingAddress = customer.ShippingAddress;

                await _context.SaveChangesAsync();

                TempData["Success"] = "Customer updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating customer: {ex.Message}");
                return View(customer);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !int.TryParse(id, out int userId))
                return RedirectToAction(nameof(Index));

            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null && user.Role == "Customer")
                {
                    _context.Users.Remove(user);
                    await _context.SaveChangesAsync();
                    TempData["Success"] = "Customer deleted successfully!";
                }
                else
                {
                    TempData["Error"] = "Customer not found!";
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting customer: {ex.Message}";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}