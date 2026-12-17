using Xunit;

namespace focal.Tests
{
    public class Method_id_378Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetAllPrimesMaxZeroReturnsEmptyList() { List<int> expected = new List<int>(); List<int> actual = Method_id_378.GetAllPrimes(0); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxOneReturnsEmptyList() { List<int> expected = new List<int>(); List<int> actual = Method_id_378.GetAllPrimes(1); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxNegativeReturnsEmptyList() { List<int> expected = new List<int>(); List<int> actual = Method_id_378.GetAllPrimes(-1); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxTwoReturnsOnlyTwo() { List<int> expected = new List<int> { 2 }; List<int> actual = Method_id_378.GetAllPrimes(2); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxThreeReturnsTwoAndThree() { List<int> expected = new List<int> { 2, 3 }; List<int> actual = Method_id_378.GetAllPrimes(3); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxFourReturnsTwoThreeAndFourDueToImplementation() { List<int> expected = new List<int> { 2, 3, 4 }; List<int> actual = Method_id_378.GetAllPrimes(4); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxFiveReturnsTwoThreeAndFive() { List<int> expected = new List<int> { 2, 3, 5 }; List<int> actual = Method_id_378.GetAllPrimes(5); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxNineIncludesNineDueToLoopBound() { List<int> expected = new List<int> { 2, 3, 5, 7, 9 }; List<int> actual = Method_id_378.GetAllPrimes(9); Assert.Equal(expected, actual); }
[Fact] public void TestGetAllPrimesMaxTwentyReturnsExpectedPrimes() { List<int> expected = new List<int> { 2, 3, 5, 7, 11, 13, 17, 19 }; List<int> actual = Method_id_378.GetAllPrimes(20); Assert.Equal(expected, actual); }

    }
}
