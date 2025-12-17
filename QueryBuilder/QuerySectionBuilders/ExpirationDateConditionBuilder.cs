using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public class ExpirationDateConditionBuilder : IQuerySectionBuilder
{
    public TimeSpan Offset { get; init; } = TimeSpan.Zero;

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        if (string.IsNullOrWhiteSpace(queryContext.ExpirationDateColumn))
        {
            throw new InvalidOperationException("ExpirationDateColumn is required in QueryContext for ExpirationDateConditionBuilder.");
        }

        var comparisonTime = DateTime.Now.Add(Offset);
        
        stringBuilder.Append(queryContext.ExpirationDateColumn);
        stringBuilder.Append(" < TIMESTAMP '");
        stringBuilder.Append(comparisonTime.ToString("yyyy-MM-dd HH:mm:ss"));
        stringBuilder.Append('\'');
    }
}
