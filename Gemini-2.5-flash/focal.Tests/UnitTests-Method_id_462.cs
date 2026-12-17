using Xunit;

namespace focal.Tests
{
    public class Method_id_462Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CheckNumberReturnsTrueForPositivePalindrome() { int number = 121; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsFalseForPositiveNonPalindrome() { int number = 123; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsTrueForSingleDigitNumber() { int number = 7; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsTrueForZero() { int number = 0; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsFalseForPositiveNumberEndingInZeroNotPalindrome() { int number = 10; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsTrueForNegativePalindrome() { int number = -121; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsFalseForNegativeNonPalindrome() { int number = -123; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }
[Fact] public void CheckNumberReturnsTrueForSingleNegativeDigit() { int number = -5; bool result = Method_id_462.CheckNumber(number); Assert.True(result); }
[Fact] public void CheckNumberReturnsFalseForNegativeNumberEndingInZeroNotPalindrome() { int number = -10; bool result = Method_id_462.CheckNumber(number); Assert.False(result); }

    }
}
