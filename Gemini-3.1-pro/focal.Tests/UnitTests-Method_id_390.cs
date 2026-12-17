using Xunit;

namespace focal.Tests
{
    public class Method_id_390Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestReverseStringIterativelyNormalStringReturnsReversed() { string input = "hello"; string expected = "olleh"; string actual = Method_id_390.reverseStringIteratively(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelyEmptyStringReturnsEmpty() { string input = ""; string expected = ""; string actual = Method_id_390.reverseStringIteratively(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelySingleCharacterReturnsSameCharacter() { string input = "a"; string expected = "a"; string actual = Method_id_390.reverseStringIteratively(input); Assert.Equal(expected, actual); }
[Fact] public void TestReverseStringIterativelyNullStringThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_390.reverseStringIteratively(input)); }

    }
}
