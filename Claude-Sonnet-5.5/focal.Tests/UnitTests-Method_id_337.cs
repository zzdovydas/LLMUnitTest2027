using Xunit;

namespace focal.Tests
{
    public class Method_id_337Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleDecisionReturnsThatDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m, 3m } }; var priorities = new List<decimal> { 1m, 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Same(matrix[0], result); }
[Fact] public void TestMultipleDecisionsReturnsBestByMinValue() { var d1 = new List<decimal> { 1m, 5m }; var d2 = new List<decimal> { 3m, 4m }; var d3 = new List<decimal> { 2m, 2m }; var matrix = new List<List<decimal>> { d1, d2, d3 }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Same(d2, result); Assert.Equal(new List<decimal> { 3m, 4m }, result); }
[Fact] public void TestPrioritiesAffectSelection() { var d1 = new List<decimal> { 10m, 10m }; var d2 = new List<decimal> { 5m, 6m }; var matrix = new List<List<decimal>> { d1, d2 }; var priorities = new List<decimal> { 0.1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Same(d2, result); }
[Fact] public void TestTieReturnsFirstDecision() { var d1 = new List<decimal> { 2m, 3m }; var d2 = new List<decimal> { 2m, 4m }; var matrix = new List<List<decimal>> { d1, d2 }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Same(d1, result); }
[Fact] public void TestNegativeValuesReturnsLeastNegativeMin() { var d1 = new List<decimal> { -5m, 2m }; var d2 = new List<decimal> { -1m, 3m }; var matrix = new List<List<decimal>> { d1, d2 }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Same(d2, result); }
[Fact] public void TestEmptyMatrixThrowsInvalidOperationException() { var matrix = new List<List<decimal>>(); var priorities = new List<decimal> { 1m }; Assert.Throws<InvalidOperationException>(() => Method_id_337.MaxMin(matrix, priorities)); }
[Fact] public void TestEmptyDecisionReturnsDecisionWithMaxValueMin() { var d1 = new List<decimal>(); var d2 = new List<decimal> { 1m }; var matrix = new List<List<decimal>> { d1, d2 }; var priorities = new List<decimal> { 1m }; var result = Method_id_337.MaxMin(matrix, priorities); Assert.Same(d1, result); }
[Fact] public void TestPrioritiesShorterThanDecisionThrowsArgumentOutOfRangeException() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m } }; var priorities = new List<decimal> { 1m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_337.MaxMin(matrix, priorities)); }

    }
}
