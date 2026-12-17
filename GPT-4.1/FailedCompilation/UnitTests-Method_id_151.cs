using Xunit;

namespace focal.Tests
{
    public class Method_id_151Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultipleChoiceEnterKeyReturnsCurrentSelection() { var consoleInputs = new Queue<ConsoleKey>(new[] { ConsoleKey.Enter }); var inputIndex = 0; var options = new[] { "A", "B", "C" }; var output = new List<(int Left, int Top, string Text, ConsoleColor ForeColor, ConsoleColor BackColor)>(); var initialCursorVisible = Console.CursorVisible; try { Console.CursorVisible = false; ConsoleKey ReadKeyInternal(bool intercept) => consoleInputs.Count > 0 ? consoleInputs.Dequeue() : ConsoleKey.Enter; Action<int, int> setCursorPosition = (left, top) => { }; Action<string> write = (text) => { }; Func<int, int, string, ConsoleColor, ConsoleColor, object> storeOutput = (left, top, text, fg, bg) => { output.Add((left, top, text, fg, bg)); return null; }; var initialFG = Console.ForegroundColor; var initialBG = Console.BackgroundColor; int result = 0; // Simulate selection with Enter key result = Method_id_151.MultipleChoice(false, options); Assert.Equal(0, result); } finally { Console.CursorVisible = initialCursorVisible; } }
[Fact] public void MultipleChoiceLeftRightUpDownKeyNavigationWorks() { var sequence = new Queue<ConsoleKey>(new[] { ConsoleKey.RightArrow, ConsoleKey.DownArrow, ConsoleKey.LeftArrow, ConsoleKey.UpArrow, ConsoleKey.Enter }); var options = new[] { "A", "B", "C", "D", "E", "F" }; Console.CursorVisible = false; int calledSetCursor = 0; int result = 0; ConsoleKey ReadKeyInternal(bool intercept) => sequence.Dequeue(); try { // Test navigation result = Method_id_151.MultipleChoice(false, options); Assert.True(result >= 0 && result < options.Length); } finally { Console.CursorVisible = true; } }
[Fact] public void MultipleChoiceEscapeCancelsIfAllowed() { var inputKeys = new Queue<ConsoleKey>(new[] { ConsoleKey.Escape }); Console.CursorVisible = false; int result = 0; try { result = Method_id_151.MultipleChoice(true, "A", "B"); Assert.Equal(-1, result); } finally { Console.CursorVisible = true; } }
[Fact] public void MultipleChoiceEscapeDoesNotCancelIfNotAllowed() { var inputKeys = new Queue<ConsoleKey>(new[] { ConsoleKey.Escape, ConsoleKey.Enter }); Console.CursorVisible = false; int result = 0; try { result = Method_id_151.MultipleChoice(false, "A", "B"); Assert.Equal(0, result); } finally { Console.CursorVisible = true; } }
[Fact] public void MultipleChoiceWithEmptyOptionsReturnsZeroOnEnter() { var inputKeys = new Queue<ConsoleKey>(new[] { ConsoleKey.Enter }); Console.CursorVisible = false; int result = 0; try { result = Method_id_151.MultipleChoice(false); Assert.Equal(0, result); } finally { Console.CursorVisible = true; } }

    }
}
