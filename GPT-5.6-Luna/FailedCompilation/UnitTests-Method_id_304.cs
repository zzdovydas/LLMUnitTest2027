using Xunit;

namespace focal.Tests
{
    public class Method_id_304Tests
    {
        // Generated tests will be inserted below.
        class MethodId304Tests { [Fact] void FactorialZeroReturnsOne() { var sut = new Method_id_304(); var result = sut.factorial(0); Assert.Equal(1, result); } [Fact] void FactorialPositiveNumberReturnsExpectedValue() { var sut = new Method_id_304(); var result = sut.factorial(5); Assert.Equal(120, result); } }

    }
}
