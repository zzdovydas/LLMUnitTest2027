using Xunit;

namespace focal.Tests
{
    public class Method_id_303Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSwapPositiveNumbersSwapsCorrectly() { var instance = new Method_id_303(); int p1 = 15; int p2 = 30; instance.Swap(ref p1, ref p2); Assert.Equal(30, p1); Assert.Equal(15, p2); }
[Fact] public void TestSwapNegativeNumbersSwapsCorrectly() { var instance = new Method_id_303(); int p1 = -5; int p2 = -10; instance.Swap(ref p1, ref p2); Assert.Equal(-10, p1); Assert.Equal(-5, p2); }
[Fact] public void TestSwapZeroAndPositiveNumberSwapsCorrectly() { var instance = new Method_id_303(); int p1 = 0; int p2 = 42; instance.Swap(ref p1, ref p2); Assert.Equal(42, p1); Assert.Equal(0, p2); }
[Fact] public void TestSwapSameValuesRemainsSame() { var instance = new Method_id_303(); int p1 = 7; int p2 = 7; instance.Swap(ref p1, ref p2); Assert.Equal(7, p1); Assert.Equal(7, p2); }

    }
}
