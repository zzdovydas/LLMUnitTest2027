using Xunit;

namespace focal.Tests
{
    public class Method_id_452Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void CommonWithIdenticalStringsReturnsAllUniqueCharacters() { var result = Method_id_452.common("abc", "abc"); Assert.Equal("abc", string.Concat(result.OrderBy(c => c))); }
[Fact] public void CommonWithNoCommonCharactersReturnsEmptyString() { var result = Method_id_452.common("abc", "def"); Assert.Equal("", result); }
[Fact] public void CommonWithEmptyFirstStringReturnsEmptyString() { var result = Method_id_452.common("", "abc"); Assert.Equal("", result); }
[Fact] public void CommonWithEmptySecondStringReturnsEmptyString() { var result = Method_id_452.common("abc", ""); Assert.Equal("", result); }
[Fact] public void CommonWithCaseSensitiveCharactersTreatsDifferently() { var result = Method_id_452.common("abc", "ABC"); Assert.Equal("", result); }
[Fact] public void CommonWithDuplicateCharactersInInputsReturnsUniqueCommonCharacters() { var result = Method_id_452.common("aabbcc", "bccbbaa"); Assert.Equal("abc", string.Concat(result.OrderBy(c => c))); }
[Fact] public void CommonWithPartialOverlapReturnsOnlyCommonUniqueCharacters() { var result = Method_id_452.common("abcdef", "defxyz"); Assert.Equal("def", string.Concat(result.OrderBy(c => c))); }
[Fact] public void CommonWithSpecialCharactersHandlesCorrectly() { var result = Method_id_452.common("!@#$", "$%^&"); Assert.Equal("$", result); }

    }
}
