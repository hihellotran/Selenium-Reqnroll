using Core.API;
using Core.Utilities;
using RestSharp;

namespace Services.API
{
    public class BookStoreService
    {
        private readonly APIClient _apiClient;

        public BookStoreService()
        {
            _apiClient = new APIClient(ConfigReader.BaseUrl);
        }

        public async Task AddBook(string userId,string token,string isbn)
        {
            var requestBody = new {userId,collectionOfIsbns = new[]{ new{ isbn}}};

            await _apiClient.ExecuteRequestAsync( "/BookStore/v1/Books", Method.Post, requestBody,token);
        }
    }
}