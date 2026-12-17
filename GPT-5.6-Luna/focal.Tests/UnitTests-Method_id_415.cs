using Xunit;

namespace focal.Tests
{
    public class Method_id_415Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestEmptyPatternReturnsEmptyArray()
{
    var pattern = string.Empty;
    var actual = Method_id_415.PrefixFunction(pattern);
    Assert.Empty(actual);
}
[Fact]
void TestSingleCharacterPatternReturnsZero()
{
    var pattern = "a";
    var actual = Method_id_415.PrefixFunction(pattern);
    Assert.Equal(new[] { 0 }, actual);
}
[Fact]
void TestMatchingCharactersIncrementPrefixValues()
{
    var pattern = "aaaa";
    var actual = Method_id_415.PrefixFunction(pattern);
    Assert.Equal(new[] { 0, 1, 2, 3 }, actual);
}
[Fact]
void TestNonMatchingCharactersResetPrefixValues()
{
    var pattern = "abcd";
    var actual = Method_id_415.PrefixFunction(pattern);
    Assert.Equal(new[] { 0, 0, 0, 0 }, actual);
}
[Fact]
void TestMixedMatchesAndMismatchesProduceExpectedValues()
{
    var pattern = "abacaba";
    var actual = Method_id_415.PrefixFunction(pattern);
    Assert.Equal(new[] { 0, 0, 1, 0, 1, 2, 3 }, actual);
}
[Fact]
void TestNullPatternThrowsNullReferenceException()
{
    Assert.Throws<NullReferenceException>(() => Method_id_415.PrefixFunction(null));
}

    }
}
