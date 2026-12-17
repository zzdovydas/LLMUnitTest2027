using Xunit;

namespace focal.Tests
{
    public class Method_id_336Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestLinearWithSingleDecisionReturnsThatDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m, 3m } }; var priorities = new List<decimal> { 0.5m, 0.3m, 0.2m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] internal void TestLinearWithMultipleDecisionsReturnsBestDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m, 3m }, new List<decimal> { 5m, 4m, 3m }, new List<decimal> { 2m, 3m, 1m } }; var priorities = new List<decimal> { 0.5m, 0.3m, 0.2m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] internal void TestLinearWithEqualValuesReturnsFirstDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 2m, 2m }, new List<decimal> { 4m, 1m } }; var priorities = new List<decimal> { 0.5m, 0.5m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] internal void TestLinearWithZeroPrioritiesReturnsFirstDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1m, 2m }, new List<decimal> { 3m, 4m } }; var priorities = new List<decimal> { 0m, 0m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] internal void TestLinearWithNegativeValuesReturnsBestDecision() { var matrix = new List<List<decimal>> { new List<decimal> { -1m, -2m }, new List<decimal> { -3m, -4m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] internal void TestLinearWithMixedValuesReturnsBestDecision() { var matrix = new List<List<decimal>> { new List<decimal> { -5m, 10m }, new List<decimal> { 5m, 5m }, new List<decimal> { 0m, 0m } }; var priorities = new List<decimal> { 0.4m, 0.6m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] internal void TestLinearWithSingleCriterionReturnsBestDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 5m }, new List<decimal> { 3m }, new List<decimal> { 7m } }; var priorities = new List<decimal> { 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[2], result); }
[Fact] internal void TestLinearWithLargeNumbersReturnsBestDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1000000m, 2000000m }, new List<decimal> { 3000000m, 1000000m } }; var priorities = new List<decimal> { 0.6m, 0.4m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[1], result); }
[Fact] internal void TestLinearWithDecimalPrecisionReturnsBestDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 1.111m, 2.222m }, new List<decimal> { 1.112m, 2.221m } }; var priorities = new List<decimal> { 0.5m, 0.5m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }
[Fact] internal void TestLinearWithAllZeroDecisionsReturnsFirstDecision() { var matrix = new List<List<decimal>> { new List<decimal> { 0m, 0m }, new List<decimal> { 0m, 0m } }; var priorities = new List<decimal> { 1m, 1m }; var result = Method_id_336.Linear(matrix, priorities); Assert.Equal(matrix[0], result); }

    }
}
