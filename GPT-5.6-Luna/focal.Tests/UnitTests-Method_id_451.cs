using Xunit;

namespace focal.Tests
{
    public class Method_id_451Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void FindsAllSubstringsForEachLength()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Method_id_451.FindAllCombinations("abc", 3);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    var expected = string.Join(System.Environment.NewLine, new[] { "a", "b", "c", "ab", "bc", "abc" }) + System.Environment.NewLine;
    Assert.Equal(expected, writer.ToString());
}
[Fact]
void FindsOnlyRequestedPrefixWhenInputIsLonger()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Method_id_451.FindAllCombinations("abcd", 2);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    var expected = string.Join(System.Environment.NewLine, new[] { "a", "b", "ab" }) + System.Environment.NewLine;
    Assert.Equal(expected, writer.ToString());
}
[Fact]
void FindsSingleCharacterCombination()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Method_id_451.FindAllCombinations("x", 1);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal("x" + System.Environment.NewLine, writer.ToString());
}
[Fact]
void ProducesNoOutputWhenNIsZero()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Method_id_451.FindAllCombinations(null, 0);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(string.Empty, writer.ToString());
}
[Fact]
void ProducesNoOutputWhenNIsNegative()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Method_id_451.FindAllCombinations("abc", -1);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(string.Empty, writer.ToString());
}
[Fact]
void ThrowsWhenNExceedsStringLength()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_451.FindAllCombinations("a", 2));
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal("a" + System.Environment.NewLine, writer.ToString());
}
[Fact]
void ThrowsForPositiveNWithEmptyString()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Assert.Throws<System.ArgumentOutOfRangeException>(() => Method_id_451.FindAllCombinations(string.Empty, 1));
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(string.Empty, writer.ToString());
}
[Fact]
void ThrowsNullReferenceExceptionForNullString()
{
    var originalOutput = System.Console.Out;
    var writer = new System.IO.StringWriter();
    System.Console.SetOut(writer);
    try
    {
        Assert.Throws<System.NullReferenceException>(() => Method_id_451.FindAllCombinations(null, 1));
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(string.Empty, writer.ToString());
}

    }
}
