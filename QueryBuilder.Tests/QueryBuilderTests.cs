using System.Text;
using System.Text.Json;
using FluentAssertions;
using QueryBuilder.Core;
using QueryBuilder.QuerySectionBuilders;

namespace QueryBuilder.Tests;

public class QueryBuilderTests
{
    private QueryContext CreateTestContext(bool distinct = false, int? limit = null)
    {
        var tableConfig = new TableConfig
        {
            Fields =
            [
                new FieldConfig { Name = "TransactionId", Columns = ["transaction_id"], Type = "array" },
                new FieldConfig { Name = "Status", Columns = ["status"], Type = "single" }
            ]
        };

        var parameters = new Dictionary<string, object>
        {
            { "TransactionId", new[] { "123", "456" } },
            { "Status", "Active" }
        };

        var paramsJson = JsonSerializer.Serialize(parameters);
        var paramsElement = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(paramsJson);

        return new QueryContext
        {
            Parameters = paramsElement!,
            TimeFrom = new DateTime(2025, 1, 1, 10, 0, 0),
            TimeTo = new DateTime(2025, 1, 1, 11, 0, 0),
            TableConfig = tableConfig,
            TableName = "TestTable",
            SelectColumns = ["col1", "col2 AS alias2"],
            Distinct = distinct,
            Limit = limit,
            TimeColumn = "created_at",
            ExpirationDateColumn = "expires_at"
        };
    }

    [Fact]
    public void QueryBuilder_Should_Generate_Basic_Select_Query()
    {
        // Arrange
        var context = CreateTestContext();
        var builder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("SELECT col1, col2 AS alias2");
        sql.Should().Contain("FROM TestTable");
        sql.Should().Contain("WHERE");
    }

    [Fact]
    public void QueryBuilder_Should_Generate_Distinct_Query()
    {
        // Arrange
        var context = CreateTestContext(distinct: true);
        var builder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("SELECT DISTINCT col1, col2 AS alias2");
    }

    [Fact]
    public void QueryBuilder_Should_Generate_Query_With_Limit()
    {
        // Arrange
        var context = CreateTestContext(limit: 100);
        var builder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().EndWith("LIMIT 100");
    }

    [Fact]
    public void QueryBuilder_Should_Generate_Count_Query()
    {
        // Arrange
        var context = CreateTestContext();
        context.IsCountQuery = true;
        var builder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("SELECT COUNT(*)");
        sql.Should().NotContain("LIMIT");
    }

    [Fact]
    public void QueryBuilder_Should_Generate_Count_Distinct_Query_Without_Aliases()
    {
        // Arrange
        var context = CreateTestContext(distinct: true);
        context.IsCountQuery = true;
        var builder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("SELECT COUNT(DISTINCT(col1, col2))");
        sql.Should().NotContain("alias2");
        sql.Should().NotContain("LIMIT");
    }

    [Fact]
    public void BuildBoth_Should_Generate_Both_Queries()
    {
        // Arrange
        var context = CreateTestContext(distinct: true, limit: 50);
        var builder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };

        // Act
        var result = builder.BuildBoth(context);

        // Assert
        result.CountQuery.Should().Contain("SELECT COUNT(DISTINCT(col1, col2))");
        result.CountQuery.Should().NotContain("LIMIT");
        result.FullQuery.Should().Contain("SELECT DISTINCT col1, col2 AS alias2");
        result.FullQuery.Should().Contain("LIMIT 50");
    }

    [Fact]
    public void AllParametersConditionBuilder_Should_Generate_AND_Between_Parameters()
    {
        // Arrange
        var context = CreateTestContext();
        var builder = new AllParametersConditionBuilder();

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("transaction_id");
        sql.Should().Contain("status");
        sql.Should().Contain("AND");
    }

    [Fact]
    public void AllParametersConditionBuilder_Should_Generate_OR_For_Array_Values()
    {
        // Arrange
        var context = CreateTestContext();
        var builder = new AllParametersConditionBuilder();

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("(transaction_id = '123' OR transaction_id = '456')");
    }

    [Fact]
    public void TimeRangeConditionBuilder_Should_Generate_Between_Clause()
    {
        // Arrange
        var context = CreateTestContext();
        var builder = new TimeRangeConditionBuilder();

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("created_at BETWEEN TIMESTAMP '2025-01-01 10:00:00' AND TIMESTAMP '2025-01-01 11:00:00'");
    }

    [Fact]
    public void TimeRangeConditionBuilder_Should_Throw_When_TimeColumn_Missing()
    {
        // Arrange - create context without TimeColumn
        var tableConfig = new TableConfig
        {
            Fields = [new FieldConfig { Name = "Test", Columns = ["test"], Type = "single" }]
        };

        var context = new QueryContext
        {
            Parameters = new Dictionary<string, JsonElement>(),
            TimeFrom = DateTime.Now,
            TimeTo = DateTime.Now.AddHours(1),
            TableConfig = tableConfig,
            TableName = "TestTable",
            SelectColumns = ["col1"],
            TimeColumn = null  // Missing TimeColumn
        };

        var builder = new TimeRangeConditionBuilder();

        // Act
        var act = () =>
        {
            var sb = new StringBuilder();
            builder.Build(sb, context);
        };

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*TimeColumn*required*");
    }

    [Fact]
    public void ExpirationDateConditionBuilder_Should_Generate_Less_Than_Clause()
    {
        // Arrange
        var context = CreateTestContext();
        var builder = new ExpirationDateConditionBuilder();

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("expires_at < TIMESTAMP");
    }

    [Fact]
    public void ExpirationDateConditionBuilder_Should_Throw_When_ExpirationDateColumn_Missing()
    {
        // Arrange - create context without ExpirationDateColumn
        var tableConfig = new TableConfig
        {
            Fields = [new FieldConfig { Name = "Test", Columns = ["test"], Type = "single" }]
        };

        var context = new QueryContext
        {
            Parameters = new Dictionary<string, JsonElement>(),
            TimeFrom = DateTime.Now,
            TimeTo = DateTime.Now.AddHours(1),
            TableConfig = tableConfig,
            TableName = "TestTable",
            SelectColumns = ["col1"],
            ExpirationDateColumn = null  // Missing ExpirationDateColumn
        };

        var builder = new ExpirationDateConditionBuilder();

        // Act
        var act = () =>
        {
            var sb = new StringBuilder();
            builder.Build(sb, context);
        };

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*ExpirationDateColumn*required*");
    }

    [Fact]
    public void InnerQueryConditionBuilder_Should_Override_SelectColumns()
    {
        // Arrange
        var context = CreateTestContext();
        var innerBuilder = new QuerySectionBuilders.QueryBuilder
        {
            Where = new AllParametersConditionBuilder()
        };
        var builder = new InnerQueryConditionBuilder
        {
            ColumnName = "group_id",
            InnerQuery = innerBuilder
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("group_id IN (SELECT group_id FROM");
        sql.Should().NotContain("col1");
        sql.Should().NotContain("alias2");
    }

    [Fact]
    public void CompositeQuerySectionBuilder_Should_Combine_With_AND()
    {
        // Arrange
        var context = CreateTestContext();
        var builder = new CompositeQuerySectionBuilder
        {
            Operator = "And",
            Conditions =
            [
                new TimeRangeConditionBuilder(),
                new AllParametersConditionBuilder()
            ]
        };

        // Act
        var sb = new StringBuilder();
        builder.Build(sb, context);
        var sql = sb.ToString();

        // Assert
        sql.Should().Contain("created_at BETWEEN");
        sql.Should().Contain("AND");
        sql.Should().Contain("transaction_id");
    }
}
