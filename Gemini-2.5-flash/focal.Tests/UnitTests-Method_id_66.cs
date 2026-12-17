using Xunit;

namespace focal.Tests
{
    public class Method_id_66Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYIsZeroReturnsX() { int x = 5; int y = 0; int expected = 5; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestYIsOneReturnsXTimesTen() { int x = 7; int y = 1; int expected = 70; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Theory] [InlineData(3, 2, 300)] [InlineData(2, 3, 2000)] public void TestYIsPositiveGreaterThanOneReturnsXTimesTenRaisedToY(int x, int y, int expected) { int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Theory] [InlineData(8, -1, 80)] [InlineData(10, -5, 100)] public void TestYIsNegativeReturnsXTimesTen(int x, int y, int expected) { int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestXIsZeroYIsZeroReturnsZero() { int x = 0; int y = 0; int expected = 0; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestXIsZeroYIsOneReturnsZero() { int x = 0; int y = 1; int expected = 0; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestXIsZeroYIsPositiveGreaterThanOneReturnsZero() { int x = 0; int y = 2; int expected = 0; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestXIsZeroYIsNegativeReturnsZero() { int x = 0; int y = -5; int expected = 0; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestLargePositiveXAndYOneDoesNotOverflow() { int x = int.MaxValue / 10; int y = 1; int expected = (int)((long)x * 10); int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestLargeNegativeXAndYOneDoesNotOverflow() { int x = int.MinValue / 10; int y = 1; int expected = (int)((long)x * 10); int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }

    }
}
