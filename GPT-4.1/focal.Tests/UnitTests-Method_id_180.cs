using Xunit;

namespace focal.Tests
{
    public class Method_id_180Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetFactorialOfZeroReturnsOne() {
    var result = Method_id_180.GetFactorial(0);
    Assert.Equal(1, result);
}
[Fact] public void TestGetFactorialOfOneReturnsOne() {
    var result = Method_id_180.GetFactorial(1);
    Assert.Equal(1, result);
}
[Fact] public void TestGetFactorialOfFiveReturnsOneTwenty() {
    var result = Method_id_180.GetFactorial(5);
    Assert.Equal(120, result);
}
[Fact] public void TestGetFactorialOfNegativeNumberReturnsOne() {
    var result = Method_id_180.GetFactorial(-3);
    Assert.Equal(1, result);
}
[Fact] public void TestGetFactorialOfLargeNumber() {
    var result = Method_id_180.GetFactorial(10);
    Assert.Equal(3628800, result);
}

    }
}
