using Xunit;

namespace focal.Tests
{
    public class Method_id_299Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsEmptyString() { var result = Method_id_299.GetFirstLetterCapitalOp(null); Assert.Equal(string.Empty, result); }
[Fact] public void TestEmptyInputReturnsEmptyString() { var result = Method_id_299.GetFirstLetterCapitalOp(""); Assert.Equal(string.Empty, result); }
[Fact] public void TestSingleWordLowerCaseReturnsCapitalizedLetter() { var result = Method_id_299.GetFirstLetterCapitalOp("hello"); Assert.Equal("H", result); }
[Fact] public void TestSingleWordAlreadyUppercaseReturnsSameLetter() { var result = Method_id_299.GetFirstLetterCapitalOp("World"); Assert.Equal("W", result); }
[Fact] public void TestMultipleWordsReturnsCapitalizedFirstLetters() { var result = Method_id_299.GetFirstLetterCapitalOp("hello world test"); Assert.Equal("H W T", result); }
[Fact] public void TestLeadingAndTrailingSpacesAreTrimmed() { var result = Method_id_299.GetFirstLetterCapitalOp("  hello world  "); Assert.Equal("H W", result); }
[Fact] public void TestMultipleSpacesBetweenWords() { var result = Method_id_299.GetFirstLetterCapitalOp("hello   world   test"); Assert.Equal("H    W    T", result); }
[Fact] public void TestWordIsSingleSpace() { var result = Method_id_299.GetFirstLetterCapitalOp(" "); Assert.Equal("", result); }
[Fact] public void TestInputWithOneCharacterEachWord() { var result = Method_id_299.GetFirstLetterCapitalOp("a b c"); Assert.Equal("A B C", result); }
[Fact] public void TestNonAlphabetCharacters() { var result = Method_id_299.GetFirstLetterCapitalOp("123 @#!"); Assert.Equal("1 @", result); }
[Fact] public void TestUnicodeLowercaseLetters() { var result = Method_id_299.GetFirstLetterCapitalOp("éclair gâteau"); Assert.Equal("É G", result); }

    }
}
