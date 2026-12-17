using Xunit;

namespace focal.Tests
{
    public class Method_id_169Tests
    {
        // Generated tests will be inserted below.
        [Theory] [InlineData("x   x   x", 'x')] [InlineData("o   o   o", 'o')] [InlineData("  x x x  ", 'x')] [InlineData("  o o o  ", 'o')] [InlineData("x  x  x  ", 'x')] [InlineData("o  o  o  ", 'o')] [InlineData("  x  x  x", 'x')] [InlineData("  o  o  o", 'o')] [InlineData(" x  x  x ", 'x')] [InlineData(" o  o  o ", 'o')] [InlineData("xxx      ", 'x')] [InlineData("ooo      ", 'o')] [InlineData("   xxx   ", 'x')] [InlineData("   ooo   ", 'o')] [InlineData("      xxx", 'x')] [InlineData("      ooo", 'o')] public void TestIsWinnerReturnsWinnerForAllWinningLines(string board, char expected) { var instance = new Method_id_169(); char[] info = board.ToCharArray(); char result = instance.is_winner(info, 3); Assert.Equal(expected, result); }
[Fact] public void TestIsWinnerNoWinnerReturnsN() { var instance = new Method_id_169(); char[] info = "xoxoxooxo".ToCharArray(); char result = instance.is_winner(info, 9); Assert.Equal('n', result); }
[Fact] public void TestIsWinnerEmptyBoardReturnsN() { var instance = new Method_id_169(); char[] info = "         ".ToCharArray(); char result = instance.is_winner(info, 3); Assert.Equal('n', result); }
[Theory] [InlineData(2)] [InlineData(0)] [InlineData(-1)] public void TestIsWinnerNumNotGreaterThanTwoReturnsN(int num) { var instance = new Method_id_169(); char[] info = "xxx      ".ToCharArray(); char result = instance.is_winner(info, num); Assert.Equal('n', result); }

    }
}
