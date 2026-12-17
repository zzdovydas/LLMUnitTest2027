using Xunit;

namespace focal.Tests
{
    public class Method_id_337Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MaxMinReturnsExpectedDecisionWithUniformPriorities() { var matrix = new List<List<decimal>> { new List<decimal> { 2m, 4m, 6m }, new List<decimal> { 3m, 3m, 3m }, new List<decimal> { 5m, 1m, 8m } }; var priorities = new List<decimal> { 1m, 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void MaxMinReturnsExpectedDecisionWithDifferentPriorities() { var matrix = new List<List<decimal>> { new List<decimal> { 10m, 10m }, new List<decimal> { 4m, 20m } }; var priorities = new List<decimal> { 0.5m, 0.1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void MaxMinReturnsExpectedDecisionWithNegativeValues() { var matrix = new List<List<decimal>> { new List<decimal> { -5m, 2m }, new List<decimal> { -3m, 1m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void MaxMinThrowsInvalidOperationExceptionForEmptyMatrix() { var matrix = new List<List<decimal>>(); var priorities = new List<decimal> { 1m }; Assert.Throws<InvalidOperationException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void MaxMinThrowsArgumentOutOfRangeExceptionWhenPrioritiesAreFewerThanDecisionElements() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m } }; var priorities = new List<decimal> { 1m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_337.MaxMin(matrix, priorities)); }

    }
}
