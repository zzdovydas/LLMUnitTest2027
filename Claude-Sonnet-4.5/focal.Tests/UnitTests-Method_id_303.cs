using Xunit;

namespace focal.Tests
{
    public class Method_id_303Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSwapTwoIntegers() { Method_id_303 instance = new Method_id_303(); int p1 = 5; int p2 = 10; instance.Swap(ref p1, ref p2); Assert.Equal(10, p1); Assert.Equal(5, p2); }
[Fact] internal void TestSwapWithZeroValues() { Method_id_303 instance = new Method_id_303(); int p1 = 0; int p2 = 0; instance.Swap(ref p1, ref p2); Assert.Equal(0, p1); Assert.Equal(0, p2); }
[Fact] internal void TestSwapWithNegativeNumbers() { Method_id_303 instance = new Method_id_303(); int p1 = -5; int p2 = -10; instance.Swap(ref p1, ref p2); Assert.Equal(-10, p1); Assert.Equal(-5, p2); }
[Fact] internal void TestSwapWithPositiveAndNegative() { Method_id_303 instance = new Method_id_303(); int p1 = 15; int p2 = -20; instance.Swap(ref p1, ref p2); Assert.Equal(-20, p1); Assert.Equal(15, p2); }
[Fact] internal void TestSwapWithMaxAndMinValues() { Method_id_303 instance = new Method_id_303(); int p1 = int.MaxValue; int p2 = int.MinValue; instance.Swap(ref p1, ref p2); Assert.Equal(int.MinValue, p1); Assert.Equal(int.MaxValue, p2); }
[Fact] internal void TestSwapWithSameValue() { Method_id_303 instance = new Method_id_303(); int p1 = 42; int p2 = 42; instance.Swap(ref p1, ref p2); Assert.Equal(42, p1); Assert.Equal(42, p2); }

    }
}
