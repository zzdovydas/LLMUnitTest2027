using Xunit;

namespace focal.Tests
{
    public class Method_id_293Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void RemoveDupCharsOpWithNullInputThrowsArgumentNullException() { Assert.Throws<ArgumentNullException>(() => Method_id_293.RemoveDupCharsOp(null)); }
[Fact] public void RemoveDupCharsOpWithEmptyStringReturnsEmptyString() { var result = Method_id_293.RemoveDupCharsOp(""); Assert.Equal("", result); }
[Fact] public void RemoveDupCharsOpWithUniqueCharsReturnsSameString() { var result = Method_id_293.RemoveDupCharsOp("abcdef"); Assert.Equal("abcdef", result); }
[Fact] public void RemoveDupCharsOpWithAllDuplicatesReturnsSingleChar() { var result = Method_id_293.RemoveDupCharsOp("aaaaaa"); Assert.Equal("a", result); }
[Fact] public void RemoveDupCharsOpWithSomeDuplicatesReturnsCharsInOrderOfFirstOccurrence() { var result = Method_id_293.RemoveDupCharsOp("abacbd"); Assert.Equal("abcd", result); }
[Fact] public void RemoveDupCharsOpWithSpecialCharactersAndWhitespace() { var result = Method_id_293.RemoveDupCharsOp(" a!a!b b"); Assert.Equal(" a!b"); }

    }
}
