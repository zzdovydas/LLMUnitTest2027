using Xunit;

namespace focal.Tests
{
    public class Method_id_499Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestShowLocationMarksHomeAtGivenPosition() { var grid = new string[6, 6]; for (int r = 0; r < 6; r++) { for (int c = 0; c < 6; c++) { grid[r, c] = "."; } } var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_499.ShowLocation(grid, 2, 3); } finally { Console.SetOut(originalOut); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.None); Assert.Equal("...H..", lines[2]); Assert.Equal("......", lines[0]); Assert.Equal("Finished ------", lines[6]); }
[Fact] public void TestShowLocationOutOfRangeNoHomeMarker() { var grid = new string[6, 6]; for (int r = 0; r < 6; r++) { for (int c = 0; c < 6; c++) { grid[r, c] = "X"; } } var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_499.ShowLocation(grid, -1, -1); } finally { Console.SetOut(originalOut); } var output = writer.ToString(); Assert.DoesNotContain("H", output.Replace("Finished ------", "")); Assert.Contains("XXXXXX", output); Assert.Contains("Finished ------", output); }
[Fact] public void TestShowLocationTopLeftCorner() { var grid = new string[6, 6]; for (int r = 0; r < 6; r++) { for (int c = 0; c < 6; c++) { grid[r, c] = "-"; } } var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_499.ShowLocation(grid, 0, 0); } finally { Console.SetOut(originalOut); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.None); Assert.Equal("H-----", lines[0]); Assert.Equal("------", lines[1]); }
[Fact] public void TestShowLocationBottomRightCorner() { var grid = new string[6, 6]; for (int r = 0; r < 6; r++) { for (int c = 0; c < 6; c++) { grid[r, c] = "o"; } } var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Method_id_499.ShowLocation(grid, 5, 5); } finally { Console.SetOut(originalOut); } var lines = writer.ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.None); Assert.Equal("ooooo H".Replace(" ", ""), lines[5]); Assert.Equal("oooooo", lines[4]); }
[Fact] public void TestShowLocationSmallGridThrowsIndexOutOfRangeException() { var grid = new string[2, 2]; var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Assert.Throws<IndexOutOfRangeException>(() => Method_id_499.ShowLocation(grid, 0, 0)); } finally { Console.SetOut(originalOut); } }
[Fact] public void TestShowLocationNullGridThrowsNullReferenceException() { var originalOut = Console.Out; var writer = new System.IO.StringWriter(); Console.SetOut(writer); try { Assert.Throws<NullReferenceException>(() => Method_id_499.ShowLocation(null, 10, 10)); } finally { Console.SetOut(originalOut); } }

    }
}
