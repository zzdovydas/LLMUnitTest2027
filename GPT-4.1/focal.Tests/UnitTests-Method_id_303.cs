using Xunit;

namespace focal.Tests
{
    public class Method_id_303Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSwapPositiveValues() { var instance = new Method_id_303(); int a = 5; int b = 10; instance.Swap(ref a, ref b); Assert.Equal(10, a); Assert.Equal(5, b); }
[Fact] public void TestSwapNegativeValues() { var instance = new Method_id_303(); int a = -3; int b = -7; instance.Swap(ref a, ref b); Assert.Equal(-7, a); Assert.Equal(-3, b); }
[Fact] public void TestSwapZeroAndPositive() { var instance = new Method_id_303(); int a = 0; int b = 8; instance.Swap(ref a, ref b); Assert.Equal(8, a); Assert.Equal(0, b); }
[Fact] public void TestSwapZeroAndNegative() { var instance = new Method_id_303(); int a = 0; int b = -2; instance.Swap(ref a, ref b); Assert.Equal(-2, a); Assert.Equal(0, b); }
[Fact] public void TestSwapSameReference() { var instance = new Method_id_303(); int a = 42; instance.Swap(ref a, ref a); Assert.Equal(42, a); }

    }
}
