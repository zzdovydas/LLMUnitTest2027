using Xunit;

namespace focal.Tests
{
    public class Method_id_378Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetAllPrimesMaxZeroReturnsEmpty() { int max = 0; var result = Method_id_378.GetAllPrimes(max); Assert.Empty(result); }
[Fact] public void TestGetAllPrimesMaxTwoReturnsTwo() { int max = 2; var result = Method_id_378.GetAllPrimes(max); Assert.Single(result); Assert.Equal(2, result[0]); }
[Fact] public void TestGetAllPrimesMaxTwentyReturnsExpectedPrimesAndHitsContinue() { int max = 20; var result = Method_id_378.GetAllPrimes(max); var expected = new System.Collections.Generic.List<int> { 2, 3, 5, 7, 11, 13, 17, 19 }; Assert.Equal(expected, result); }

    }
}
