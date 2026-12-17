using Xunit;

namespace focal.Tests
{
    public class Method_id_169Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void IsWinnerNumLessThanOrEqualToTwoReturnsN() { var instance = new Method_id_169(); char[] info = { 'x', 'x', 'x', 'x', 'x', 'x', 'x', 'x', 'x' }; Assert.Equal('n', instance.is_winner(info, 2)); }
[Fact] public void IsWinnerDiagonalXReturnsX() { var instance = new Method_id_169(); char[] info = { 'x', 'a', 'a', 'a', 'x', 'a', 'a', 'a', 'x' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerDiagonalOReturnsO() { var instance = new Method_id_169(); char[] info = { 'o', 'a', 'a', 'a', 'o', 'a', 'a', 'a', 'o' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerReverseDiagonalXReturnsX() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'x', 'a', 'x', 'a', 'x', 'a', 'a' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerReverseDiagonalOReturnsO() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'o', 'a', 'o', 'a', 'o', 'a', 'a' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerFirstColumnXReturnsX() { var instance = new Method_id_169(); char[] info = { 'x', 'a', 'a', 'x', 'a', 'a', 'x', 'a', 'a' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerFirstColumnOReturnsO() { var instance = new Method_id_169(); char[] info = { 'o', 'a', 'a', 'o', 'a', 'a', 'o', 'a', 'a' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerLastColumnXReturnsX() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'x', 'a', 'a', 'x', 'a', 'a', 'x' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerLastColumnOReturnsO() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'o', 'a', 'a', 'o', 'a', 'a', 'o' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerMiddleColumnXReturnsX() { var instance = new Method_id_169(); char[] info = { 'a', 'x', 'a', 'a', 'x', 'a', 'a', 'x', 'a' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerMiddleColumnOReturnsO() { var instance = new Method_id_169(); char[] info = { 'a', 'o', 'a', 'a', 'o', 'a', 'a', 'o', 'a' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerFirstRowXReturnsX() { var instance = new Method_id_169(); char[] info = { 'x', 'x', 'x', 'a', 'a', 'a', 'a', 'a', 'a' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerFirstRowOReturnsO() { var instance = new Method_id_169(); char[] info = { 'o', 'o', 'o', 'a', 'a', 'a', 'a', 'a', 'a' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerMiddleRowXReturnsX() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'a', 'x', 'x', 'x', 'a', 'a', 'a' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerMiddleRowOReturnsO() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'a', 'o', 'o', 'o', 'a', 'a', 'a' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerLastRowXReturnsX() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'a', 'a', 'a', 'a', 'x', 'x', 'x' }; Assert.Equal('x', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerLastRowOReturnsO() { var instance = new Method_id_169(); char[] info = { 'a', 'a', 'a', 'a', 'a', 'a', 'o', 'o', 'o' }; Assert.Equal('o', instance.is_winner(info, 3)); }
[Fact] public void IsWinnerNoWinnerReturnsN() { var instance = new Method_id_169(); char[] info = { 'x', 'o', 'x', 'x', 'o', 'o', 'o', 'x', 'x' }; Assert.Equal('n', instance.is_winner(info, 3)); }

    }
}
