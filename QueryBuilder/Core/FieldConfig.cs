namespace QueryBuilder.Core;

public class FieldConfig
{
    public required string Name { get; init; }
    public required List<string> Columns { get; init; }
    public required string Type { get; init; }
}
