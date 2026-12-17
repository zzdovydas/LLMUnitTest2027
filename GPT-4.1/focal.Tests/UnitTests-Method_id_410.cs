using Xunit;

namespace focal.Tests
{
    public class Method_id_410Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void RemoveSubstringsRemovesSingleSubstring() { var input = "hello world"; var substrings = new[] { "world" }; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("hello ", result); }
[Fact] public void RemoveSubstringsRemovesMultipleSubstrings() { var input = "abracadabra"; var substrings = new[] { "a", "b" }; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("rcdr", result); }
[Fact] public void RemoveSubstringsWithNoSubstringsReturnsOriginal() { var input = "sample"; var substrings = new string[0]; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("sample", result); }
[Fact] public void RemoveSubstringsWithSubstringNotInStringReturnsOriginal() { var input = "test"; var substrings = new[] { "notfound" }; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("test", result); }
[Fact] public void RemoveSubstringsWithEmptyStringAndEmptySubstringsReturnsEmpty() { var input = string.Empty; var substrings = new string[0]; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal(string.Empty, result); }
[Fact] public void RemoveSubstringsWithEmptyStringAndNonEmptySubstringsReturnsEmpty() { var input = string.Empty; var substrings = new[] { "a", "b" }; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal(string.Empty, result); }
[Fact] public void RemoveSubstringsWithOverlappingSubstrings() { var input = "abcabc"; var substrings = new[] { "ab", "bc" }; var result = Method_id_410.RemoveSubstrings(input, substrings); Assert.Equal("c", result); }
[Fact] public void RemoveSubstringsWithNullInputThrowsArgumentNullException() { string input = null; var substrings = new[] { "a" }; Assert.Throws<ArgumentNullException>(() => Method_id_410.RemoveSubstrings(input, substrings)); }
[Fact] public void RemoveSubstringsWithNullSubstringsThrowsArgumentNullException() { var input = "abc"; string[] substrings = null; Assert.Throws<ArgumentNullException>(() => Method_id_410.RemoveSubstrings(input, substrings)); }

    }
}
