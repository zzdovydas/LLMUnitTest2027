using Xunit;

namespace focal.Tests
{
    public class Method_id_304Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFactorialOfZeroReturnsOne() { var instance = new Method_id_304(); int result = instance.factorial(0); Assert.Equal(1, result); }
[Fact] public void TestFactorialOfOneReturnsOne() { var instance = new Method_id_304(); int result = instance.factorial(1); Assert.Equal(1, result); }
[Fact] public void TestFactorialOfTwoReturnsTwo() { var instance = new Method_id_304(); int result = instance.factorial(2); Assert.Equal(2, result); }
[Fact] public void TestFactorialOfThreeReturnsSix() { var instance = new Method_id_304(); int result = instance.factorial(3); Assert.Equal(6, result); }
[Fact] public void TestFactorialOfFourReturnsTwentyFour() { var instance = new Method_id_304(); int result = instance.factorial(4); Assert.Equal(24, result); }
[Fact] public void TestFactorialOfFiveReturnsOneTwenty() { var instance = new Method_id_304(); int result = instance.factorial(5); Assert.Equal(120, result); }
[Fact] public void TestFactorialOfTenReturnsCorrectValue() { var instance = new Method_id_304(); int result = instance.factorial(10); Assert.Equal(3628800, result); }

    }
}
