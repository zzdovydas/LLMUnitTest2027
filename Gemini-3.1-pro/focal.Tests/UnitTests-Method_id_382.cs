using Xunit;

namespace focal.Tests
{
    public class Method_id_382Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestFindMaxWithPositiveNumbersReturnsMaximumValue()
{
    var instance = new Method_id_382();
    int[] input = new[] { 1, 5, 3, 9, 2 };
    int result = instance.FindMax(input);
    Assert.Equal(9, result);
}
[Fact]
public void TestFindMaxWithNegativeNumbersReturnsMaximumValue()
{
    var instance = new Method_id_382();
    int[] input = new[] { -10, -5, -3, -9, -20 };
    int result = instance.FindMax(input);
    Assert.Equal(-3, result);
}
[Fact]
public void TestFindMaxWithEmptyArrayReturnsMinValue()
{
    var instance = new Method_id_382();
    int[] input = new int[0];
    int result = instance.FindMax(input);
    Assert.Equal(int.MinValue, result);
}
[Fact]
public void TestFindMaxWithNullArrayThrowsArgumentNullException()
{
    var instance = new Method_id_382();
    Assert.Throws<ArgumentNullException>(() => instance.FindMax(null));
}

    }
}
