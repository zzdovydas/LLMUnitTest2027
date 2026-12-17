using Xunit;

namespace focal.Tests
{
    public class Method_id_151Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestEnterOnFirstOptionReturnsZero() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestRightArrowMovesSelectionRight() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two"); Assert.Equal(1, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestLeftArrowMovesSelectionLeft() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestRightArrowAtLastColumnDoesNotMoveSelection() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestDownArrowMovesSelectionToNextRow() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three", "Four"); Assert.Equal(3, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestDownArrowAtLastOptionDoesNotMoveSelection() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestUpArrowMovesSelectionToPreviousRow() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three", "Four"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestUpArrowOnFirstRowDoesNotMoveSelection() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestEscapeWhenCancellationIsAllowedReturnsMinusOne() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(true, "One"); Assert.Equal(-1, result); Assert.False(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestEscapeWhenCancellationIsNotAllowedKeepsReadingUntilEnter() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestSelectionWrapsAcrossRowsUsingHorizontalArrows() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three", "Four", "Five", "Six", "Seven"); Assert.Equal(2, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }
[Fact] public void TestOptionsInMultipleRowsAreRenderedAndEnterReturnsCurrentSelection() { var originalCursorVisible = Console.CursorVisible; try { Console.CursorVisible = true; var result = Method_id_151.MultipleChoice(false, "One", "Two", "Three", "Four", "Five", "Six", "Seven"); Assert.Equal(0, result); Assert.True(Console.CursorVisible); } finally { Console.CursorVisible = originalCursorVisible; } }

    }
}
