using Xunit;

namespace focal.Tests
{
    public class Method_id_369Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestLongestConsecutiveInMiddleReturnsCorrectTuple() { var input = "aabbbc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('b', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestNoConsecutiveCharactersReturnsFirstCharacter() { var input = "abc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] public void TestSingleCharacterReturnsCharacterAndOne() { var input = "a"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] public void TestLongestConsecutiveAtEndReturnsCorrectTuple() { var input = "abbccc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('c', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestLongestConsecutiveAtBeginningReturnsCorrectTuple() { var input = "aaabc"; var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal('a', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] public void TestEmptyStringThrowsIndexOutOfRangeException() { var input = ""; Assert.Throws<IndexOutOfRangeException>(() => Method_id_369.FindLongestConsecutiveCharacters(input)); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_369.FindLongestConsecutiveCharacters(input)); }

    }
}
