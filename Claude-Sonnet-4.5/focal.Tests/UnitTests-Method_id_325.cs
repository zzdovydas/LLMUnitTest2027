using Xunit;

namespace focal.Tests
{
    public class Method_id_325Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestBothParametersZeroReturnsIntMaxValue() { var instance = new Method_id_325(); var result = instance.FindGcd(0, 0); Assert.Equal(int.MaxValue, result); }
[Fact] internal void TestFirstParameterZeroReturnsSecondParameter() { var instance = new Method_id_325(); var result = instance.FindGcd(0, 5); Assert.Equal(5, result); }
[Fact] internal void TestSecondParameterZeroReturnsFirstParameter() { var instance = new Method_id_325(); var result = instance.FindGcd(10, 0); Assert.Equal(10, result); }
[Fact] internal void TestBothPositiveNumbersReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(48, 18); Assert.Equal(6, result); }
[Fact] internal void TestBothPositiveNumbersWithGcdOneReturnOne() { var instance = new Method_id_325(); var result = instance.FindGcd(17, 19); Assert.Equal(1, result); }
[Fact] internal void TestSameNumbersReturnsNumber() { var instance = new Method_id_325(); var result = instance.FindGcd(15, 15); Assert.Equal(15, result); }
[Fact] internal void TestLargeNumbersReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(1071, 462); Assert.Equal(21, result); }
[Fact] internal void TestFirstLargerThanSecondReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(100, 25); Assert.Equal(25, result); }
[Fact] internal void TestSecondLargerThanFirstReturnsGcd() { var instance = new Method_id_325(); var result = instance.FindGcd(25, 100); Assert.Equal(25, result); }
[Fact] internal void TestOneAndAnyNumberReturnsOne() { var instance = new Method_id_325(); var result = instance.FindGcd(1, 100); Assert.Equal(1, result); }
[Fact] internal void TestAnyNumberAndOneReturnsOne() { var instance = new Method_id_325(); var result = instance.FindGcd(100, 1); Assert.Equal(1, result); }

    }
}
