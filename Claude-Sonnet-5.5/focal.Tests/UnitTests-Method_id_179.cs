using Xunit;

namespace focal.Tests
{
    public class Method_id_179Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOddLengthStringReturnsMiddleChar() { string input = "abc"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("b", result); }
[Fact] public void TestSingleCharStringReturnsSameChar() { string input = "a"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("a", result); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = string.Empty; string result = Method_id_179.GetMiddleChar(input); Assert.Equal(string.Empty, result); }
[Fact] public void TestTwoCharStringReturnsSecondChar() { string input = "ab"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("b", result); }
[Fact] public void TestFourCharStringReturnsTwoMiddleChars() { string input = "abcd"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("bc", result); }
[Fact] public void TestSixCharStringReturnsTwoMiddleChars() { string input = "abcdef"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("cd", result); }
[Fact] public void TestLongOddLengthStringReturnsMiddleChar() { string input = "abcdefg"; string result = Method_id_179.GetMiddleChar(input); Assert.Equal("d", result); }
[Fact] public void TestNullInputThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_179.GetMiddleChar(null)); }

    }
}
