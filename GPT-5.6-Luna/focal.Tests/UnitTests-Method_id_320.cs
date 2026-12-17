using Xunit;

namespace focal.Tests
{
    public class Method_id_320Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNegativeNumberReturnsFalse()
{
    int number = -1;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.False(result);
}
[Fact]
public void TestMinimumIntegerReturnsFalse()
{
    int number = int.MinValue;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.False(result);
}
[Fact]
public void TestZeroReturnsTrue()
{
    int number = 0;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.True(result);
}
[Fact]
public void TestOneReturnsTrue()
{
    int number = 1;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.True(result);
}
[Fact]
public void TestPerfectSquareReturnsTrue()
{
    int number = 144;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.True(result);
}
[Fact]
public void TestNonPerfectSquareReturnsFalse()
{
    int number = 145;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.False(result);
}
[Fact]
public void TestLargestRepresentablePerfectSquareReturnsTrue()
{
    int number = 46340 * 46340;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.True(result);
}
[Fact]
public void TestMaximumIntegerReturnsFalse()
{
    int number = int.MaxValue;
    bool result = Method_id_320.IsPerfectSquare(number);
    Assert.False(result);
}

    }
}
