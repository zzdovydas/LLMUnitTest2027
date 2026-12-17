using Xunit;

namespace focal.Tests
{
    public class Method_id_297Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsNA() { string result = Method_id_297.FindMaxOccurrencesOp(null); Assert.Equal("N/A", result); }
[Fact] public void TestEmptyInputReturnsNA() { string result = Method_id_297.FindMaxOccurrencesOp(string.Empty); Assert.Equal("N/A", result); }
[Fact] public void TestSingleCharacterInput() { string input = "a"; string result = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("a (1)", result); }
[Fact] public void TestNoMaxOccurrencesUniqueCharacters() { string input = "abc"; string result = Method_id_297.FindMaxOccurrencesOp(input); string[] parts = result.Split(new string[] { " (" }, System.StringSplitOptions.None); string charPart = parts[0]; int actualCount = int.Parse(parts[1].TrimEnd(')')); System.Collections.Generic.HashSet<char> actualChars = new System.Collections.Generic.HashSet<char>(charPart.Split(' ').Select(s => s[0])); Assert.Equal(1, actualCount); Assert.True(new System.Collections.Generic.HashSet<char> { 'a', 'b', 'c' }.SetEquals(actualChars)); }
[Fact] public void TestMultipleDistinctCharactersOneMax() { string input = "hello"; string result = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("l (2)", result); }
[Fact] public void TestMultipleDistinctCharactersMultipleMax() { string input = "aabbc"; string result = Method_id_297.FindMaxOccurrencesOp(input); string[] parts = result.Split(new string[] { " (" }, System.StringSplitOptions.None); string charPart = parts[0]; int actualCount = int.Parse(parts[1].TrimEnd(')')); System.Collections.Generic.HashSet<char> actualChars = new System.Collections.Generic.HashSet<char>(charPart.Split(' ').Select(s => s[0])); Assert.Equal(2, actualCount); Assert.True(new System.Collections.Generic.HashSet<char> { 'a', 'b' }.SetEquals(actualChars)); }
[Fact] public void TestInputWithSpacesIgnored() { string input = "hello world"; string result = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("l (3)", result); }
[Fact] public void TestInputWithOnlySpacesThrowsInvalidOperationException() { string input = "   "; Assert.Throws<System.InvalidOperationException>(() => Method_id_297.FindMaxOccurrencesOp(input)); }
[Fact] public void TestInputWithNumbersAndSpecialCharacters() { string input = "123!@#1"; string result = Method_id_297.FindMaxOccurrencesOp(input); Assert.Equal("1 (2)", result); }
[Fact] public void TestInputCaseSensitivity() { string input = "AaBb"; string result = Method_id_297.FindMaxOccurrencesOp(input); string[] parts = result.Split(new string[] { " (" }, System.StringSplitOptions.None); string charPart = parts[0]; int actualCount = int.Parse(parts[1].TrimEnd(')')); System.Collections.Generic.HashSet<char> actualChars = new System.Collections.Generic.HashSet<char>(charPart.Split(' ').Select(s => s[0])); Assert.Equal(1, actualCount); Assert.True(new System.Collections.Generic.HashSet<char> { 'A', 'a', 'B', 'b' }.SetEquals(actualChars)); }

    }
}
