using Xunit;

namespace focal.Tests
{
    public class Method_id_151Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void MultipleChoiceCanCancelReturnsNegativeOneOnEscape() { var options = new string[]{"Option1", "Option2"}; TestConsole.SetInputKeys(ConsoleKey.Escape); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(-1, result); }
[Fact] public void MultipleChoiceCannotCancelContinuesOnEscapeThenEnter() { var options = new string[]{"Option1", "Option2"}; TestConsole.SetInputKeys(ConsoleKey.Escape, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(false, options); Assert.Equal(0, result); }
[Fact] public void MultipleChoiceReturnsZeroForEmptyOptionsOnEnter() { var options = new string[]{}; TestConsole.SetInputKeys(ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(0, result); }
[Fact] public void MultipleChoiceThrowsNullReferenceExceptionForNullOptions() { TestConsole.SetInputKeys(ConsoleKey.Enter); Assert.Throws<NullReferenceException>(() => Method_id_151.MultipleChoice(true, null)); }
[Fact] public void MultipleChoiceReturnsCorrectSelectionOnEnterForSingleOption() { var options = new string[]{"SingleOption"}; TestConsole.SetInputKeys(ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(0, result); }
[Fact] public void MultipleChoiceMovesRightAndReturnsCorrectSelection() { var options = new string[]{"O1", "O2", "O3", "O4"}; TestConsole.SetInputKeys(ConsoleKey.RightArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(1, result); }
[Fact] public void MultipleChoiceStaysAtRightBoundaryWhenMovingRight() { var options = new string[]{"O1", "O2", "O3", "O4"}; TestConsole.SetInputKeys(ConsoleKey.RightArrow, ConsoleKey.RightArrow, ConsoleKey.RightArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(2, result); }
[Fact] public void MultipleChoiceMovesLeftAndReturnsCorrectSelection() { var options = new string[]{"O1", "O2", "O3", "O4"}; TestConsole.SetInputKeys(ConsoleKey.RightArrow, ConsoleKey.RightArrow, ConsoleKey.LeftArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(1, result); }
[Fact] public void MultipleChoiceStaysAtLeftBoundaryWhenMovingLeft() { var options = new string[]{"O1", "O2", "O3", "O4"}; TestConsole.SetInputKeys(ConsoleKey.LeftArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(0, result); }
[Fact] public void MultipleChoiceMovesDownAndReturnsCorrectSelection() { var options = new string[]{"O1", "O2", "O3", "O4", "O5", "O6", "O7"}; TestConsole.SetInputKeys(ConsoleKey.DownArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(3, result); }
[Fact] public void MultipleChoiceStaysAtLowerBoundaryWhenMovingDown() { var options = new string[]{"O1", "O2", "O3", "O4", "O5", "O6", "O7"}; TestConsole.SetInputKeys(ConsoleKey.DownArrow, ConsoleKey.DownArrow, ConsoleKey.DownArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(6, result); }
[Fact] public void MultipleChoiceMovesUpAndReturnsCorrectSelection() { var options = new string[]{"O1", "O2", "O3", "O4", "O5", "O6", "O7"}; TestConsole.SetInputKeys(ConsoleKey.DownArrow, ConsoleKey.DownArrow, ConsoleKey.UpArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(3, result); }
[Fact] public void MultipleChoiceStaysAtUpperBoundaryWhenMovingUp() { var options = new string[]{"O1", "O2", "O3", "O4", "O5", "O6", "O7"}; TestConsole.SetInputKeys(ConsoleKey.UpArrow, ConsoleKey.Enter); int result = Method_id_151.MultipleChoice(true, options); Assert.Equal(0, result); }

    }
}
