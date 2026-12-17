using Xunit;

namespace focal.Tests
{
    public class Method_id_293Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithNoDuplicatesReturnsSameString() { string input = "abcde"; string expected = "abcde"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithDuplicatesRemovesThemCorrectly() { string input = "aabbcde"; string expected = "abcde"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithAllDuplicatesReturnsSingleCharacter() { string input = "aaaaa"; string expected = "a"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithMixedCaseDuplicatesPreservesCase() { string input = "aAbbA"; string expected = "aAb"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestStringWithSpecialCharactersRemovesDuplicates() { string input = "!@#$%^&!"; string expected = "!@#$%^&"; string actual = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<System.NullReferenceException>(() => Method_id_293.RemoveDupCharsOp(input)); }

    }
}
