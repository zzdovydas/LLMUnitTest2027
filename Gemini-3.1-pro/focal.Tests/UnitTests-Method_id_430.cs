using Xunit;

namespace focal.Tests
{
    public class Method_id_430Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNaiveWhenBIsZeroReturnsZero() { long a = 5; long b = 0; long result = Method_id_430.Naive(a, b); Assert.Equal(0, result); }
[Fact] public void TestNaiveWhenBIsOneReturnsA() { long a = 5; long b = 1; long result = Method_id_430.Naive(a, b); Assert.Equal(5, result); }
[Fact] public void TestNaiveWhenBIsEvenReturnsCorrectResult() { long a = 5; long b = 4; long result = Method_id_430.Naive(a, b); Assert.Equal(20, result); }
[Fact] public void TestNaiveWhenBIsOddReturnsCorrectResult() { long a = 7; long b = 3; long result = Method_id_430.Naive(a, b); Assert.Equal(21, result); }
[Fact] public void TestNaiveWithNegativeAReturnsCorrectResult() { long a = -6; long b = 3; long result = Method_id_430.Naive(a, b); Assert.Equal(-18, result); }

    }
}
