using Xunit;

namespace focal.Tests
{
    public class Method_id_410Tests
    {
        // Generated tests will be inserted below.
        [Fact] void TestRemovesAllOccurrencesOfEachSubstring()
{
    var input = "abracadabra";
    var substrings = new[] { "abra", "cad" };
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal(string.Empty, result);
}
[Fact] void TestReturnsInputWhenSubstringArrayIsEmpty()
{
    var input = "unchanged";
    var substrings = new string[0];
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal(input, result);
}
[Fact] void TestLeavesInputUnchangedWhenNoSubstringMatches()
{
    var input = "hello world";
    var substrings = new[] { "x", "yz" };
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal(input, result);
}
[Fact] void TestAppliesSubstringsInProvidedOrder()
{
    var input = "abab";
    var substrings = new[] { "ab", "b" };
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal(string.Empty, result);
}
[Fact] void TestRemovesRepeatedOccurrencesOfOneSubstring()
{
    var input = "aaaaa";
    var substrings = new[] { "aa" };
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal("a", result);
}
[Fact] void TestHandlesEmptyInputWithNonEmptySubstring()
{
    var input = string.Empty;
    var substrings = new[] { "value" };
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal(string.Empty, result);
}
[Fact] void TestHandlesSubstringLongerThanInput()
{
    var input = "cat";
    var substrings = new[] { "caterpillar" };
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Equal(input, result);
}
[Fact] void TestReturnsNullForNullInputWithEmptySubstringArray()
{
    string input = null!;
    var substrings = new string[0];
    var result = Method_id_410.RemoveSubstrings(input, substrings);
    Assert.Null(result);
}
[Fact] void TestThrowsForNullInputWithSubstring()
{
    string input = null!;
    var substrings = new[] { "value" };
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_410.RemoveSubstrings(input, substrings));
    Assert.NotNull(exception);
}
[Fact] void TestThrowsForNullSubstringArray()
{
    string[] substrings = null!;
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_410.RemoveSubstrings("value", substrings));
    Assert.NotNull(exception);
}
[Fact] void TestThrowsForNullSubstringElement()
{
    var substrings = new string[] { null! };
    var exception = Assert.Throws<System.ArgumentNullException>(() => Method_id_410.RemoveSubstrings("value", substrings));
    Assert.NotNull(exception);
}
[Fact] void TestThrowsForEmptySubstringElement()
{
    var substrings = new[] { string.Empty };
    var exception = Assert.Throws<System.ArgumentException>(() => Method_id_410.RemoveSubstrings("value", substrings));
    Assert.NotNull(exception);
}

    }
}
