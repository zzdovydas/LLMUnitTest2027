using Xunit;

namespace focal.Tests
{
    public class Method_id_369Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestSingleCharacterReturnsCharAndOne() { var result = Method_id_369.FindLongestConsecutiveCharacters("a"); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] internal void TestAllSameCharactersReturnsCharAndLength() { var result = Method_id_369.FindLongestConsecutiveCharacters("aaaa"); Assert.Equal('a', result.Item1); Assert.Equal(4, result.Item2); }
[Fact] internal void TestAllDifferentCharactersReturnsFirstCharAndOne() { var result = Method_id_369.FindLongestConsecutiveCharacters("abcd"); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] internal void TestConsecutiveAtBeginning() { var result = Method_id_369.FindLongestConsecutiveCharacters("aaabbc"); Assert.Equal('a', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestConsecutiveAtMiddle() { var result = Method_id_369.FindLongestConsecutiveCharacters("abbbcc"); Assert.Equal('b', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestConsecutiveAtEnd() { var result = Method_id_369.FindLongestConsecutiveCharacters("aabbccc"); Assert.Equal('c', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestMultipleConsecutiveGroupsSameLength() { var result = Method_id_369.FindLongestConsecutiveCharacters("aabbcc"); Assert.Equal('a', result.Item1); Assert.Equal(2, result.Item2); }
[Fact] internal void TestLongerConsecutiveInMiddle() { var result = Method_id_369.FindLongestConsecutiveCharacters("aabbbbbcc"); Assert.Equal('b', result.Item1); Assert.Equal(5, result.Item2); }
[Fact] internal void TestTwoCharactersConsecutive() { var result = Method_id_369.FindLongestConsecutiveCharacters("aa"); Assert.Equal('a', result.Item1); Assert.Equal(2, result.Item2); }
[Fact] internal void TestTwoCharactersDifferent() { var result = Method_id_369.FindLongestConsecutiveCharacters("ab"); Assert.Equal('a', result.Item1); Assert.Equal(1, result.Item2); }
[Fact] internal void TestLongestConsecutiveUpdatedMidway() { var result = Method_id_369.FindLongestConsecutiveCharacters("aabbbaa"); Assert.Equal('b', result.Item1); Assert.Equal(3, result.Item2); }
[Fact] internal void TestCurrentResetsAfterNonMatch() { var result = Method_id_369.FindLongestConsecutiveCharacters("aabaaa"); Assert.Equal('a', result.Item1); Assert.Equal(3, result.Item2); }

    }
}
