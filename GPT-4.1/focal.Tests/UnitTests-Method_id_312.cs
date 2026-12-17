using Xunit;

namespace focal.Tests
{
    public class Method_id_312Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberOneReturnsZero() {
    var result = Method_id_312.SumOfDivisors(1);
    Assert.Equal(0, result);
}
[Fact] public void TestPrimeNumberReturnsOne() {
    var result = Method_id_312.SumOfDivisors(7);
    Assert.Equal(1, result);
}
[Fact] public void TestPerfectNumberReturnsOriginal() {
    var result = Method_id_312.SumOfDivisors(6);
    Assert.Equal(6, result);
}
[Fact] public void TestCompositeNumberReturnsCorrectSum() {
    var result = Method_id_312.SumOfDivisors(8);
    Assert.Equal(7, result);
}
[Fact] public void TestLargeNumberReturnsCorrectSum() {
    var result = Method_id_312.SumOfDivisors(28);
    Assert.Equal(28, result);
}

    }
}
