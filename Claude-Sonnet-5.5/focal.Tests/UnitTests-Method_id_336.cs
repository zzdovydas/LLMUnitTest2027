using Xunit;

namespace focal.Tests
{
    public class Method_id_336Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleDecisionReturnsThatDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m } }; var priorities = new List<decimal> { 0.5m, 0.5m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Same(matrix[0], result); }
[Fact] public void TestMultipleDecisionsReturnsBestDecision() { var best = new List<decimal> { 5m, 5m }; var matrix = new List<List<decimal>> { new List<decimal> { 1m, 1m }, best, new List<decimal> { 2m, 3m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Same(best, result); Assert.Equal(new List<decimal> { 5m, 5m }, result); }
[Fact] public void TestTieReturnsFirstBestDecision() { var first = new List<decimal> { 2m, 2m }; var second = new List<decimal> { 3m, 1m }; var matrix = new List<List<decimal>> { new List<decimal> { 1m, 1m }, first, second }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Same(first, result); }
[Fact] public void TestPrioritiesWeightAffectsSelection() { var a = new List<decimal> { 10m, 1m }; var b = new List<decimal> { 1m, 10m }; var matrix = new List<List<decimal>> { a, b }; var priorities = new List<decimal> { 0.1m, 0.9m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Same(b, result); }
[Fact] public void TestNegativeValuesReturnsLeastNegativeDecision() { var a = new List<decimal> { -5m, -5m }; var b = new List<decimal> { -1m, -1m }; var matrix = new List<List<decimal>> { a, b }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Same(b, result); }
[Fact] public void TestEmptyMatrixThrowsInvalidOperationException() { var matrix = new List<List<decimal>>(); var priorities = new List<decimal> { 1m }; Assert.Throws<InvalidOperationException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void TestPrioritiesShorterThanCriteriaThrowsArgumentOutOfRangeException() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m } }; var priorities = new List<decimal> { 1m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void TestNullMatrixThrowsNullReferenceException() { var priorities = new List<decimal> { 1m }; Assert.Throws<NullReferenceException>(() => Method_id_336.Linear(null, priorities)); }
[Fact] public void TestDecisionWithNoCriteriaReturnsEmptyDecision() { var empty = new List<decimal>(); var matrix = new List<List<decimal>> { empty }; var priorities = new List<decimal>(); var result = Method_id_336.Linear(matrix, priorities); Assert.Same(empty, result); }

    }
}
