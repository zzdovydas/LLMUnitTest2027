using Xunit;

namespace focal.Tests
{
    public class Method_id_430Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNaiveWithBZeroReturnsZero() { var result = Method_id_430.Naive(10, 0); Assert.Equal(0, result); }
[Fact] public void TestNaiveWithBOneReturnsA() { var result = Method_id_430.Naive(7, 1); Assert.Equal(7, result); }
[Fact] public void TestNaiveWithBEvenReturnsCorrectResult() { var result = Method_id_430.Naive(3, 4); Assert.Equal(12, result); }
[Fact] public void TestNaiveWithBOddReturnsCorrectResult() { var result = Method_id_430.Naive(5, 3); Assert.Equal(15, result); }
[Fact] public void TestNaiveWithNegativeA() { var result = Method_id_430.Naive(-2, 5); Assert.Equal(-10, result); }
[Fact] public void TestNaiveWithNegativeB() { var result = Method_id_430.Naive(2, -3); Assert.Equal(-6, result); }
[Fact] public void TestNaiveWithBothNegative() { var result = Method_id_430.Naive(-2, -4); Assert.Equal(8, result); }
[Fact] public void TestNaiveWithLargeNumbers() { var result = Method_id_430.Naive(1000000, 3); Assert.Equal(3000000, result); }

    }
}
