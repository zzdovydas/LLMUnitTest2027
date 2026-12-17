using Xunit;

namespace focal.Tests
{
    public class Method_id_444Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestSingleElementReturnsElement()
{
    int[] nums = new int[] { 5 };
    int result = Method_id_444.FindSingleNumber(nums);
    Assert.Equal(5, result);
}
[Fact]
public void TestMultipleElementsReturnsUnique()
{
    int[] nums = new int[] { 2, 2, 1 };
    int result = Method_id_444.FindSingleNumber(nums);
    Assert.Equal(1, result);
}
[Fact]
public void TestNegativeNumbersReturnsUnique()
{
    int[] nums = new int[] { -1, -2, -1, -3, -2 };
    int result = Method_id_444.FindSingleNumber(nums);
    Assert.Equal(-3, result);
}
[Fact]
public void TestWithZerosReturnsUnique()
{
    int[] nums = new int[] { 0, 1, 0 };
    int result = Method_id_444.FindSingleNumber(nums);
    Assert.Equal(1, result);
}
[Fact]
public void TestEmptyArrayReturnsZero()
{
    int[] nums = new int[0];
    int result = Method_id_444.FindSingleNumber(nums);
    Assert.Equal(0, result);
}
[Fact]
public void TestNullInputThrowsNullReferenceException()
{
    int[] nums = null;
    Assert.Throws<NullReferenceException>(() => Method_id_444.FindSingleNumber(nums));
}

    }
}
