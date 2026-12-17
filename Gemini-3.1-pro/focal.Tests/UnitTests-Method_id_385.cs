using Xunit;

namespace focal.Tests
{
    public class Method_id_385Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestRecurringCharFound() { int[] arr = new int[] { 1, 2, 3, 2, 1 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(2, result); }
[Fact] public void TestNoRecurringCharReturnsZero() { int[] arr = new int[] { 1, 2, 3, 4 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] public void TestEmptyArrayReturnsZero() { int[] arr = new int[0]; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(0, result); }
[Fact] public void TestNegativeRecurringCharFound() { int[] arr = new int[] { -1, -5, -1 }; int result = Method_id_385.FindFirstRecurringChar(arr); Assert.Equal(-1, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_385.FindFirstRecurringChar(null)); }

    }
}
