using MRMSPlugin.Constants;
using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MRMSPlugin.Controllers
{
    public static class TokenController
    {
        private static string _bearerToken;
        private static readonly HttpClient _httpClient = new HttpClient(); // Singleton HttpClient

        public static async Task<string> GetTokenAsync()
        {
            // If the token is null or empty, generate a new one
            if (string.IsNullOrEmpty(_bearerToken))
            {
                return await GenerateTokenAsync();
            }

            // If the token is not valid, generate a new one
            if (!await IsValidTokenAsync())
            {
                return await GenerateTokenAsync();
            }

            // Return the valid token
            return _bearerToken;
        }

        private static async Task<string> GenerateTokenAsync()
        {
            try
            {
                string apiUrl = $"{Constant.ApiBaseUrl}/generateToken";
                var credentials = new { email = "admin@mrms.com", password = "password" };

                // Send POST request with JSON body
                var content = new StringContent(JsonConvert.SerializeObject(credentials), Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(apiUrl, content).ConfigureAwait(false);
                response.EnsureSuccessStatusCode();

                // Extract token from response
                string responseBody = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                dynamic responseObject = JsonConvert.DeserializeObject(responseBody);
                string token = responseObject?.token;

                // Store token and return it
                if (!string.IsNullOrEmpty(token))
                {
                    _bearerToken = token;
                    return token;
                }

                MessageBox.Show("Token not found in the response.");
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching token: {ex.Message}");
                return null;
            }
        }

        private static async Task<bool> IsValidTokenAsync()
        {
            if (string.IsNullOrEmpty(_bearerToken))
            {
                return false;
            }

            try
            {
                string apiUrl = $"{Constant.ApiBaseUrl}/isValidToken";

                // Clear previous headers
                _httpClient.DefaultRequestHeaders.Clear();

                // Add Authorization header with Bearer token
                _httpClient.DefaultRequestHeaders.Add("Authorization", "Bearer " + _bearerToken);

                // Add Accept header to expect JSON response
                _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");

                HttpResponseMessage response = await _httpClient.GetAsync(apiUrl).ConfigureAwait(false);

                // If status code is 200, the token is valid
                return response.StatusCode == System.Net.HttpStatusCode.OK;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error checking token validity: {ex.Message}");
                return false;
            }
        }

    }
}