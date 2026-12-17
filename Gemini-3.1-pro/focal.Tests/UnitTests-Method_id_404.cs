using Xunit;

namespace focal.Tests
{
    public class Method_id_404Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSwapPositiveIntegers() { int left = 5; int right = 10; Method_id_404.Swap(ref left, ref right); Assert.Equal(10, left); Assert.Equal(5, right); }
[Fact] public void TestSwapNegativeAndPositiveIntegers() { int left = -15; int right = 20; Method_id_404.Swap(ref left, ref right); Assert.Equal(20, left); Assert.Equal(-15, right); }
[Fact] public void TestSwapExtremeValues() { int left = 2147483647; int right = -2147483648; Method_id_404.Swap(ref left, ref right); Assert.Equal(-2147483648, left); Assert.Equal(2147483647, right); }
[Fact] public void TestSwapIdenticalIntegers() { int left = 7; int right = 7; Method_id_404.Swap(ref left, ref right); Assert.Equal(7, left); Assert.Equal(7, right); }

    }
}
