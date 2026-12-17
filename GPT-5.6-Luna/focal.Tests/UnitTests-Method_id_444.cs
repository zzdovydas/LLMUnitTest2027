using Xunit;

namespace focal.Tests
{
    public class Method_id_444Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyArrayReturnsZero() { int[] nums = new int[0]; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(0, result); }
[Fact] void TestSingleElementReturnsThatElement() { int[] nums = new int[] { 42 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(42, result); }
[Fact] void TestPairedValuesReturnUnpairedValue() { int[] nums = new int[] { 4, 1, 2, 1, 2 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(4, result); }
[Fact] void TestNegativeAndPairedValuesReturnUniqueValue() { int[] nums = new int[] { -7, 3, -7, 3, 9 }; int result = Method_id_444.FindSingleNumber(nums); Assert.Equal(9, result); }
[Fact] void TestNullInputThrowsNullReferenceException() { int[] nums = null; Assert.Throws<System.NullReferenceException>(() => Method_id_444.FindSingleNumber(nums)); }

    }
}
