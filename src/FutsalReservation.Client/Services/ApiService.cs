using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace FutsalReservationClient.Services
{
    public class ApiService
    {
        private readonly string baseUrl = "https://localhost:44396/api/";

        public async Task<string> Get(string endpoint)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        delegate { return true; };

                    client.BaseAddress = new Uri(baseUrl);
                    client.DefaultRequestHeaders.Accept.Clear();
                    client.DefaultRequestHeaders.Accept.Add(
                        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/xml")
                    );

                    System.Diagnostics.Debug.WriteLine($"=== GET REQUEST ===");
                    System.Diagnostics.Debug.WriteLine($"URL: {baseUrl}{endpoint}");

                    var response = await client.GetAsync(endpoint);

                    System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent = await response.Content.ReadAsStringAsync();
                        System.Diagnostics.Debug.WriteLine($"Error Content: {errorContent}");
                        throw new Exception($"API Error: {response.StatusCode} - {errorContent}");
                    }

                    var content = await response.Content.ReadAsStringAsync();

                    System.Diagnostics.Debug.WriteLine($"Content Length: {content.Length}");
                    System.Diagnostics.Debug.WriteLine($"First 500 chars: {content.Substring(0, Math.Min(500, content.Length))}");

                    return content;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== GET ERROR: {endpoint} ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                throw new Exception($"Gagal mengambil data dari API: {ex.Message}", ex);
            }
        }

        public async Task<string> Post(string endpoint, string xmlContent)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        delegate { return true; };

                    client.BaseAddress = new Uri(baseUrl);
                    client.Timeout = TimeSpan.FromSeconds(30);

                    var content = new StringContent(xmlContent, Encoding.UTF8, "application/xml");

                    System.Diagnostics.Debug.WriteLine($"=== POST REQUEST ===");
                    System.Diagnostics.Debug.WriteLine($"URL: {baseUrl}{endpoint}");
                    System.Diagnostics.Debug.WriteLine($"Request XML:\n{xmlContent}");

                    var response = await client.PostAsync(endpoint, content);

                    System.Diagnostics.Debug.WriteLine($"Status Code: {response.StatusCode}");

                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Response: {responseContent}");

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"API Error: {response.StatusCode} - {responseContent}");
                    }

                    return responseContent;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== POST ERROR: {endpoint} ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                throw new Exception($"Gagal mengirim data ke API: {ex.Message}", ex);
            }
        }

        public async Task<string> Put(string endpoint, string xmlContent)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        delegate { return true; };

                    client.BaseAddress = new Uri(baseUrl);

                    var content = new StringContent(xmlContent, Encoding.UTF8, "application/xml");

                    System.Diagnostics.Debug.WriteLine($"=== PUT REQUEST ===");
                    System.Diagnostics.Debug.WriteLine($"URL: {baseUrl}{endpoint}");

                    var response = await client.PutAsync(endpoint, content);

                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"API Error: {response.StatusCode} - {responseContent}");
                    }

                    return responseContent;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== PUT ERROR: {endpoint} ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                throw new Exception($"Gagal update data ke API: {ex.Message}", ex);
            }
        }

        public async Task<string> Delete(string endpoint)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    System.Net.ServicePointManager.ServerCertificateValidationCallback =
                        delegate { return true; };

                    client.BaseAddress = new Uri(baseUrl);

                    System.Diagnostics.Debug.WriteLine($"=== DELETE REQUEST ===");
                    System.Diagnostics.Debug.WriteLine($"URL: {baseUrl}{endpoint}");

                    var response = await client.DeleteAsync(endpoint);

                    var responseContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        throw new Exception($"API Error: {response.StatusCode} - {responseContent}");
                    }

                    return responseContent;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== DELETE ERROR: {endpoint} ===");
                System.Diagnostics.Debug.WriteLine(ex.ToString());
                throw new Exception($"Gagal hapus data dari API: {ex.Message}", ex);
            }
        }
    }
}