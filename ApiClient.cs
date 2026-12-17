using Newtonsoft.Json.Linq;
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RestApiAutomation.Tests
{
    internal class ApiClient : IDisposable
    {
        private readonly HttpClient _httpClient;

        public ApiClient(string baseUrl, string token)
        {
            _httpClient = new HttpClient
            {
                BaseAddress = new Uri(baseUrl)
            };
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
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

        
        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}