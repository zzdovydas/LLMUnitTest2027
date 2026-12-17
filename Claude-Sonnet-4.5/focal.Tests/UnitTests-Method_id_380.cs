using Xunit;

namespace focal.Tests
{
    public class Method_id_380Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestElementFoundAtFirstPosition() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 1); Assert.Equal(0, result); }
[Fact] internal void TestElementFoundAtLastPosition() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 5); Assert.Equal(4, result); }
[Fact] internal void TestElementFoundAtMiddlePosition() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 3); Assert.Equal(2, result); }
[Fact] internal void TestElementNotFoundReturnsMinusOne() { int[] input = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_380.Search(input, 0, 4, 6); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementArrayFoundReturnsIndex() { int[] input = new int[] { 5 }; int result = Method_id_380.Search(input, 0, 0, 5); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayNotFoundReturnsMinusOne() { int[] input = new int[] { 5 }; int result = Method_id_380.Search(input, 0, 0, 3); Assert.Equal(-1, result); }
[Fact] internal void TestElementInLeftHalf() { int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; int result = Method_id_380.Search(input, 0, 8, 2); Assert.Equal(1, result); }
[Fact] internal void TestElementInRightHalf() { int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; int result = Method_id_380.Search(input, 0, 8, 8); Assert.Equal(7, result); }
[Fact] internal void TestSearchInSubrange() { int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; int result = Method_id_380.Search(input, 2, 6, 5); Assert.Equal(4, result); }
[Fact] internal void TestElementNotInSubrange() { int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }; int result = Method_id_380.Search(input, 2, 6, 8); Assert.Equal(-1, result); }
[Fact] internal void TestTwoElementArrayFoundFirst() { int[] input = new int[] { 1, 5 }; int result = Method_id_380.Search(input, 0, 1, 1); Assert.Equal(0, result); }
[Fact] internal void TestTwoElementArrayFoundSecond() { int[] input = new int[] { 1, 5 }; int result = Method_id_380.Search(input, 0, 1, 5); Assert.Equal(1, result); }
[Fact] internal void TestTwoElementArrayNotFound() { int[] input = new int[] { 1, 5 }; int result = Method_id_380.Search(input, 0, 1, 3); Assert.Equal(-1, result); }
[Fact] internal void TestElementAtMidpoint() { int[] input = new int[] { 1, 2, 3, 4, 5, 6, 7 }; int result = Method_id_380.Search(input, 0, 6, 4); Assert.Equal(3, result); }
[Fact] internal void TestNegativeNumbers() { int[] input = new int[] { -10, -5, 0, 5, 10 }; int result = Method_id_380.Search(input, 0, 4, -5); Assert.Equal(1, result); }
[Fact] internal void TestDuplicateElements() { int[] input = new int[] { 1, 2, 2, 2, 5 }; int result = Method_id_380.Search(input, 0, 4, 2); Assert.True(result >= 1 && result <= 3); }

    }
}
