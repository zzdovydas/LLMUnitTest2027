using Xunit;

namespace focal.Tests
{
    public class Method_id_422Tests
    {
        // Generated tests will be inserted below.
        [Fact] void BitsToCharReturnsCWhenBothInputsAreTrue() { bool a = true; bool b = true; char expected = 'C'; char actual = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, actual); }
[Fact] void BitsToCharReturnsGWhenFirstInputIsTrueAndSecondInputIsFalse() { bool a = true; bool b = false; char expected = 'G'; char actual = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, actual); }
[Fact] void BitsToCharReturnsTWhenFirstInputIsFalseAndSecondInputIsTrue() { bool a = false; bool b = true; char expected = 'T'; char actual = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, actual); }
[Fact] void BitsToCharReturnsAWhenBothInputsAreFalse() { bool a = false; bool b = false; char expected = 'A'; char actual = Method_id_422.BitsToChar(a, b); Assert.Equal(expected, actual); }

    }
}
