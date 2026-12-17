using Xunit;

namespace focal.Tests
{
    public class Method_id_180Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestZeroInputReturnsOne() { int input = 0; double result = Method_id_180.GetFactorial(input); Assert.Equal(1, result); }
[Fact] public void TestOneInputReturnsOne() { int input = 1; double result = Method_id_180.GetFactorial(input); Assert.Equal(1, result); }
[Fact] public void TestPositiveInputReturnsFactorial() { int input = 5; double result = Method_id_180.GetFactorial(input); Assert.Equal(120, result); }
[Fact] public void TestNegativeInputReturnsOne() { int input = -5; double result = Method_id_180.GetFactorial(input); Assert.Equal(1, result); }

    }
}
