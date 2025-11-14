using System.Diagnostics;
using ABCRetailers.Models;
using ABCRetailers.Models.ViewModels;
using ABCRetailers.Services;
using Microsoft.AspNetCore.Mvc;

namespace ABCRetailers.Controllers
{
    public class HomeController : Controller
    {
        private readonly IFunctionsApi _api;
        private readonly ILogger<HomeController> _logger;

        public HomeController(IFunctionsApi api, ILogger<HomeController> logger)
        {
            _api = api;
            _logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            // Check if user is logged in
            var username = HttpContext.Session.GetString("Username");
            var role = HttpContext.Session.GetString("Role");

            try
            {
                var products = await _api.GetProductsAsync();
                var customers = await _api.GetCustomersAsync();
                var orders = await _api.GetOrdersAsync();

                var vm = new HomeViewModel
                {
                    FeaturedProducts = products.Take(8).ToList(),
                    ProductCount = products.Count,
                    CustomerCount = customers.Count,
                    OrderCount = orders.Count
                };

                if (string.IsNullOrEmpty(username))
                {
                    // User not logged in, show public home page
                    return View(vm);
                }

                // User is logged in, show appropriate dashboard
                return role switch
                {
                    "Admin" => View("AdminDashboard", vm),
                    "Customer" => View("CustomerDashboard", vm),
                    _ => View(vm)
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading data from Azure Functions API");

                // Return empty view model for non-logged in users
                var emptyVm = new HomeViewModel();

                if (string.IsNullOrEmpty(username))
                {
                    return View(emptyVm);
                }

                return role switch
                {
                    "Admin" => View("AdminDashboard", emptyVm),
                    "Customer" => View("CustomerDashboard", emptyVm),
                    _ => View(emptyVm)
                };
            }
        }

        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}