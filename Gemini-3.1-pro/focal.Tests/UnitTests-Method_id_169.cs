using Xunit;

namespace focal.Tests
{
    public class Method_id_169Tests
    {
        // Generated tests will be inserted below.
        [Fact] public void TestNumLessThanThreeReturnsN() { var obj = new Method_id_169(); char[] info = new char[] { 'x', 'x', 'x', '-', '-', '-', '-', '-', '-' }; var result = obj.is_winner(info, 2); Assert.Equal('n', result); }
[Fact] public void TestXWinsDiag048ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { 'x', '-', '-', '-', 'x', '-', '-', '-', 'x' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsDiag048ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { 'o', '-', '-', '-', 'o', '-', '-', '-', 'o' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsDiag246ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', 'x', '-', 'x', '-', 'x', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsDiag246ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', 'o', '-', 'o', '-', 'o', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsCol036ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { 'x', '-', '-', 'x', '-', '-', 'x', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsCol036ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { 'o', '-', '-', 'o', '-', '-', 'o', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsCol258ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', 'x', '-', '-', 'x', '-', '-', 'x' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsCol258ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', 'o', '-', '-', 'o', '-', '-', 'o' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsCol147ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { '-', 'x', '-', '-', 'x', '-', '-', 'x', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsCol147ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { '-', 'o', '-', '-', 'o', '-', '-', 'o', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsRow012ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { 'x', 'x', 'x', '-', '-', '-', '-', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsRow012ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { 'o', 'o', 'o', '-', '-', '-', '-', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsRow345ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', '-', 'x', 'x', 'x', '-', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsRow345ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', '-', 'o', 'o', 'o', '-', '-', '-' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestXWinsRow678ReturnsX() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', '-', '-', '-', '-', 'x', 'x', 'x' }; var result = obj.is_winner(info, 3); Assert.Equal('x', result); }
[Fact] public void TestOWinsRow678ReturnsO() { var obj = new Method_id_169(); char[] info = new char[] { '-', '-', '-', '-', '-', '-', 'o', 'o', 'o' }; var result = obj.is_winner(info, 3); Assert.Equal('o', result); }
[Fact] public void TestNoWinnerReturnsN() { var obj = new Method_id_169(); char[] info = new char[] { 'x', 'o', 'x', 'o', 'x', 'o', 'o', 'x', 'o' }; var result = obj.is_winner(info, 3); Assert.Equal('n', result); }

    }
}
