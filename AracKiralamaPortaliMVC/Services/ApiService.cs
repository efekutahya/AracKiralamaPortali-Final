using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace AracKiralamaPortaliMVC.Services
{
    public class ApiService : IApiService
    {
        private readonly IHttpClientFactory  _factory;
        private readonly IHttpContextAccessor _ctx;
        private static readonly JsonSerializerOptions _json =
            new() { PropertyNameCaseInsensitive = true };

        public ApiService(IHttpClientFactory factory, IHttpContextAccessor ctx)
        { _factory = factory; _ctx = ctx; }

        private HttpClient CreateClient()
        {
            var client = _factory.CreateClient("AracKiralamaPortaliAPI");
            var token  = _ctx.HttpContext?.Session.GetString("JwtToken");
            if (!string.IsNullOrEmpty(token))
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        public async Task<T?> GetAsync<T>(string endpoint)
        {
            var res = await CreateClient().GetAsync(endpoint);
            if (!res.IsSuccessStatusCode) return default;
            return JsonSerializer.Deserialize<T>(await res.Content.ReadAsStringAsync(), _json);
        }

        public async Task<T?> PostAsync<T>(string endpoint, object data)
        {
            var res = await CreateClient().PostAsync(endpoint, Json(data));
            if (!res.IsSuccessStatusCode) return default;
            var body = await res.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(body) ? default : JsonSerializer.Deserialize<T>(body, _json);
        }

        public async Task<HttpResponseMessage> PostRawAsync(string endpoint, object data) =>
            await CreateClient().PostAsync(endpoint, Json(data));

        public async Task<T?> PutAsync<T>(string endpoint, object data)
        {
            var res = await CreateClient().PutAsync(endpoint, Json(data));
            if (!res.IsSuccessStatusCode) return default;
            var body = await res.Content.ReadAsStringAsync();
            return string.IsNullOrWhiteSpace(body) ? default : JsonSerializer.Deserialize<T>(body, _json);
        }

        public async Task<bool> DeleteAsync(string endpoint) =>
            (await CreateClient().DeleteAsync(endpoint)).IsSuccessStatusCode;

        public async Task<bool> PatchAsync(string endpoint, object? data = null)
        {
            var req = new HttpRequestMessage(HttpMethod.Patch, endpoint) { Content = Json(data ?? new {}) };
            return (await CreateClient().SendAsync(req)).IsSuccessStatusCode;
        }

        private static StringContent Json(object obj) =>
            new(JsonSerializer.Serialize(obj), Encoding.UTF8, "application/json");
    }
}
