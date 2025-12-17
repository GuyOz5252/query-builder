using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public class DateComparisonConditionBuilder : IQuerySectionBuilder
{
    public required string ColumnName { get; init; }
    public required string Operator { get; init; }
    public TimeSpan Offset { get; init; } = TimeSpan.Zero;

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        var comparisonTime = DateTime.Now.Add(Offset);
        
        stringBuilder.Append(ColumnName);
        stringBuilder.Append(' ');
        stringBuilder.Append(Operator);
        stringBuilder.Append(" TIMESTAMP '");
        stringBuilder.Append(comparisonTime.ToString("yyyy-MM-dd HH:mm:ss"));
        stringBuilder.Append('\'');
    }
}
