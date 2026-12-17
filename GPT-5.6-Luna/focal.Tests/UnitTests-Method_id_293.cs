using Xunit;

namespace focal.Tests
{
    public class Method_id_293Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsEmptyString() { string input = string.Empty; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal(string.Empty, result); }
[Fact] void TestInputWithAllUniqueCharactersPreservesOrder() { string input = "abcdef"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("abcdef", result); }
[Fact] void TestDuplicateCharactersAreRemovedAndFirstOccurrencesPreserved() { string input = "banana"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("ban", result); }
[Fact] void TestRepeatedCharacterIsReturnedOnlyOnce() { string input = "aaaaaa"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("a", result); }
[Fact] void TestCaseWhitespaceAndUnicodeCharactersAreHandledDistinctly() { string input = "Aa A😀😀a"; string result = Method_id_293.RemoveDupCharsOp(input); Assert.Equal("Aa 😀", result); }
[Fact] void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_293.RemoveDupCharsOp(input)); }

    }
}
