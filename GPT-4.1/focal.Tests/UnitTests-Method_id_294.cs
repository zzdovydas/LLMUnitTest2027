using Xunit;

namespace focal.Tests
{
    public class Method_id_294Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() { var result = Method_id_294.ReverseStringOp(""); Assert.Equal("", result); }
[Fact] public void TestSingleCharacterStringReturnsSameString() { var result = Method_id_294.ReverseStringOp("a"); Assert.Equal("a", result); }
[Fact] public void TestMultipleCharacterStringIsReversed() { var result = Method_id_294.ReverseStringOp("abc"); Assert.Equal("cba", result); }
[Fact] public void TestStringWithSpacesIsReversed() { var result = Method_id_294.ReverseStringOp("a b c"); Assert.Equal("c b a", result); }
[Fact] public void TestStringWithSpecialCharactersIsReversed() { var result = Method_id_294.ReverseStringOp("!@#"); Assert.Equal("#@!", result); }

    }
}
