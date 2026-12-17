using Xunit;

namespace focal.Tests
{
    public class Method_id_378Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMaxZeroReturnsEmptyList() { int max = 0; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestMaxOneReturnsEmptyList() { int max = 1; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestMaxTwoReturnsTwo() { int max = 2; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new List<int> { 2 }, result); }
[Fact] public void TestMaxTenReturnsPrimesUpToTen() { int max = 10; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new List<int> { 2, 3, 5, 7 }, result); }
[Fact] public void TestMaxTwentyReturnsPrimesAndSkipsMarkedNumbers() { int max = 20; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new List<int> { 2, 3, 5, 7, 11, 13, 17, 19 }, result); }
[Fact] public void TestMaxThirtyReturnsPrimesUpToThirty() { int max = 30; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new List<int> { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29 }, result); }
[Fact] public void TestMaxFourPerfectSquareLoopNotEntered() { int max = 4; var result = Method_id_378.GetAllPrimes(max); Assert.Equal(new List<int> { 2, 3, 4 }, result); }
[Fact] public void TestMaxMinusOneReturnsEmptyList() { int max = -1; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestMaxLessThanMinusOneThrowsOverflowException() { int max = -2; Assert.Throws<OverflowException>(() => Method_id_378.GetAllPrimes(max)); }

    }
}
