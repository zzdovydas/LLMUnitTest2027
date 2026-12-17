using Xunit;

namespace focal.Tests
{
    public class Method_id_344Tests
    {
        // Generated tests will be inserted below.
        [Fact] void EmptyInputReturnsZero() { var number = string.Empty; var result = Method_id_344.GetSum(number); Assert.Equal(0, result); }
[Fact] void CalculatesDoubledAndUnmodifiedDigits() { var number = "12"; var result = Method_id_344.GetSum(number); Assert.Equal(4, result); }
[Fact] void SubtractsNineWhenDoubledDigitExceedsNine() { var number = "59"; var result = Method_id_344.GetSum(number); Assert.Equal(10, result); }
[Fact] void CalculatesSumForOddLengthInput() { var number = "123"; var result = Method_id_344.GetSum(number); Assert.Equal(8, result); }
[Fact] void HandlesNonDigitCharactersUsingCharacterValue() { var number = "a"; var result = Method_id_344.GetSum(number); Assert.Equal(40, result); }
[Fact] void NullInputThrowsNullReferenceException() { string number = null; System.Action action = () => Method_id_344.GetSum(number); var exception = Assert.Throws<System.NullReferenceException>(action); Assert.NotNull(exception); }

    }
}
