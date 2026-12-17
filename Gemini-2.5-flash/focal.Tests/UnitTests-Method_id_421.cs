using Xunit;

namespace focal.Tests
{
    public class Method_id_421Tests
    {
        // Generated tests will be inserted below.
        [Theory][InlineData('G'), InlineData('g')] public void CharToBitsReturnsTrueFalseForG(char inputChar) { bool[] expected = { true, false }; bool[] actual = Method_id_421.CharToBits(inputChar); Assert.Equal(expected, actual); }
[Theory][InlineData('C'), InlineData('c')] public void CharToBitsReturnsTrueTrueForC(char inputChar) { bool[] expected = { true, true }; bool[] actual = Method_id_421.CharToBits(inputChar); Assert.Equal(expected, actual); }
[Theory][InlineData('T'), InlineData('t')] public void CharToBitsReturnsFalseTrueForT(char inputChar) { bool[] expected = { false, true }; bool[] actual = Method_id_421.CharToBits(inputChar); Assert.Equal(expected, actual); }
[Theory][InlineData('A'), InlineData('a'), InlineData('Z'), InlineData('z'), InlineData('1'), InlineData('$')] public void CharToBitsReturnsFalseFalseForOtherCharacters(char inputChar) { bool[] expected = { false, false }; bool[] actual = Method_id_421.CharToBits(inputChar); Assert.Equal(expected, actual); }

    }
}
