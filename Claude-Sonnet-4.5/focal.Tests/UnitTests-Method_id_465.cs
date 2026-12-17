using Xunit;

namespace focal.Tests
{
    public class Method_id_465Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyArrayReturnsMinusOne() { int[] array = new int[0]; int result = Method_id_465.Find(array, 5); Assert.Equal(-1, result); }
[Fact] internal void TestSingleElementArrayFoundReturnsZero() { int[] array = new int[] { 10 }; int result = Method_id_465.Find(array, 10); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayNotFoundReturnsMinusOne() { int[] array = new int[] { 10 }; int result = Method_id_465.Find(array, 5); Assert.Equal(-1, result); }
[Fact] internal void TestTargetAtFirstIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_465.Find(array, 1); Assert.Equal(0, result); }
[Fact] internal void TestTargetAtLastIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_465.Find(array, 5); Assert.Equal(4, result); }
[Fact] internal void TestTargetAtMiddleIndex() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_465.Find(array, 3); Assert.Equal(2, result); }
[Fact] internal void TestTargetNotFoundInArray() { int[] array = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_465.Find(array, 10); Assert.Equal(-1, result); }
[Fact] internal void TestTargetLessThanAllElements() { int[] array = new int[] { 5, 10, 15, 20, 25 }; int result = Method_id_465.Find(array, 1); Assert.Equal(-1, result); }
[Fact] internal void TestTargetGreaterThanAllElements() { int[] array = new int[] { 5, 10, 15, 20, 25 }; int result = Method_id_465.Find(array, 30); Assert.Equal(-1, result); }
[Fact] internal void TestTwoElementArrayTargetAtFirst() { int[] array = new int[] { 10, 20 }; int result = Method_id_465.Find(array, 10); Assert.Equal(0, result); }
[Fact] internal void TestTwoElementArrayTargetAtSecond() { int[] array = new int[] { 10, 20 }; int result = Method_id_465.Find(array, 20); Assert.Equal(1, result); }
[Fact] internal void TestTwoElementArrayTargetNotFound() { int[] array = new int[] { 10, 20 }; int result = Method_id_465.Find(array, 15); Assert.Equal(-1, result); }
[Fact] internal void TestLargeArrayTargetFound() { int[] array = new int[] { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 }; int result = Method_id_465.Find(array, 13); Assert.Equal(6, result); }
[Fact] internal void TestLargeArrayTargetNotFound() { int[] array = new int[] { 1, 3, 5, 7, 9, 11, 13, 15, 17, 19 }; int result = Method_id_465.Find(array, 12); Assert.Equal(-1, result); }
[Fact] internal void TestNegativeNumbersTargetFound() { int[] array = new int[] { -10, -5, 0, 5, 10 }; int result = Method_id_465.Find(array, -5); Assert.Equal(1, result); }
[Fact] internal void TestNegativeNumbersTargetNotFound() { int[] array = new int[] { -10, -5, 0, 5, 10 }; int result = Method_id_465.Find(array, -3); Assert.Equal(-1, result); }

    }
}
