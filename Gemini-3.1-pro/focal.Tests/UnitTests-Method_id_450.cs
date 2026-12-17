using Xunit;

namespace focal.Tests
{
    public class Method_id_450Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { string input = ""; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(0, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_450.CountNumberOfSpaces(null)); }
[Fact] public void TestStringWithSingleSpaceReturnsOne() { string input = " "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }
[Fact] public void TestStringWithMultipleSpacesReturnsCorrectCount() { string input = "Hello   world  test"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(3, result); }
[Fact] public void TestStringWithLeadingAndTrailingSpacesReturnsCorrectCount() { string input = "  Hello world  "; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(2, result); }
[Fact] public void TestStringWithNoSpacesReturnsOne() { string input = "HelloWorld"; int result = Method_id_450.CountNumberOfSpaces(input); Assert.Equal(1, result); }

    }
}
