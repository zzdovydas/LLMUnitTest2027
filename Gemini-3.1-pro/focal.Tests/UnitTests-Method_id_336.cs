using Xunit;

namespace focal.Tests
{
    public class Method_id_336Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void LinearReturnsFirstDecisionWhenBest() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m }, new List<decimal> { 1m, 1m } }; var priorities = new List<decimal> { 0.5m, 0.5m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] public void LinearReturnsLastDecisionWhenBest() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 1m }, new List<decimal> { 2m, 3m } }; var priorities = new List<decimal> { 0.5m, 0.5m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void LinearReturnsSingleDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 5m, 5m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] public void LinearEmptyMatrixThrowsInvalidOperationException() { var matrix = new List<List<decimal>>(); var priorities = new List<decimal> { 1m }; Assert.Throws<InvalidOperationException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void LinearFewerPrioritiesThrowsArgumentOutOfRangeException() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 1m } }; var priorities = new List<decimal> { 1m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void LinearNullMatrixThrowsNullReferenceException() { var priorities = new List<decimal> { 1m }; Assert.Throws<NullReferenceException>(() => Method_id_336.Linear(null, priorities)); }

    }
}
