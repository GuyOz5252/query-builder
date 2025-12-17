using System.Text.Json;
using QueryBuilder.Core;
using System.Text;

namespace QueryBuilder.Sample;

public class Program
{
    public static void Main(string[] args)
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };

        try
        {
            var root = JsonSerializer.Deserialize<RootConfig>(json, options);
            if (root?.Queries == null)
            {
                Console.WriteLine("No queries found in configuration.");
                return;
            }
            var tableConfigsJson = JsonSerializer.Serialize(root.TableConfigs);
            var tableConfigs = JsonSerializer.Deserialize<Dictionary<string, TableConfig>>(tableConfigsJson, options);
            
            var paramsDict = new Dictionary<string, object>
            {
                { "TransactionId", new[] {"123"} }
            };
            
            var paramsJson = JsonSerializer.Serialize(paramsDict);
            var paramsElement = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(paramsJson);

            var context = new QueryContext
            {
                Parameters = paramsElement!, 
                TimeFrom = DateTime.Now,
                TimeTo = DateTime.Now.AddHours(1),
                TableConfig = tableConfigs!["RawDataTable"],
                TableName = "RawDataTable",
                SelectColumns = ["raw_data", "transactionid transaction_id"], // manually select the relevant columns
                Distinct = true,
                Limit = 1000,
                TimeColumn = "starttime",
                ExpirationDateColumn = "expirationdate"
            };

            var query = root.Queries["UseCase2"];
            Console.WriteLine("Generated SQL");
            var sb = new StringBuilder();
            query.Build(sb, context);
            var sql = sb.ToString();
            Console.WriteLine(sql);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            if (ex.InnerException != null)
            {
                 Console.WriteLine($"Inner: {ex.InnerException.Message}");
            }
        }
    }
}

public class RootConfig
{
    public Dictionary<string, IQuerySectionBuilder> Queries { get; set; } = new();
    public Dictionary<string, TableConfig> TableConfigs { get; set; } = new();
}
