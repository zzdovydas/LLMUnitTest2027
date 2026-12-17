using Xunit;

namespace focal.Tests
{
    public class Method_id_378Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestInputLessThanTwoReturnsEmptyList() { var result = Method_id_378.GetAllPrimes(1); Assert.Empty(result); }
[Fact] public void TestInputTwoReturnsListWithTwo() { var result = Method_id_378.GetAllPrimes(2); Assert.Single(result); Assert.Contains(2, result); }
[Fact] public void TestPrimesUpToTenReturnsCorrectList() { var result = Method_id_378.GetAllPrimes(10); var expected = new List<int> { 2, 3, 5, 7 }; Assert.Equal(expected, result); }
[Fact] public void TestPrimesUpToTwentyReturnsCorrectList() { var result = Method_id_378.GetAllPrimes(20); var expected = new List<int> { 2, 3, 5, 7, 11, 13, 17, 19 }; Assert.Equal(expected, result); }
[Fact] public void TestInputZeroReturnsEmptyList() { var result = Method_id_378.GetAllPrimes(0); Assert.Empty(result); }

    }
}
