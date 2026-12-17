using Xunit;

namespace focal.Tests
{
    public class Method_id_389Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { string input = ""; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("", result); }
[Fact] public void TestNormalStringReturnsReversedString() { string input = "hello"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("olleh", result); }
[Fact] public void TestSingleCharacterStringReturnsSameString() { string input = "a"; string result = Method_id_389.reverseStringRecursively(input); Assert.Equal("a", result); }
[Fact] public void TestNullStringThrowsNullReferenceException() { string input = null; Assert.Throws<NullReferenceException>(() => Method_id_389.reverseStringRecursively(input)); }

    }
}
