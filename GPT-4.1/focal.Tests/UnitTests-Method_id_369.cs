using Xunit;

namespace focal.Tests
{
    public class Method_id_369Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSingleCharacterInputReturnsCorrectTuple() { var result = Method_id_369.FindLongestConsecutiveCharacters("a"); Assert.Equal(Tuple.Create('a', 1), result); }
[Fact] public void TestAllSameCharactersReturnsWholeLength() { var result = Method_id_369.FindLongestConsecutiveCharacters("bbbb"); Assert.Equal(Tuple.Create('b', 4), result); }
[Fact] public void TestMultipleConsecutiveCharactersReturnsMax() { var result = Method_id_369.FindLongestConsecutiveCharacters("abbcccdd"); Assert.Equal(Tuple.Create('c', 3), result); }
[Fact] public void TestNoConsecutiveCharactersReturnsFirstCharacter() { var result = Method_id_369.FindLongestConsecutiveCharacters("abcd"); Assert.Equal(Tuple.Create('a', 1), result); }
[Fact] public void TestLongestRunAtEndReturnsCorrectTuple() { var result = Method_id_369.FindLongestConsecutiveCharacters("abbbcccc"); Assert.Equal(Tuple.Create('c', 4), result); }
[Fact] public void TestLongestRunAtBeginningReturnsCorrectTuple() { var result = Method_id_369.FindLongestConsecutiveCharacters("aaaabcd"); Assert.Equal(Tuple.Create('a', 4), result); }
[Fact] public void TestStringWithSpacesReturnsCorrectTuple() { var result = Method_id_369.FindLongestConsecutiveCharacters("a  bb   ccc"); Assert.Equal(Tuple.Create('c', 3), result); }
[Fact] public void TestStringWithTiesReturnsFirstActualMaxRun() { var result = Method_id_369.FindLongestConsecutiveCharacters("abbcc"); Assert.Equal(Tuple.Create('b', 2), result); }

    }
}
