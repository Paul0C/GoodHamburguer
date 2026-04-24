using System.Net.Http.Json;
using System.Text.Json;
using GoodHamburguer.Models;

namespace GoodHamburguer.Services;

public class ApiClient
{
    private readonly HttpClient _http;
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
    };

    public ApiClient(HttpClient http) => _http = http;

    public async Task<ApiResult<T>> GetAsync<T>(string path)
    {
        try
        {
            var response = await _http.GetAsync(path);
            return await ReadResultAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Fail<T>(ex.Message);
        }
    }

    public async Task<ApiResult<T>> PostAsync<T>(string path, object body)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(path, body, JsonOptions);
            return await ReadResultAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Fail<T>(ex.Message);
        }
    }

    public async Task<ApiResult<T>> PutAsync<T>(string path, object body)
    {
        try
        {
            var response = await _http.PutAsJsonAsync(path, body, JsonOptions);
            return await ReadResultAsync<T>(response);
        }
        catch (Exception ex)
        {
            return Fail<T>(ex.Message);
        }
    }

    public async Task<ApiResult<object>> DeleteAsync(string path)
    {
        try
        {
            var response = await _http.DeleteAsync(path);
            return await ReadResultAsync<object>(response);
        }
        catch (Exception ex)
        {
            return Fail<object>(ex.Message);
        }
    }

    private static async Task<ApiResult<T>> ReadResultAsync<T>(HttpResponseMessage response)
    {
        var content = await response.Content.ReadAsStringAsync();

        if (string.IsNullOrWhiteSpace(content))
        {
            return response.IsSuccessStatusCode
                ? new ApiResult<T> { IsSuccess = true }
                : Fail<T>($"HTTP {(int)response.StatusCode}");
        }

        try
        {
            var parsed = JsonSerializer.Deserialize<ApiResult<T>>(content, JsonOptions);
            if (parsed is not null) return parsed;
        }
        catch (JsonException)
        {
        }

        return Fail<T>(content);
    }

    private static ApiResult<T> Fail<T>(string message) => new()
    {
        IsSuccess = false,
        Error = new ApiError { Code = "Client", Message = message }
    };
}
