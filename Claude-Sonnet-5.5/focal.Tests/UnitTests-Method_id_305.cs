using Xunit;

namespace focal.Tests
{
    public class Method_id_305Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGenerateFibZeroReturnsOne() { var instance = new Method_id_305(); int result = instance.GenerateFib(0); Assert.Equal(1, result); }
[Fact] public void TestGenerateFibOneReturnsOne() { var instance = new Method_id_305(); int result = instance.GenerateFib(1); Assert.Equal(1, result); }
[Fact] public void TestGenerateFibTwoReturnsTwo() { var instance = new Method_id_305(); int result = instance.GenerateFib(2); Assert.Equal(2, result); }
[Theory] [InlineData(3, 3)] [InlineData(4, 5)] [InlineData(5, 8)] [InlineData(6, 13)] [InlineData(10, 89)] public void TestGenerateFibRecursiveCasesReturnExpected(int n, int expected) { var instance = new Method_id_305(); int result = instance.GenerateFib(n); Assert.Equal(expected, result); }

    }
}
