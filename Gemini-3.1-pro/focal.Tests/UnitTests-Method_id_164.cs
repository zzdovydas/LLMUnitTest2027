using Xunit;

namespace focal.Tests
{
    public class Method_id_164Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void DrawBoardNullBoardThrowsNullReferenceException() { string[] board = null; Assert.Throws<System.NullReferenceException>(() => Method_id_164.DrawBoard(board)); }
[Fact] public void DrawBoardEmptyBoardExecutesSuccessfully() { var originalOut = System.Console.Out; var sw = new System.IO.StringWriter(); string[] board = new string[0]; try { System.Console.SetOut(sw); Method_id_164.DrawBoard(board); var result = sw.ToString(); Assert.NotEmpty(result); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void DrawBoardOneByOneBoardExecutesSuccessfully() { var originalOut = System.Console.Out; var sw = new System.IO.StringWriter(); string[] board = new string[] { "Z" }; try { System.Console.SetOut(sw); Method_id_164.DrawBoard(board); var result = sw.ToString(); Assert.Contains("Z", result); } finally { System.Console.SetOut(originalOut); } }
[Fact] public void DrawBoardWithVariousStringsExecutesSuccessfully() { var originalOut = System.Console.Out; var sw = new System.IO.StringWriter(); string[] board = new string[] { null, "X", "OO", "Y" }; try { System.Console.SetOut(sw); Method_id_164.DrawBoard(board); var result = sw.ToString(); Assert.Contains("O", result); Assert.Contains("X", result); Assert.Contains("Y", result); } finally { System.Console.SetOut(originalOut); } }

    }
}
