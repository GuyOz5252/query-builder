using System.Text;
using QueryBuilder.Abstract;
using QueryBuilder.Core;

namespace QueryBuilder.QuerySectionBuilders;

public static class QueryBuilderExtensions
{
    public static QueryResult BuildBoth(this IQuerySectionBuilder builder, QueryContext context)
    {
        var fullSb = new StringBuilder();
        builder.Build(fullSb, context);
        
        context.IsCountQuery = true;
        var countSb = new StringBuilder();
        builder.Build(countSb, context);
        
        return new QueryResult
        {
            CountQuery = countSb.ToString(),
            FullQuery = fullSb.ToString()
        };
    }
}
