using Xunit;

namespace focal.Tests
{
    public class Method_id_385Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { int[] arr = new int[0]; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] public void TestNoRecurringReturnsZero() { int[] arr = new int[] { 1, 2, 3, 4 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] public void TestRecurringElementReturnsFirstRecurring() { int[] arr = new int[] { 2, 5, 1, 2, 3, 5, 1, 2, 4 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(2, result); }
[Fact] public void TestSecondValueRecurringFirstReturnsThatValue() { int[] arr = new int[] { 2, 1, 1, 2, 3, 3, 2, 2 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(1, result); }
[Fact] public void TestSingleElementReturnsZero() { int[] arr = new int[] { 7 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] public void TestAdjacentDuplicatesReturnsDuplicate() { int[] arr = new int[] { 9, 9 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(9, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_385.FindFirstRecurringChar(null)); }

    }
}
