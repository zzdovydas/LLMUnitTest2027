using Xunit;

namespace focal.Tests
{
    public class Method_id_179Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetMiddleCharForNullStringThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_179.GetMiddleChar(input)); }
[Fact] public void TestGetMiddleCharForEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestGetMiddleCharForSingleCharacterStringReturnsThatCharacter() { string input = "a"; string expected = "a"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestGetMiddleCharForOddLengthStringReturnsMiddleCharacter() { string input = "abcde"; string expected = "c"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestGetMiddleCharForTwoCharacterStringReturnsSecondCharacter() { string input = "ab"; string expected = "b"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestGetMiddleCharForFourCharacterStringReturnsTwoMiddleCharacters() { string input = "abcd"; string expected = "bc"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestGetMiddleCharForSixCharacterStringReturnsTwoMiddleCharacters() { string input = "abcdef"; string expected = "cd"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }

    }
}
