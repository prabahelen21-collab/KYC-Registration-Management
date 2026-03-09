using System;
using System.Net.Http;
using System.Net.Http.Headers;

namespace KycManagement.ApiClient
{
    public static class ApiHttpClient
    {
        private static readonly Lazy<HttpClient> _lazy = new Lazy<HttpClient>(() =>
        {
            var client = new HttpClient();

            
            client.BaseAddress = new Uri("http://localhost:64750/");

            client.DefaultRequestHeaders.Accept.Clear();
            client.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json")
            );

            return client;
        });

        public static HttpClient Client => _lazy.Value;
    }
}