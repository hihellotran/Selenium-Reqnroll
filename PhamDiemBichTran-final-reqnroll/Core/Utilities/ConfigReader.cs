using Microsoft.Extensions.Configuration;

namespace Core.Utilities;

public static class ConfigReader
{
    private static readonly IConfigurationRoot _configuration;

    static ConfigReader()
    {
        _configuration = new ConfigurationBuilder()
            .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
            .AddJsonFile(
                Path.Combine("Configurations", "appsettings.json"),
                optional: false,
                reloadOnChange: true)
            .Build();
    }

    public static string GetValue(string key)
    {
        var value = _configuration[key];

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException(
                $"Configuration key '{key}' not found.");
        }

        return value;
    }

    public static string BaseUrl => GetValue("AppSettings:BaseUrl");
    public static string Browser => GetValue("AppSettings:Browser");
    public static int Timeout => int.Parse(GetValue("AppSettings:TimeoutSeconds"));
}