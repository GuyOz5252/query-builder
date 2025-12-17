using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public class QueryBuilder : IQuerySectionBuilder
{
    public required IQuerySectionBuilder Where { get; init; }

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        stringBuilder.Append("SELECT ");
        
        if (queryContext.IsCountQuery)
        {
            if (queryContext.Distinct)
            {
                stringBuilder.Append("COUNT(DISTINCT(");
                if (queryContext.SelectColumns.Count == 0 || queryContext.SelectColumns is ["*"])
                {
                    stringBuilder.Append('*');
                }
                else
                {
                    var columnsWithoutAliases = queryContext.SelectColumns
                        .Select(col => col.Split(' ')[0].Trim());
                    stringBuilder.Append(string.Join(", ", columnsWithoutAliases));
                }
                stringBuilder.Append("))");
            }
            else
            {
                stringBuilder.Append("COUNT(*)");
            }
        }
        else
        {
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
        
        if (!queryContext.IsCountQuery && queryContext.Limit.HasValue)
        {
            stringBuilder.Append(" LIMIT ");
            stringBuilder.Append(queryContext.Limit.Value);
        }
    }
}
