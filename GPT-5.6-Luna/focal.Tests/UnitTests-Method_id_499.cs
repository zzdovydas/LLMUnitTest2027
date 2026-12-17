using Xunit;

namespace focal.Tests
{
    public class Method_id_499Tests
    {
        // Generated tests will be inserted below.
        [Fact]
void TestShowLocationMarksTopLeftAndPrintsFinished()
{
    var grid = new string[6, 6];
    for (var row = 0; row < 6; row++)
    {
        for (var column = 0; column < 6; column++)
        {
            grid[row, column] = row.ToString() + column.ToString();
        }
    }

    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);

    try
    {
        Method_id_499.ShowLocation(grid, 0, 0);

        var expected = "H0102030405\n101112131415\n202122232425\n303132333435\n404142434445\n505152535455\nFinished ------\n";
        Assert.Equal(expected, writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestShowLocationMarksBottomRightCell()
{
    var grid = new string[6, 6];
    for (var row = 0; row < 6; row++)
    {
        for (var column = 0; column < 6; column++)
        {
            grid[row, column] = "[" + row + "," + column + "]";
        }
    }

    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);

    try
    {
        Method_id_499.ShowLocation(grid, 5, 5);

        var expected = "[0,0][0,1][0,2][0,3][0,4][0,5]\n[1,0][1,1][1,2][1,3][1,4][1,5]\n[2,0][2,1][2,2][2,3][2,4][2,5]\n[3,0][3,1][3,2][3,3][3,4][3,5]\n[4,0][4,1][4,2][4,3][4,4][4,5]\n[5,0][5,1][5,2][5,3][5,4]H\nFinished ------\n";
        Assert.Equal(expected, writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Theory]
[InlineData(-1, 0)]
[InlineData(0, -1)]
[InlineData(6, 0)]
[InlineData(0, 6)]
void TestShowLocationPrintsGridWithoutMarkerForOutsideCoordinates(int markerRow, int markerColumn)
{
    var grid = new string[6, 6];
    for (var row = 0; row < 6; row++)
    {
        for (var column = 0; column < 6; column++)
        {
            grid[row, column] = "x";
        }
    }

    var writer = new System.IO.StringWriter();
    var originalOutput = System.Console.Out;
    System.Console.SetOut(writer);

    try
    {
        Method_id_499.ShowLocation(grid, markerRow, markerColumn);

        Assert.Equal("xxxxxx\nxxxxxx\nxxxxxx\nxxxxxx\nxxxxxx\nxxxxxx\nFinished ------\n", writer.ToString());
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}
[Fact]
void TestShowLocationThrowsForNullGrid()
{
    var originalOutput = System.Console.Out;
    System.Console.SetOut(new System.IO.StringWriter());

    try
    {
        Assert.Throws<System.NullReferenceException>(() => Method_id_499.ShowLocation(null, 0, 0));
    }
    finally
    {
        System.Console.SetOut(originalOutput);
    }
}

    }
}
