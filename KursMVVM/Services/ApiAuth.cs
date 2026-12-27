using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace KursMVVM.Services
{
    public static class ApiAuth
    {
        public const string BaseUrl = "https://localhost:7034/";
        private static string? token;

        public static async Task AuthorizeAsync(HttpClient client)
        {
            if (string.IsNullOrEmpty(token))
            {
                using (var authClient = new HttpClient())
                {
                    var response = await authClient.PostAsync(BaseUrl + "api/Autorize/login?login=admin&password=admin", null);
                    response.EnsureSuccessStatusCode();
                    token = await response.Content.ReadAsStringAsync();
                }
            }
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }
}
