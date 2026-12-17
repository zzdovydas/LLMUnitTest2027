using Xunit;

namespace focal.Tests
{
    public class Method_id_404Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestSwapExchangesDifferentValues() { int left = 7; int right = -3; Method_id_404.Swap(ref left, ref right); Assert.Equal(-3, left); Assert.Equal(7, right); }
[Fact] void TestSwapExchangesIntegerBoundaryValues() { int left = int.MinValue; int right = int.MaxValue; Method_id_404.Swap(ref left, ref right); Assert.Equal(int.MaxValue, left); Assert.Equal(int.MinValue, right); }
[Fact] void TestSwapLeavesEqualValuesUnchanged() { int left = 42; int right = 42; Method_id_404.Swap(ref left, ref right); Assert.Equal(42, left); Assert.Equal(42, right); }

    }
}
