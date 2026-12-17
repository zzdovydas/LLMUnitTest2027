using Xunit;

namespace focal.Tests
{
    public class Method_id_291Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestAllUniqueCharactersReturnsSameString() { string input = "abc"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("abc", result); }
[Fact] public void TestAllDuplicateCharactersReturnsEmptyString() { string input = "aabb"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestMoreThanTwoDuplicatesReturnsEmptyString() { string input = "aaa"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestMixedCharactersReturnsOnlyUniqueCharacters() { string input = "aab"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("b", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_291.FindUniqueCharsOp(null)); }

    }
}
