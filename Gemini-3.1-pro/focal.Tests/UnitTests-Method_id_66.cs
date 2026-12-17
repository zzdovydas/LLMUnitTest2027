using Xunit;

namespace focal.Tests
{
    public class Method_id_66Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYIsZeroReturnsX() { int x = 5; int y = 0; int expected = 5; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestYIsOneReturnsXTimesTen() { int x = 5; int y = 1; int expected = 50; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestYIsGreaterThanOneReturnsExpected() { int x = 5; int y = 3; int expected = 5000; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }
[Fact] public void TestYIsNegativeReturnsXTimesTen() { int x = 5; int y = -2; int expected = 50; int actual = Method_id_66.computeProduct(x, y); Assert.Equal(expected, actual); }

    }
}
