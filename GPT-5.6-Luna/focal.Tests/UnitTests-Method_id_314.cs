using Xunit;

namespace focal.Tests
{
    public class Method_id_314Tests
    {
        // Generated tests will be inserted below.
        [Theory]
[InlineData(0L)]
[InlineData(-1L)]
void TestNonPositiveStepThrowsArgumentException(long k)
{
    long n = 5L;
    var exception = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k));
    Assert.Equal("The step cannot be smaller than 1", exception.Message);
}
[Theory]
[InlineData(5L, 6L)]
[InlineData(0L, 1L)]
void TestStepGreaterThanGroupThrowsArgumentException(long n, long k)
{
    var exception = Assert.Throws<ArgumentException>(() => Method_id_314.FindWinner(n, k));
    Assert.Equal("The step cannot be greater than the size of the group", exception.Message);
}
[Fact]
void TestSinglePersonReturnsOne()
{
    long n = 1L;
    long k = 1L;
    long result = Method_id_314.FindWinner(n, k);
    Assert.Equal(1L, result);
}
[Fact]
void TestStepOneReturnsLastPosition()
{
    long n = 5L;
    long k = 1L;
    long result = Method_id_314.FindWinner(n, k);
    Assert.Equal(5L, result);
}
[Fact]
void TestTypicalJosephusCaseReturnsCorrectPosition()
{
    long n = 5L;
    long k = 2L;
    long result = Method_id_314.FindWinner(n, k);
    Assert.Equal(3L, result);
}
[Fact]
void TestStepEqualToGroupSizeReturnsCorrectPosition()
{
    long n = 5L;
    long k = 5L;
    long result = Method_id_314.FindWinner(n, k);
    Assert.Equal(2L, result);
}

    }
}
