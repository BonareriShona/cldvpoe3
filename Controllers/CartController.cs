using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using ABCRetailers.Models;
using ABCRetailers.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace ABCRetailers.Controllers
{
    public class CartController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ========================
        // VIEW CART
        // ========================
        public async Task<IActionResult> Index()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var cartItems = await _context.Cart
                    .Where(c => c.CustomerUsername == username)
                    .ToListAsync();

                return View(cartItems);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error loading cart: {ex.Message}";
                return View(new List<Cart>());
            }
        }

        // ========================
        // ADD ITEM TO CART
        // ========================
        [HttpPost]
        public async Task<IActionResult> Add(int productId, int quantity)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToAction("Index");
                }

                if (quantity < 1)
                {
                    TempData["ErrorMessage"] = "Quantity must be at least 1.";
                    return RedirectToAction("Index");
                }

                if (product.StockAvailable < quantity)
                {
                    TempData["ErrorMessage"] = $"Insufficient stock. Available: {product.StockAvailable}";
                    return RedirectToAction("Index");
                }

                // Check if item already exists in cart
                var existingCartItem = await _context.Cart
                    .FirstOrDefaultAsync(c => c.CustomerUsername == username && c.ProductId == productId);

                if (existingCartItem != null)
                {
                    // Update quantity if item exists
                    existingCartItem.Quantity += quantity;
                }
                else
                {
                    // Add new item to cart
                    var cartItem = new Cart
                    {
                        CustomerUsername = username,
                        ProductId = productId,
                        Quantity = quantity
                    };
                    _context.Cart.Add(cartItem);
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Item added to cart successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error adding item to cart: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // ========================
        // UPDATE QUANTITY
        // ========================
        [HttpPost]
        public async Task<IActionResult> Update(int id, int quantity)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var cartItem = await _context.Cart
                    .FirstOrDefaultAsync(c => c.Id == id && c.CustomerUsername == username);

                if (cartItem == null)
                {
                    TempData["ErrorMessage"] = "Cart item not found.";
                    return RedirectToAction("Index");
                }

                if (quantity < 1)
                {
                    // Remove item if quantity is 0 or less
                    _context.Cart.Remove(cartItem);
                }
                else
                {
                    // Check stock availability
                    var product = await _context.Products.FindAsync(cartItem.ProductId);
                    if (product != null && quantity > product.StockAvailable)
                    {
                        TempData["ErrorMessage"] = $"Insufficient stock. Available: {product.StockAvailable}";
                        return RedirectToAction("Index");
                    }

                    cartItem.Quantity = quantity;
                }

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Cart updated successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error updating cart: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // ========================
        // REMOVE ITEM FROM CART
        // ========================
        [HttpPost]
        public async Task<IActionResult> Remove(int id)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var cartItem = await _context.Cart
                    .FirstOrDefaultAsync(c => c.Id == id && c.CustomerUsername == username);

                if (cartItem == null)
                {
                    TempData["ErrorMessage"] = "Cart item not found.";
                    return RedirectToAction("Index");
                }

                _context.Cart.Remove(cartItem);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Item removed from cart successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error removing item from cart: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // ========================
        // CHECKOUT / PLACE ORDER
        // ========================
        [HttpPost]
        public async Task<IActionResult> Checkout()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var cartItems = await _context.Cart
                    .Where(c => c.CustomerUsername == username)
                    .Include(c => c.Product) // If you have navigation property
                    .ToListAsync();

                if (!cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Your cart is empty.";
                    return RedirectToAction("Index");
                }

                // Convert cart items to orders
                foreach (var cartItem in cartItems)
                {
                    var product = await _context.Products.FindAsync(cartItem.ProductId);
                    if (product != null)
                    {
                        var order = new Order
                        {
                            CustomerUsername = username,
                            ProductId = cartItem.ProductId,
                            ProductName = product.ProductName,
                            Quantity = cartItem.Quantity,
                            UnitPrice = product.Price,
                            OrderDateUtc = DateTime.UtcNow,
                            Status = OrderStatus.Submitted
                        };
                        _context.Orders.Add(order);

                        // Update product stock
                        product.StockAvailable -= cartItem.Quantity;
                    }
                }

                // Clear the cart
                _context.Cart.RemoveRange(cartItems);

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Order placed successfully! Your items are on the way.";
                return RedirectToAction("Confirmation");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error during checkout: {ex.Message}";
                return RedirectToAction("Index");
            }
        }

        // ========================
        // ORDER CONFIRMATION PAGE
        // ========================
        public IActionResult Confirmation()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            return View();
        }

        // ========================
        // VIEW PRODUCTS (For adding to cart)
        // ========================
        public async Task<IActionResult> Products()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var products = await _context.Products.ToListAsync();
                return View(products);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load products at this time.";
                return View(new List<Product>());
            }
        }
        // ========================
        // VIEW PRODUCTS FOR CUSTOMERS
        // ========================
        public async Task<IActionResult> Product()
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var products = await _context.Products
                    .Where(p => p.StockAvailable > 0) // Only show products in stock
                    .ToListAsync();

                return View(products);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Unable to load products at this time.";
                return View(new List<Product>());
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddToCart(int productId, int quantity = 1)
        {
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            if (string.IsNullOrEmpty(username) || role != "Customer")
                return RedirectToAction("Login", "Login");

            try
            {
                var product = await _context.Products.FindAsync(productId);
                if (product == null)
                {
                    TempData["ErrorMessage"] = "Product not found.";
                    return RedirectToAction("Products");
                }

                if (quantity < 1)
                {
                    TempData["ErrorMessage"] = "Quantity must be at least 1.";
                    return RedirectToAction("Products");
                }

                if (product.StockAvailable < quantity)
                {
                    TempData["ErrorMessage"] = $"Insufficient stock. Available: {product.StockAvailable}";
                    return RedirectToAction("Products");
                }

                // Check if item already exists in cart
                var existingCartItem = await _context.Cart
                    .FirstOrDefaultAsync(c => c.CustomerUsername == username && c.ProductId == productId);

                if (existingCartItem != null)
                {
                    // Update quantity if item exists
                    existingCartItem.Quantity += quantity;
                    TempData["SuccessMessage"] = "Product quantity updated in cart!";
                }
                else
                {
                    // Add new item to cart
                    var cartItem = new Cart
                    {
                        CustomerUsername = username,
                        ProductId = productId,
                        Quantity = quantity
                    };
                    _context.Cart.Add(cartItem);
                    TempData["SuccessMessage"] = "Product added to cart successfully!";
                }

                await _context.SaveChangesAsync();
                return RedirectToAction("Products");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Error adding product to cart: {ex.Message}";
                return RedirectToAction("Products");
            }
        }
    }
}