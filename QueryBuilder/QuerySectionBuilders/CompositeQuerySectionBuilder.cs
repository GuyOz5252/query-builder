using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public class CompositeQuerySectionBuilder : IQuerySectionBuilder
{
    public required string Operator { get; init; }
    public required List<IQuerySectionBuilder> Conditions { get; init; } = [];

    public void Build(StringBuilder stringBuilder, QueryContext queryContext)
    {
        if (Conditions.Count == 0)
        {
            return;
        }

        var first = true;
        foreach (var condition in Conditions)
        {
             var startLen = stringBuilder.Length;
             
             if (!first)
             {
                 stringBuilder.Append(' ');
                 stringBuilder.Append(Operator.ToUpper());
                 stringBuilder.Append(' ');
             }
             
             stringBuilder.Append('(');
             
             var beforeBuildLen = stringBuilder.Length;
             
             condition.Build(stringBuilder, queryContext);
             
             if (stringBuilder.Length == beforeBuildLen)
             {
                 stringBuilder.Length = startLen;
             }
             else
             {
                 stringBuilder.Append(')');
                 first = false;
             }
        }
    }
}
