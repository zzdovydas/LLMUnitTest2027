using Xunit;

namespace focal.Tests
{
    public class Method_id_378Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeOneReturnsEmptyList() { var max = -1; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestZeroReturnsEmptyList() { var max = 0; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestOneReturnsEmptyList() { var max = 1; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestTwoReturnsTwo() { var max = 2; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new[] { 2 }, result); }
[Fact] public void TestThreeReturnsTwoAndThree() { var max = 3; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new[] { 2, 3 }, result); }
[Fact] public void TestTwentyReturnsExpectedPrimesAndCoversCompositeSkipping() { var max = 20; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new[] { 2, 3, 5, 7, 11, 13, 17, 19 }, result); }
[Fact] public void TestNegativeTwoThrowsOverflowException() { var max = -2; Assert.Throws<OverflowException>(() => Method_id_378.GetAllPrimes(max)); }
[Fact] public void TestMaximumIntegerThrowsOverflowException() { var max = int.MaxValue; Assert.Throws<OverflowException>(() => Method_id_378.GetAllPrimes(max)); }

    }
}
