using Xunit;

namespace focal.Tests
{
    public class Method_id_385Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var result = Method_id_385.FindFirstRecurringChar(new int[0]); Assert.Equal(0, result); }
[Fact] public void TestNoRecurringCharReturnsZero() { var result = Method_id_385.FindFirstRecurringChar(new int[] {1,2,3,4}); Assert.Equal(0, result); }
[Fact] public void TestFirstRecurringCharAtStart() { var result = Method_id_385.FindFirstRecurringChar(new int[] {2,1,2,3,4}); Assert.Equal(2, result); }
[Fact] public void TestFirstRecurringCharLaterInArray() { var result = Method_id_385.FindFirstRecurringChar(new int[] {1,2,3,4,1}); Assert.Equal(1, result); }
[Fact] public void TestMultipleRecurringCharsReturnsFirst() { var result = Method_id_385.FindFirstRecurringChar(new int[] {3,2,1,2,3}); Assert.Equal(2, result); }
[Fact] public void TestSingleElementArrayReturnsZero() { var result = Method_id_385.FindFirstRecurringChar(new int[] {10}); Assert.Equal(0, result); }
[Fact] public void TestAllElementsSameReturnsFirstElement() { var result = Method_id_385.FindFirstRecurringChar(new int[] {4,4,4,4}); Assert.Equal(4, result); }

    }
}
