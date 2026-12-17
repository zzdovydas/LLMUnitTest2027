using Xunit;

namespace focal.Tests
{
    public class Method_id_456Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsReversed() { var result = Method_id_456.ReverseStringRecursively("", "", 0); Assert.Equal("", result); }
[Fact] public void TestNonEmptyStringReversesCorrectly() { var result = Method_id_456.ReverseStringRecursively("abc", "", 0); Assert.Equal("cba", result); }
[Fact] public void TestNonEmptyStringWithInitialReversedNotEmpty() { var result = Method_id_456.ReverseStringRecursively("abc", "x", 0); Assert.Equal("xcba", result); }
[Fact] public void TestIndexGreaterThanStringLengthReturnsReversed() { var result = Method_id_456.ReverseStringRecursively("abc", "init", 4); Assert.Equal("init", result); }
[Fact] public void TestSingleCharacterString() { var result = Method_id_456.ReverseStringRecursively("z", "", 0); Assert.Equal("z", result); }

    }
}
