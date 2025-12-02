using System.Net.Http;

namespace MercurioGenerator.Classes
{
    public static class HttpClientFactory
    {
        private static readonly HttpClient _client = new HttpClient
        {
            MaxResponseContentBufferSize = 65536000
        };

        public static HttpClient GetClient()
        {
            return _client;
        }
    }
}
