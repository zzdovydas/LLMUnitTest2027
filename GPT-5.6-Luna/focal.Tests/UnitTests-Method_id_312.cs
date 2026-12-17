using Xunit;

namespace focal.Tests
{
    public class Method_id_312Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroReturnsZero() { var number = 0; var result = Method_id_312.SumOfDivisors(number); Assert.Equal(0, result); }
[Fact] public void TestNegativeNumberReturnsZero() { var number = -10; var result = Method_id_312.SumOfDivisors(number); Assert.Equal(0, result); }
[Fact] public void TestOneReturnsZero() { var number = 1; var result = Method_id_312.SumOfDivisors(number); Assert.Equal(0, result); }
[Fact] public void TestPrimeNumberReturnsOne() { var number = 7; var result = Method_id_312.SumOfDivisors(number); Assert.Equal(1, result); }
[Fact] public void TestCompositeNumberReturnsProperDivisorSum() { var number = 12; var result = Method_id_312.SumOfDivisors(number); Assert.Equal(16, result); }
[Fact] public void TestPerfectNumberReturnsProperDivisorSum() { var number = 6; var result = Method_id_312.SumOfDivisors(number); Assert.Equal(6, result); }

    }
}
