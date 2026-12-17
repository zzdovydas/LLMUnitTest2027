using Xunit;

namespace focal.Tests
{
    public class Method_id_449Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void CheckIfAnagramReturnsTrueForAnagrams()
{
    string first = "listen";
    string second = "silent";

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.True(result);
}
[Fact]
void CheckIfAnagramIgnoresLetterCase()
{
    string first = "AbC";
    string second = "cba";

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.True(result);
}
[Fact]
void CheckIfAnagramReturnsTrueForRepeatedLettersInDifferentOrder()
{
    string first = "aabbcc";
    string second = "ccbbaa";

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.True(result);
}
[Fact]
void CheckIfAnagramReturnsTrueForTwoEmptyStrings()
{
    string first = string.Empty;
    string second = string.Empty;

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.True(result);
}
[Fact]
void CheckIfAnagramReturnsFalseForDifferentLetters()
{
    string first = "hello";
    string second = "world";

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.False(result);
}
[Fact]
void CheckIfAnagramReturnsFalseForDifferentLengths()
{
    string first = "ab";
    string second = "abc";

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.False(result);
}
[Fact]
void CheckIfAnagramReturnsFalseWhenWhitespaceChangesTheCharacterCounts()
{
    string first = "ab ";
    string second = "ba";

    bool result = Method_id_449.CheckIfAnagram(first, second);

    Assert.False(result);
}
[Fact]
void CheckIfAnagramThrowsWhenFirstInputIsNull()
{
    string first = null;
    string second = "abc";
    System.Action action = () => Method_id_449.CheckIfAnagram(first, second);

    System.NullReferenceException result = Assert.Throws<System.NullReferenceException>(action);

    Assert.NotNull(result);
}
[Fact]
void CheckIfAnagramThrowsWhenSecondInputIsNull()
{
    string first = "abc";
    string second = null;
    System.Action action = () => Method_id_449.CheckIfAnagram(first, second);

    System.NullReferenceException result = Assert.Throws<System.NullReferenceException>(action);

    Assert.NotNull(result);
}

    }
}
