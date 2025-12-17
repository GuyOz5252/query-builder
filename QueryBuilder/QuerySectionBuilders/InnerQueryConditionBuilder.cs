using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public class InnerQueryConditionBuilder : IQuerySectionBuilder
{
    public required string ColumnName { get; init; }
    public required IQuerySectionBuilder InnerQuery { get; init; }

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        if (string.IsNullOrWhiteSpace(ColumnName))
        {
            throw new InvalidOperationException("ColumnName is required for InnerQueryConditionBuilder.");
        }

        stringBuilder.Append(ColumnName);
        stringBuilder.Append(" IN (");
        
        var innerContext = new QueryContext
        {
            Parameters = queryContext.Parameters,
            TimeFrom = queryContext.TimeFrom,
            TimeTo = queryContext.TimeTo,
            TableConfig = queryContext.TableConfig,
            TableName = queryContext.TableName,
            SelectColumns = [ColumnName],
            Limit = queryContext.Limit,
            ExpirationDateColumn = queryContext.ExpirationDateColumn,
            TimeColumn = queryContext.TimeColumn
        };
        
        InnerQuery.Build(stringBuilder, innerContext);
        
        stringBuilder.Append(')');
    }
}
