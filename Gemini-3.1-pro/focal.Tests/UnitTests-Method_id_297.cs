using Xunit;

namespace focal.Tests
{
    public class Method_id_297Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestNullInputReturnsNA()
{
    string input = null;
    string result = Method_id_297.FindMaxOccurrencesOp(input);
    Assert.Equal("N/A", result);
}
[Fact]
public void TestEmptyInputReturnsNA()
{
    string input = "";
    string result = Method_id_297.FindMaxOccurrencesOp(input);
    Assert.Equal("N/A", result);
}
[Fact]
public void TestSpacesOnlyInputThrowsInvalidOperationException()
{
    string input = "   ";
    Assert.Throws<InvalidOperationException>(() => Method_id_297.FindMaxOccurrencesOp(input));
}
[Fact]
public void TestSingleCharacterReturnsCharAndOne()
{
    string input = "hello";
    string result = Method_id_297.FindMaxOccurrencesOp(input);
    Assert.Equal("l (2)", result);
}
[Fact]
public void TestMultipleCharactersMultipleMaxReturnsAllMaxChars()
{
    string input = "aabb";
    string result = Method_id_297.FindMaxOccurrencesOp(input);
    Assert.True(result == "a b (2)" || result == "b a (2)");
}
[Fact]
public void TestSpacesAreIgnoredInCount()
{
    string input = "a a b";
    string result = Method_id_297.FindMaxOccurrencesOp(input);
    Assert.Equal("a (2)", result);
}

    }
}
