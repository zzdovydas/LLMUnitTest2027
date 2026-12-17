using Xunit;

namespace focal.Tests
{
    public class Method_id_430Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNaiveWithBothParametersZeroReturnsZero() { long a = 0; long b = 0; long result = Method_id_430.Naive(a, b); Assert.Equal(0, result); }
[Fact] public void TestNaiveWithBEqualToZeroReturnsZero() { long a = 5; long b = 0; long result = Method_id_430.Naive(a, b); Assert.Equal(0, result); }
[Fact] public void TestNaiveWithBEqualToOneReturnsA() { long a = 7; long b = 1; long result = Method_id_430.Naive(a, b); Assert.Equal(7, result); }
[Fact] public void TestNaiveWithEvenBReturnsCorrectResult() { long a = 3; long b = 4; long result = Method_id_430.Naive(a, b); Assert.Equal(12, result); }
[Fact] public void TestNaiveWithOddBReturnsCorrectResult() { long a = 3; long b = 5; long result = Method_id_430.Naive(a, b); Assert.Equal(15, result); }
[Fact] public void TestNaiveWithBEqualToTwoReturnsCorrectResult() { long a = 6; long b = 2; long result = Method_id_430.Naive(a, b); Assert.Equal(12, result); }
[Fact] public void TestNaiveWithBEqualToThreeReturnsCorrectResult() { long a = 4; long b = 3; long result = Method_id_430.Naive(a, b); Assert.Equal(12, result); }
[Fact] public void TestNaiveWithLargeEvenBReturnsCorrectResult() { long a = 2; long b = 8; long result = Method_id_430.Naive(a, b); Assert.Equal(16, result); }
[Fact] public void TestNaiveWithLargeOddBReturnsCorrectResult() { long a = 2; long b = 9; long result = Method_id_430.Naive(a, b); Assert.Equal(18, result); }
[Fact] public void TestNaiveWithNegativeAAndPositiveBReturnsCorrectResult() { long a = -5; long b = 3; long result = Method_id_430.Naive(a, b); Assert.Equal(-15, result); }
[Fact] public void TestNaiveWithPositiveAAndNegativeBReturnsCorrectResult() { long a = 5; long b = -3; long result = Method_id_430.Naive(a, b); Assert.Equal(-15, result); }
[Fact] public void TestNaiveWithBothNegativeReturnsCorrectResult() { long a = -5; long b = -4; long result = Method_id_430.Naive(a, b); Assert.Equal(20, result); }
[Fact] public void TestNaiveWithAEqualToZeroAndBGreaterThanZeroReturnsZero() { long a = 0; long b = 10; long result = Method_id_430.Naive(a, b); Assert.Equal(0, result); }

    }
}
