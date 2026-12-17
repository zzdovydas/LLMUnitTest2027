using Xunit;

namespace focal.Tests
{
    public class Method_id_34Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestAscendingArrayUsesEarlyExitAndWritesOutput()
{
    var values = new[] { 1, 2, 3 };
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 3);
        Assert.Equal(new[] { 1, 2, 3 }, values);
        Assert.Equal("1/2/3/", writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestDescendingArraySortsThroughAllPasses()
{
    var values = new[] { 3, 2, 1 };
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 3);
        Assert.Equal(new[] { 1, 2, 3 }, values);
        Assert.Equal("1/2/3/", writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestEqualAdjacentValuesAreHandledAsSwaps()
{
    var values = new[] { 2, 2 };
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 2);
        Assert.Equal(new[] { 2, 2 }, values);
        Assert.Equal("2/2/", writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestEmptyArrayWithZeroCountProducesNoOutput()
{
    var values = Array.Empty<int>();
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 0);
        Assert.Empty(values);
        Assert.Equal(string.Empty, writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestSingleElementArrayIsWrittenUnchanged()
{
    var values = new[] { 7 };
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 1);
        Assert.Equal(new[] { 7 }, values);
        Assert.Equal("7/", writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestOnlyRequestedPrefixIsSortedAndWritten()
{
    var values = new[] { 3, 1, 2, 9 };
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 3);
        Assert.Equal(new[] { 1, 2, 3, 9 }, values);
        Assert.Equal("1/2/3/", writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestNegativeCountDoesNotAccessArrayOrWriteOutput()
{
    var values = new[] { 4, 3, 2 };
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, -1);
        Assert.Equal(new[] { 4, 3, 2 }, values);
        Assert.Equal(string.Empty, writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestCountBeyondArrayLengthThrowsIndexOutOfRangeException()
{
    var values = new[] { 1 };
    var exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_34.BubbleSortSecond(values, 2));
    Assert.NotNull(exception);
}
[Fact]
void TestNullArrayWithPositiveCountThrowsNullReferenceException()
{
    var values = (int[])null;
    var exception = Assert.Throws<System.NullReferenceException>(() => Method_id_34.BubbleSortSecond(values, 2));
    Assert.NotNull(exception);
}
[Fact]
void TestNullArrayWithZeroCountProducesNoOutput()
{
    var values = (int[])null;
    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);
    try
    {
        Method_id_34.BubbleSortSecond(values, 0);
        Assert.Equal(string.Empty, writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}

    }
}
