using Xunit;

namespace focal.Tests
{
    public class Method_id_418Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestModulaGreaterThanOneAppliesModulo() { Decimal result = Method_id_418.PartialPermutation(5m, 3m, 7m); Assert.Equal(4m, result); }
[Fact] public void TestModulaOneNoModulo() { Decimal result = Method_id_418.PartialPermutation(5m, 3m, 1m); Assert.Equal(60m, result); }
[Fact] public void TestModulaZeroNoModulo() { Decimal result = Method_id_418.PartialPermutation(5m, 2m, 0m); Assert.Equal(20m, result); }
[Fact] public void TestKZeroReturnsOne() { Decimal result = Method_id_418.PartialPermutation(5m, 0m, 10m); Assert.Equal(1m, result); }
[Fact] public void TestKEqualsNReturnsFactorial() { Decimal result = Method_id_418.PartialPermutation(4m, 4m, 0m); Assert.Equal(24m, result); }
[Fact] public void TestNegativeModulaNoModulo() { Decimal result = Method_id_418.PartialPermutation(6m, 2m, -5m); Assert.Equal(30m, result); }
[Fact] public void TestSingleElementWithModulo() { Decimal result = Method_id_418.PartialPermutation(10m, 1m, 3m); Assert.Equal(1m, result); }

    }
}
