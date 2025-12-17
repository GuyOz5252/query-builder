using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public class TimeRangeConditionBuilder : IQuerySectionBuilder
{
    public TimeSpan StartOffset { get; init; } = TimeSpan.Zero;
    public TimeSpan EndOffset { get; init; } = TimeSpan.Zero;

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        if (string.IsNullOrWhiteSpace(queryContext.TimeColumn))
        {
            throw new InvalidOperationException("TimeColumn is required in QueryContext for TimeRangeConditionBuilder.");
        }

        var from = queryContext.TimeFrom.Add(StartOffset);
        var to = queryContext.TimeTo.Add(EndOffset);

        stringBuilder.Append(queryContext.TimeColumn);
        stringBuilder.Append(" BETWEEN TIMESTAMP '");
        stringBuilder.Append(from.ToString("yyyy-MM-dd HH:mm:ss"));
        stringBuilder.Append("' AND TIMESTAMP '");
        stringBuilder.Append(to.ToString("yyyy-MM-dd HH:mm:ss"));
        stringBuilder.Append('\'');
    }
}
