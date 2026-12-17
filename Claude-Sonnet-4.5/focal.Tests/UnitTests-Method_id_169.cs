using Xunit;

namespace focal.Tests
{
    public class Method_id_169Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumLessThanOrEqualToTwoReturnsN() { var method = new Method_id_169(); char[] info = new char[9]; char result = method.is_winner(info, 2); Assert.Equal('n', result); }
[Fact] public void TestNumEqualToTwoReturnsN() { var method = new Method_id_169(); char[] info = new char[9]; char result = method.is_winner(info, 1); Assert.Equal('n', result); }
[Fact] public void TestNumZeroReturnsN() { var method = new Method_id_169(); char[] info = new char[9]; char result = method.is_winner(info, 0); Assert.Equal('n', result); }
[Fact] public void TestDiagonalTopLeftToBottomRightXWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'o', 'o', 'o', 'x', 'o', 'o', 'o', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestDiagonalTopLeftToBottomRightOWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'x', 'x', 'x', 'o', 'x', 'x', 'x', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestDiagonalTopRightToBottomLeftXWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'o', 'x', 'o', 'x', 'o', 'x', 'o', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestDiagonalTopRightToBottomLeftOWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'x', 'o', 'x', 'o', 'x', 'o', 'x', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestLeftColumnXWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'o', 'o', 'x', 'o', 'o', 'x', 'o', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestLeftColumnOWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'x', 'x', 'o', 'x', 'x', 'o', 'x', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestRightColumnXWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'o', 'x', 'o', 'o', 'x', 'o', 'o', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestRightColumnOWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'x', 'o', 'x', 'x', 'o', 'x', 'x', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestMiddleColumnXWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'x', 'o', 'o', 'x', 'o', 'o', 'x', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestMiddleColumnOWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'o', 'x', 'x', 'o', 'x', 'x', 'o', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestTopRowXWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'x', 'x', 'o', 'o', 'o', 'o', 'o', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestTopRowOWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'o', 'o', 'x', 'x', 'x', 'x', 'x', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestMiddleRowXWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'o', 'o', 'x', 'x', 'x', 'o', 'o', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestMiddleRowOWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'x', 'x', 'o', 'o', 'o', 'x', 'x', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestBottomRowXWins() { var method = new Method_id_169(); char[] info = new char[] {'o', 'o', 'o', 'o', 'o', 'o', 'x', 'x', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestBottomRowOWins() { var method = new Method_id_169(); char[] info = new char[] {'x', 'x', 'x', 'x', 'x', 'x', 'o', 'o', 'o'}; char result = method.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestNoWinnerReturnsN() { var method = new Method_id_169(); char[] info = new char[] {'x', 'o', 'x', 'x', 'o', 'o', 'o', 'x', 'x'}; char result = method.is_winner(info, 3); Assert.Equal('n', result); }

    }
}
