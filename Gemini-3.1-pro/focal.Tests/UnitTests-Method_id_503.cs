using Xunit;

namespace focal.Tests
{
    public class Method_id_503Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeUpperBoundReturnsEmptyArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(-1); Assert.Empty(result); }
[Fact] public void TestInclusiveUpperBoundZeroReturnsArrayOfLengthOne() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(0); Assert.Single(result); Assert.False(result[0]); }
[Fact] public void TestInclusiveUpperBoundOneReturnsExpectedArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(1); Assert.Equal(2, result.Length); Assert.False(result[0]); Assert.False(result[1]); }
[Fact] public void TestInclusiveUpperBoundTwoReturnsExpectedArray() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(2); Assert.Equal(3, result.Length); Assert.False(result[0]); Assert.False(result[1]); Assert.True(result[2]); }
[Fact] public void TestInclusiveUpperBoundFourLeavesFourAsTrue() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(4); Assert.Equal(5, result.Length); Assert.True(result[4]); }
[Fact] public void TestInclusiveUpperBoundTenReturnsExpectedPrimes() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(10); bool[] expected = new bool[] { false, false, true, true, false, true, false, true, false, false, false }; Assert.Equal(expected, result); }
[Fact] public void TestInclusiveUpperBoundTwentyHitsNonPrimeCondition() { var instance = new Method_id_503(); var result = instance.FindPrimesUpTo(20); Assert.Equal(21, result.Length); Assert.False(result[4]); Assert.True(result[19]); }

    }
}
