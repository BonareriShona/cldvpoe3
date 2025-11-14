using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ABCRetailers.Models;
using ABCRetailers.Data;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Controllers
{
    public class OrderController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrderController(ApplicationDbContext context)
        {
            _context = context;
        }

        // LIST ORDERS
        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username))
                return RedirectToAction("Login", "Login");

            try
            {
                var orders = await _context.Orders.ToListAsync();

                // Customers only see their own orders
                if (role == "Customer")
                {
                    orders = orders.Where(o => o.CustomerUsername == username).ToList();
                }

                return View(orders);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading orders: {ex.Message}";
                return View(new List<Order>());
            }
        }

        // ORDER DETAILS
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("Index");
                }

                var username = HttpContext.Session.GetString("Username");
                var role = HttpContext.Session.GetString("Role");

                if (role == "Customer" && order.CustomerUsername != username)
                {
                    TempData["Error"] = "Access denied.";
                    return RedirectToAction("Index");
                }

                return View(order);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading order: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // EDIT ORDER
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("Index");
                }

                var username = HttpContext.Session.GetString("Username");
                var role = HttpContext.Session.GetString("Role");

                if (role == "Customer" && order.CustomerUsername != username)
                {
                    TempData["Error"] = "Access denied.";
                    return RedirectToAction("Index");
                }

                return View(order);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading order: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Order model)
        {
            if (id != model.Id)
                return RedirectToAction("Index");

            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("Index");
                }

                var username = HttpContext.Session.GetString("Username");
                var role = HttpContext.Session.GetString("Role");

                if (role == "Customer" && order.CustomerUsername != username)
                {
                    TempData["Error"] = "Access denied.";
                    return RedirectToAction("Index");
                }

                // Only status can be updated
                order.Status = model.Status;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Order updated successfully.";
                return RedirectToAction("Details", new { id });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error updating order: {ex.Message}");
                return View(model);
            }
        }

        // DELETE ORDER
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var order = await _context.Orders.FindAsync(id);
                if (order == null)
                {
                    TempData["Error"] = "Order not found.";
                    return RedirectToAction("Index");
                }

                var username = HttpContext.Session.GetString("Username");
                var role = HttpContext.Session.GetString("Role");

                if (role == "Customer" && order.CustomerUsername != username)
                {
                    TempData["Error"] = "Access denied.";
                    return RedirectToAction("Index");
                }

                _context.Orders.Remove(order);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Order deleted successfully.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error deleting order: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // CREATE ORDER (For testing - you can add orders manually)
        public IActionResult Create()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToAction("Login", "Login");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Order order)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToAction("Login", "Login");

            if (!ModelState.IsValid)
                return View(order);

            try
            {
                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                TempData["Success"] = "Order created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error creating order: {ex.Message}");
                return View(order);
            }
        }


        // Add this to your OrderController
        public async Task<IActionResult> Manage()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Admin")
                return RedirectToAction("Login", "Login");

            try
            {
                var orders = await _context.Orders.ToListAsync();
                return View(orders);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error loading orders: {ex.Message}";
                return View(new List<Order>());
            }
        }
    }
}