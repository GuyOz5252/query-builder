using System.Text;
using System.Text.Json.Serialization;
using QueryBuilder.Core;
using QueryBuilder.QuerySectionBuilders;

namespace QueryBuilder.Abstract;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(QuerySectionBuilders.QueryBuilder), typeDiscriminator: "Query")]
[JsonDerivedType(typeof(CompositeQuerySectionBuilder), typeDiscriminator: "Group")]
[JsonDerivedType(typeof(ParameterConditionBuilder), typeDiscriminator: "Parameter")]
[JsonDerivedType(typeof(AllParametersConditionBuilder), typeDiscriminator: "AllParameters")]
[JsonDerivedType(typeof(TimeRangeConditionBuilder), typeDiscriminator: "TimeRange")]
[JsonDerivedType(typeof(DateComparisonConditionBuilder), typeDiscriminator: "DateComparison")]
[JsonDerivedType(typeof(ExpirationDateConditionBuilder), typeDiscriminator: "ExpirationDate")]
[JsonDerivedType(typeof(InnerQueryConditionBuilder), typeDiscriminator: "InnerQuery")]
public interface IQuerySectionBuilder
{
    void Build(StringBuilder stringBuilder, QueryContext queryContext);
}
