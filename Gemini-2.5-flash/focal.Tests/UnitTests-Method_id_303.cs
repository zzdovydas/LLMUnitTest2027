using Xunit;

namespace focal.Tests
{
    public class Method_id_303Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData(5, 10, 10, 5)] [InlineData(0, 7, 7, 0)] [InlineData(7, 0, 0, 7)] [InlineData(-3, -8, -8, -3)] [InlineData(5, -2, -2, 5)] public void SwapExchangesValuesCorrectly(int p1Initial, int p2Initial, int p1Expected, int p2Expected) { Method_id_303 instance = new Method_id_303(); int p1 = p1Initial; int p2 = p2Initial; instance.Swap(ref p1, ref p2); Assert.Equal(p1Expected, p1); Assert.Equal(p2Expected, p2); }
[Fact] public void SwapHandlesIdenticalValues() { Method_id_303 instance = new Method_id_303(); int p1 = 7; int p2 = 7; instance.Swap(ref p1, ref p2); Assert.Equal(7, p1); Assert.Equal(7, p2); }
[Fact] public void SwapHandlesMaxAndMinIntegerValues() { Method_id_303 instance = new Method_id_303(); int p1 = int.MaxValue; int p2 = int.MinValue; instance.Swap(ref p1, ref p2); Assert.Equal(int.MinValue, p1); Assert.Equal(int.MaxValue, p2); }

    }
}
