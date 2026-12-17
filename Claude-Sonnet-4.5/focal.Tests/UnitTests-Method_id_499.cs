using Xunit;

namespace focal.Tests
{
    public class Method_id_499Tests
    {
        // Generated tests will be inserted below.
        [Fact] internal void TestShowLocationPrintsCorrectOutputForTargetPosition() { var grid = new string[6, 6]; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) { grid[i, j] = "."; } } var consoleOutput = new System.IO.StringWriter(); Console.SetOut(consoleOutput); Method_id_499.ShowLocation(grid, 2, 3); var output = consoleOutput.ToString(); Assert.Contains("H", output); Assert.Contains("Finished ------", output); }
[Fact] internal void TestShowLocationPrintsHAtTopLeftCorner() { var grid = new string[6, 6]; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) { grid[i, j] = "X"; } } var consoleOutput = new System.IO.StringWriter(); Console.SetOut(consoleOutput); Method_id_499.ShowLocation(grid, 0, 0); var output = consoleOutput.ToString(); var lines = output.Split(new[] { Environment.NewLine }, StringSplitOptions.None); Assert.StartsWith("H", lines[0]); Assert.Contains("Finished ------", output); }
[Fact] internal void TestShowLocationPrintsHAtBottomRightCorner() { var grid = new string[6, 6]; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) { grid[i, j] = "O"; } } var consoleOutput = new System.IO.StringWriter(); Console.SetOut(consoleOutput); Method_id_499.ShowLocation(grid, 5, 5); var output = consoleOutput.ToString(); var lines = output.Split(new[] { Environment.NewLine }, StringSplitOptions.None); Assert.Contains("H", lines[5]); Assert.Contains("Finished ------", output); }
[Fact] internal void TestShowLocationPrintsGridWithDifferentCharacters() { var grid = new string[6, 6]; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) { grid[i, j] = (i + j).ToString(); } } var consoleOutput = new System.IO.StringWriter(); Console.SetOut(consoleOutput); Method_id_499.ShowLocation(grid, 3, 2); var output = consoleOutput.ToString(); Assert.Contains("H", output); Assert.Contains("Finished ------", output); }
[Fact] internal void TestShowLocationPrintsHAtMiddlePosition() { var grid = new string[6, 6]; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) { grid[i, j] = "-"; } } var consoleOutput = new System.IO.StringWriter(); Console.SetOut(consoleOutput); Method_id_499.ShowLocation(grid, 3, 3); var output = consoleOutput.ToString(); Assert.Contains("H", output); Assert.Contains("Finished ------", output); }
[Fact] internal void TestShowLocationPrintsAllPositionsExceptTarget() { var grid = new string[6, 6]; for (int i = 0; i < 6; i++) { for (int j = 0; j < 6; j++) { grid[i, j] = "*"; } } var consoleOutput = new System.IO.StringWriter(); Console.SetOut(consoleOutput); Method_id_499.ShowLocation(grid, 1, 4); var output = consoleOutput.ToString(); int hCount = 0; foreach (char c in output) { if (c == 'H') hCount++; } Assert.Equal(1, hCount); Assert.Contains("Finished ------", output); }

    }
}
