using Xunit;

namespace focal.Tests
{
    public class Method_id_450Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsZero() {var s = "";var expected = 0;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithOnlySpacesReturnsOne() {var s = "   ";var expected = 1;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithNoSpacesReturnsOne() {var s = "word";var expected = 1;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithSingleSpacesReturnsCorrectCount() {var s = "hello world";var expected = 2;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithMultipleInternalSpacesReturnsCorrectCount() {var s = "hello  world";var expected = 2;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithLeadingTrailingSpacesReturnsCorrectCount() {var s = "  hello world  ";var expected = 2;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithAllTypesOfSpacesReturnsCorrectCount() {var s = "  hello   world   again  ";var expected = 3;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}
[Fact] public void TestStringWithOneWordSurroundedBySpacesReturnsOne() {var s = "  word  ";var expected = 1;var actual = Method_id_450.CountNumberOfSpaces(s);Assert.Equal(expected, actual);}

    }
}
