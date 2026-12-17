using Xunit;

namespace focal.Tests
{
    public class Method_id_66Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ComputeProductWhenYIsZeroReturnsX() { int x = 7; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(x, result); }
[Fact] public void ComputeProductWhenYIsOneReturnsXTimes10() { int x = 5; int y = 1; int result = Method_id_66.computeProduct(x, y); Assert.Equal(x * 10, result); }
[Fact] public void ComputeProductWhenYIsGreaterThanOneReturnsXTimes10PoweredY() { int x = 2; int y = 3; int result = Method_id_66.computeProduct(x, y); Assert.Equal(x * 1000, result); }
[Fact] public void ComputeProductWithNegativeXAndZeroYReturnsNegativeX() { int x = -4; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(x, result); }
[Fact] public void ComputeProductWithNegativeXAndPositiveY() { int x = -3; int y = 2; int result = Method_id_66.computeProduct(x, y); Assert.Equal(x * 100, result); }
[Fact] public void ComputeProductWithZeroXAndPositiveYReturnsZero() { int x = 0; int y = 4; int result = Method_id_66.computeProduct(x, y); Assert.Equal(0, result); }
[Fact] public void ComputeProductWithBothZeroReturnsZero() { int x = 0; int y = 0; int result = Method_id_66.computeProduct(x, y); Assert.Equal(0, result); }

    }
}
