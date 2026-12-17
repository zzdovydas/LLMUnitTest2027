using Xunit;

namespace focal.Tests
{
    public class Method_id_180Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumberIsZeroReturnsOne() { double expected = 1; int number = 0; double actual = Method_id_180.GetFactorial(number); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveNumberOneReturnsOne() { double expected = 1; int number = 1; double actual = Method_id_180.GetFactorial(number); Assert.Equal(expected, actual); }
[Fact] public void TestPositiveNumberFiveReturnsFactorial() { double expected = 120; int number = 5; double actual = Method_id_180.GetFactorial(number); Assert.Equal(expected, actual); }
[Fact] public void TestNegativeNumberReturnsOne() { double expected = 1; int number = -5; double actual = Method_id_180.GetFactorial(number); Assert.Equal(expected, actual); }

    }
}
