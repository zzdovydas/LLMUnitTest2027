using Xunit;

namespace focal.Tests
{
    public class Method_id_337Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MaxMinWithNullMatrixThrowsException() { List<List<decimal>> matrix = null; List<decimal> priorities = new List<decimal> { 1m }; Assert.Throws<NullReferenceException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void MaxMinWithNullPrioritiesThrowsException() { var matrix = new List<List<decimal>> { new List<decimal> { 1m } }; List<decimal> priorities = null; Assert.Throws<NullReferenceException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void MaxMinWithEmptyMatrixThrowsException() { var matrix = new List<List<decimal>>(); var priorities = new List<decimal> { 1m }; Assert.Throws<InvalidOperationException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void MaxMinWithEmptyPrioritiesThrowsException() { var matrix = new List<List<decimal>> { new List<decimal> { 1m } }; var priorities = new List<decimal>(); Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void MaxMinWithDecisionCountMismatchThrowsException() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m } }; var priorities = new List<decimal> { 1m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void MaxMinReturnsCorrectDecisionWhenSingleDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 2m, 4m } }; var priorities = new List<decimal> { 1m, 0.5m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] public void MaxMinReturnsDecisionWithLargestMinimum() { var matrix = new List<List<decimal>> { new List<decimal> { 2m, 6m }, new List<decimal> { 4m, 3m } }; var priorities = new List<decimal> { 1m, 0.5m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void MaxMinCanHandleNegativeAndZeroValues() { var matrix = new List<List<decimal>> { new List<decimal> { 0m, -1m }, new List<decimal> { -2m, 3m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] public void MaxMinReturnsFirstIfMultipleWithSameMinimum() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 1m }, new List<decimal> { 1m, 1m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Equal(matrix[0], result); }

    }
}
