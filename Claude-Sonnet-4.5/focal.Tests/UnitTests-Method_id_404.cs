using Xunit;

namespace focal.Tests
{
    public class Method_id_404Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSwapTwoPositiveIntegers() { int left = 5; int right = 10; Method_id_404.Swap(ref left, ref right); Assert.Equal(10, left); Assert.Equal(5, right); }
[Fact] internal void TestSwapTwoNegativeIntegers() { int left = -3; int right = -7; Method_id_404.Swap(ref left, ref right); Assert.Equal(-7, left); Assert.Equal(-3, right); }
[Fact] internal void TestSwapPositiveAndNegativeIntegers() { int left = 15; int right = -20; Method_id_404.Swap(ref left, ref right); Assert.Equal(-20, left); Assert.Equal(15, right); }
[Fact] internal void TestSwapZeroAndPositiveInteger() { int left = 0; int right = 42; Method_id_404.Swap(ref left, ref right); Assert.Equal(42, left); Assert.Equal(0, right); }
[Fact] internal void TestSwapZeroAndNegativeInteger() { int left = 0; int right = -18; Method_id_404.Swap(ref left, ref right); Assert.Equal(-18, left); Assert.Equal(0, right); }
[Fact] internal void TestSwapTwoZeros() { int left = 0; int right = 0; Method_id_404.Swap(ref left, ref right); Assert.Equal(0, left); Assert.Equal(0, right); }
[Fact] internal void TestSwapMaxAndMinIntegerValues() { int left = int.MaxValue; int right = int.MinValue; Method_id_404.Swap(ref left, ref right); Assert.Equal(int.MinValue, left); Assert.Equal(int.MaxValue, right); }
[Fact] internal void TestSwapSameValues() { int left = 100; int right = 100; Method_id_404.Swap(ref left, ref right); Assert.Equal(100, left); Assert.Equal(100, right); }

    }
}
