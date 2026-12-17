using Xunit;

namespace focal.Tests
{
    public class Method_id_369Tests
    {
        // Generated tests will be inserted below.
[Fact] public void TestEmptyInputThrowsIndexOutOfRangeException() { Assert.Throws<IndexOutOfRangeException>(() => Method_id_369.FindLongestConsecutiveCharacters("")); }
[Fact] public void TestSingleCharacterInputReturnsCorrectTuple() { var input = "a"; var expected = Tuple.Create('a', 1); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestAllSameCharactersReturnsCorrectTuple() { var input = "aaaaa"; var expected = Tuple.Create('a', 5); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestNoConsecutiveCharactersReturnsFirstCharOne() { var input = "abcde"; var expected = Tuple.Create('a', 1); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestLongestAtBeginningReturnsCorrectTuple() { var input = "aaabbc"; var expected = Tuple.Create('a', 3); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestLongestInMiddleReturnsCorrectTuple() { var input = "xbbbyy"; var expected = Tuple.Create('b', 3); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestLongestAtEndReturnsCorrectTuple() { var input = "xxyyy"; var expected = Tuple.Create('y', 3); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestTiedLongestSequencesFirstOccurrenceWins() { var input = "aaabbbccc"; var expected = Tuple.Create('a', 3); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestMixedCharactersAndNumbersReturnsCorrectTuple() { var input = "11122333"; var expected = Tuple.Create('1', 3); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestSpecialCharactersReturnsCorrectTuple() { var input = "!!@@##$$"; var expected = Tuple.Create('!', 2); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }
[Fact] public void TestCaseSensitivityReturnsCorrectTuple() { var input = "aaAAbb"; var expected = Tuple.Create('a', 2); var result = Method_id_369.FindLongestConsecutiveCharacters(input); Assert.Equal(expected, result); }

    }
}
