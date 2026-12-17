using Xunit;

namespace focal.Tests
{
    public class Method_id_355Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNullInputThrowsNullReferenceException()
{
    var method = new Method_id_355();
    int[] nums = null;

    Assert.Throws<NullReferenceException>(() => method.FindNextGreaterElement(nums));
}
[Fact]
public void TestEmptyArrayReturnsEmptyArray()
{
    var method = new Method_id_355();
    var nums = Array.Empty<int>();

    var result = method.FindNextGreaterElement(nums);

    Assert.Empty(result);
}
[Fact]
public void TestSingleElementReturnsMinusOne()
{
    var method = new Method_id_355();
    var nums = new[] { 7 };

    var result = method.FindNextGreaterElement(nums);

    Assert.Equal(new[] { -1 }, result);
}
[Fact]
public void TestStrictlyIncreasingElementsReturnNextElements()
{
    var method = new Method_id_355();
    var nums = new[] { 1, 2, 3, 4 };

    var result = method.FindNextGreaterElement(nums);

    Assert.Equal(new[] { 2, 3, 4, -1 }, result);
}
[Fact]
public void TestStrictlyDecreasingElementsReturnMinusOne()
{
    var method = new Method_id_355();
    var nums = new[] { 4, 3, 2, 1 };

    var result = method.FindNextGreaterElement(nums);

    Assert.Equal(new[] { -1, -1, -1, -1 }, result);
}
[Fact]
public void TestMixedElementsResolveImmediateGreaterElements()
{
    var method = new Method_id_355();
    var nums = new[] { 2, 1, 2, 4, 3 };

    var result = method.FindNextGreaterElement(nums);

    Assert.Equal(new[] { 4, 2, 4, -1, -1 }, result);
}
[Fact]
public void TestDuplicateElementsAreNotGreater()
{
    var method = new Method_id_355();
    var nums = new[] { 5, 5, 5 };

    var result = method.FindNextGreaterElement(nums);

    Assert.Equal(new[] { -1, -1, -1 }, result);
}
[Fact]
public void TestNegativeAndBoundaryValuesAreComparedCorrectly()
{
    var method = new Method_id_355();
    var nums = new[] { int.MinValue, -1, int.MaxValue, 0 };

    var result = method.FindNextGreaterElement(nums);

    Assert.Equal(new[] { -1, int.MaxValue, -1, -1 }, result);
}

    }
}
