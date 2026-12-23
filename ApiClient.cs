using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RestApiAutomation.Tests
{
    internal class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;

        public ApiClient(string baseUrl, string token, HttpMessageHandler? handler = null)
        {
                _httpClient = handler == null
                    ? new HttpClient()
                    : new HttpClient(handler);

                _httpClient.BaseAddress = new Uri(baseUrl);

                _httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);

                _httpClient.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public Task<HttpResponseMessage> GetAsync(string endpoint)
        {
            return _httpClient.GetAsync(endpoint);
        }

        public Task<HttpResponseMessage> PostAsJsonAsync<T>(string endpoint, T data)
        {
            return _httpClient.PostAsJsonAsync(endpoint, data);
        }
        public Task<HttpResponseMessage> PutAsJsonAsync<T>(string endpoint, T data)
        {
            return _httpClient.PutAsJsonAsync(endpoint, data);
        }
        public async Task<HttpResponseMessage> PatchAsJsonAsync<T>(string endpoint, T data)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Patch, endpoint)
            {
                Content = JsonContent.Create(data)
            };

            return await _httpClient.SendAsync(request);
        }

        public Task<HttpResponseMessage> DeleteAsync(string endpoint)
        {
            return _httpClient.DeleteAsync(endpoint);
        }

        public bool HasAuthorizationHeader()
        {
            return _httpClient.DefaultRequestHeaders.Authorization != null;
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }

        public async Task<HttpResponseMessage> GetAsync(
            string endpoint,
            string requestId)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Get, endpoint);

            request.Headers.Add("X-Request-Id", requestId);

            return await _httpClient.SendAsync(request);
        }
    }
}