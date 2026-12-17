using Xunit;

namespace focal.Tests
{
    public class Method_id_163Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestGetXOLocationWithNullAtFirstPosition() { var board = new string[] { null, "X", "O", "X" }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestGetXOLocationWithNullInMiddle() { var board = new string[] { "X", null, "O", "X" }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestGetXOLocationWithNullAtLastPosition() { var board = new string[] { "X", "O", "X", null }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestGetXOLocationWithNoNull() { var board = new string[] { "X", "O", "X", "O" }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestGetXOLocationSingleElementNull() { var board = new string[] { null }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestGetXOLocationNineElementBoard() { var board = new string[] { "X", "O", "X", "O", null, "X", "O", "X", "O" }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }
[Fact] public void TestGetXOLocationSixteenElementBoard() { var board = new string[] { "X", "O", "X", "O", "X", "O", "X", null, "O", "X", "O", "X", "O", "X", "O", "X" }; var consoleInput = new StringReader(" "); Console.SetIn(consoleInput); Assert.Throws<System.IO.IOException>(() => Method_id_163.GetXOLocation(board)); }

    }
}
