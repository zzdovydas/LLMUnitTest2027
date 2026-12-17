using Xunit;

namespace focal.Tests
{
    public class Method_id_163Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestSelectInitialNullCellWithEnterReturnsCorrectIndex() {
    var board = new string[] {null, "O", "X", "O"};
    // Set up console emulation: cursor pos call and ReadKey
    var keySequence = new Queue<ConsoleKeyInfo>(new [] {
        new ConsoleKeyInfo(' ', ConsoleKey.Enter, false, false, false)
    });
    var origCursorPos = Console.GetCursorPosition();
    var origOut = Console.Out;
    var origIn = Console.In;
    try
    {
        Console.SetOut(new System.IO.StringWriter());
        Console.SetIn(new System.IO.StringReader(" "));
        Console.SetCursorPosition(0, 0); // Dummy to satisfy method
        Console.SetCursorPosition = (int left, int top) => { };
        Console.ReadKey = () => keySequence.Dequeue();
        int result = Method_id_163.GetXOLocation(board);
        Assert.Equal(0, result);
    }
    finally
    {
        Console.SetOut(origOut);
        Console.SetIn(origIn);
        Console.SetCursorPosition(origCursorPos.Left, origCursorPos.Top);
    }
}
[Fact] public void TestNavigateRightSelectNextNullCellWithSpacebar() {
    var board = new string[] {"X", null, "O", null};
    var keySequence = new Queue<ConsoleKeyInfo>(new [] {
        new ConsoleKeyInfo(' ', ConsoleKey.RightArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.Spacebar, false, false, false)
    });
    var origCursorPos = Console.GetCursorPosition();
    var origOut = Console.Out;
    var origIn = Console.In;
    try
    {
        Console.SetOut(new System.IO.StringWriter());
        Console.SetIn(new System.IO.StringReader(" "));
        Console.SetCursorPosition(0, 0); // Dummy
        Console.SetCursorPosition = (int left, int top) => { };
        Console.ReadKey = () => keySequence.Dequeue();
        int result = Method_id_163.GetXOLocation(board);
        Assert.Equal(1, result);
    }
    finally
    {
        Console.SetOut(origOut);
        Console.SetIn(origIn);
        Console.SetCursorPosition(origCursorPos.Left, origCursorPos.Top);
    }
}
[Fact] public void TestNavigateDownAndLeftToSelectNullCell() {
    var board = new string[] {null, "O", "X", null};
    var keySequence = new Queue<ConsoleKeyInfo>(new [] {
        new ConsoleKeyInfo(' ', ConsoleKey.DownArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.LeftArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.Enter, false, false, false)
    });
    var origCursorPos = Console.GetCursorPosition();
    var origOut = Console.Out;
    var origIn = Console.In;
    try
    {
        Console.SetOut(new System.IO.StringWriter());
        Console.SetIn(new System.IO.StringReader(" "));
        Console.SetCursorPosition(0, 0); // Dummy
        Console.SetCursorPosition = (int left, int top) => { };
        Console.ReadKey = () => keySequence.Dequeue();
        int result = Method_id_163.GetXOLocation(board);
        Assert.Equal(3, result);
    }
    finally
    {
        Console.SetOut(origOut);
        Console.SetIn(origIn);
        Console.SetCursorPosition(origCursorPos.Left, origCursorPos.Top);
    }
}
[Fact] public void TestDoNotMoveLeftOnFirstColumn() {
    var board = new string[] {null, "O", "X", "O"};
    var keySequence = new Queue<ConsoleKeyInfo>(new [] {
        new ConsoleKeyInfo(' ', ConsoleKey.LeftArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.Enter, false, false, false)
    });
    var origCursorPos = Console.GetCursorPosition();
    var origOut = Console.Out;
    var origIn = Console.In;
    try
    {
        Console.SetOut(new System.IO.StringWriter());
        Console.SetIn(new System.IO.StringReader(" "));
        Console.SetCursorPosition(0, 0); // Dummy
        Console.SetCursorPosition = (int left, int top) => { };
        Console.ReadKey = () => keySequence.Dequeue();
        int result = Method_id_163.GetXOLocation(board);
        Assert.Equal(0, result);
    }
    finally
    {
        Console.SetOut(origOut);
        Console.SetIn(origIn);
        Console.SetCursorPosition(origCursorPos.Left, origCursorPos.Top);
    }
}
[Fact] public void TestDoNotMoveUpOnFirstRow() {
    var board = new string[] {null, "O", "X", "O"};
    var keySequence = new Queue<ConsoleKeyInfo>(new [] {
        new ConsoleKeyInfo(' ', ConsoleKey.UpArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.Enter, false, false, false)
    });
    var origCursorPos = Console.GetCursorPosition();
    var origOut = Console.Out;
    var origIn = Console.In;
    try
    {
        Console.SetOut(new System.IO.StringWriter());
        Console.SetIn(new System.IO.StringReader(" "));
        Console.SetCursorPosition(0, 0); // Dummy
        Console.SetCursorPosition = (int left, int top) => { };
        Console.ReadKey = () => keySequence.Dequeue();
        int result = Method_id_163.GetXOLocation(board);
        Assert.Equal(0, result);
    }
    finally
    {
        Console.SetOut(origOut);
        Console.SetIn(origIn);
        Console.SetCursorPosition(origCursorPos.Left, origCursorPos.Top);
    }
}
[Fact] public void TestDoNotMoveRightOrDownOnLastColumnOrRow() {
    var board = new string[] {"O", "X", null, null};
    var keySequence = new Queue<ConsoleKeyInfo>(new [] {
        new ConsoleKeyInfo(' ', ConsoleKey.RightArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.RightArrow, false, false, false), // Try to go past last col
        new ConsoleKeyInfo(' ', ConsoleKey.DownArrow, false, false, false),
        new ConsoleKeyInfo(' ', ConsoleKey.DownArrow, false, false, false), // Try to go past last row
        new ConsoleKeyInfo(' ', ConsoleKey.Enter, false, false, false)
    });
    var origCursorPos = Console.GetCursorPosition();
    var origOut = Console.Out;
    var origIn = Console.In;
    try
    {
        Console.SetOut(new System.IO.StringWriter());
        Console.SetIn(new System.IO.StringReader(" "));
        Console.SetCursorPosition(0, 0); // Dummy
        Console.SetCursorPosition = (int left, int top) => { };
        Console.ReadKey = () => keySequence.Dequeue();
        int result = Method_id_163.GetXOLocation(board);
        Assert.True(result == 2 || result == 3);
    }
    finally
    {
        Console.SetOut(origOut);
        Console.SetIn(origIn);
        Console.SetCursorPosition(origCursorPos.Left, origCursorPos.Top);
    }
}

    }
}
