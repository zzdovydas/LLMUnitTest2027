using Xunit;

namespace focal.Tests
{
    public class Method_id_390Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { var result = Method_id_390.reverseStringIteratively(""); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterStringReturnsSameString() { var result = Method_id_390.reverseStringIteratively("a"); Assert.Equal("a", result); }
[Fact] public void TestPalindromeStringReturnsItself() { var result = Method_id_390.reverseStringIteratively("madam"); Assert.Equal("madam", result); }
[Fact] public void TestNormalStringIsReversed() { var result = Method_id_390.reverseStringIteratively("hello"); Assert.Equal("olleh", result); }
[Fact] public void TestStringWithSpacesIsReversed() { var result = Method_id_390.reverseStringIteratively("a b c"); Assert.Equal("c b a", result); }
[Fact] public void TestStringWithSpecialCharactersIsReversed() { var result = Method_id_390.reverseStringIteratively("a!b@c"); Assert.Equal("c@b!a", result); }

    }
}
