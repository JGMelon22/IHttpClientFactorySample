namespace IHttpClientFactorySample.Domains.Shared;

public static class WeatherErrors
{
    public static readonly Error DeserializationFailure = new(
        ErrorCodes.WeatherDeserializationError, "Failed to deserialize response");

    public static readonly Error FetchDataError = new(
        ErrorCodes.WeatherFetchError, "An error occurred while fetching weather data");
}
