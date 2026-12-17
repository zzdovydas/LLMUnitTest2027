using Xunit;

namespace focal.Tests
{
    public class Method_id_369Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestSingleCharacterReturnsCharacterAndCount()
{
    var input = "x";
    var result = Method_id_369.FindLongestConsecutiveCharacters(input);
    Assert.Equal('x', result.Item1);
    Assert.Equal(1, result.Item2);
}
[Fact]
void TestAllSameCharactersReturnsEntireRun()
{
    var input = "zzzzz";
    var result = Method_id_369.FindLongestConsecutiveCharacters(input);
    Assert.Equal('z', result.Item1);
    Assert.Equal(5, result.Item2);
}
[Fact]
void TestDifferentCharactersResetCurrentRun()
{
    var input = "abcd";
    var result = Method_id_369.FindLongestConsecutiveCharacters(input);
    Assert.Equal('a', result.Item1);
    Assert.Equal(1, result.Item2);
}
[Fact]
void TestLongestRunLaterInInputUpdatesMaximum()
{
    var input = "abbbcc";
    var result = Method_id_369.FindLongestConsecutiveCharacters(input);
    Assert.Equal('b', result.Item1);
    Assert.Equal(3, result.Item2);
}
[Fact]
void TestShorterLaterRunDoesNotReplaceMaximum()
{
    var input = "aaabb";
    var result = Method_id_369.FindLongestConsecutiveCharacters(input);
    Assert.Equal('a', result.Item1);
    Assert.Equal(3, result.Item2);
}
[Fact]
void TestEqualLengthRunsKeepFirstCharacter()
{
    var input = "aabb";
    var result = Method_id_369.FindLongestConsecutiveCharacters(input);
    Assert.Equal('a', result.Item1);
    Assert.Equal(2, result.Item2);
}
[Fact]
void TestEmptyInputThrowsIndexOutOfRangeException()
{
    var input = string.Empty;
    Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_369.FindLongestConsecutiveCharacters(input));
}
[Fact]
void TestNullInputThrowsNullReferenceException()
{
    string input = null;
    Assert.Throws<System.NullReferenceException>(() => Method_id_369.FindLongestConsecutiveCharacters(input));
}

    }
}
