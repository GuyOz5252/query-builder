using System.Text.Json;

namespace QueryBuilder.Core;

public class QueryContext
{
    public required Dictionary<string, JsonElement> Parameters { get; init; } = [];
    public required DateTime TimeFrom { get; init; }
    public required DateTime TimeTo { get; init; }
    public required TableConfig TableConfig { get; init; }
    public required string TableName { get; init; }
    public required List<string> SelectColumns { get; init; }
    public bool Distinct { get; init; }
    public int? Limit { get; init; }
    public string? ExpirationDateColumn { get; init; }
    public string? TimeColumn { get; init; }
    public bool IsCountQuery { get; set; }
}
