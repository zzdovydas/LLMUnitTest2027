using Xunit;

namespace focal.Tests
{
    public class Method_id_66Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestYZeroReturnsX() { int x = 5; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(5, result); }
[Fact] public void TestYOneMultipliesByTen() { int x = 5; int y = 1; int result = Method_id_66.computeProduct(x, y); Assert.Equal(50, result); }
[Fact] public void TestYThreeMultipliesByThousand() { int x = 2; int y = 3; int result = Method_id_66.computeProduct(x, y); Assert.Equal(2000, result); }
[Fact] public void TestNegativeYMultipliesByTenOnce() { int x = 4; int y = -2; int result = Method_id_66.computeProduct(x, y); Assert.Equal(40, result); }
[Fact] public void TestXZeroYPositiveReturnsZero() { int x = 0; int y = 4; int result = Method_id_66.computeProduct(x, y); Assert.Equal(0, result); }
[Fact] public void TestNegativeXYTwoReturnsNegativeHundreds() { int x = -3; int y = 2; int result = Method_id_66.computeProduct(x, y); Assert.Equal(-300, result); }

    }
}
