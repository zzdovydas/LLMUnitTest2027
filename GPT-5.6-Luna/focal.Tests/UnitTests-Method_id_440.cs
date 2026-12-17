using Xunit;

namespace focal.Tests
{
    public class Method_id_440Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestReturnsOneWhenBothInputsAreOne() { int first = 1; int second = 1; int result = Method_id_440.GCD(first, second); Assert.Equal(1, result); }
[Fact] void TestReturnsOneWhenFirstInputIsOneAndSecondIsGreater() { int first = 1; int second = 5; int result = Method_id_440.GCD(first, second); Assert.Equal(1, result); }
[Fact] void TestReturnsOneForCoprimeInputs() { int first = 3; int second = 5; int result = Method_id_440.GCD(first, second); Assert.Equal(1, result); }
[Fact] void TestReturnsGreatestCommonDivisorWhenBothInputsAreDivisibleByTwo() { int first = 4; int second = 6; int result = Method_id_440.GCD(first, second); Assert.Equal(2, result); }
[Fact] void TestReturnsGreatestCommonDivisorWhenFirstInputIsGreater() { int first = 9; int second = 6; int result = Method_id_440.GCD(first, second); Assert.Equal(3, result); }
[Fact] void TestReturnsInputWhenBothPositiveInputsAreEqual() { int first = 8; int second = 8; int result = Method_id_440.GCD(first, second); Assert.Equal(8, result); }
[Fact] void TestReturnsOneWhenAnInputIsZero() { int first = 0; int second = 7; int result = Method_id_440.GCD(first, second); Assert.Equal(1, result); }
[Fact] void TestReturnsOneWhenTheSmallerInputIsNegative() { int first = -6; int second = 9; int result = Method_id_440.GCD(first, second); Assert.Equal(1, result); }

    }
}
