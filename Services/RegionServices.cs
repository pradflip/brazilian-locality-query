using System.Net.Http.Json;
using brazilian_locality_query.Models;

namespace brazilian_locality_query.Services
{
    public class RegionServices
    {
        public async Task<List<Region>?> GetRegionsAsync()
        {
            List<Region>? regions = new List<Region>();
            try
            {
                HttpClient httpClient = new HttpClient();
                var response = await httpClient.GetAsync($"{Configuration.BaseUrl}/regioes");
                regions = await response.Content.ReadFromJsonAsync<List<Region>>();

            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao carregar regioes. ", ex.Message);
            }

            return regions;

        }
    }
}