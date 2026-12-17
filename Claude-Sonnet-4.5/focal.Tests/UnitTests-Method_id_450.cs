using Xunit;

namespace focal.Tests
{
    public class Method_id_450Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestEmptyStringReturnsZero() { string input = ""; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(0, result); }
[Fact] internal void TestSingleWordReturnsOne() { string input = "Hello"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }
[Fact] internal void TestTwoWordsReturnTwo() { string input = "Hello World"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] internal void TestMultipleWordsReturnsCorrectCount() { string input = "The quick brown fox"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(4, result); }
[Fact] internal void TestStringWithMultipleConsecutiveSpaces() { string input = "Hello  World"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] internal void TestStringWithManyConsecutiveSpaces() { string input = "Hello     World"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] internal void TestStringWithLeadingSpaces() { string input = "   Hello World"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] internal void TestStringWithTrailingSpaces() { string input = "Hello World   "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] internal void TestStringWithLeadingAndTrailingSpaces() { string input = "   Hello World   "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] internal void TestStringWithMixedSpacing() { string input = "  Hello   World  Test  "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(3, result); }
[Fact] internal void TestStringWithOnlySpaces() { string input = "     "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(0, result); }
[Fact] internal void TestStringWithSingleSpace() { string input = " "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(0, result); }
[Fact] internal void TestSingleCharacterString() { string input = "A"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }
[Fact] internal void TestComplexStringWithVaryingSpaces() { string input = "One  Two   Three    Four"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(4, result); }

    }
}
