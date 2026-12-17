using Xunit;

namespace focal.Tests
{
    public class Method_id_456Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNormalStringReturnsReversed() { string input = "hello"; string expected = "olleh"; string result = Method_id_456.ReverseStringRecursively(input, "", 0); Assert.Equal(expected, result); }
[Fact] public void TestEmptyStringReturnsEmpty() { string input = ""; string expected = ""; string result = Method_id_456.ReverseStringRecursively(input, "", 0); Assert.Equal(expected, result); }
[Fact] public void TestSingleCharacterReturnsSame() { string input = "a"; string expected = "a"; string result = Method_id_456.ReverseStringRecursively(input, "", 0); Assert.Equal(expected, result); }
[Fact] public void TestIndexEqualLengthReturnsReversedInitial() { string input = "abc"; string expected = "xyz"; string result = Method_id_456.ReverseStringRecursively(input, "xyz", 3); Assert.Equal(expected, result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { Assert.Throws<NullReferenceException>(() => Method_id_456.ReverseStringRecursively(null, "", 0)); }

    }
}
