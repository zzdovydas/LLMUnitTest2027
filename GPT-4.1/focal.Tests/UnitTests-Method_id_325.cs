using Xunit;

namespace focal.Tests
{
    public class Method_id_325Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void FindGcd_BothZero_ReturnsIntMaxValue() { var instance = new Method_id_325(); var result = instance.FindGcd(0, 0); Assert.Equal(int.MaxValue, result); }
[Fact] public void FindGcd_AZero_BNonZero_ReturnsB() { var instance = new Method_id_325(); var result = instance.FindGcd(0, 17); Assert.Equal(17, result); }
[Fact] public void FindGcd_ANonZero_BZero_ReturnsA() { var instance = new Method_id_325(); var result = instance.FindGcd(15, 0); Assert.Equal(15, result); }
[Fact] public void FindGcd_PositiveNumbers_ReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(54, 24); Assert.Equal(6, result); }
[Fact] public void FindGcd_NegativeNumbers_ReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(-27, -36); Assert.Equal(-9, result); }
[Fact] public void FindGcd_PositiveAndNegativeNumbers_ReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(27, -36); Assert.Equal(-9, result); }
[Fact] public void FindGcd_TwoEqualNonZeroNumbers_ReturnsThatNumber() { var instance = new Method_id_325(); var result = instance.FindGcd(8, 8); Assert.Equal(8, result); }

    }
}
