using Xunit;

namespace focal.Tests
{
    public class Method_id_299Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestNullInputReturnsEmptyString() { string result = Method_id_299.GetFirstLetterCapitalOp(null); Assert.Equal(string.Empty, result); }
[Fact] internal void TestEmptyStringReturnsEmptyString() { string result = Method_id_299.GetFirstLetterCapitalOp(string.Empty); Assert.Equal(string.Empty, result); }
[Fact] internal void TestWhitespaceOnlyReturnsEmptyString() { string result = Method_id_299.GetFirstLetterCapitalOp("   "); Assert.Equal(string.Empty, result); }
[Fact] internal void TestSingleWordReturnsCapitalizedWord() { string result = Method_id_299.GetFirstLetterCapitalOp("hello"); Assert.Equal("Hello", result); }
[Fact] internal void TestMultipleWordsReturnsEachWordCapitalized() { string result = Method_id_299.GetFirstLetterCapitalOp("hello world test"); Assert.Equal("Hello World Test", result); }
[Fact] internal void TestAlreadyCapitalizedWordsRemainsCapitalized() { string result = Method_id_299.GetFirstLetterCapitalOp("Hello World"); Assert.Equal("Hello World", result); }
[Fact] internal void TestMixedCaseWordsCapitalizesFirstLetter() { string result = Method_id_299.GetFirstLetterCapitalOp("hELLo wORLd"); Assert.Equal("HELLO WORLD", result); }
[Fact] internal void TestSingleCharacterWordReturnsCapitalized() { string result = Method_id_299.GetFirstLetterCapitalOp("a"); Assert.Equal("A", result); }
[Fact] internal void TestMultipleSingleCharacterWords() { string result = Method_id_299.GetFirstLetterCapitalOp("a b c"); Assert.Equal("A B C", result); }
[Fact] internal void TestLeadingAndTrailingSpaces() { string result = Method_id_299.GetFirstLetterCapitalOp("  hello world  "); Assert.Equal("Hello World", result); }
[Fact] internal void TestMultipleSpacesBetweenWords() { string result = Method_id_299.GetFirstLetterCapitalOp("hello  world"); Assert.Equal("Hello  World", result); }
[Fact] internal void TestEmptyStringsBetweenSpaces() { string result = Method_id_299.GetFirstLetterCapitalOp("hello   world"); Assert.Equal("Hello    World", result); }

    }
}
