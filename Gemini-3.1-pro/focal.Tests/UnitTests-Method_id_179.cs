using Xunit;

namespace focal.Tests
{
    public class Method_id_179Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestOddLengthStringReturnsMiddleChar() { string input = "abc"; string expected = "b"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestEvenLengthStringReturnsTwoMiddleChars() { string input = "abcd"; string expected = "bc"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestLengthTwoStringReturnsSecondChar() { string input = "ab"; string expected = "b"; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string expected = ""; string actual = Method_id_179.GetMiddleChar(input); Assert.Equal(expected, actual); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_179.GetMiddleChar(null)); }

    }
}
