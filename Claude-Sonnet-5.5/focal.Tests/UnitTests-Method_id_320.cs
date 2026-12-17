using Xunit;

namespace focal.Tests
{
    public class Method_id_320Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData(-1)]
[InlineData(-100)]
[InlineData(int.MinValue)]
public void TestNegativeNumberReturnsFalse(int number)
{
    var result = Method_id_320.IsPerfectSquare(number);
    Assert.False(result);
}
[Theory]
[InlineData(0)]
[InlineData(1)]
[InlineData(4)]
[InlineData(9)]
[InlineData(144)]
[InlineData(46340 * 46340)]
public void TestPerfectSquareReturnsTrue(int number)
{
    var result = Method_id_320.IsPerfectSquare(number);
    Assert.True(result);
}
[Theory]
[InlineData(2)]
[InlineData(3)]
[InlineData(10)]
[InlineData(99)]
[InlineData(int.MaxValue)]
public void TestNonPerfectSquareReturnsFalse(int number)
{
    var result = Method_id_320.IsPerfectSquare(number);
    Assert.False(result);
}

    }
}
