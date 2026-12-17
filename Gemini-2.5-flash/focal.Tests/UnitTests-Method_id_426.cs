using Xunit;

namespace focal.Tests
{
    public class Method_id_426Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestElementFoundMidOddLength() { int[] arr = {1, 5, 10}; int num = 5; int low = 0; int high = arr.Length - 1; int expected = 1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestElementFoundMidEvenLength() { int[] arr = {1, 5, 10, 15}; int num = 10; int low = 0; int high = arr.Length - 1; int expected = 2; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestElementNotFoundInArray() { int[] arr = {1, 5, 10}; int num = 7; int low = 0; int high = arr.Length - 1; int expected = -1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestElementNotFoundSmallerThanFirst() { int[] arr = {1, 5, 10}; int num = 0; int low = 0; int high = arr.Length - 1; int expected = -1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestElementNotFoundLargerThanLast() { int[] arr = {1, 5, 10}; int num = 11; int low = 0; int high = arr.Length - 1; int expected = -1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithOneElementNotFound() { int[] arr = {5}; int num = 10; int low = 0; int high = arr.Length - 1; int expected = -1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyArrayRangeReturnsNegativeOne() { int[] arr = {1, 2, 3}; int num = 5; int low = 0; int high = -1; int expected = -1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }
[Fact] public void TestLowEqualsHighNotFound() { int[] arr = {1, 2, 3}; int num = 5; int low = 0; int high = 0; int expected = -1; int actual = Method_id_426.BinarySearchRecursiveAux(arr, num, low, high); Assert.Equal(expected, actual); }

    }
}
