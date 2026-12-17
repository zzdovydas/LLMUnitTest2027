using Xunit;

namespace focal.Tests
{
    public class Method_id_378Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestMaxZeroReturnsEmptyList() { var result = Method_id_378.GetAllPrimes(0); Assert.Empty(result); }
[Fact] internal void TestMaxOneReturnsEmptyList() { var result = Method_id_378.GetAllPrimes(1); Assert.Empty(result); }
[Fact] internal void TestMaxTwoReturnsListWithTwo() { var result = Method_id_378.GetAllPrimes(2); Assert.Single(result); Assert.Equal(2, result[0]); }
[Fact] internal void TestMaxThreeReturnsListWithTwoAndThree() { var result = Method_id_378.GetAllPrimes(3); Assert.Equal(2, result.Count); Assert.Equal(2, result[0]); Assert.Equal(3, result[1]); }
[Fact] internal void TestMaxFourReturnsListWithTwoAndThree() { var result = Method_id_378.GetAllPrimes(4); Assert.Equal(2, result.Count); Assert.Equal(2, result[0]); Assert.Equal(3, result[1]); }
[Fact] internal void TestMaxTenReturnsCorrectPrimes() { var result = Method_id_378.GetAllPrimes(10); var expected = new List<int> { 2, 3, 5, 7 }; Assert.Equal(expected.Count, result.Count); Assert.Equal(expected, result); }
[Fact] internal void TestMaxTwentyReturnsCorrectPrimes() { var result = Method_id_378.GetAllPrimes(20); var expected = new List<int> { 2, 3, 5, 7, 11, 13, 17, 19 }; Assert.Equal(expected.Count, result.Count); Assert.Equal(expected, result); }
[Fact] internal void TestMaxFiftyReturnsCorrectPrimes() { var result = Method_id_378.GetAllPrimes(50); var expected = new List<int> { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47 }; Assert.Equal(expected.Count, result.Count); Assert.Equal(expected, result); }
[Fact] internal void TestMaxOneHundredReturnsCorrectNumberOfPrimes() { var result = Method_id_378.GetAllPrimes(100); Assert.Equal(25, result.Count); Assert.Contains(2, result); Assert.Contains(97, result); Assert.DoesNotContain(100, result); }
[Fact] internal void TestSqrtBoundaryWithNine() { var result = Method_id_378.GetAllPrimes(9); var expected = new List<int> { 2, 3, 5, 7 }; Assert.Equal(expected, result); }
[Fact] internal void TestSqrtBoundaryWithSixteen() { var result = Method_id_378.GetAllPrimes(16); var expected = new List<int> { 2, 3, 5, 7, 11, 13 }; Assert.Equal(expected, result); }
[Fact] internal void TestPrimeTableMarking() { var result = Method_id_378.GetAllPrimes(30); Assert.Contains(2, result); Assert.Contains(29, result); Assert.DoesNotContain(4, result); Assert.DoesNotContain(6, result); Assert.DoesNotContain(8, result); Assert.DoesNotContain(9, result); Assert.DoesNotContain(10, result); }

    }
}
