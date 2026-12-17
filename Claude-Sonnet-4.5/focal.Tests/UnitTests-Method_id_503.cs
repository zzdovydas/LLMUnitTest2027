using Xunit;

namespace focal.Tests
{
    public class Method_id_503Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestInclusiveUpperBoundZeroReturnsArrayWithOneFalseElement() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(0); Assert.Single(result); Assert.False(result[0]); }
[Fact] internal void TestInclusiveUpperBoundOneReturnsTwoElementsWithBothFalse() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(1); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.False(result[1]); }
[Fact] internal void TestInclusiveUpperBoundTwoReturnsCorrectPrimeArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(2); Assert.Equal(3, result.Length); Assert.False(result[0]); Assert.False(result[1]); Assert.True(result[2]); }
[Fact] internal void TestInclusiveUpperBoundTenReturnsCorrectPrimeArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(10); Assert.Equal(11, result.Length); Assert.False(result[0]); Assert.False(result[1]); Assert.True(result[2]); Assert.True(result[3]); Assert.False(result[4]); Assert.True(result[5]); Assert.False(result[6]); Assert.True(result[7]); Assert.False(result[8]); Assert.False(result[9]); Assert.False(result[10]); }
[Fact] internal void TestInclusiveUpperBoundThreeReturnsCorrectPrimeArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(3); Assert.Equal(4, result.Length); Assert.False(result[0]); Assert.False(result[1]); Assert.True(result[2]); Assert.True(result[3]); }
[Fact] internal void TestInclusiveUpperBoundFourReturnsCorrectPrimeArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(4); Assert.Equal(5, result.Length); Assert.False(result[0]); Assert.False(result[1]); Assert.True(result[2]); Assert.True(result[3]); Assert.False(result[4]); }
[Fact] internal void TestInclusiveUpperBoundTwentyReturnsCorrectPrimeArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(20); Assert.Equal(21, result.Length); Assert.False(result[0]); Assert.False(result[1]); Assert.True(result[2]); Assert.True(result[3]); Assert.False(result[4]); Assert.True(result[5]); Assert.False(result[6]); Assert.True(result[7]); Assert.False(result[8]); Assert.False(result[9]); Assert.False(result[10]); Assert.True(result[11]); Assert.False(result[12]); Assert.True(result[13]); Assert.False(result[14]); Assert.False(result[15]); Assert.False(result[16]); Assert.True(result[17]); Assert.False(result[18]); Assert.True(result[19]); Assert.False(result[20]); }
[Fact] internal void TestInclusiveUpperBoundFiftyReturnsCorrectNumberOfPrimes() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(50); Assert.Equal(51, result.Length); var primeCount = result.Count(x => x); Assert.Equal(15, primeCount); }
[Fact] internal void TestInclusiveUpperBoundOneHundredReturnsCorrectNumberOfPrimes() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(100); Assert.Equal(101, result.Length); var primeCount = result.Count(x => x); Assert.Equal(25, primeCount); }

    }
}
