using Xunit;

namespace focal.Tests
{
    public class Method_id_450Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestEmptyInputReturnsZero() { string input = string.Empty; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(0, result); }
[Fact] void TestNullInputThrowsNullReferenceException() { string input = null; Assert.Throws<System.NullReferenceException>(() => Method_id_450.CountNumberOfSpaces(input)); }
[Fact] void TestSingleWordReturnsOne() { string input = "hello"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }
[Fact] void TestSingleSpacesBetweenWordsReturnsWordCount() { string input = "one two three"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(3, result); }
[Fact] void TestConsecutiveSpacesAreCollapsed() { string input = "one  two"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] void TestLongRunOfSpacesIsCollapsedThroughMultipleIterations() { string input = "one     two"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] void TestLeadingAndTrailingSpacesAreTrimmed() { string input = "  one two  "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] void TestWhitespaceOnlyNonEmptyInputReturnsOne() { string input = "   "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }
[Fact] void TestTabBetweenWordsIsNotTreatedAsSeparator() { string input = "one\ttwo"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }

    }
}
