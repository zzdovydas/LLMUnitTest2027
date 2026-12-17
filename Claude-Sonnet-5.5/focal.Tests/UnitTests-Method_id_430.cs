using Xunit;

namespace focal.Tests
{
    public class Method_id_430Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestBZeroReturnsZero() { long a = 5; long b = 0; long result = Method_id_430.Naive(a, b); Assert.Equal(0, result); }
[Fact] public void TestBOneReturnsA() { long a = 7; long b = 1; long result = Method_id_430.Naive(a, b); Assert.Equal(7, result); }
[Fact] public void TestBEvenReturnsProduct() { long a = 3; long b = 4; long result = Method_id_430.Naive(a, b); Assert.Equal(12, result); }
[Fact] public void TestBOddReturnsProduct() { long a = 3; long b = 5; long result = Method_id_430.Naive(a, b); Assert.Equal(15, result); }
[Fact] public void TestAZeroReturnsZero() { long a = 0; long b = 9; long result = Method_id_430.Naive(a, b); Assert.Equal(0, result); }
[Fact] public void TestNegativeAReturnsNegativeProduct() { long a = -4; long b = 6; long result = Method_id_430.Naive(a, b); Assert.Equal(-24, result); }
[Theory] [InlineData(2, 2, 4)] [InlineData(2, 3, 6)] [InlineData(10, 7, 70)] [InlineData(1, 100, 100)] public void TestVariousInputsReturnExpectedProduct(long a, long b, long expected) { long result = Method_id_430.Naive(a, b); Assert.Equal(expected, result); }

    }
}
