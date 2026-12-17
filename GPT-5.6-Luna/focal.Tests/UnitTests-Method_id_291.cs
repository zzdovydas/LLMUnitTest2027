using Xunit;

namespace focal.Tests
{
    public class Method_id_291Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestNullInputThrowsNullReferenceException()
{
    var input = (string)null;
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_291.FindUniqueCharsOp(input));
    Assert.NotNull(exception);
}
[Fact]
void TestEmptyInputReturnsEmptyString()
{
    var input = string.Empty;
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal(string.Empty, result);
}
[Fact]
void TestSingleCharacterReturnsThatCharacter()
{
    var input = "x";
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal("x", result);
}
[Fact]
void TestAllDistinctCharactersAreReturned()
{
    var input = "abc";
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal(3, result.Length);
    Assert.Contains('a', result);
    Assert.Contains('b', result);
    Assert.Contains('c', result);
}
[Fact]
void TestAdjacentDuplicateIsRemovedFromResult()
{
    var input = "aab";
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal("b", result);
}
[Fact]
void TestPreviouslyUsedCharacterTakesTheUsedCharacterBranch()
{
    var input = "aba";
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal("b", result);
}
[Fact]
void TestAllRepeatedCharactersProduceEmptyString()
{
    var input = "aaaa";
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal(string.Empty, result);
}
[Fact]
void TestCharacterCasingIsHandledSeparately()
{
    var input = "aA";
    var result = Method_id_291.FindUniqueCharsOp(input);
    Assert.Equal(2, result.Length);
    Assert.Contains('a', result);
    Assert.Contains('A', result);
}

    }
}
