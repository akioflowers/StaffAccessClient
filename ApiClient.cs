using System.Net.Http;
namespace StaffAccessClient;
public static class ApiClient
{
    public static readonly HttpClient Client = new()
    {
        BaseAddress = new Uri("http://localhost:5000/"),
        Timeout = TimeSpan.FromSeconds(10)
    };
}
