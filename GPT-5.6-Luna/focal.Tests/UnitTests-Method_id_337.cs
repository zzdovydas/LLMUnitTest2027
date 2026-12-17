using Xunit;

namespace focal.Tests
{
    public class Method_id_337Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void MaxMinReturnsDecisionWithHighestMinimumValue()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { 7m, 3m, 8m },
        new List<decimal> { 4m, 6m, 5m },
        new List<decimal> { 2m, 9m, 1m }
    };
    var priorities = new List<decimal> { 1m, 1m, 1m };

    var result = Method_id_337.MaxMin(matrix, priorities);

    Assert.Equal(new List<decimal> { 4m, 6m, 5m }, result);
}
[Fact]
void MaxMinUsesPrioritiesAndEvaluatesNonMinimumValues()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { 10m, 4m },
        new List<decimal> { 8m, 9m }
    };
    var priorities = new List<decimal> { 0.5m, 2m };

    var result = Method_id_337.MaxMin(matrix, priorities);

    Assert.Same(matrix[0], result);
}
[Fact]
void MaxMinReturnsFirstDecisionWhenMinimumValuesTie()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { 3m, 7m },
        new List<decimal> { 3m, 9m },
        new List<decimal> { 1m, 10m }
    };
    var priorities = new List<decimal> { 1m, 1m };

    var result = Method_id_337.MaxMin(matrix, priorities);

    Assert.Same(matrix[0], result);
}
[Fact]
void MaxMinReturnsEmptyDecisionWhenItHasLargestInitialMinimum()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal>(),
        new List<decimal> { -1m }
    };
    var priorities = new List<decimal> { 1m };

    var result = Method_id_337.MaxMin(matrix, priorities);

    Assert.Same(matrix[0], result);
    Assert.Empty(result);
}
[Fact]
void MaxMinSupportsNegativeValuesAndPriorities()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { -2m, 4m },
        new List<decimal> { 3m, -1m }
    };
    var priorities = new List<decimal> { -2m, 3m };

    var result = Method_id_337.MaxMin(matrix, priorities);

    Assert.Same(matrix[0], result);
    Assert.Equal(new List<decimal> { -2m, 4m }, result);
}
[Fact]
void MaxMinIgnoresAdditionalPriorities()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { 2m, 9m },
        new List<decimal> { 4m, 1m }
    };
    var priorities = new List<decimal> { 2m, 3m, 1000m };

    var result = Method_id_337.MaxMin(matrix, priorities);

    Assert.Same(matrix[0], result);
}
[Fact]
void MaxMinThrowsWhenMatrixIsNull()
{
    var priorities = new List<decimal> { 1m };

    Assert.Throws<NullReferenceException>(() => Method_id_337.MaxMin(null, priorities));
}
[Fact]
void MaxMinThrowsWhenMatrixIsEmpty()
{
    var matrix = new List<List<decimal>>();
    var priorities = new List<decimal>();

    Assert.Throws<InvalidOperationException>(() => Method_id_337.MaxMin(matrix, priorities));
}
[Fact]
void MaxMinThrowsWhenDecisionIsNull()
{
    var matrix = new List<List<decimal>> { null };
    var priorities = new List<decimal> { 1m };

    Assert.Throws<NullReferenceException>(() => Method_id_337.MaxMin(matrix, priorities));
}
[Fact]
void MaxMinThrowsWhenPrioritiesAreNull()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { 1m }
    };

    Assert.Throws<NullReferenceException>(() => Method_id_337.MaxMin(matrix, null));
}
[Fact]
void MaxMinThrowsWhenPrioritiesAreInsufficient()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { 1m, 2m }
    };
    var priorities = new List<decimal> { 1m };

    Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_337.MaxMin(matrix, priorities));
}
[Fact]
void MaxMinThrowsWhenMultiplicationOverflows()
{
    var matrix = new List<List<decimal>>
    {
        new List<decimal> { decimal.MaxValue }
    };
    var priorities = new List<decimal> { 2m };

    Assert.Throws<OverflowException>(() => Method_id_337.MaxMin(matrix, priorities));
}

    }
}
