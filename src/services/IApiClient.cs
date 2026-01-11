namespace engine.services;

public interface IApiClient
{
    Task<string> GetAsync(string url);
    Task<string> PostAsync(string url, string payload);
    Task<bool> PingAsync();
}
