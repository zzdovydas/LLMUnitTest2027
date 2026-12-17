using Xunit;

namespace focal.Tests
{
    public class Method_id_299Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNullInputReturnsEmptyString() { string actual = Method_id_299.GetFirstLetterCapitalOp(null); Assert.Equal(string.Empty, actual); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string actual = Method_id_299.GetFirstLetterCapitalOp(string.Empty); Assert.Equal(string.Empty, actual); }
[Fact] public void TestSingleWordCapitalizesFirstLetter() { string input = "hello"; string expected = "H"; string actual = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestMultipleWordsCapitalizesFirstLetterOfEach() { string input = "hello world"; string expected = "H W"; string actual = Method_id_299.GetFirstLetterCapitalOp(input); Assert.Equal(expected, actual); }
[Fact] public void TestInputWithLeadingSpaceThrowsArgumentOutOfRangeException() { string input = " hello"; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }
[Fact] public void TestInputWithTrailingSpaceThrowsArgumentOutOfRangeException() { string input = "hello "; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }
[Fact] public void TestInputWithLeadingAndTrailingSpacesThrowsArgumentOutOfRangeException() { string input = " hello "; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }
[Fact] public void TestInputWithMultipleSpacesBetweenWordsThrowsArgumentOutOfRangeException() { string input = "hello   world"; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }
[Fact] public void TestInputWithOnlySpacesThrowsArgumentOutOfRangeException() { string input = "   "; Assert.Throws<ArgumentOutOfRangeException>(() => Method_id_299.GetFirstLetterCapitalOp(input)); }

    }
}
