using IHttpClientFactorySample.Domains.Dtos;
using IHttpClientFactorySample.Domains.Shared;
using IHttpClientFactorySample.Infrastructure.Configurations;
using IHttpClientFactorySample.Interfaces;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Options;

namespace IHttpClientFactorySample.Infrastructure.Services;

public class OpenWeatherMapService(HttpClient httpClient,
    ILogger<OpenWeatherMapService> logger,
    IOptions<OpenWeatherMapApiConfiguration> options) : IOpenWeatherMapService
{
    private readonly string _apiKey = options.Value.ApiKey;

    public async Task<Result<RootResponse>> GetCurrentWeatherByCityAsync(string city, string units, CancellationToken cancellationToken)
    {
        logger.LogInformation("Getting weather for {City} ({Units})", city, units);

        Dictionary<string, string?> queryParams = new()
        {
            ["q"] = city,
            ["units"] = units,
            ["appid"] = _apiKey
        };

        var url = QueryHelpers.AddQueryString("weather", queryParams);

        try
        {

            var response = await httpClient.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var data = await response.Content.ReadFromJsonAsync<RootResponse>(cancellationToken);
            
            return data != null
                ? data
                : WeatherErrors.DeserializationFailure;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error while trying to fetch data from OpenWeatherMapAPI");
            return WeatherErrors.FetchDataError;
        }
    }
}
