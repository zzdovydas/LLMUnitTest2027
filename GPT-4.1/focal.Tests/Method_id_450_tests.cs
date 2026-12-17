using Xunit;

namespace focal.Tests
{
    public class Method_id_450Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { var result = Method_id_450.CountNumberOfSpaces(""); Assert.Equal(0, result); }
[Fact] public void TestStringWithoutSpacesReturnsOne() { var result = Method_id_450.CountNumberOfSpaces("hello"); Assert.Equal(1, result); }
[Fact] public void TestStringWithSingleSpacesBetweenWords() { var result = Method_id_450.CountNumberOfSpaces("hello world example"); Assert.Equal(3, result); }
[Fact] public void TestStringWithMultipleSpacesBetweenWords() { var result = Method_id_450.CountNumberOfSpaces("hello   world   example"); Assert.Equal(3, result); }
[Fact] public void TestStringWithLeadingAndTrailingSpaces() { var result = Method_id_450.CountNumberOfSpaces("   hello world   "); Assert.Equal(2, result); }
[Fact] public void TestStringWithOnlySpaces() { var result = Method_id_450.CountNumberOfSpaces("     "); Assert.Equal(0, result); }
[Fact] public void TestStringWithOneSpace() { var result = Method_id_450.CountNumberOfSpaces(" "); Assert.Equal(0, result); }

    }
}
