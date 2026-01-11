
namespace engine
{
    public static class EnvLoader
    {
        public static string GetSecret(string key)
        {
            var value = Environment.GetEnvironmentVariable(key);
            if (string.IsNullOrEmpty(value))
            {
                throw new Exception($"Environment variable '{key}' is not set.");
            }
            return value;
        }
    }
}