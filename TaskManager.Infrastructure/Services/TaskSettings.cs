using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace TaskManager.Infrastructure.Services;

public sealed class TaskSettings
{
    private static readonly string[] EnvironmentNames = ["Development", "Testing", "PreProduction", "Production"];

    public bool IsDevelopment { get; init; }
    public required string ConnectionString { get; init; }
    public required LogLevel MinimumLevel { get; init; }

    public static TaskSettings Load(string[] args)
    {
        const string prefix = "--environment=";
        var environment = args switch
        {
            [] => "Development",
            ["--environment", string name] => name,
            [string option] when option.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) => option[prefix.Length..],
            _ => throw InvalidEnvironment()
        };

        return Read(environment);
    }

    private static TaskConfigurationException InvalidEnvironment()
    {
        return new TaskConfigurationException($"Укажите --environment и одно из окружений: {string.Join(", ", EnvironmentNames)}.");
    }

    public static TaskSettings Read(string environment)
    {
        var name = EnvironmentNames.SingleOrDefault(x => x.Equals(environment, StringComparison.OrdinalIgnoreCase))
            ?? throw InvalidEnvironment();
        var file = $"appsettings.{name}.json";

        try
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile(file, optional: false)
                .Build();

            var connection = config.GetConnectionString("DefaultConnection");
            var builder = new NpgsqlConnectionStringBuilder(connection ?? string.Empty)
            {
                ClientEncoding = "UTF8"
            };

            if (string.IsNullOrWhiteSpace(builder.Host) || string.IsNullOrWhiteSpace(builder.Database))
            {
                throw new TaskConfigurationException($"{file}\nНе найдены Host и Database в DefaultConnection.");
            }

            return new TaskSettings
            {
                IsDevelopment = name == "Development",
                ConnectionString = builder.ConnectionString,
                MinimumLevel = Enum.Parse<LogLevel>(config["Logging:LogLevel:Default"] ?? "Warning", true)
            };
        }
        catch (Exception ex) 
        {
            var reason = ex switch
            {
                FileNotFoundException => "Файл настроек не найден.",
                IOException => "Не удалось прочитать файл настроек.",
                _ => "Проверьте DefaultConnection (Host, Database, Port) и Logging:LogLevel:Default."
            };

            throw new TaskConfigurationException($"{file}\n{reason}");
        }
    }
}
