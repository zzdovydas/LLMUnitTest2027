using Xunit;

namespace focal.Tests
{
    public class Method_id_66Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestYEqualsZeroReturnsX() { int x = 5; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(5, result); }
[Fact] internal void TestYEqualsOneReturnsXTimesTen() { int x = 5; int y = 1; int result = Method_id_66.computeProduct(x, y); Assert.Equal(50, result); }
[Fact] internal void TestYEqualsTwoReturnsXTimesHundred() { int x = 5; int y = 2; int result = Method_id_66.computeProduct(x, y); Assert.Equal(500, result); }
[Fact] internal void TestYEqualsThreeReturnsXTimesThousand() { int x = 3; int y = 3; int result = Method_id_66.computeProduct(x, y); Assert.Equal(3000, result); }
[Fact] internal void TestXEqualsZeroYEqualsZero() { int x = 0; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(0, result); }
[Fact] internal void TestXEqualsZeroYGreaterThanZero() { int x = 0; int y = 2; int result = Method_id_66.computeProduct(x, y); Assert.Equal(0, result); }
[Fact] internal void TestNegativeXYEqualsZero() { int x = -5; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(-5, result); }
[Fact] internal void TestNegativeXYGreaterThanZero() { int x = -2; int y = 2; int result = Method_id_66.computeProduct(x, y); Assert.Equal(-200, result); }
[Fact] internal void TestLargeYValue() { int x = 1; int y = 5; int result = Method_id_66.computeProduct(x, y); Assert.Equal(100000, result); }
[Fact] internal void TestXEqualsOneYEqualsOne() { int x = 1; int y = 1; int result = Method_id_66.computeProduct(x, y); Assert.Equal(10, result); }

    }
}
