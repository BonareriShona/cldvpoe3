using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using ABCRetailers.Models;

namespace ABCRetailers.Services;

public class FunctionsApiClient : IFunctionsApi
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions _json = new(JsonSerializerDefaults.Web);

    private const string CustomersRoute = "customers";
    private const string ProductsRoute = "products";
    private const string OrdersRoute = "orders";
    private const string UploadsRoute = "uploads/proof-of-payment";

    public FunctionsApiClient(IHttpClientFactory factory)
    {
        _http = factory.CreateClient("Functions");
    }

    private static HttpContent JsonBody(object obj)
        => new StringContent(JsonSerializer.Serialize(obj, _json), Encoding.UTF8, "application/json");

    private static async Task<T> ReadJsonAsync<T>(HttpResponseMessage resp)
    {
        resp.EnsureSuccessStatusCode();
        var stream = await resp.Content.ReadAsStreamAsync();
        return await JsonSerializer.DeserializeAsync<T>(stream, _json)
            ?? throw new Exception("Deserialization failed");
    }

    // ---------- Customers ----------
    public async Task<List<Customer>> GetCustomersAsync()
        => await ReadJsonAsync<List<Customer>>(await _http.GetAsync(CustomersRoute));

    public async Task<Customer?> GetCustomerAsync(string id)
    {
        var resp = await _http.GetAsync($"{CustomersRoute}/{id}");
        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await ReadJsonAsync<Customer>(resp);
    }

    public async Task<Customer?> GetCustomerByUsernameAsync(string username)
    {
        var resp = await _http.GetAsync($"{CustomersRoute}/byusername/{Uri.EscapeDataString(username)}");
        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await ReadJsonAsync<Customer>(resp);
    }

    public async Task<Customer> CreateCustomerAsync(Customer c)
        => await ReadJsonAsync<Customer>(await _http.PostAsync(CustomersRoute, JsonBody(c)));

    public async Task<Customer> UpdateCustomerAsync(string id, Customer c)
        => await ReadJsonAsync<Customer>(await _http.PutAsync($"{CustomersRoute}/{id}", JsonBody(c)));

    public async Task DeleteCustomerAsync(string id)
        => (await _http.DeleteAsync($"{CustomersRoute}/{id}")).EnsureSuccessStatusCode();

    // ---------- Products ----------
    public async Task<List<Product>> GetProductsAsync()
        => await ReadJsonAsync<List<Product>>(await _http.GetAsync(ProductsRoute));

    public async Task<Product?> GetProductAsync(string id)
    {
        var resp = await _http.GetAsync($"{ProductsRoute}/{id}");
        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await ReadJsonAsync<Product>(resp);
    }

    public async Task<Product> CreateProductAsync(Product p, IFormFile? imageFile)
    {
        using var form = new MultipartFormDataContent();

        form.Add(new StringContent(p.ProductName), "ProductName");
        form.Add(new StringContent(p.Description ?? ""), "Description");
        form.Add(new StringContent(p.Price.ToString()), "Price");
        form.Add(new StringContent(p.StockAvailable.ToString()), "StockAvailable");

        if (imageFile != null)
        {
            var file = new StreamContent(imageFile.OpenReadStream());
            file.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);
            form.Add(file, "ImageFile", imageFile.FileName);
        }

        return await ReadJsonAsync<Product>(await _http.PostAsync(ProductsRoute, form));
    }

    public async Task<Product> UpdateProductAsync(string id, Product p, IFormFile? imageFile)
    {
        using var form = new MultipartFormDataContent();

        form.Add(new StringContent(p.ProductName), "ProductName");
        form.Add(new StringContent(p.Description ?? ""), "Description");
        form.Add(new StringContent(p.Price.ToString()), "Price");
        form.Add(new StringContent(p.StockAvailable.ToString()), "StockAvailable");

        if (imageFile != null)
        {
            var file = new StreamContent(imageFile.OpenReadStream());
            file.Headers.ContentType = new MediaTypeHeaderValue(imageFile.ContentType);
            form.Add(file, "ImageFile", imageFile.FileName);
        }

        return await ReadJsonAsync<Product>(await _http.PutAsync($"{ProductsRoute}/{id}", form));
    }

    public async Task DeleteProductAsync(string id)
        => (await _http.DeleteAsync($"{ProductsRoute}/{id}")).EnsureSuccessStatusCode();

    // ---------- Orders ----------
    public async Task<List<Order>> GetOrdersAsync()
        => await ReadJsonAsync<List<Order>>(await _http.GetAsync(OrdersRoute));

    public async Task<Order?> GetOrderAsync(string id)
    {
        var resp = await _http.GetAsync($"{OrdersRoute}/{id}");
        if (resp.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        return await ReadJsonAsync<Order>(resp);
    }

    public async Task<Order> CreateOrderAsync(string customerId, string productId, int quantity)
    {
        var payload = new { customerId, productId, quantity };
        return await ReadJsonAsync<Order>(await _http.PostAsync(OrdersRoute, JsonBody(payload)));
    }

    public async Task UpdateOrderStatusAsync(string id, string newStatus)
        => (await _http.PatchAsync($"{OrdersRoute}/{id}/status", JsonBody(new { status = newStatus }))).EnsureSuccessStatusCode();

    public async Task DeleteOrderAsync(string id)
        => (await _http.DeleteAsync($"{OrdersRoute}/{id}")).EnsureSuccessStatusCode();

    // ---------- Uploads ----------
    public async Task<string> UploadProofOfPaymentAsync(IFormFile file, string? orderId, string? customerName)
    {
        // Simple local file storage as fallback
        try
        {
            // Create uploads directory in wwwroot
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            // Generate unique filename
            var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            // Save file locally
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return uniqueFileName;
        }
        catch (Exception ex)
        {
            throw new Exception($"Failed to save file: {ex.Message}");
        }
    }
}

internal static class HttpClientPatchExtensions
{
    public static Task<HttpResponseMessage> PatchAsync(this HttpClient client, string requestUri, HttpContent content)
        => client.SendAsync(new HttpRequestMessage(HttpMethod.Patch, requestUri) { Content = content });
}