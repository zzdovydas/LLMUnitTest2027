using Xunit;

namespace focal.Tests
{
    public class Method_id_293Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Action act = () => Method_id_293.RemoveDupCharsOp(input); Assert.Throws<NullReferenceException>(act); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithNoDuplicatesReturnsOriginalString() { string input = "abcdef"; string expected = "abcdef"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithDuplicatesReturnsStringWithoutDuplicates() { string input = "aabbccddeeff"; string expected = "abcdef"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithAllSameCharactersReturnsSingleCharacter() { string input = "aaaaaa"; string expected = "a"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }

    }
}
