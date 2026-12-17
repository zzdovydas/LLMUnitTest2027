using Xunit;

namespace focal.Tests
{
    public class Method_id_502Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestMultiplyByZeroReturnsZero() { var instance = new Method_id_502(); var result = instance.Multiply(5, 0); Assert.Equal(0, result); }
[Fact] public void TestZeroTimesNumberReturnsZero() { var instance = new Method_id_502(); var result = instance.Multiply(0, 7); Assert.Equal(0, result); }
[Fact] public void TestMultiplyByOneReturnsFirstNumber() { var instance = new Method_id_502(); var result = instance.Multiply(9, 1); Assert.Equal(9, result); }
[Fact] public void TestMultiplyByEvenNumber() { var instance = new Method_id_502(); var result = instance.Multiply(3, 4); Assert.Equal(12, result); }
[Fact] public void TestMultiplyByOddNumber() { var instance = new Method_id_502(); var result = instance.Multiply(6, 7); Assert.Equal(42, result); }
[Fact] public void TestMultiplyNegativeSecondNumberReturnsZero() { var instance = new Method_id_502(); var result = instance.Multiply(5, -3); Assert.Equal(0, result); }
[Fact] public void TestMultiplyNegativeFirstNumber() { var instance = new Method_id_502(); var result = instance.Multiply(-4, 5); Assert.Equal(-20, result); }
[Theory] [InlineData(2, 3, 6)] [InlineData(10, 10, 100)] [InlineData(1, 15, 15)] [InlineData(12, 0, 0)] public void TestMultiplyVariousValues(int x, int y, int expected) { var instance = new Method_id_502(); var result = instance.Multiply(x, y); Assert.Equal(expected, result); }

    }
}
