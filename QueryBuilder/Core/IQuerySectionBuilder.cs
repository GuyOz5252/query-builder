using System.Text.Json.Serialization;
using QueryBuilder.Builders;
using System.Text;

namespace QueryBuilder.Core;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Builders.QueryBuilder), typeDiscriminator: "Query")]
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
