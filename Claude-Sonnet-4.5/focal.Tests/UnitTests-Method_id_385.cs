using Xunit;

namespace focal.Tests
{
    public class Method_id_385Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestArrayWithFirstRecurringCharReturnsFirstRecurrence() { int[] arr = new int[] { 1, 2, 3, 2, 1 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(2, result); }
[Fact] internal void TestArrayWithImmediateRecurringCharReturnsIt() { int[] arr = new int[] { 5, 5, 3, 4 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(5, result); }
[Fact] internal void TestArrayWithNoRecurringCharReturnsZero() { int[] arr = new int[] { 1, 2, 3, 4, 5 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] internal void TestEmptyArrayReturnsZero() { int[] arr = new int[] { }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] internal void TestSingleElementArrayReturnsZero() { int[] arr = new int[] { 10 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] internal void TestArrayWithTwoIdenticalElementsReturnsElement() { int[] arr = new int[] { 7, 7 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(7, result); }
[Fact] internal void TestArrayWithNegativeNumbersReturnsFirstRecurrence() { int[] arr = new int[] { -1, -2, -3, -2 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(-2, result); }
[Fact] internal void TestArrayWithZeroAsRecurringCharReturnsZero() { int[] arr = new int[] { 1, 0, 2, 0 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] internal void TestArrayWithMultipleRecurrencesReturnsFirst() { int[] arr = new int[] { 1, 2, 3, 4, 2, 3 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(2, result); }
[Fact] internal void TestArrayWithAllSameElementsReturnsElement() { int[] arr = new int[] { 9, 9, 9, 9 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(9, result); }

    }
}
