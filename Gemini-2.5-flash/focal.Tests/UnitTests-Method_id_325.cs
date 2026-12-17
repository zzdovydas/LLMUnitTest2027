using Xunit;

namespace focal.Tests
{
    public class Method_id_325Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFindGcdBothZeroReturnsMaxValue() { Method_id_325 instance = new Method_id_325(); int a = 0; int b = 0; int result = instance.FindGcd(a, b); Assert.Equal(int.MaxValue, result); }
[Theory] [InlineData(0, 5, 5)] [InlineData(5, 0, 5)] [InlineData(0, -5, -5)] [InlineData(-5, 0, -5)] public void TestFindGcdOneZeroReturnsOtherValue(int a, int b, int expected) { Method_id_325 instance = new Method_id_325(); int result = instance.FindGcd(a, b); Assert.Equal(expected, result); }
[Theory] [InlineData(10, 5, 5)] [InlineData(5, 10, 5)] [InlineData(48, 18, 6)] [InlineData(18, 48, 6)] [InlineData(7, 5, 1)] [InlineData(1, 1, 1)] [InlineData(1, 10, 1)] [InlineData(10, 1, 1)] [InlineData(int.MaxValue, 1, 1)] [InlineData(int.MaxValue, int.MaxValue, int.MaxValue)] public void TestFindGcdPositiveInputs(int a, int b, int expected) { Method_id_325 instance = new Method_id_325(); int result = instance.FindGcd(a, b); Assert.Equal(expected, result); }
[Theory] [InlineData(-10, 5, 5)] [InlineData(10, -5, -5)] [InlineData(-10, -5, -5)] [InlineData(48, -18, -6)] [InlineData(-48, 18, 6)] [InlineData(-48, -18, -6)] [InlineData(int.MinValue, 1, 1)] [InlineData(1, int.MinValue, 1)] [InlineData(int.MinValue, int.MinValue, int.MinValue)] public void TestFindGcdWithNegativeInputs(int a, int b, int expected) { Method_id_325 instance = new Method_id_325(); int result = instance.FindGcd(a, b); Assert.Equal(expected, result); }

    }
}
