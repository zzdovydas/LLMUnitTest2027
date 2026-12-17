using Xunit;

namespace focal.Tests
{
    public class Method_id_450Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() { int result = Method_id_450.CountNumberOfSpaces(""); Assert.Equal(0, result); }
[Fact] public void TestSingleWordReturnsOne() { int result = Method_id_450.CountNumberOfSpaces("hello"); Assert.Equal(1, result); }
[Fact] public void TestTwoWordsSingleSpaceReturnsTwo() { int result = Method_id_450.CountNumberOfSpaces("hello world"); Assert.Equal(2, result); }
[Fact] public void TestMultipleSpacesBetweenWordsAreCollapsed() { int result = Method_id_450.CountNumberOfSpaces("hello     world   again"); Assert.Equal(3, result); }
[Fact] public void TestLeadingAndTrailingSpacesAreTrimmed() { int result = Method_id_450.CountNumberOfSpaces("   hello world   "); Assert.Equal(2, result); }
[Fact] public void TestOnlySpacesReturnsOne() { int result = Method_id_450.CountNumberOfSpaces("     "); Assert.Equal(1, result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_450.CountNumberOfSpaces(null)); }

    }
}
