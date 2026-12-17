using Xunit;

namespace focal.Tests
{
    public class Method_id_369Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleCharacterReturnsCharAndOne() { var input = "a"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] public void TestNoConsecutiveCharactersReturnsFirstCharAndOne() { var input = "abc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] public void TestAllSameCharactersReturnsCharAndLength() { var input = "aaaa"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(4, result.Item2); }
[Fact] public void TestLongestRunInMiddle() { var input = "abbbcc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('b', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestLongestRunAtEnd() { var input = "aabccc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('c', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestEqualLengthRunsReturnsFirstRun() { var input = "aabb"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(2, result.Item2); }
[Fact] public void TestCurrentResetsAfterDifferentCharacter() { var input = "aabaaa"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestEmptyStringThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_369.FindLongestConsecutiveCharacters(string.Empty)); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_369.FindLongestConsecutiveCharacters(null)); }

    }
}
