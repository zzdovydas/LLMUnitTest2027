using Xunit;

namespace focal.Tests
{
    public class Method_id_503Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNegativeOneReturnsEmptyArray() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(-1); Assert.Empty(result); }
[Fact] public void TestLessThanNegativeOneThrowsOverflowException() { var sut = new Method_id_503(); Assert.Throws<OverflowException>(() => sut.FindPrimesUpTo(-2)); }
[Fact] public void TestZeroReturnsSingleFalse() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(0); Assert.Equal(new bool[] { false }, result); }
[Fact] public void TestOneReturnsTwoFalseValues() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(1); Assert.Equal(new bool[] { false, false }, result); }
[Fact] public void TestTwoMarksTwoAsPrime() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(2); Assert.Equal(new bool[] { false, false, true }, result); }
[Fact] public void TestThreeMarksTwoAndThreeAsPrime() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(3); Assert.Equal(new bool[] { false, false, true, true }, result); }
[Fact] public void TestTenReturnsCorrectPrimes() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(10); var expected = new bool[] { false, false, true, true, false, true, false, true, false, false, false }; Assert.Equal(expected, result); }
[Fact] public void TestThirtyReturnsCorrectPrimes() { var sut = new Method_id_503(); var result = sut.FindPrimesUpTo(30); var primes = new List<int> { 2, 3, 5, 7, 11, 13, 17, 19, 23, 29 }; Assert.Equal(31, result.Length); for (var i = 0; i < result.Length; i++) { Assert.Equal(primes.Contains(i), result[i]); } }

    }
}
