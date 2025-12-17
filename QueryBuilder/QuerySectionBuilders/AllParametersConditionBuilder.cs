using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Options;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.Builders;

public class AllParametersConditionBuilder : IQuerySectionBuilder
{
    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        var first = true;

        foreach (var kvp in queryContext.Parameters)
        {
            var fieldName = kvp.Key;
            var element = kvp.Value;

            // Find the field configuration
            var fieldConfig = queryContext.TableConfig.Fields.FirstOrDefault(f => f.Name == fieldName);
            if (fieldConfig == null)
            {
                continue; // Skip parameters that don't have a field config
            }

            // Process each column in the field (for composed fields)
            foreach (var column in fieldConfig.Columns)
            {
                if (!first)
                {
                    stringBuilder.Append(" AND ");
                }

                // Handle array vs single value
                if (element.ValueKind == JsonValueKind.Array)
                {
                    var arrayItems = element.EnumerateArray().ToList();
                    
                    // If array has single item, treat as single
                    if (arrayItems.Count == 1)
                    {
                        stringBuilder.Append(column);
                        stringBuilder.Append(" = '");
                        stringBuilder.Append(arrayItems[0].ToString());
                        stringBuilder.Append('\'');
                    }
                    else if (arrayItems.Count > 1)
                    {
                        stringBuilder.Append('(');
                        var firstItem = true;
                        foreach (var item in arrayItems)
                        {
                            if (!firstItem)
                            {
                                stringBuilder.Append(" OR ");
                            }

                            stringBuilder.Append(column);
                            stringBuilder.Append(" = '");
                            stringBuilder.Append(item.ToString());
                            stringBuilder.Append('\'');
                            firstItem = false;
                        }
                        stringBuilder.Append(')');
                    }
                }
                else
                {
                    stringBuilder.Append(column);
                    stringBuilder.Append(" = '");
                    stringBuilder.Append(element.ToString());
                    stringBuilder.Append('\'');
                }

                first = false;
            }
        }
    }
}
