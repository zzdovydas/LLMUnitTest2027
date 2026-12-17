using Xunit;

namespace focal.Tests
{
    public class Method_id_336Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void LinearCalculatesCorrectlyForMultipleDecisionsAndCriteria() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { 10m, 20m }, new List<decimal> { 5m, 30m }, new List<decimal> { 15m, 10m } }; List<decimal> priorities = new List<decimal> { 0.5m, 0.5m }; List<decimal> expected = new List<decimal> { 5m, 30m }; List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearReturnsSingleDecisionWhenMatrixContainsOne() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { 10m, 20m } }; List<decimal> priorities = new List<decimal> { 0.5m, 0.5m }; List<decimal> expected = new List<decimal> { 10m, 20m }; List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearHandlesSingleCriterionDecisions() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { 10m }, new List<decimal> { 5m }, new List<decimal> { 15m } }; List<decimal> priorities = new List<decimal> { 1.0m }; List<decimal> expected = new List<decimal> { 15m }; List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearHandlesAllZeroValues() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { 0m, 0m }, new List<decimal> { 0m, 0m } }; List<decimal> priorities = new List<decimal> { 1.0m, 1.0m }; List<decimal> expected = new List<decimal> { 0m, 0m }; List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearHandlesNegativeValuesCorrectly() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { -10m, 5m }, new List<decimal> { -5m, -2m } }; List<decimal> priorities = new List<decimal> { 1.0m, 2.0m }; List<decimal> expected = new List<decimal> { -10m, 5m }; List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearReturnsFirstDecisionInCaseOfTie() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { 10m, 20m }, new List<decimal> { 20m, 10m } }; List<decimal> priorities = new List<decimal> { 0.5m, 0.5m }; List<decimal> expected = new List<decimal> { 10m, 20m }; List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearThrowsInvalidOperationExceptionForEmptyMatrix() { List<List<decimal>> matrix = new List<List<decimal>>(); List<decimal> priorities = new List<decimal> { 1.0m, 1.0m }; Assert.Throws<InvalidOperationException>(() => Method_id_336.Linear(matrix, priorities)); }
[Fact] public void LinearHandlesEmptyInnerListsAndPriorities() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal>(), new List<decimal>() }; List<decimal> priorities = new List<decimal>(); List<decimal> expected = new List<decimal>(); List<decimal> actual = Method_id_336.Linear(matrix, priorities); Assert.Equal(expected, actual); }
[Fact] public void LinearThrowsArgumentOutOfRangeExceptionForMismatchedSizes() { List<List<decimal>> matrix = new List<List<decimal>> { new List<decimal> { 10m, 20m } }; List<decimal> priorities = new List<decimal> { 0.5m }; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_336.Linear(matrix, priorities)); }

    }
}
