using Xunit;

namespace focal.Tests
{
    public class Method_id_404Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSwapPositiveValues() { int left = 1; int right = 2; Method_id_404.Swap(ref left, ref right); Assert.Equal(2, left); Assert.Equal(1, right); }
[Fact] public void TestSwapNegativeValues() { int left = -5; int right = -10; Method_id_404.Swap(ref left, ref right); Assert.Equal(-10, left); Assert.Equal(-5, right); }
[Fact] public void TestSwapEqualValues() { int left = 7; int right = 7; Method_id_404.Swap(ref left, ref right); Assert.Equal(7, left); Assert.Equal(7, right); }
[Fact] public void TestSwapZeroAndNonZero() { int left = 0; int right = 42; Method_id_404.Swap(ref left, ref right); Assert.Equal(42, left); Assert.Equal(0, right); }
[Fact] public void TestSwapExtremeValues() { int left = int.MaxValue; int right = int.MinValue; Method_id_404.Swap(ref left, ref right); Assert.Equal(int.MinValue, left); Assert.Equal(int.MaxValue, right); }

    }
}
