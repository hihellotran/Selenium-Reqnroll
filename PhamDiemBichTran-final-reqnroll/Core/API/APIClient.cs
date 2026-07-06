using RestSharp;

namespace Core.API
{
    public class APIClient
    {
        private readonly RestClient _client;

        public APIClient(string baseUrl)
        {
            _client = new RestClient(baseUrl);
        }

        public async Task<RestResponse> ExecuteRequestAsync(
            string endpoint,
            Method method,
            object? body = null,
            string? token = null)
        {
            var request = new RestRequest(endpoint, method);

            request.AddHeader("Accept", "application/json");

            if (!string.IsNullOrWhiteSpace(token))
            {
                request.AddHeader("Authorization", $"Bearer {token}");
            }

            if (body != null)
            {
                request.AddJsonBody(body);
            }

            var response = await _client.ExecuteAsync(request);

            if (!response.IsSuccessful)
            {
                throw new Exception(
                    $"API Request Failed" +
                    $"\nEndpoint: {endpoint}" +
                    $"\nStatus Code: {response.StatusCode}" +
                    $"\nResponse: {response.Content}");
            }

            return response;
        }
    }
}