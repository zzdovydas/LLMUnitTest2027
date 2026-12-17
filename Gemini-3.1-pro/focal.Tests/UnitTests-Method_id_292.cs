using Xunit;

namespace focal.Tests
{
    public class Method_id_292Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_292.FindDupCharsOp(null)); }
[Fact] public void TestEmptyStringReturnsEmpty() { string input = ""; string expected = ""; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestSingleCharReturnsEmpty() { string input = "a"; string expected = ""; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestNoDuplicatesReturnsEmpty() { string input = "abcdef"; string expected = ""; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestOneDuplicateReturnsDuplicateChar() { string input = "hello"; string expected = "l"; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestDuplicateAtEndsReturnsDuplicateChar() { string input = "aba"; string expected = "a"; string actual = Method_id_292.FindDupCharsOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleDuplicatesReturnsUniqueDuplicateChars() { string input = "aabbcc"; string actual = Method_id_292.FindDupCharsOp(input); Assert.Contains("a", actual); Assert.Contains("b", actual); Assert.Contains("c", actual); Assert.Equal(3, actual.Length); }

    }
}
