using Xunit;

namespace focal.Tests
{
    public class Method_id_510Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_510.Encode(input); Assert.Equal("", result); }
[Fact] internal void TestSingleCharacterReturnsCharacterWithCount() { string input = "a"; string result = Method_id_510.Encode(input); Assert.Equal("a1", result); }
[Fact] internal void TestMultipleSameConsecutiveCharacters() { string input = "aaaa"; string result = Method_id_510.Encode(input); Assert.Equal("a4", result); }
[Fact] internal void TestMultipleDifferentCharacters() { string input = "abcd"; string result = Method_id_510.Encode(input); Assert.Equal("a1b1c1d1", result); }
[Fact] internal void TestMixedConsecutiveAndSingleCharacters() { string input = "aaabbc"; string result = Method_id_510.Encode(input); Assert.Equal("a3b2c1", result); }
[Fact] internal void TestAllSameCharacters() { string input = "zzzzz"; string result = Method_id_510.Encode(input); Assert.Equal("z5", result); }
[Fact] internal void TestTwoConsecutiveCharacters() { string input = "aa"; string result = Method_id_510.Encode(input); Assert.Equal("a2", result); }
[Fact] internal void TestAlternatingCharacters() { string input = "ababab"; string result = Method_id_510.Encode(input); Assert.Equal("a1b1a1b1a1b1", result); }
[Fact] internal void TestMultipleGroupsOfConsecutiveCharacters() { string input = "aaabbbaaa"; string result = Method_id_510.Encode(input); Assert.Equal("a3b3a3", result); }
[Fact] internal void TestSpecialCharacters() { string input = "!!!"; string result = Method_id_510.Encode(input); Assert.Equal("!3", result); }
[Fact] internal void TestNumericCharacters() { string input = "1112223"; string result = Method_id_510.Encode(input); Assert.Equal("1323231", result); }
[Fact] internal void TestWhitespaceCharacters() { string input = "   "; string result = Method_id_510.Encode(input); Assert.Equal(" 3", result); }
[Fact] internal void TestMixedCaseCharacters() { string input = "AAAaaa"; string result = Method_id_510.Encode(input); Assert.Equal("A3a3", result); }
[Fact] internal void TestLongConsecutiveSequence() { string input = new string('x', 100); string result = Method_id_510.Encode(input); Assert.Equal("x100", result); }
[Fact] internal void TestSingleCharacterAtEnd() { string input = "aaab"; string result = Method_id_510.Encode(input); Assert.Equal("a3b1", result); }
[Fact] internal void TestSingleCharacterAtStart() { string input = "abbb"; string result = Method_id_510.Encode(input); Assert.Equal("a1b3", result); }

    }
}
