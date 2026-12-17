using Xunit;

namespace focal.Tests
{
    public class Method_id_380Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementFoundReturnsIndex() { int[] input = new int[] { 5 }; int result = Method_id_380.Search(input, 0, 0, 5); Assert.Equal(0, result); }
[Fact] public void TestSingleElementNotFoundReturnsMinusOne() { int[] input = new int[] { 5 }; int result = Method_id_380.Search(input, 0, 0, 3); Assert.Equal(-1, result); }
[Fact] public void TestElementAtMidReturnsMidIndex() { int[] input = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_380.Search(input, 0, 4, 5); Assert.Equal(2, result); }
[Fact] public void TestElementInLeftHalfReturnsIndex() { int[] input = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_380.Search(input, 0, 4, 1); Assert.Equal(0, result); }
[Fact] public void TestElementInRightHalfReturnsIndex() { int[] input = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_380.Search(input, 0, 4, 9); Assert.Equal(4, result); }
[Fact] public void TestElementLargerThanAllReturnsMinusOne() { int[] input = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_380.Search(input, 0, 4, 10); Assert.Equal(-1, result); }
[Fact] public void TestElementSmallerThanAllReturnsMinusOne() { int[] input = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_380.Search(input, 0, 4, 0); Assert.Equal(-1, result); }
[Fact] public void TestElementMissingBetweenValuesReturnsMinusOne() { int[] input = new int[] { 1, 3, 5, 7, 9 }; int result = Method_id_380.Search(input, 0, 4, 6); Assert.Equal(-1, result); }

    }
}
