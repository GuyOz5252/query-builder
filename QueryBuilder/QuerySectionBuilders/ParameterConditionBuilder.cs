using System.Text.Json;
using System.Text.Json.Serialization;
using QueryBuilder.Core;
using System.Text;
using QueryBuilder.Abstract;

namespace QueryBuilder.Builders;

public class ParameterConditionBuilder : IQuerySectionBuilder
{
    public required string ParameterKey { get; init; }
    public required string ColumnName { get; init; }
    public required string Operator { get; init; }

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        if (string.IsNullOrWhiteSpace(ParameterKey) || 
            !queryContext.Parameters.TryGetValue(ParameterKey, out var element))
        {
            throw new InvalidOperationException($"Parameter '{ParameterKey}' is required but not found in QueryContext.Parameters.");
        }
        
        var col = string.IsNullOrWhiteSpace(ColumnName) ? ParameterKey : ColumnName;

        if (element.ValueKind == JsonValueKind.Array)
        {
             stringBuilder.Append(col);
             stringBuilder.Append(" IN (");
             var first = true;
             foreach (var item in element.EnumerateArray())
             {
                 if (!first)
                 {
                     stringBuilder.Append(", ");
                 }

                 stringBuilder.Append('\'');
                 stringBuilder.Append(item.ToString());
                 stringBuilder.Append('\'');
                 first = false;
             }
             stringBuilder.Append(')');
        }
        else
        {
            stringBuilder.Append(col);
            stringBuilder.Append(" = '");
            stringBuilder.Append(element.ToString());
            stringBuilder.Append('\'');
        }
    }
}
