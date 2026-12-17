using Xunit;

namespace focal.Tests
{
    public class Method_id_336Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestLinearSelectsDecisionWithHighestWeightedValue()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { 1m, 2m },
        new System.Collections.Generic.List<decimal> { 3m, 1m },
        new System.Collections.Generic.List<decimal> { 0m, 4m }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 2m, 3m };

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(matrix[2], result);
    Assert.Equal(new System.Collections.Generic.List<decimal> { 0m, 4m }, result);
}
[Fact]
void TestLinearSelectsFirstDecisionWhenItIsBest()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { 5m, 1m },
        new System.Collections.Generic.List<decimal> { 1m, 1m },
        new System.Collections.Generic.List<decimal> { 0m, 2m }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 2m, 1m };

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(matrix[0], result);
}
[Fact]
void TestLinearSelectsFirstDecisionWhenValuesTie()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { 1m },
        new System.Collections.Generic.List<decimal> { 2m },
        new System.Collections.Generic.List<decimal> { 2m }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 1m };

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(matrix[1], result);
}
[Fact]
void TestLinearReturnsOnlyEmptyDecision()
{
    var emptyDecision = new System.Collections.Generic.List<decimal>();
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>> { emptyDecision };
    var priorities = new System.Collections.Generic.List<decimal>();

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(emptyDecision, result);
    Assert.Empty(result);
}
[Fact]
void TestLinearSelectsFirstOfMultipleEmptyDecisions()
{
    var firstDecision = new System.Collections.Generic.List<decimal>();
    var secondDecision = new System.Collections.Generic.List<decimal>();
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>> { firstDecision, secondDecision };
    var priorities = new System.Collections.Generic.List<decimal>();

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(firstDecision, result);
}
[Fact]
void TestLinearHandlesNegativeDecisionValues()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { -5m },
        new System.Collections.Generic.List<decimal> { -2m },
        new System.Collections.Generic.List<decimal> { -8m }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 1m };

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(matrix[1], result);
}
[Fact]
void TestLinearIgnoresAdditionalPriorities()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { 2m, 3m },
        new System.Collections.Generic.List<decimal> { 1m, 1m }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 4m, 5m, 100m };

    var result = Method_id_336.Linear(matrix, priorities);

    Assert.Same(matrix[0], result);
    Assert.Equal(new System.Collections.Generic.List<decimal> { 2m, 3m }, result);
}
[Fact]
void TestLinearThrowsForEmptyMatrix()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>();
    var priorities = new System.Collections.Generic.List<decimal>();

    var exception = Assert.Throws<System.InvalidOperationException>(() => Method_id_336.Linear(matrix, priorities));

    Assert.NotNull(exception);
}
[Fact]
void TestLinearThrowsWhenDecisionHasMoreCriteriaThanPriorities()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { 1m, 2m }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 1m };

    var exception = Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_336.Linear(matrix, priorities));

    Assert.NotNull(exception);
}
[Fact]
void TestLinearThrowsForNullMatrix()
{
    System.Collections.Generic.List<System.Collections.Generic.List<decimal>> matrix = null;
    var priorities = new System.Collections.Generic.List<decimal>();

    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_336.Linear(matrix, priorities));

    Assert.NotNull(exception);
}
[Fact]
void TestLinearThrowsForNullPriorities()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { 1m }
    };
    System.Collections.Generic.List<decimal> priorities = null;

    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_336.Linear(matrix, priorities));

    Assert.NotNull(exception);
}
[Fact]
void TestLinearThrowsForNullDecision()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>> { null };
    var priorities = new System.Collections.Generic.List<decimal>();

    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_336.Linear(matrix, priorities));

    Assert.NotNull(exception);
}
[Fact]
void TestLinearThrowsWhenDecimalMultiplicationOverflows()
{
    var matrix = new System.Collections.Generic.List<System.Collections.Generic.List<decimal>>
    {
        new System.Collections.Generic.List<decimal> { decimal.MaxValue }
    };
    var priorities = new System.Collections.Generic.List<decimal> { 2m };

    var exception = Assert.Throws<System.OverflowException>(() => Method_id_336.Linear(matrix, priorities));

    Assert.NotNull(exception);
}

    }
}
