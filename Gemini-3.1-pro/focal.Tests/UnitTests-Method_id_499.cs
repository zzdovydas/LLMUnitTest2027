using Xunit;

namespace focal.Tests
{
    public class Method_id_499Tests
    {
        // Generated tests will be inserted below.
        [Fact]
public void TestShowLocationPrintsCorrectly()
{
    var grid = new string[6, 6];
    for (int r = 0; r < 6; r++)
    {
        for (int c = 0; c < 6; c++)
        {
            grid[r, c] = "-";
        }
    }
    var originalOut = System.Console.Out;
    using var sw = new System.IO.StringWriter();
    System.Console.SetOut(sw);
    try
    {
        Method_id_499.ShowLocation(grid, 2, 3);
    }
    finally
    {
        System.Console.SetOut(originalOut);
    }
    var output = sw.ToString();
    var expected = new System.Text.StringBuilder();
    for (int r = 0; r < 6; r++)
    {
        for (int c = 0; c < 6; c++)
        {
            if (r == 2 && c == 3) expected.Append("H");
            else expected.Append("-");
        }
        expected.AppendLine("");
    }
    expected.AppendLine("Finished ------");
    Assert.Equal(expected.ToString(), output);
}
[Fact]
public void TestShowLocationNoMatchPrintsGridOnly()
{
    var grid = new string[6, 6];
    for (int r = 0; r < 6; r++)
    {
        for (int c = 0; c < 6; c++)
        {
            grid[r, c] = "O";
        }
    }
    var originalOut = System.Console.Out;
    using var sw = new System.IO.StringWriter();
    System.Console.SetOut(sw);
    try
    {
        Method_id_499.ShowLocation(grid, -1, -1);
    }
    finally
    {
        System.Console.SetOut(originalOut);
    }
    var output = sw.ToString();
    var expected = new System.Text.StringBuilder();
    for (int r = 0; r < 6; r++)
    {
        for (int c = 0; c < 6; c++)
        {
            expected.Append("O");
        }
        expected.AppendLine("");
    }
    expected.AppendLine("Finished ------");
    Assert.Equal(expected.ToString(), output);
}
[Fact]
public void TestShowLocationThrowsIndexOutOfRangeExceptionForSmallGrid()
{
    var grid = new string[5, 5];
    Assert.Throws<System.IndexOutOfRangeException>(() => Method_id_499.ShowLocation(grid, 0, 0));
}
[Fact]
public void TestShowLocationThrowsNullReferenceExceptionForNullGrid()
{
    string[,] grid = null;
    Assert.Throws<System.NullReferenceException>(() => Method_id_499.ShowLocation(grid, 0, 0));
}

    }
}
