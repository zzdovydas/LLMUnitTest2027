using Xunit;

namespace focal.Tests
{
    public class Method_id_501Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestAddZeroReturnsOne() { var instance = new Method_id_501(); int result = instance.Add(0); Assert.Equal(1, result); }
[Fact] public void TestAddPositiveOddNumberReturnsEven() { var instance = new Method_id_501(); int result = instance.Add(5); Assert.Equal(6, result); }
[Fact] public void TestAddPositiveEvenNumberReturnsOdd() { var instance = new Method_id_501(); int result = instance.Add(12); Assert.Equal(13, result); }
[Fact] public void TestAddNegativeNumberReturnsCorrectResult() { var instance = new Method_id_501(); int result = instance.Add(-1); Assert.Equal(0, result); }
[Fact] public void TestAddNegativeEvenNumberReturnsCorrectResult() { var instance = new Method_id_501(); int result = instance.Add(-4); Assert.Equal(-3, result); }
[Fact] public void TestAddMaxValueReturnsMinValue() { var instance = new Method_id_501(); int result = instance.Add(int.MaxValue); Assert.Equal(int.MinValue, result); }

    }
}
