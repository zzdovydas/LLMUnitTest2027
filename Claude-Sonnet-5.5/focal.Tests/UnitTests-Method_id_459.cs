using Xunit;

namespace focal.Tests
{
    public class Method_id_459Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroCountReturnsOnlyZero() { int numbersCount = 0; var result = Method_id_459.GetSequence(numbersCount); Assert.Equal(new List<int> { 0 }, result); }
[Fact] public void TestNegativeCountReturnsOnlyZero() { int numbersCount = -5; var result = Method_id_459.GetSequence(numbersCount); Assert.Equal(new List<int> { 0 }, result); }
[Fact] public void TestOneCountReturnsZeroAndOne() { int numbersCount = 1; var result = Method_id_459.GetSequence(numbersCount); Assert.Equal(new List<int> { 0, 1 }, result); }
[Fact] public void TestThreeCountReturnsFirstFourItems() { int numbersCount = 3; var result = Method_id_459.GetSequence(numbersCount); Assert.Equal(new List<int> { 0, 1, 1, 2 }, result); }
[Fact] public void TestFiveCountReturnsFibonacciSequence() { int numbersCount = 5; var result = Method_id_459.GetSequence(numbersCount); Assert.Equal(new List<int> { 0, 1, 1, 2, 3, 5 }, result); }
[Fact] public void TestTenCountReturnsExpectedLengthAndLastValue() { int numbersCount = 10; var result = Method_id_459.GetSequence(numbersCount); Assert.Equal(11, result.Count); Assert.Equal(55, result[10]); }

    }
}
