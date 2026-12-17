using Xunit;

namespace focal.Tests
{
    public class Method_id_380Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSearchNullInputThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_380.Search(input, 0, 0, 5)); }
[Fact] public void TestSearchEmptyArrayThrowsIndexOutOfRangeException() { int[] input = new int[0]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_380.Search(input, 0, -1, 5)); }
[Fact] public void TestSearchElementFoundFirst() { int[] input = {10, 20, 30, 40, 50}; int i = 0; int j = input.Length - 1; int element = 10; int expected = 0; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementFoundLast() { int[] input = {10, 20, 30, 40, 50}; int i = 0; int j = input.Length - 1; int element = 50; int expected = 4; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementFoundMiddleEvenLength() { int[] input = {10, 20, 30, 40}; int i = 0; int j = input.Length - 1; int element = 20; int expected = 1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementFoundMiddleOddLength() { int[] input = {10, 20, 30, 40, 50}; int i = 0; int j = input.Length - 1; int element = 30; int expected = 2; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementNotFoundSmallerThanAll() { int[] input = {10, 20, 30}; int i = 0; int j = input.Length - 1; int element = 5; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementNotFoundLargerThanAll() { int[] input = {10, 20, 30}; int i = 0; int j = input.Length - 1; int element = 35; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementNotFoundWithinRange() { int[] input = {10, 20, 40, 50}; int i = 0; int j = input.Length - 1; int element = 30; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchSingleElementArrayFound() { int[] input = {5}; int i = 0; int j = input.Length - 1; int element = 5; int expected = 0; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchSingleElementArrayNotFound() { int[] input = {5}; int i = 0; int j = input.Length - 1; int element = 10; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementFoundInSubRange() { int[] input = {1, 5, 10, 15, 20}; int i = 1; int j = 3; int element = 10; int expected = 2; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementNotFoundInSubRange() { int[] input = {1, 5, 10, 15, 20}; int i = 1; int j = 3; int element = 7; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementFoundAtBoundaryOfSubRange() { int[] input = {1, 5, 10, 15, 20}; int i = 1; int j = 3; int element = 5; int expected = 1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementFoundAtOtherBoundaryOfSubRange() { int[] input = {1, 5, 10, 15, 20}; int i = 1; int j = 3; int element = 15; int expected = 3; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementNotFoundSmallestInSubRange() { int[] input = {1, 5, 10, 15, 20}; int i = 1; int j = 3; int element = 3; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }
[Fact] public void TestSearchElementNotFoundLargestInSubRange() { int[] input = {1, 5, 10, 15, 20}; int i = 1; int j = 3; int element = 17; int expected = -1; int actual = Method_id_380.Search(input, i, j, element); Assert.Equal(expected, actual); }

    }
}
