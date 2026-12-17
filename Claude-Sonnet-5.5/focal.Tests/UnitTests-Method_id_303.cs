using Xunit;

namespace focal.Tests
{
    public class Method_id_303Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSwapDifferentValues() { var instance = new Method_id_303(); int a = 1; int b = 2; instance.Swap(ref a, ref b); Assert.Equal(2, a); Assert.Equal(1, b); }
[Fact] public void TestSwapEqualValues() { var instance = new Method_id_303(); int a = 5; int b = 5; instance.Swap(ref a, ref b); Assert.Equal(5, a); Assert.Equal(5, b); }
[Fact] public void TestSwapNegativeAndPositiveValues() { var instance = new Method_id_303(); int a = -10; int b = 20; instance.Swap(ref a, ref b); Assert.Equal(20, a); Assert.Equal(-10, b); }
[Fact] public void TestSwapWithZero() { var instance = new Method_id_303(); int a = 0; int b = 99; instance.Swap(ref a, ref b); Assert.Equal(99, a); Assert.Equal(0, b); }
[Fact] public void TestSwapExtremeValues() { var instance = new Method_id_303(); int a = int.MaxValue; int b = int.MinValue; instance.Swap(ref a, ref b); Assert.Equal(int.MinValue, a); Assert.Equal(int.MaxValue, b); }

    }
}
