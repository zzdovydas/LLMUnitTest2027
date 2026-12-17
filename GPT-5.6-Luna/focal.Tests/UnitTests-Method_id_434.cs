using Xunit;

namespace focal.Tests
{
    public class Method_id_434Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestSingleElementReturnsElement()
{
    var nums = new int[] { 42 };
    var result = Method_id_434.FindMajorityElement(nums);
    Assert.Equal(42, result);
}
[Fact]
public void TestMatchingElementsIncrementCounterAndReturnElement()
{
    var nums = new int[] { 7, 7, 7 };
    var result = Method_id_434.FindMajorityElement(nums);
    Assert.Equal(7, result);
}
[Fact]
public void TestCounterZeroSelectsNextElement()
{
    var nums = new int[] { 1, 2, 3 };
    var result = Method_id_434.FindMajorityElement(nums);
    Assert.Equal(3, result);
}
[Fact]
public void TestCounterZeroAtEndReturnsMinusOne()
{
    var nums = new int[] { 1, 2 };
    var result = Method_id_434.FindMajorityElement(nums);
    Assert.Equal(-1, result);
}
[Fact]
public void TestNullInputThrowsNullReferenceException()
{
    int[] nums = null;
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_434.FindMajorityElement(nums));
    Assert.NotNull(exception);
}
[Fact]
public void TestEmptyInputThrowsIndexOutOfRangeException()
{
    var nums = new int[0];
    var exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_434.FindMajorityElement(nums));
    Assert.NotNull(exception);
}

    }
}
