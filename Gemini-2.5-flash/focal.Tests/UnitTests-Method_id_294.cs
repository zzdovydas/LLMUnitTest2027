using Xunit;

namespace focal.Tests
{
    public class Method_id_294Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseStringOpNullInputThrowsNullReferenceException() { string p_strInput = null; Assert.Throws<NullReferenceException>(() => Method_id_294.ReverseStringOp(p_strInput)); }
[Fact] public void TestReverseStringOpEmptyStringReturnsEmptyString() { string p_strInput = String.Empty; string expected = String.Empty; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringOpSingleCharacterStringReturnsSameCharacter() { string p_strInput = "a"; string expected = "a"; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringOpNormalStringReturnsReversed() { string p_strInput = "hello"; string expected = "olleh"; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringOpStringWithSpacesReturnsReversed() { string p_strInput = "hello world"; string expected = "dlrow olleh"; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringOpStringWithSpecialCharactersReturnsReversed() { string p_strInput = "!@#$"; string expected = "$#@!"; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringOpStringWithNumbersReturnsReversed() { string p_strInput = "12345"; string expected = "54321"; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringOpMixedCharactersReturnsReversed() { string p_strInput = "a1B2c3"; string expected = "3c2B1a"; string actual = Method_id_294.ReverseStringOp(p_strInput); Assert.Equal(expected, actual); }

    }
}
