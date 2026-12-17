using Xunit;

namespace focal.Tests
{
    public class Method_id_404Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SwapPositiveNumbers() { int left = 5; int right = 10; Method_id_404.Swap(ref left, ref right); Assert.Equal(10, left); Assert.Equal(5, right); }
[Fact] public void SwapNegativeNumbers() { int left = -5; int right = -10; Method_id_404.Swap(ref left, ref right); Assert.Equal(-10, left); Assert.Equal(-5, right); }
[Fact] public void SwapZeroAndPositive() { int left = 0; int right = 7; Method_id_404.Swap(ref left, ref right); Assert.Equal(7, left); Assert.Equal(0, right); }
[Fact] public void SwapPositiveAndZero() { int left = 7; int right = 0; Method_id_404.Swap(ref left, ref right); Assert.Equal(0, left); Assert.Equal(7, right); }
[Fact] public void SwapEqualNumbers() { int left = 8; int right = 8; Method_id_404.Swap(ref left, ref right); Assert.Equal(8, left); Assert.Equal(8, right); }
[Fact] public void SwapPositiveAndNegative() { int left = 10; int right = -3; Method_id_404.Swap(ref left, ref right); Assert.Equal(-3, left); Assert.Equal(10, right); }
[Fact] public void SwapNegativeAndPositive() { int left = -3; int right = 10; Method_id_404.Swap(ref left, ref right); Assert.Equal(10, left); Assert.Equal(-3, right); }

    }
}
