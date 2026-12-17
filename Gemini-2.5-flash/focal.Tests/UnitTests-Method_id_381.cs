using Xunit;

namespace focal.Tests
{
    public class Method_id_381Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void SearchThrowsNullReferenceExceptionForNullInputAndValidPattern() { var instance = new Method_id_381(); string input = null; string pattern = "abc"; Assert.Throws<NullReferenceException>(() => instance.Search(input, pattern)); }
[Fact] public void SearchThrowsNullReferenceExceptionForValidInputAndNullPattern() { var instance = new Method_id_381(); string input = "abc"; string pattern = null; Assert.Throws<NullReferenceException>(() => instance.Search(input, pattern)); }
[Fact] public void SearchThrowsNullReferenceExceptionForNullInputAndNullPattern() { var instance = new Method_id_381(); string input = null; string pattern = null; Assert.Throws<NullReferenceException>(() => instance.Search(input, pattern)); }
[Fact] public void SearchThrowsIndexOutOfRangeExceptionForEmptyPatternAndValidInput() { var instance = new Method_id_381(); string input = "anyinput"; string pattern = ""; Assert.Throws<IndexOutOfRangeException>(() => instance.Search(input, pattern)); }
[Fact] public void SearchReturnsMinusOneForEmptyInputAndNonEmptyPattern() { var instance = new Method_id_381(); string input = ""; string pattern = "abc"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsZeroForFullMatchAtBeginning() { var instance = new Method_id_381(); string input = "abcdefg"; string pattern = "abc"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchReturnsCorrectIndexForMatchInMiddle() { var instance = new Method_id_381(); string input = "abcdefg"; string pattern = "cde"; int result = instance.Search(input, pattern); Assert.Equal(2, result); }
[Fact] public void SearchReturnsCorrectIndexForMatchAtEnd() { var instance = new Method_id_381(); string input = "abcdefg"; string pattern = "efg"; int result = instance.Search(input, pattern); Assert.Equal(4, result); }
[Fact] public void SearchReturnsZeroForPatternIdenticalToInput() { var instance = new Method_id_381(); string input = "exactmatch"; string pattern = "exactmatch"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchReturnsZeroForInputAndPatternWithSameSingleCharacter() { var instance = new Method_id_381(); string input = "a"; string pattern = "a"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchReturnsMinusOneForNoMatch() { var instance = new Method_id_381(); string input = "abcdef"; string pattern = "xyz"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneWhenInputIsShorterThanPattern() { var instance = new Method_id_381(); string input = "abc"; string pattern = "abcd"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneWhenPatternIsNotPresent() { var instance = new Method_id_381(); string input = "thequickbrownfox"; string pattern = "jump"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchHandlesOverlappingMatchesReturnsFirstOccurrence() { var instance = new Method_id_381(); string input = "aaaaa"; string pattern = "aaa"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchHandlesPartialMatchThenFullMatch() { var instance = new Method_id_381(); string input = "ababa"; string pattern = "aba"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchHandlesMismatchAndBacktrackingInSearchLoop() { var instance = new Method_id_381(); string input = "abacaba"; string pattern = "ababa"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchHandlesPatternWithRepeatedCharacters() { var instance = new Method_id_381(); string input = "aaaaaaa"; string pattern = "aaa"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchHandlesPatternWithAlternatingCharacters() { var instance = new Method_id_381(); string input = "abababa"; string pattern = "aba"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }
[Fact] public void SearchReturnsCorrectIndexForSingleCharacterPattern() { var instance = new Method_id_381(); string input = "xyz"; string pattern = "y"; int result = instance.Search(input, pattern); Assert.Equal(1, result); }
[Fact] public void SearchReturnsMinusOneForSingleCharacterPatternNotFound() { var instance = new Method_id_381(); string input = "abc"; string pattern = "z"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchReturnsMinusOneForInputWithSingleCharacterAndDifferentSingleCharacterPattern() { var instance = new Method_id_381(); string input = "a"; string pattern = "b"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchIsCaseSensitive() { var instance = new Method_id_381(); string input = "HelloWorld"; string pattern = "world"; int result = instance.Search(input, pattern); Assert.Equal(-1, result); }
[Fact] public void SearchFindsMatchAfterInitialPartialMatchAndReset() { var instance = new Method_id_381(); string input = "abracadabra"; string pattern = "cadabra"; int result = instance.Search(input, pattern); Assert.Equal(4, result); }
[Fact] public void SearchReturnsFirstIndexOfMultipleMatches() { var instance = new Method_id_381(); string input = "abababa"; string pattern = "aba"; int result = instance.Search(input, pattern); Assert.Equal(0, result); }

    }
}
