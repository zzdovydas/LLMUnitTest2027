using Xunit;

namespace focal.Tests
{
    public class Method_id_304Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestFactorialOfZeroReturnsOne() { Method_id_304 instance = new Method_id_304(); int n = 0; int expected = 1; int actual = instance.factorial(n); Assert.Equal(expected, actual); }
[Fact] public void TestFactorialOfOneReturnsOne() { Method_id_304 instance = new Method_id_304(); int n = 1; int expected = 1; int actual = instance.factorial(n); Assert.Equal(expected, actual); }
[Fact] public void TestFactorialOfPositiveNumberReturnsCorrectResult() { Method_id_304 instance = new Method_id_304(); int n = 5; int expected = 120; int actual = instance.factorial(n); Assert.Equal(expected, actual); }

    }
}
