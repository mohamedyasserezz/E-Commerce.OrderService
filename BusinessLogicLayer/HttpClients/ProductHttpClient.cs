using BusinessLogicLayer.Dtos;
using System.Net.Http.Json;

namespace BusinessLogicLayer.HttpClients
{
    public class ProductHttpClient(HttpClient _httpClient)
    {
        public async Task<ProductDto?> GetProductByIdAsync(Guid productId)
        {
            var response = await _httpClient.GetAsync($"/api/products/search/product-id/{productId}");
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return null;
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.BadRequest)
                {
                    throw new HttpRequestException($"Bad request when retrieving product data. Status code: {response.StatusCode}");
                }
                else
                {
                    throw new HttpRequestException($"Failed to retrieve product data. Status code: {response.StatusCode}");
                }
            }
            var product = await response.Content.ReadFromJsonAsync<ProductDto>();
            return product;
        }
    }
}