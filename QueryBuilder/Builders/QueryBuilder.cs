using QueryBuilder.Core;
using System.Text;

namespace QueryBuilder.Builders;

public class QueryBuilder : IQuerySectionBuilder
{
    public required IQuerySectionBuilder Where { get; init; }

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        stringBuilder.Append("SELECT ");
        
        if (queryContext.Distinct)
        {
            stringBuilder.Append("DISTINCT ");
        }
        
        if (queryContext.SelectColumns.Count == 0 || queryContext.SelectColumns is ["*"])
        {
            stringBuilder.Append('*');
        }
        else
        {
            stringBuilder.Append(string.Join(", ", queryContext.SelectColumns));
        }
        
        stringBuilder.Append(" FROM ");
        stringBuilder.Append(queryContext.TableName);

        var originalLength = stringBuilder.Length;
        stringBuilder.Append(" WHERE ");
        var lengthAfterWhere = stringBuilder.Length;
            
        Where.Build(stringBuilder, queryContext);
            
        if (stringBuilder.Length == lengthAfterWhere)
        {
            stringBuilder.Length = originalLength;
        }
        
        if (queryContext.Limit.HasValue)
        {
            stringBuilder.Append(" LIMIT ");
            stringBuilder.Append(queryContext.Limit.Value);
        }
    }
}
