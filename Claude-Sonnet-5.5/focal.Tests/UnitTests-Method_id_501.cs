using Xunit;

namespace focal.Tests
{
    public class Method_id_501Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAddZeroReturnsOne() { var instance = new Method_id_501(); int result = instance.Add(0); Assert.Equal(1, result); }
[Fact] public void TestAddOneReturnsTwo() { var instance = new Method_id_501(); int result = instance.Add(1); Assert.Equal(2, result); }
[Theory] [InlineData(2, 3)] [InlineData(3, 4)] [InlineData(7, 8)] [InlineData(15, 16)] [InlineData(5, 6)] [InlineData(11, 12)] public void TestAddPositiveNumbersReturnsIncremented(int input, int expected) { var instance = new Method_id_501(); int result = instance.Add(input); Assert.Equal(expected, result); }
[Fact] public void TestAddMinusOneReturnsZero() { var instance = new Method_id_501(); int result = instance.Add(-1); Assert.Equal(0, result); }
[Fact] public void TestAddMinusTwoReturnsMinusOne() { var instance = new Method_id_501(); int result = instance.Add(-2); Assert.Equal(-1, result); }
[Fact] public void TestAddMaxValueReturnsMinValue() { var instance = new Method_id_501(); int result = instance.Add(int.MaxValue); Assert.Equal(int.MinValue, result); }
[Fact] public void TestAddMinValueReturnsMinValuePlusOne() { var instance = new Method_id_501(); int result = instance.Add(int.MinValue); Assert.Equal(int.MinValue + 1, result); }

    }
}
