using Xunit;

namespace focal.Tests
{
    public class Method_id_380Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchElementAtStartReturnsIndex() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, input.Length - 1, 1); Assert.Equal(0, result); }
[Fact] public void SearchElementAtEndReturnsIndex() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, input.Length - 1, 5); Assert.Equal(4, result); }
[Fact] public void SearchElementInMiddleReturnsIndex() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, input.Length - 1, 3); Assert.Equal(2, result); }
[Fact] public void SearchElementNotFoundReturnsMinusOne() { int[] input = { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, input.Length - 1, 6); Assert.Equal(-1, result); }
[Fact] public void SearchSingleElementArrayElementFound() { int[] input = { 7 }; int result = Method_id_380.Search(input, 0, 0, 7); Assert.Equal(0, result); }
[Fact] public void SearchSingleElementArrayElementNotFound() { int[] input = { 7 }; int result = Method_id_380.Search(input, 0, 0, 8); Assert.Equal(-1, result); }
[Fact] public void SearchTwoElementArrayFindSecond() { int[] input = { 10, 20 }; int result = Method_id_380.Search(input, 0, 1, 20); Assert.Equal(1, result); }
[Fact] public void SearchSearchesLastBranchEdge() { int[] input = { 1, 2, 3, 4, 5, 6 }; int result = Method_id_380.Search(input, 0, input.Length - 1, 6); Assert.Equal(5, result); }
[Fact] public void SearchWithLeftAndRightRangeWorks() { int[] input = { 3, 5, 7, 9, 11 }; int result = Method_id_380.Search(input, 1, 3, 9); Assert.Equal(3, result); }
[Fact] public void SearchReturnsMinusOneWhenElementNotInSubarray() { int[] input = { 3, 5, 7, 9, 11 }; int result = Method_id_380.Search(input, 1, 3, 8); Assert.Equal(-1, result); }

    }
}
