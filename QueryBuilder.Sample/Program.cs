using System.Text.Json;
using QueryBuilder.Core;
using QueryBuilder.Abstract;
using QueryBuilder.QuerySectionBuilders;
using Newtonsoft.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace QueryBuilder.Sample;

public class Program
{
    public static void Main(string[] args)
    {
        var json = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));

        try
        {
            var root = JsonConvert.DeserializeObject<RootConfig>(json, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.Auto
            });
            if (root?.Queries == null)
            {
                Console.WriteLine("No queries found in configuration.");
                return;
            }
            
            var tableConfigs = JsonConvert.DeserializeObject<Dictionary<string, TableConfig>>(
                JsonConvert.SerializeObject(root.TableConfigs));
            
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

            var query = root.Queries["UseCase1"];
            
            var result = query.BuildBoth(context);
            
            Console.WriteLine("Count Query:");
            Console.WriteLine(result.CountQuery);
            Console.WriteLine();
            
            Console.WriteLine("Full Query:");
            Console.WriteLine(result.FullQuery);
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
