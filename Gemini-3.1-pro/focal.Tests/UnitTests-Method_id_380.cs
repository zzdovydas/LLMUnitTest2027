using Xunit;

namespace focal.Tests
{
    public class Method_id_380Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestElementInMiddleReturnsIndex() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 3); Assert.Equal(2, result); }
[Fact] public void TestElementAtStartReturnsIndex() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 1); Assert.Equal(0, result); }
[Fact] public void TestElementAtEndReturnsIndex() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 5); Assert.Equal(4, result); }
[Fact] public void TestElementNotFoundSmallerReturnsMinusOne() { int[] input = { 1, 2, 3 }; int result = Method_id_380.Search(input, 0, 2, 0); Assert.Equal(-1, result); }
[Fact] public void TestElementNotFoundLargerReturnsMinusOne() { int[] input = { 1, 2, 3 }; int result = Method_id_380.Search(input, 0, 2, 4); Assert.Equal(-1, result); }
[Fact] public void TestElementNotFoundBetweenElementsReturnsMinusOne() { int[] input = { 1, 3 }; int result = Method_id_380.Search(input, 0, 1, 2); Assert.Equal(-1, result); }
[Fact] public void TestSingleElementFoundReturnsIndex() { int[] input = { 10 }; int result = Method_id_380.Search(input, 0, 0, 10); Assert.Equal(0, result); }
[Fact] public void TestSingleElementNotFoundReturnsMinusOne() { int[] input = { 10 }; int result = Method_id_380.Search(input, 0, 0, 5); Assert.Equal(-1, result); }

    }
}
