using Core.API;
using Core.Utilities;
using Newtonsoft.Json.Linq;
using RestSharp;
using Services.Model.API;

namespace Services.API
{
    public class AccountService
    {
        private readonly APIClient _apiClient;

        public AccountService()
        {
            _apiClient = new APIClient(ConfigReader.BaseUrl);
        }

        public async Task<string> GenerateToken(UserApi user)
        {
            var response = await _apiClient.ExecuteRequestAsync("/Account/v1/GenerateToken",Method.Post,
                new
                {
                    userName = user.UserName,
                    password = user.Password
                });

            var json = JObject.Parse(response.Content!);

            return json["token"]?.ToString() ?? string.Empty;
        }
    }
}