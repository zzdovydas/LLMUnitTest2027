using Xunit;

namespace focal.Tests
{
    public class Method_id_404Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSwapWithDifferentValuesSwapsCorrectly() { int a = 5; int b = 10; Method_id_404.Swap(ref a, ref b); Assert.Equal(10, a); Assert.Equal(5, b); }
[Fact] public void TestSwapWithEqualValuesRemainsUnchanged() { int a = 7; int b = 7; Method_id_404.Swap(ref a, ref b); Assert.Equal(7, a); Assert.Equal(7, b); }
[Fact] public void TestSwapWithNegativeValuesSwapsCorrectly() { int a = -3; int b = 12; Method_id_404.Swap(ref a, ref b); Assert.Equal(12, a); Assert.Equal(-3, b); }
[Fact] public void TestSwapWithZeroAndValueSwapsCorrectly() { int a = 0; int b = 42; Method_id_404.Swap(ref a, ref b); Assert.Equal(42, a); Assert.Equal(0, b); }

    }
}
