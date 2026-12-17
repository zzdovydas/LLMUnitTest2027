using Xunit;

namespace focal.Tests
{
    public class Method_id_291Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmpty() { string input = ""; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_291.FindUniqueCharsOp(null)); }
[Fact] public void TestAllUniqueCharsReturnsAllChars() { string input = "abc"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(3, result.Length); Assert.Contains('a', result); Assert.Contains('b', result); Assert.Contains('c', result); }
[Fact] public void TestAllDuplicatesReturnsEmpty() { string input = "aabbcc"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("", result); }
[Fact] public void TestMixedUniqueAndDuplicateChars() { string input = "abca"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(2, result.Length); Assert.Contains('b', result); Assert.Contains('c', result); Assert.DoesNotContain('a', result); }
[Fact] public void TestCharAppearingThreeTimesIsNotUnique() { string input = "aaab"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("b", result); }
[Fact] public void TestSingleCharReturnsThatChar() { string input = "x"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal("x", result); }
[Fact] public void TestCaseSensitivityTreatsDifferentCasesAsDistinct() { string input = "aA"; string result = Method_id_291.FindUniqueCharsOp(input); Assert.Equal(2, result.Length); Assert.Contains('a', result); Assert.Contains('A', result); }

    }
}
