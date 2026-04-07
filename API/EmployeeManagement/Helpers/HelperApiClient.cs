using System;
using System.Net.Http;
using System.Threading.Tasks;

namespace EmployeeManagement.Helpers
{
    public class HelperApiClient
    {
        private readonly HttpClient httpClient;

        public HelperApiClient()
        {
            httpClient = new HttpClient();
        }

        public async Task<string> SendMessage(string phone, string message)
        {
            try
            {
                var url = "https://leaves.dahabshiil.com/helper.php";
                var content = new FormUrlEncodedContent(new[]
                {
                new KeyValuePair<string, string>("phone", phone),
                new KeyValuePair<string, string>("message", message)
            });

                var response = await httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();

                var responseContent = await response.Content.ReadAsStringAsync();
                return responseContent;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                return null;
            }
        }
    }
}
