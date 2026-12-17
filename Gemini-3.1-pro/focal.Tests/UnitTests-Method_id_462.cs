using Xunit;

namespace focal.Tests
{
    public class Method_id_462Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestPositivePalindromeReturnsTrue() { int input = 1221; bool result = Method_id_462.CheckNumber(input); Assert.True(result); }
[Fact] public void TestPositiveNonPalindromeReturnsFalse() { int input = 1234; bool result = Method_id_462.CheckNumber(input); Assert.False(result); }
[Fact] public void TestSingleDigitReturnsTrue() { int input = 7; bool result = Method_id_462.CheckNumber(input); Assert.True(result); }
[Fact] public void TestZeroReturnsTrue() { int input = 0; bool result = Method_id_462.CheckNumber(input); Assert.True(result); }
[Fact] public void TestNegativePalindromeReturnsTrue() { int input = -121; bool result = Method_id_462.CheckNumber(input); Assert.True(result); }
[Fact] public void TestNegativeNonPalindromeReturnsFalse() { int input = -123; bool result = Method_id_462.CheckNumber(input); Assert.False(result); }

    }
}
