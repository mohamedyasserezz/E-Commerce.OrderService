using BusinessLogicLayer.Dtos;
using System.Net.Http.Json;

namespace BusinessLogicLayer.HttpClients;

public class UserMicroserviceClient(HttpClient _httpClient)
{
    public async Task<UserDto?> GetUserByIdAsync(Guid userId)
    {
        var response = await _httpClient.GetAsync($"/api/user/{userId}");
        if (!response.IsSuccessStatusCode)
        {
            if(response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }
            else if(response.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                throw new HttpRequestException($"Bad request when retrieving user data. Status code: {response.StatusCode}");
            }
            else
            {
                // throw new HttpRequestException($"Failed to retrieve user data. Status code: {response.StatusCode}");


            }
        }
        var user = await response.Content.ReadFromJsonAsync<UserDto>();
        return user;
    }
}
