using Xunit;

namespace focal.Tests
{
    public class Method_id_475Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void AppleCountEmptyApplesReturnsZero() { var instance = new Method_id_475(); int result = instance.AppleCount(7, 10, 4, new int[0]); Assert.Equal(0, result); }
[Fact] public void AppleCountAllApplesInsideReturnsCount() { var instance = new Method_id_475(); int result = instance.AppleCount(2, 8, 2, new int[] {1, 2, 3}); Assert.Equal(3, result); }
[Fact] public void AppleCountNoApplesInsideReturnsZero() { var instance = new Method_id_475(); int result = instance.AppleCount(5, 10, 1, new int[] {-10, -9, -8}); Assert.Equal(0, result); }
[Fact] public void AppleCountSomeApplesInsideReturnsCorrectCount() { var instance = new Method_id_475(); int result = instance.AppleCount(7, 11, 5, new int[] {2, 3, -2, 7, -4}); Assert.Equal(2, result); }
[Fact] public void AppleCountApplesOnHouseEdgesIncluded() { var instance = new Method_id_475(); int result = instance.AppleCount(3, 5, 2, new int[] {1, 3}); Assert.Equal(2, result); }

    }
}
