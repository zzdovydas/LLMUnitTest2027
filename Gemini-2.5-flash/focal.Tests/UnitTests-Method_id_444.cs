using Xunit;

namespace focal.Tests
{
    public class Method_id_444Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleElementArrayReturnsThatElement() { int[] nums = {5}; int expected = 5; int actual = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, actual); }
[Fact] public void TestTypicalCaseReturnsUniqueNumber() { int[] nums = {2, 2, 1}; int expected = 1; int actual = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, actual); }
[Fact] public void TestLargerArrayReturnsUniqueNumber() { int[] nums = {4, 1, 2, 1, 2}; int expected = 4; int actual = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, actual); }
[Fact] public void TestUniqueNumberIsZeroReturnsZero() { int[] nums = {0, 5, 5}; int expected = 0; int actual = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, actual); }
[Fact] public void TestArrayWithNegativeNumbersReturnsUniqueNumber() { int[] nums = {-1, -1, 2}; int expected = 2; int actual = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyArrayReturnsZero() { int[] nums = {}; int expected = 0; int actual = Method_id_444.FindSingleNumber(nums); Assert.Equal(expected, actual); }
[Fact] public void TestNullArrayThrowsNullReferenceException() { int[] nums = null; Assert.Throws<System.NullReferenceException>(() => Method_id_444.FindSingleNumber(nums)); }

    }
}
