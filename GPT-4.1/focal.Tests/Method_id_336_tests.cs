using Xunit;

namespace focal.Tests
{
    public class Method_id_336Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void LinearWithSingleDecisionReturnsThatDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1.0m, 2.0m } }; var priorities = new List<decimal> { 0.5m, 0.5m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] public void LinearWithMultipleDecisionsReturnsMostValuableDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1.0m, 2.0m }, new List<decimal> { 3.0m, 1.0m } }; var priorities = new List<decimal> { 2.0m, 3.0m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void LinearWithMultipleBestDecisionsReturnsFirst() { var matrix = new List<List<decimal>> { new List<decimal> { 1.0m, 2.0m }, new List<decimal> { 3.0m, -1.0m }, new List<decimal> { 1.0m, 2.0m } }; var priorities = new List<decimal> { 1.0m, 2.0m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] public void LinearWithNegativeValuesWorksCorrectly() { var matrix = new List<List<decimal>> { new List<decimal> { -1.0m, -2.0m }, new List<decimal> { -3.0m, -1.0m } }; var priorities = new List<decimal> { 1.0m, 2.0m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] public void LinearThrowsIfMatrixIsEmpty() { var matrix = new List<List<decimal>>(); var priorities = new List<decimal> { 1.0m, 2.0m }; Assert.Throws<InvalidOperationException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void LinearThrowsIfDecisionHasFewerPriorities() { var matrix = new List<List<decimal>> { new List<decimal> { 1.0m } }; var priorities = new List<decimal> { 1.0m, 2.0m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void LinearWithEmptyCriteriaSetsReturnsFirstSet() { var matrix = new List<List<decimal>> { new List<decimal>() }; var priorities = new List<decimal>(); var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }

    }
}
