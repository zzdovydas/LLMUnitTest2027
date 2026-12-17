using Xunit;

namespace focal.Tests
{
    public class Method_id_303Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestSwapsDistinctValues() { var sut = new Method_id_303(); int first = 12; int second = -7; sut.Swap(ref first, ref second); Assert.Equal(-7, first); Assert.Equal(12, second); }
[Fact] void TestSwapsEqualValues() { var sut = new Method_id_303(); int first = 42; int second = 42; sut.Swap(ref first, ref second); Assert.Equal(42, first); Assert.Equal(42, second); }
[Fact] void TestSwapsMinimumAndMaximumIntegers() { var sut = new Method_id_303(); int first = int.MinValue; int second = int.MaxValue; sut.Swap(ref first, ref second); Assert.Equal(int.MaxValue, first); Assert.Equal(int.MinValue, second); }

    }
}
