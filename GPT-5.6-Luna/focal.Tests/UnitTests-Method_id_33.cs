using Xunit;

namespace focal.Tests
{
    public class Method_id_33Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestBubbleSortFirstSortsUnorderedValues()
{
    var values = new[] { 5, 1, 4, 2, 8 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, values.Length);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 1, 2, 4, 5, 8 }, values);
    Assert.Equal("your answer is:1/2/4/5/8/", output.ToString());
}
[Fact]
public void TestBubbleSortFirstLeavesSortedValuesUnchanged()
{
    var values = new[] { 1, 2, 3, 4 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, values.Length);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 1, 2, 3, 4 }, values);
    Assert.Equal("your answer is:1/2/3/4/", output.ToString());
}
[Fact]
public void TestBubbleSortFirstHandlesEqualValues()
{
    var values = new[] { 4, 4, 4 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, values.Length);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 4, 4, 4 }, values);
    Assert.Equal("your answer is:4/4/4/", output.ToString());
}
[Fact]
public void TestBubbleSortFirstHandlesEmptyArray()
{
    var values = Array.Empty<int>();
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, 0);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Empty(values);
    Assert.Equal("your answer is:", output.ToString());
}
[Fact]
public void TestBubbleSortFirstHandlesSingleElement()
{
    var values = new[] { 7 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, 1);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 7 }, values);
    Assert.Equal("your answer is:7/", output.ToString());
}
[Fact]
public void TestBubbleSortFirstSortsOnlyFirstNValues()
{
    var values = new[] { 4, 3, 2, 1 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, 3);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 2, 3, 4, 1 }, values);
    Assert.Equal("your answer is:2/3/4/", output.ToString());
}
[Fact]
public void TestBubbleSortFirstHandlesNegativeN()
{
    var values = new[] { 7, 8 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        Method_id_33.BubbleSortFirst(values, -1);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 7, 8 }, values);
    Assert.Equal("your answer is:", output.ToString());
}
[Fact]
public void TestBubbleSortFirstThrowsWhenNExceedsArrayLength()
{
    var values = new[] { 2, 1 };
    var output = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(output);

    try
    {
        var exception = Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_33.BubbleSortFirst(values, 3));
        Assert.NotNull(exception);
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }

    Assert.Equal(new[] { 1, 2 }, values);
    Assert.Empty(output.ToString());
}

    }
}
