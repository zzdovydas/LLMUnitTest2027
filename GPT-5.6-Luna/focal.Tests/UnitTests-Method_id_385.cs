using Xunit;

namespace focal.Tests
{
    public class Method_id_385Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyArrayReturnsZero() { var input = new int[0]; var result = Method_id_385.FindFirstRecurringChar(input); Assert.Equal(0, result); }
[Fact] public void TestUniqueElementsReturnsZero() { var input = new[] { 1, 2, 3, 4 }; var result = Method_id_385.FindFirstRecurringChar(input); Assert.Equal(0, result); }
[Fact] public void TestFirstRecurringElementIsReturned() { var input = new[] { 7, 3, 5, 3, 7 }; var result = Method_id_385.FindFirstRecurringChar(input); Assert.Equal(3, result); }
[Fact] public void TestAdjacentDuplicateIsReturned() { var input = new[] { 9, 9, 4 }; var result = Method_id_385.FindFirstRecurringChar(input); Assert.Equal(9, result); }
[Fact] public void TestZeroCanBeReturnedAsRecurringElement() { var input = new[] { 0, 2, 0 }; var result = Method_id_385.FindFirstRecurringChar(input); Assert.Equal(0, result); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] input = null; Assert.Throws<NullReferenceException>(() => Method_id_385.FindFirstRecurringChar(input)); }

    }
}
