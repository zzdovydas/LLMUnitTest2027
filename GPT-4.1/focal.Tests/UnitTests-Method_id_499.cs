using Xunit;

namespace focal.Tests
{
    public class Method_id_499Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void ShowLocationPlacesHAtCorrectPosition() { var grid = new string[6,6]; for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) grid[i, j] = "X"; var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_499.ShowLocation(grid, 2, 3); var output = stringWriter.ToString(); var lines = output.Split(new[] {'\n', '\r'}, StringSplitOptions.RemoveEmptyEntries); Assert.Equal('H', lines[2][3]); Assert.Contains("Finished ------", output); }
[Fact] public void ShowLocationHandlesDifferentLocations() { var grid = new string[6,6]; for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) grid[i, j] = i.ToString() + j.ToString(); var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_499.ShowLocation(grid, 0, 0); var output = stringWriter.ToString(); Assert.StartsWith("H", output.Trim()); Assert.Contains("Finished ------", output); }
[Fact] public void ShowLocationHandlesLastPosition() { var grid = new string[6,6]; for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) grid[i, j] = "-"; var stringWriter = new System.IO.StringWriter(); Console.SetOut(stringWriter); Method_id_499.ShowLocation(grid, 5, 5); var output = stringWriter.ToString(); var lines = output.Split(new[] {'\n', '\r'}, StringSplitOptions.RemoveEmptyEntries); Assert.Equal('H', lines[5][5]); Assert.Contains("Finished ------", output); }
[Fact] public void ShowLocationThrowsIndexOutOfRangeIfInputInvalid() { var grid = new string[6,6]; Assert.Throws<IndexOutOfRangeException>(() => Method_id_499.ShowLocation(grid, 6, 0)); Assert.Throws<IndexOutOfRangeException>(() => Method_id_499.ShowLocation(grid, 0, 6)); }

    }
}
