using Xunit;

namespace focal.Tests
{
    public class Method_id_389Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEmptyStringReturnsEmptyString() {
    var input = "";
    var result = Method_id_389.reverseStringRecursively(input);
    Assert.Equal("", result);
}
[Fact] public void TestSingleCharacterReturnsSameCharacter() {
    var input = "a";
    var result = Method_id_389.reverseStringRecursively(input);
    Assert.Equal("a", result);
}
[Fact] public void TestMultipleCharactersReturnsReversedString() {
    var input = "hello";
    var result = Method_id_389.reverseStringRecursively(input);
    Assert.Equal("olleh", result);
}
[Fact] public void TestStringWithSpacesReturnsReversedString() {
    var input = "ab cd";
    var result = Method_id_389.reverseStringRecursively(input);
    Assert.Equal("dc ba", result);
}
[Fact] public void TestStringWithSpecialCharactersReturnsReversedString() {
    var input = "a!b@c";
    var result = Method_id_389.reverseStringRecursively(input);
    Assert.Equal("c@b!a", result);
}
[Fact] public void TestNullStringThrowsException() {
    Assert.Throws<NullReferenceException>(() => Method_id_389.reverseStringRecursively(null));
}

    }
}
