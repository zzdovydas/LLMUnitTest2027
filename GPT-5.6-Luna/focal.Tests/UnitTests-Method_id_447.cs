using Xunit;

namespace focal.Tests
{
    public class Method_id_447Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsSameArray() { var input = new int[0]; var result = Method_id_447.performInsertionSort(input, 0); Assert.Same(input, result); Assert.Empty(result); }
[Fact] public void TestSingleElementArrayRemainsUnchanged() { var input = new[] { 7 }; var result = Method_id_447.performInsertionSort(input, 1); Assert.Equal(new[] { 7 }, result); }
[Fact] public void TestZeroCountLeavesArrayUnchanged() { var input = new[] { 3, 1, 2 }; var result = Method_id_447.performInsertionSort(input, 0); Assert.Same(input, result); Assert.Equal(new[] { 3, 1, 2 }, result); }
[Fact] public void TestAlreadySortedArrayRemainsSorted() { var input = new[] { 1, 2, 3, 4 }; var result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(new[] { 1, 2, 3, 4 }, result); }
[Fact] public void TestReverseSortedArrayIsSorted() { var input = new[] { 4, 3, 2, 1 }; var result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(new[] { 1, 2, 3, 4 }, result); }
[Fact] public void TestDuplicateValuesAreSorted() { var input = new[] { 3, 1, 2, 1, 3 }; var result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(new[] { 1, 1, 2, 3, 3 }, result); }
[Fact] public void TestNegativeAndPositiveValuesAreSorted() { var input = new[] { 0, -3, 5, -1, 2 }; var result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(new[] { -3, -1, 0, 2, 5 }, result); }
[Fact] public void TestCountSortsOnlyTheSpecifiedPrefix() { var input = new[] { 3, 1, 2, 0, -1 }; var result = Method_id_447.performInsertionSort(input, 3); Assert.Same(input, result); Assert.Equal(new[] { 1, 2, 3, 0, -1 }, result); }
[Fact] public void TestEqualValuesDoNotEnterInsertionBranch() { var input = new[] { 5, 5, 5 }; var result = Method_id_447.performInsertionSort(input, input.Length); Assert.Equal(new[] { 5, 5, 5 }, result); }
[Fact] public void TestNegativeCountLeavesArrayUnchanged() { var input = new[] { 2, 1 }; var result = Method_id_447.performInsertionSort(input, -1); Assert.Same(input, result); Assert.Equal(new[] { 2, 1 }, result); }
[Fact] public void TestNullArrayWithZeroCountReturnsNull() { int[] input = null; var result = Method_id_447.performInsertionSort(input, 0); Assert.Null(result); }

    }
}
